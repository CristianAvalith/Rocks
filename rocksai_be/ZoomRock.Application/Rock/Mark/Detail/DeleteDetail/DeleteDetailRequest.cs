using MediatR;
using Swashbuckle.AspNetCore.Annotations;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.Detail.DeleteDetail;

public class DeleteDetailRequest : IRequest<ResponseData<DeleteDetailResponse,ResponseMessage>>
{
    public int DetailId { get; set; }
}
