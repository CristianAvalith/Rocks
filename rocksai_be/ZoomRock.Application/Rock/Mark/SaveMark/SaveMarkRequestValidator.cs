using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.SaveMark;
public class SaveMarkRequestValidator : AbstractValidator<SaveMarkRequest>
{
    private readonly MessageManager _messageManager;

    public SaveMarkRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(SaveMarkRequest.Title)));

        RuleFor(x => x.RockName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(SaveMarkRequest.RockName)));

        RuleFor(x => x.X)
             .NotEmpty()
             .WithMessage(_messageManager.GetNotification(
                 FunctionalMessage.NOT_NULL, nameof(SaveMarkRequest.X)));

        RuleFor(x => x.Y)
             .NotEmpty()
             .WithMessage(_messageManager.GetNotification(
                 FunctionalMessage.NOT_NULL, nameof(SaveMarkRequest.Y)));
    }
}