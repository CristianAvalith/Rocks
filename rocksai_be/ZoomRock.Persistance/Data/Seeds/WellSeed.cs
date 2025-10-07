using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZoomRock.Persistance.Data.Tables;
namespace ZoomRock.Persistance.Data.Seeds;

class WellSeed : IEntityTypeConfiguration<Well>
{
    public void Configure(EntityTypeBuilder<Well> builder)
    {
        builder.HasData(
            new Well
            {
                Id = 1,
                Name = "Naturaleza",
                CreationDate = new DateTime(2025, 2, 26, 18, 3, 34, 961, DateTimeKind.Utc).AddTicks(7445),

            });
    }
}