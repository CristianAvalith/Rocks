using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;
public class UpdateDetailRequestValidator : AbstractValidator<UpdateDetailRequest>
{
    private readonly MessageManager _messageManager;

    public UpdateDetailRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.DetailId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(UpdateDetailRequest.DetailId)));


        RuleFor(x => x.Note)
             .NotEmpty()
             .WithMessage(_messageManager.GetNotification(
                 FunctionalMessage.NOT_NULL, nameof(UpdateDetailRequest.Note)));
    }
}