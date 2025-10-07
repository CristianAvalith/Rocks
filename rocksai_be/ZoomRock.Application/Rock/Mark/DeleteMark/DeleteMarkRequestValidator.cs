using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.DeleteMark;
public class DeleteMarkRequestValidator : AbstractValidator<DeleteMarkRequest>
{
    private readonly MessageManager _messageManager;

    public DeleteMarkRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.MarkId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(DeleteMarkRequest.MarkId)));


    }
}