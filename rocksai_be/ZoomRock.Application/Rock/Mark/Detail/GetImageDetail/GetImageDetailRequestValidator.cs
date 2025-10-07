using FluentValidation;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.Detail.GetImageDetail;


public class GetImageDetailRequestValidator : AbstractValidator<GetImageDetailRequest>
{
    private readonly MessageManager _messageManager;

    public GetImageDetailRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(GetImageDetailRequest.FileName)));

    }
}