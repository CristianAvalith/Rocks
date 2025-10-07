using MediatR;
using Swashbuckle.AspNetCore.Annotations;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.DeleteMark;

public class DeleteMarkRequest : IRequest<ResponseData<DeleteMarkResponse,ResponseMessage>>
{
    public int MarkId { get; set; }
}
