using Swashbuckle.AspNetCore.Annotations;

namespace ZoomRock.Api.Controllers.Request;

public class AddDetailToMarkRequestModel

{
    /// <example>1</example>
    [SwaggerSchema("Mark Id")]
    public int MarkId { get; set; }

    /// <example>Se evalúa presencia de rocas calizas</example>
    [SwaggerSchema("Note")]
    public string Note { get; set; }

    public IFormFile File { get; set; }
}
