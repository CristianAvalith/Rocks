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

namespace ZoomRock.Application.Rock.Mark.Detail.AddDetail;

public class AddDetailToMarkHandler : IRequestHandler<AddDetailToMarkRequest, ResponseData<AddDetailToMarkResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly IValidator<AddDetailToMarkRequest> _validator;
    private readonly MessageManager _messageManager;

    public AddDetailToMarkHandler(ILogRegister logger,
                             IRockService rockService,
                             MessageManager messageManager,
                             IValidator<AddDetailToMarkRequest> validator)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<AddDetailToMarkResponse, ResponseMessage>> Handle(AddDetailToMarkRequest request, CancellationToken cancellationToken)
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

            await _rockService.AddDetailToMarkAsync(request.MarkId, request.Note, request.File);

            var responseData = new ResponseData<AddDetailToMarkResponse, ResponseMessage>(
                                   code: (int)Code.Created,
                                   data: new AddDetailToMarkResponse() { Success = true },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (MarkNotFoundException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.MARK_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<AddDetailToMarkResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<AddDetailToMarkResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
