using MediatR;
using ZoomRock.Core.DTOs;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.ListWells;

public class ListWellsHandler : IRequestHandler<ListWellsRequest, ResponseData<ListWellsResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly MessageManager _messageManager;


    public ListWellsHandler(ILogRegister logger, IRockService rockService, MessageManager messageManager)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
    }

    public async Task<ResponseData<ListWellsResponse, ResponseMessage>> Handle(ListWellsRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(GetType().Name);

        try
        {
           List<WellData> listWells = await _rockService.ListWellsAsync();

            var responseData = new ResponseData<ListWellsResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new ListWellsResponse() { Wells = listWells },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<ListWellsResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<ListWellsResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
