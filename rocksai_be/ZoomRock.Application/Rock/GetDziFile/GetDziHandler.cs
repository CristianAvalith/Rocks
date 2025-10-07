using FluentValidation;
using MediatR;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GetDziFile;

public class GetDziHandler : IRequestHandler<GetDziRequest, ResponseData<GetDziResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _imageService;
    private readonly IValidator<GetDziRequest> _validator;
    private readonly MessageManager _messageManager;


    public GetDziHandler(ILogRegister logger,
                             IRockService imageService,
                             MessageManager messageManager,
                             IValidator<GetDziRequest> validator)
    {
        _logger = logger;
        _imageService = imageService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<GetDziResponse, ResponseMessage>> Handle(GetDziRequest request, CancellationToken cancellationToken)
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

            string dziPath = await _imageService.GetDziFileAsync(request.FileName, request.WellName);

            var responseData = new ResponseData<GetDziResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new GetDziResponse() { DziPath = dziPath},
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (DziNotFoundException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.DZI_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<GetDziResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<GetDziResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
