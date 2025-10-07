using Swashbuckle.AspNetCore.Annotations;
namespace ZoomRock.Api.Controllers.Request;

public class UpdateDetailRequestModel
{
    /// <example>1</example>
    [SwaggerSchema("Detail Id")]
    public int DetailId { get; set; }

    /// <example>Se evalúa presencia de rocas calizas. Esto fue extraido del pozo el día 9/4/25</example>
    [SwaggerSchema("Note")]
    public string Note { get; set; }
}
