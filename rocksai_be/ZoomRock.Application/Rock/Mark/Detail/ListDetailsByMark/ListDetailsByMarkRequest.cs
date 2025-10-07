using MediatR;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.Detail.ListDetailsByMark;


public class ListDetailsByMarkRequest : IRequest<ResponseData<ListDetailsByMarkResponse, ResponseMessage>>
{
    public int MarkId { get; set; }
}