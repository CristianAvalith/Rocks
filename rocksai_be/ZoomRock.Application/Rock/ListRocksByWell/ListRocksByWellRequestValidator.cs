using FluentValidation;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.ListRocksByWell;

public class ListRocksByWellRequestValidator : AbstractValidator<ListRocksByWellRequest>
{
    private readonly MessageManager _messageManager;

    public ListRocksByWellRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.WellId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(ListRocksByWellRequest.WellId)));

    }
}