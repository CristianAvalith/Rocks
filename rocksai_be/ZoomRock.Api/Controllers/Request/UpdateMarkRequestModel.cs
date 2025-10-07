using Swashbuckle.AspNetCore.Annotations;

namespace ZoomRock.Api.Controllers.Request;

public class UpdateMarkRequestModel
{
    /// <example>1</example>
    [SwaggerSchema("Mark Id")]
    public int MarkId { get; set; }

    /// <example>Presencia de Calcio</example>
    [SwaggerSchema("Title")]
    public string Title { get; set; }

    /// <example>0.9</example>
    [SwaggerSchema("X")]
    public float X { get; set; }

    /// <example>0.3</example>
    [SwaggerSchema("Y")]
    public float Y { get; set; }
}
