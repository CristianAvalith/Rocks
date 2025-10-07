using MediatR;
using ZoomRock.CrossCutting.ResponseData;
namespace ZoomRock.Application.Rock.Mark.ListMarks;

public class ListMarksRequest : IRequest<ResponseData<ListMarksResponse,ResponseMessage>>
{
    public string RockName { get; set; }
}
