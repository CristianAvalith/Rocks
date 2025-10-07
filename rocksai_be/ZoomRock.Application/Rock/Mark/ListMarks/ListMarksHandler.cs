using MediatR;
using ZoomRock.Core.DTOs;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;
namespace ZoomRock.Application.Rock.Mark.ListMarks;

public class ListMarksHandler : IRequestHandler<ListMarksRequest, ResponseData<ListMarksResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _rockService;
    private readonly MessageManager _messageManager;


    public ListMarksHandler(ILogRegister logger, IRockService rockService, MessageManager messageManager)
    {
        _logger = logger;
        _rockService = rockService;
        _messageManager = messageManager;
    }

    public async Task<ResponseData<ListMarksResponse, ResponseMessage>> Handle(ListMarksRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(GetType().Name);

        try
        {
           List<MarkData> marks = await _rockService.ListMarksAsync(request.RockName);

            var responseData = new ResponseData<ListMarksResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new ListMarksResponse() { Marks = marks },
                                   message: null
                                   );

            return await Task.FromResult(responseData);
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

    private async Task<ResponseData<ListMarksResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<ListMarksResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
