using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name).HasColumnType("varchar(50)").HasMaxLength(50);
        builder.Property(x => x.Email).HasColumnType("varchar(100)").HasMaxLength(100);
        builder.Property(x => x.Phone).HasColumnType("varchar(11)").HasMaxLength(11);
        builder.ComplexProperty(x => x.Address);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_" + typeof(T).Name + "_Email",
                "Email LIKE '_%@_%._%'");
            t.HasCheckConstraint("CK_" + typeof(T).Name + "_Phone",
                "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%') AND Phone NOT LIKE '%[^0-9]%'");
        });
    }
}
