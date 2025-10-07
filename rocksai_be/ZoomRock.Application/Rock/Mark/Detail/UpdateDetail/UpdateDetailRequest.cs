using MediatR;
using Swashbuckle.AspNetCore.Annotations;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;

public class UpdateDetailRequest : IRequest<ResponseData<UpdateDetailResponse,ResponseMessage>>
{
    public int DetailId { get; set; }

    public string Note { get; set; }
}
