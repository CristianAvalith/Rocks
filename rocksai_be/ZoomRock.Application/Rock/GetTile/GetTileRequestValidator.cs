using FluentValidation;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.GetTile;

public class GetTileRequestValidator : AbstractValidator<GetTileRequest>
{
    private readonly MessageManager _messageManager;

    public GetTileRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(GetTileRequest.FileName)));

        RuleFor(x => x.Level)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(GetTileRequest.Level)));
    }
}