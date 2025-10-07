using FluentValidation;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.ListMarks;

public class ListMarksRequestValidator : AbstractValidator<ListMarksRequest>
{
    private readonly MessageManager _messageManager;

    public ListMarksRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.RockName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(ListMarksRequest.RockName)));

    }
}