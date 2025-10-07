using FluentValidation;
using MediatR;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.Core.Interfaces;
using ZoomRock.CrossCutting.Exceptions;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GetTile;

public class GetTileHandler : IRequestHandler<GetTileRequest, ResponseData<GetTileResponse, ResponseMessage>>
{
    private readonly ILogRegister _logger;
    private readonly IRockService _imageService;
    private readonly IValidator<GetTileRequest> _validator;
    private readonly MessageManager _messageManager;


    public GetTileHandler(ILogRegister logger,
                             IRockService imageService,
                             MessageManager messageManager,
                             IValidator<GetTileRequest> validator)
    {
        _logger = logger;
        _imageService = imageService;
        _messageManager = messageManager;
        _validator = validator;
    }

    public async Task<ResponseData<GetTileResponse, ResponseMessage>> Handle(GetTileRequest request, CancellationToken cancellationToken)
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

            string tilePath = await _imageService.GetTilePathAsync(request.WellName, request.FileName, request.Level, request.X, request.Y);

            var responseData = new ResponseData<GetTileResponse, ResponseMessage>(
                                   code: (int)Code.Success,
                                   data: new GetTileResponse() { TilePath = tilePath},
                                   message: null
                                   );

            return await Task.FromResult(responseData);
        }
        catch (ParameterException e)
        {
            return await HandleException(Code.BadRequest, e.Errors, e);
        }
        catch (TileNotFoundException e)
        {
            return await HandleException(Code.NotFound, [_messageManager.GetNotification(FunctionalMessage.TILE_NOT_FOUND)], e);
        }
        catch (Exception e)
        {
            return await HandleException(Code.ServiceUnavailable, [_messageManager.GetNotification(FunctionalMessage.SERVICE_UNAVAILABLE)], e);
        }
    }

    private async Task<ResponseData<GetTileResponse, ResponseMessage>> HandleException(Code errorCode, List<string> message, Exception e)
    {
        _logger.LogError(e, e.Message);

        var responseData = new ResponseData<GetTileResponse, ResponseMessage>(
                           code: (int)errorCode,
                           data: null,
                           message: new ResponseMessage()
                           {
                               Message = message
                           });

        return await Task.FromResult(responseData);
    }
}
