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
namespace ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;

public class UpdateDetailHandler : IRequestHandler<UpdateDetailRequest, ResponseData<UpdateDetailResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly IValidator<UpdateDetailRequest> _validator;
    private readonly MessageManager _messageManager;

    public UpdateDetailHandler(ILogRegister logger,
                             IRockService rockService,
                             MessageManager messageManager,
                             IValidator<UpdateDetailRequest> validator)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<UpdateDetailResponse, ResponseMessage>> Handle(UpdateDetailRequest request, CancellationToken cancellationToken)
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

            await _rockService.UpdateDetailAsync(request.DetailId, request.Note);

            var responseData = new ResponseData<UpdateDetailResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new UpdateDetailResponse() { Success = true },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (DetailNotFoundException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.DETAIL_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<UpdateDetailResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<UpdateDetailResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
