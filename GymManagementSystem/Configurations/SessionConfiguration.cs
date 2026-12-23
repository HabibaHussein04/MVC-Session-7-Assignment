using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        builder.HasOne(x => x.Trainer).WithMany(t => t.Sessions)
            .HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("SessionCapacityConstraint", "Capacity BETWEEN 1 AND 25");
            t.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
        });
    }
}
