using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(e => e.PasswordHash)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        // Relationship configured on the User side
        builder.HasMany(e => e.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.Email)
            .IsUnique();

        //Default users password "Password!!!2026"
        builder.HasData(
            new User
            {
                Id = "af5bdb0e-1645-480d-a9d2-a19192b9a21d",
                Email = "default@taskmanager.com",
                Name = "Default User",
                PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=",
                CreatedAt = new DateTime(2026, 06, 27)
            },
            new User { Id = "b11c749d-006b-4ef7-b47c-c19a2f8028f5", Email = "john.doe@gmail.com", Name = "John Doe", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "1e45e0ff-b929-447a-bb09-99d5773ff271", Email = "alice.smith@yahoo.com", Name = "Alice Smith", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a004", Email = "bob.johnson@outlook.com", Name = "Bob Johnson", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a005", Email = "carol.williams@gmail.com", Name = "Carol Williams", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a006", Email = "david.brown@hotmail.com", Name = "David Brown", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a007", Email = "emily.davis@gmail.com", Name = "Emily Davis", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a008", Email = "frank.miller@icloud.com", Name = "Frank Miller", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a009", Email = "grace.wilson@gmail.com", Name = "Grace Wilson", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a010", Email = "henry.moore@outlook.com", Name = "Henry Moore", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a011", Email = "ivy.taylor@yahoo.com", Name = "Ivy Taylor", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a012", Email = "jack.anderson@gmail.com", Name = "Jack Anderson", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a013", Email = "kate.thomas@hotmail.com", Name = "Kate Thomas", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a014", Email = "leo.white@gmail.com", Name = "Leo White", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a015", Email = "mia.harris@outlook.com", Name = "Mia Harris", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a016", Email = "noah.martin@yahoo.com", Name = "Noah Martin", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a017", Email = "olivia.clark@gmail.com", Name = "Olivia Clark", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a018", Email = "paul.lewis@hotmail.com", Name = "Paul Lewis", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a019", Email = "ryan.walker@gmail.com", Name = "Ryan Walker", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) },
            new User { Id = "33a1a09d-1645-480d-a9d2-a19192b9a020", Email = "sophia.hall@outlook.com", Name = "Sophia Hall", PasswordHash = "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=", CreatedAt = new DateTime(2026, 06, 27) }
        );
    }
}
