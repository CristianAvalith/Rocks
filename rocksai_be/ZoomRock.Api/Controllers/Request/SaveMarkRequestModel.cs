using Swashbuckle.AspNetCore.Annotations;
namespace ZoomRock.Api.Controllers.Request;

[SwaggerSchema("")]
public class SaveMarkRequestModel
{
    /// <example>obsidiana</example>
    [SwaggerSchema("Rock Name")]
    public string RockName { get; set; }

    /// <example>Posible presencia de Calcio</example>
    [SwaggerSchema("Title")]
    public string Title { get; set; }

    /// <example>0.5</example>
    [SwaggerSchema("X")]
    public float X { get; set; }

    /// <example>0.6</example>
    [SwaggerSchema("Y")]
    public float Y { get; set; }
}
