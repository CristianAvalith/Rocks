using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ZoomRock.Persistance.Data.Tables;

[Table("Mark")]
public class Mark
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    [Required]
    public int RockId { get; set; }

    [ForeignKey("RockId")]
    public virtual Rock Rock { get; set; }

    [Required]
    public float X { get; set; }

    [Required]
    public float Y { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }

    public ICollection<MarkDetail> Details { get; set; }

}
