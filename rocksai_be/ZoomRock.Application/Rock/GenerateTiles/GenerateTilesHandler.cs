using MediatR;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GenerateTiles;

public class GenerateTilesHanlder : IRequestHandler<GenerateTilesRequest, ResponseData<GenerateTilesResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _imageService;
    private readonly MessageManager _messageManager;


    public GenerateTilesHanlder(ILogRegister logger, IRockService imageService, MessageManager messageManager)
    {
        _logger = logger;
        _imageService = imageService;
        _messageManager = messageManager;
    }

    public async Task<ResponseData<GenerateTilesResponse, ResponseMessage>> Handle(GenerateTilesRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(GetType().Name);

        try
        {
            await _imageService.GenerateTilesAsync();

            var responseData = new ResponseData<GenerateTilesResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new GenerateTilesResponse() { Success = true},
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (WellsFolderNotExistException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.WELL_FOLDER_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<GenerateTilesResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<GenerateTilesResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
