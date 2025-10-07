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

namespace ZoomRock.Application.Rock.Mark.Detail.ListDetailsByMark;

public class ListDetailsByMarkHandler : IRequestHandler<ListDetailsByMarkRequest, ResponseData<ListDetailsByMarkResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly IValidator<ListDetailsByMarkRequest> _validator;
    private readonly MessageManager _messageManager;


    public ListDetailsByMarkHandler(ILogRegister logger,
                             IRockService rockService,
                             MessageManager messageManager,
                             IValidator<ListDetailsByMarkRequest> validator)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<ListDetailsByMarkResponse, ResponseMessage>> Handle(ListDetailsByMarkRequest request, CancellationToken cancellationToken)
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

            List<MarkDetailData> details = await _rockService.ListDetailsByMarkAsync(request.MarkId);

            var responseData = new ResponseData<ListDetailsByMarkResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new ListDetailsByMarkResponse() { Details = details },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<ListDetailsByMarkResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<ListDetailsByMarkResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
