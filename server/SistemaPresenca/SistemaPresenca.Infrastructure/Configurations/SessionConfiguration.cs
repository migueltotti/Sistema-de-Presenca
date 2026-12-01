using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPresenca.Domain.Entities;

namespace SistemaPresenca.Infrastructure.Configurations;

public class SessionConfiguration : BaseEntityConfiguration<Session>
{
    public override void Configure(EntityTypeBuilder<Session> builder)
    {
        base.Configure(builder);

        builder.ToTable("Sessions");

        builder.Property(s => s.InitiedAt)
            .IsRequired(false);

        builder.Property(s => s.FinalizedAt)
            .IsRequired(false);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(s => s.TotalLessons)
            .IsRequired();

        builder.Property(s => s.RoomBookingId)
            .IsRequired(false);

        builder.HasOne(s => s.Subject)
            .WithMany()
            .HasForeignKey(s => s.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}