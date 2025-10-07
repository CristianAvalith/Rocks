using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.ListWells;

public class ListWellsRequest : IRequest<ResponseData<ListWellsResponse,ResponseMessage>>
{
}
