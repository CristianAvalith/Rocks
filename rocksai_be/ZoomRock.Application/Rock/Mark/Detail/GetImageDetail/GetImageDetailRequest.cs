using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.Detail.GetImageDetail;


public class GetImageDetailRequest : IRequest<ResponseData<GetImageDetailResponse, ResponseMessage>>
{
    public string FileName { get; set; }
}