using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Infrastructure.Identity;

namespace UTB.Utulek.Infrastructure.Database.Configuration;

public class VirtualAdoptionConfiguration : IEntityTypeConfiguration<VirtualAdoption>
{
    public void Configure(EntityTypeBuilder<VirtualAdoption> builder)
    {
        // VirtualAdoption.User má typ rozhraní IApplicationUser (Domain o Identity neví),
        // EF ho proto musí namapovat na konkrétní třídu ApplicationUser.
        // Délka 255 odpovídá sloupci AspNetUsers.Id, jinak MySQL cizí klíč nevytvoří (longtext).
        builder.Property(v => v.UserId).HasMaxLength(255);

        builder.HasOne<ApplicationUser>(v => v.User as ApplicationUser)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
