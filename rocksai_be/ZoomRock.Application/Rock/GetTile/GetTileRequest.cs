using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.GetTile;


public class GetTileRequest : IRequest<ResponseData<GetTileResponse, ResponseMessage>>
{
    public string WellName { get; set; }
    public string FileName { get; set; }
    public int Level { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}