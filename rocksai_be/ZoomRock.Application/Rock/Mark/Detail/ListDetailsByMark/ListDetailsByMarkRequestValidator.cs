using FluentValidation;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.Detail.ListDetailsByMark;


public class ListDetailsByMarkRequestValidator : AbstractValidator<ListDetailsByMarkRequest>
{
    private readonly MessageManager _messageManager;

    public ListDetailsByMarkRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.MarkId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(ListDetailsByMarkRequest.MarkId)));

    }
}