using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ZoomRock.Persistance.Data.Tables;

[Table("Well")]
public class Well
{

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    public List<Rock> Rocks { get; set; } = [];

}
