using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Runtime.Intrinsics.X86;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data.Configurations;

public class UserTaskConfiguration : IEntityTypeConfiguration<UserTask>
{
    public void Configure(EntityTypeBuilder<UserTask> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        // Safe relational link back to User
        builder.HasOne(e => e.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.UserId);

        var defaultUserId = "af5bdb0e-1645-480d-a9d2-a19192b9a21d";

        builder.HasData(
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572001"), Title = "Implement JWT Authentication", Description = "Configure middleware and token validation parameters in Program.cs", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 25), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 22) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572002"), Title = "Setup Clean Architecture Scaffold", Description = "Create core project layers: Domain, Application, Infrastructure, and API", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 26), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 23) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572003"), Title = "Write Application Unit Tests", Description = "Cover CreateUserTaskCommandHandler using Moq and FluentAssertions framework", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 06, 28), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 24) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572004"), Title = "Configure SQL Server Database", Description = "Switch EF Core provider from In-Memory engine over to physical local instance", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 27), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 24) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572005"), Title = "Apply Entity Configurations", Description = "Extract OnModelCreating inline statements into separate Fluent API mapping files", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 29), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 25) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572006"), Title = "Fix CurrentUserService DI Error", Description = "Register AddHttpContextAccessor dependency hierarchy inside bootstrap configuration", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 28), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 25) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572007"), Title = "Create MediatR Validation Behavior", Description = "Intercept operational requests globally to trigger automated FluentValidation checks", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 06, 30), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 26) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572008"), Title = "Build Angular 21 Architecture Shell", Description = "Initialize standalone workspace framework containing unified routing contexts", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 07, 01), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 26) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572009"), Title = "Integrate PrimeNG Styling Presets", Description = "Import Aura visual design structure configurations into global styles pipeline", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 29), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 26) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572010"), Title = "Refactor UserSession NgRx Store", Description = "Rebuild legacy component classes using lightweight functional signalStore blocks", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 07, 02), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572011"), Title = "Implement Double-Bang Operator Fix", Description = "Enforce strict boolean casting properties on state authentication selector signals", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 06, 30), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572012"), Title = "Unify Frontend Single File Components", Description = "Consolidate inline layouts, scss blocks, and lifecycle logics inside a single file", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 07, 03), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572013"), Title = "Fix RouterLink Unknown Reference Error", Description = "Explicitly declare core navigation modules within component metadata arrays", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 07, 01), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572014"), Title = "Resolve DatePipe Compilation Warnings", Description = "Import CommonModule references into datatable grid rendering files", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 07, 02), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572015"), Title = "Remove Obsolete Animations Package", Description = "Drop legacy packages since PrimeNG v21 utilizes native fluid CSS transitions", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 07, 03), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572016"), Title = "Patch tsconfig app output boundaries", Description = "Append missing rootDir configurations to satisfy compile tracking properties", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 07, 04), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572017"), Title = "Fix Deep Linking MIME Type Failures", Description = "Configure explicit withHashLocation routing strategies into core app configurations", Status = (UserTaskStatus)2, DueDate = new DateTime(2026, 07, 05), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572018"), Title = "Stabilize Paginator State Contexts", Description = "Swap destructuring if directives with native hidden layout property bindings", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 07, 04), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572019"), Title = "Hook Native Table Loading Overlays", Description = "Map data indicators directly to async loading state control signals", Status = (UserTaskStatus)1, DueDate = new DateTime(2026, 07, 05), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572020"), Title = "Optimize Server Side Task Pagination", Description = "Introduce database level Skip and Take operations returning unified total counts", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 06), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572021"), Title = "Create Paged Task Query Endpoints", Description = "Expose query parameters for page filtering through minimal API parameters", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 07), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572022"), Title = "Build Task Creation Dialog Modal", Description = "Design input forms encapsulating textareas and calendar controls", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 08), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572023"), Title = "Integrate Task Autocomplete Searches", Description = "Leverage existing paginated user lists to fetch assignees during typing loops", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 09), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572024"), Title = "Fix Object Object String Serialization", Description = "Declare explicit list formatting items using custom template components", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 10), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572025"), Title = "Debug User Session Identity Storage", Description = "Trace login success handler endpoints to stop pushing null references", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 11), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572026"), Title = "Configure Global Toast Interceptors", Description = "Bind unified toast listeners to capture transactional feedback from APIs", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 12), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572027"), Title = "Enforce Cross-Field Form Controls", Description = "Write advanced match validators preventing password mismatch signup loops", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 13), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572028"), Title = "Secure Server Data Query Scopes", Description = "Enforce multi-tenant where boundaries inside data layer repository scripts", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 14), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) },
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572029"), Title = "Clean launchSettings profiles config", Description = "Append precise launchUrls to force automated swagger route launches", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 15), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) }, 
            new UserTask { Id = Guid.Parse("ca703080-692a-43c3-8822-22a00e572030"), Title = "Prepare Tech Exercise Presentation", Description = "Draft slide decks highlighting software choices, DDD patterns and AI metrics", Status = (UserTaskStatus)0, DueDate = new DateTime(2026, 07, 17), UserId = defaultUserId, CreatedAt = new DateTime(2026, 06, 27) });
    }
}
