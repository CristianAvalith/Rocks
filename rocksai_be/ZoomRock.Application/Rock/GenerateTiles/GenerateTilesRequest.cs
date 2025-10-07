using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GenerateTiles;

public class GenerateTilesRequest : IRequest<ResponseData<GenerateTilesResponse, ResponseMessage>>
{
}
