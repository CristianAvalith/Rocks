using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.UpdateMark;
public class UpdateMarkRequestValidator : AbstractValidator<UpdateMarkRequest>
{
    private readonly MessageManager _messageManager;

    public UpdateMarkRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(UpdateMarkRequest.Title)));

        RuleFor(x => x.MarkId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(UpdateMarkRequest.MarkId)));

        RuleFor(x => x.X)
             .NotEmpty()
             .WithMessage(_messageManager.GetNotification(
                 FunctionalMessage.NOT_NULL, nameof(UpdateMarkRequest.X)));

        RuleFor(x => x.Y)
             .NotEmpty()
             .WithMessage(_messageManager.GetNotification(
                 FunctionalMessage.NOT_NULL, nameof(UpdateMarkRequest.Y)));
    }
}