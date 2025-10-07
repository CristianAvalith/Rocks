using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ZoomRock.Persistance.Data.Tables;

[Table("Rock")]
public class Rock
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int WellId { get; set; }

    [Required]
    [ForeignKey("WellId")]
    public virtual Well Well { get; set; }

    [Required]
    public float DepthStart { get; set; }

    [Required] 
    public float DepthEnd { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Name { get; set; }    

    public DateTime CreationDate { get; set; }
}
