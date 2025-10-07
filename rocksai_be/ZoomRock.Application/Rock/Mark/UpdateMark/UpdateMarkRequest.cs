using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.UpdateMark;

public class UpdateMarkRequest : IRequest<ResponseData<UpdateMarkResponse, ResponseMessage>>
{
    public int MarkId { get; set; }
    public string Title { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
}