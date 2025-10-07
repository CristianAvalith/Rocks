using MediatR;
using Swashbuckle.AspNetCore.Annotations;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.SaveMark;

public class SaveMarkRequest : IRequest<ResponseData<SaveMarkResponse,ResponseMessage>>
{
    public string RockName { get; set; }
    public string Title { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
}
