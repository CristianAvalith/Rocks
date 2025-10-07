using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.Detail.DeleteDetail;
public class DeleteDetailRequestValidator : AbstractValidator<DeleteDetailRequest>
{
    private readonly MessageManager _messageManager;

    public DeleteDetailRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.DetailId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(DeleteDetailRequest.DetailId)));


    }
}