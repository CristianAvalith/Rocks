using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.GetDziFile;

public class GetDziRequestValidator : AbstractValidator<GetDziRequest>
{
    private readonly MessageManager _messageManager;

    public GetDziRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(GetDziRequest.FileName)));

        RuleFor(x => x.WellName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(GetDziRequest.WellName)));
    }
}