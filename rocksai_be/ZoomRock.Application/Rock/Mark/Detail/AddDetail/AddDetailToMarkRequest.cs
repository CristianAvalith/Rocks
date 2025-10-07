using MediatR;
using Microsoft.AspNetCore.Http;
using ZoomRock.CrossCutting.ResponseData;

namespace ZoomRock.Application.Rock.Mark.Detail.AddDetail;

public class AddDetailToMarkRequest : IRequest<ResponseData<AddDetailToMarkResponse,ResponseMessage>>
{

    public int MarkId { get; set; }

    public string Note { get; set; }

    public IFormFile File { get; set; }
}
