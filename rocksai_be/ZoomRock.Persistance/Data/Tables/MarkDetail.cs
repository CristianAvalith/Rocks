using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZoomRock.Persistance.Data.Tables;

[Table("MarkDetail")]
public class MarkDetail
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MarkId { get; set; }

    [ForeignKey("MarkId")]
    public Mark Mark { get; set; }

    public string Url { get; set; }

    [Required]
    public string Note { get; set; }

    [Required]
    public DateTime CreationDate { get; set; }
}