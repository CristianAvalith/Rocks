using FluentValidation;
using MediatR;
using ZoomRock.Core.DTOs;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.SaveMark;

public class SaveMarkHandler : IRequestHandler<SaveMarkRequest, ResponseData<SaveMarkResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly IValidator<SaveMarkRequest> _validator;
    private readonly MessageManager _messageManager;

    public SaveMarkHandler(ILogRegister logger,
                             IRockService rockService,
                             MessageManager messageManager,
                             IValidator<SaveMarkRequest> validator)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<SaveMarkResponse, ResponseMessage>> Handle(SaveMarkRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(GetType().Name);

        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errorMessages = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
                throw new ParameterException(errorMessages);
            }

            MarkData mark = await _rockService.SaveMarkAsync(request.RockName, request.Title, request.X, request.Y);

            var responseData = new ResponseData<SaveMarkResponse, ResponseMessage>(
                                   code: (int)Code.Created,
                                   data: new SaveMarkResponse() { Mark = mark },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (RockNotFoundException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.ROCK_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<SaveMarkResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<SaveMarkResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
