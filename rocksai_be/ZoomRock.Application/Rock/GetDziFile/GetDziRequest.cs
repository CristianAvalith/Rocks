using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GetDziFile;

public class GetDziRequest : IRequest<ResponseData<GetDziResponse,ResponseMessage>>
{
    public string FileName { get; set; }
    public string WellName { get; set; }

}
