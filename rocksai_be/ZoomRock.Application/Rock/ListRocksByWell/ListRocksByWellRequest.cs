using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.ListRocksByWell;


public class ListRocksByWellRequest : IRequest<ResponseData<ListRocksByWellResponse, ResponseMessage>>
{
    public int WellId { get; set; }
}