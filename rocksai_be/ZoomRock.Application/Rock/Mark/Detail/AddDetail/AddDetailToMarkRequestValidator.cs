using FluentValidation;
using ZoomRock.CrossCutting.Messages;
using ZoomRock.CrossCutting.MessagesManager;
namespace ZoomRock.Application.Rock.Mark.Detail.AddDetail;

public class AddDetailToMarkRequestValidator : AbstractValidator<AddDetailToMarkRequest>
{
    private readonly MessageManager _messageManager;

    public AddDetailToMarkRequestValidator(MessageManager messageManager)
    {
        _messageManager = messageManager;
        ValidateMandatory();
    }
    private void ValidateMandatory()
    {
        RuleFor(x => x.MarkId)
            .NotEmpty()
            .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.NOT_NULL, nameof(AddDetailToMarkRequest.MarkId)));
        
        When(x => x.File != null, () =>
        {
            RuleFor(x => x.File)
                .Must(file =>
                {
                    var permittedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(file.FileName)?.ToLower();
                    return permittedExtensions.Contains(extension);
                })
                .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.FORMAT_IMAGE_ERROR, nameof(AddDetailToMarkRequest.File)));

            RuleFor(x => x.File.ContentType)
                .Must(type => type == "image/jpeg" || type == "image/png")
                .WithMessage(_messageManager.GetNotification(
                FunctionalMessage.FORMAT_IMAGE_ERROR, nameof(AddDetailToMarkRequest.File)));
        });
    }
}