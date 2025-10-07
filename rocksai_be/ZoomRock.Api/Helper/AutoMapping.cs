using AutoMapper;
using ZoomRock.Api.Controllers.Request;
using ZoomRock.Application.Rock.Mark.Detail.AddDetail;
using ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;
using ZoomRock.Application.Rock.Mark.SaveMark;
using ZoomRock.Application.Rock.Mark.UpdateMark;
using ZoomRock.Core.DTOs;
using ZoomRock.Persistance.Data.Tables;

namespace ZoomRock.Api.Helper;

public class AutoMapping : Profile
{
    public AutoMapping()
    {

        EntityToDto();
        ModelToRequest();
    }

    private void EntityToDto()
    {
        CreateMap<Well, WellData>();
        CreateMap<Rock, RockData>();
        CreateMap<Mark, MarkData>();
        CreateMap<MarkDetail, MarkDetailData>();

    }

    private void ModelToRequest()
    {
        CreateMap<SaveMarkRequestModel, SaveMarkRequest>();
        CreateMap<AddDetailToMarkRequestModel, AddDetailToMarkRequest>();
        CreateMap<UpdateDetailRequestModel, UpdateDetailRequest>();
        CreateMap<UpdateMarkRequestModel, UpdateMarkRequest>();
    }

}
