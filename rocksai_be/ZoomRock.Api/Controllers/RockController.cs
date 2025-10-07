using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ZoomRock.Api.Controllers.Request;
using ZoomRock.Application.Rock.GenerateTiles;
using ZoomRock.Application.Rock.GetDziFile;
using ZoomRock.Application.Rock.GetTile;
using ZoomRock.Application.Rock.ListRocksByWell;
using ZoomRock.Application.Rock.ListWells;
using ZoomRock.Application.Rock.Mark.DeleteMark;
using ZoomRock.Application.Rock.Mark.Detail.AddDetail;
using ZoomRock.Application.Rock.Mark.Detail.DeleteDetail;
using ZoomRock.Application.Rock.Mark.Detail.GetImageDetail;
using ZoomRock.Application.Rock.Mark.Detail.ListDetailsByMark;
using ZoomRock.Application.Rock.Mark.Detail.UpdateDetail;
using ZoomRock.Application.Rock.Mark.ListMarks;
using ZoomRock.Application.Rock.Mark.SaveMark;
using ZoomRock.Application.Rock.Mark.UpdateMark;
using ZoomRock.CrossCutting.Helpers;
using ZoomRock.CrossCutting.Log;
namespace ZoomRock.Api.Controllers;

[ApiController]
[Route("api/v1/rock")]
public class RockController : ControllerBase
{
    private readonly ILogRegister _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public RockController(ILogRegister logger, IMediator mediator, IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    #region GENERATE TILES
    [HttpPost("generate-tiles")]
    public async Task<IActionResult> GenerateTiles()
    {
        _logger.LogInformation(nameof(GenerateTiles), GetType().Name);

        try
        {
            var result = await _mediator.Send(new GenerateTilesRequest());

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            return StatusCode(500, "Error al procesar las imágenes.");
        }
    }
    #endregion

    #region GET DZI
    [HttpGet("get-dzi")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDziFile([FromQuery] string wellName, [FromQuery] string fileName)
    {
        try
        {
            var result = await _mediator.Send(new GetDziRequest() { FileName = fileName, WellName = wellName });

            if (result.Code == (int)Code.Success)
            {
                return PhysicalFile(result.Data.DziPath, "application/xml");
            }

            return result.Code switch
            {
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };

        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }

    #endregion

    #region LIST well
    [HttpGet("list-wells")]
    public async Task<IActionResult> ListWells()
    {
        try
        {
            var result = await _mediator.Send(new ListWellsRequest());

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }

    [HttpGet("list-rocks-by-well")]
    public async Task<IActionResult> ListRocksByWellId([FromQuery] int wellId)
    {
        try
        {
            var result = await _mediator.Send(new ListRocksByWellRequest() { WellId = wellId});

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region GET TILE
    [HttpGet("get-tile/{wellName}/{rockName}/{level}/{x}_{y}.jpg")]
    public async Task<IActionResult> GetTile(string wellName, string rockName, int level, int x, int y)
    {
        try
        {
            var result = await _mediator.Send(new GetTileRequest() { WellName = wellName, FileName = rockName, Level = level, X = x, Y = y });

            if (result.Code == (int)Code.Success)
            {
                return PhysicalFile(result.Data.TilePath, "image/jpeg");
            }

            return result.Code switch
            {
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }

    #endregion

    #region SAVE MARK
    [HttpPost("save-mark")]
    public async Task<IActionResult> SaveMark([FromBody] SaveMarkRequestModel request)
    {
        try
        {
            var result = await _mediator.Send(_mapper.Map<SaveMarkRequest>(request));

            return result.Code switch
            {
                (int)Code.Created => Created("", result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }

    #endregion

    #region LIST MARKS BY ROCK
    [HttpGet("list-marks")]
    public async Task<IActionResult> ListMarks([FromQuery] string rockName)
    {
        try
        {
            var result = await _mediator.Send(new ListMarksRequest() { RockName = rockName });

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region UPDATE MARK
    [HttpPut("update-mark")]
    public async Task<IActionResult> UpdateMark([FromBody] UpdateMarkRequestModel request)
    {
        try
        {
            var result = await _mediator.Send(_mapper.Map<UpdateMarkRequest>(request));

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }

    #endregion

    #region DELETE MARK
    [HttpDelete("delete-mark")]
    public async Task<IActionResult> DeleteMark([FromQuery] int markId)
    {
        try
        {
            var result = await _mediator.Send(new DeleteMarkRequest() { MarkId = markId});

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region ADD DETAIL TO MARK
    [HttpPost("add-detail")]
    public async Task<IActionResult> AddNoteToMark([FromForm] AddDetailToMarkRequestModel request)
    {
        try
        {
            var result = await _mediator.Send(_mapper.Map<AddDetailToMarkRequest>(request));

            return result.Code switch
            {
                (int)Code.Created => Created("", result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region LIST DETAIL BY MARK

    [HttpGet("list-detail-by-mark")]
    public async Task<IActionResult> ListDetailByMark([FromQuery] int markId)
    {
        try
        {
            var result = await _mediator.Send(new ListDetailsByMarkRequest() { MarkId = markId });
            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region UPDATE DETAIL 
    [HttpPut("update-detail")]
    public async Task<IActionResult> UpdateDetail([FromBody] UpdateDetailRequestModel request)
    {
        try
        {
            var result = await _mediator.Send(_mapper.Map<UpdateDetailRequest>(request));

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region DELETE DETAIL
    [HttpDelete("delete-detail")]
    public async Task<IActionResult> DeleteDetail([FromQuery] int detailId)
    {
        try
        {
            var result = await _mediator.Send(new DeleteDetailRequest() { DetailId = detailId });

            return result.Code switch
            {
                (int)Code.Success => Ok(result),
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion

    #region GET IMAGE DETAIL
    [HttpGet("get-image-detail/{fileName}")]
    public async Task<IActionResult> GetImageDetail(string fileName)
    {
        try
        {
            var result = await _mediator.Send(new GetImageDetailRequest() { FileName = fileName });

            if (result.Code == (int)Code.Success)
            {
                return PhysicalFile(result.Data.FilePath, "image/jpeg");
            }
            return result.Code switch
            {
                (int)Code.BadRequest => BadRequest(result),
                (int)Code.NotFound => NotFound(result),
                (int)Code.ServiceUnavailable => StatusCode(StatusCodes.Status503ServiceUnavailable, result),
                _ => StatusCode(StatusCodes.Status503ServiceUnavailable, result)
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Ha ocurrido un error en el servidor");
        }
    }
    #endregion
}