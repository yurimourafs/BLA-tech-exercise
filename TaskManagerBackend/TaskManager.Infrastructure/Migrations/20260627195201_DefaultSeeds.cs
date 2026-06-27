using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DefaultSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "PasswordHash" },
                values: new object[,]
                {
                    { "1e45e0ff-b929-447a-bb09-99d5773ff271", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice.smith@yahoo.com", "Alice Smith", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a004", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "bob.johnson@outlook.com", "Bob Johnson", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a005", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "carol.williams@gmail.com", "Carol Williams", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a006", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "david.brown@hotmail.com", "David Brown", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a007", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "emily.davis@gmail.com", "Emily Davis", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a008", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "frank.miller@icloud.com", "Frank Miller", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a009", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "grace.wilson@gmail.com", "Grace Wilson", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a010", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "henry.moore@outlook.com", "Henry Moore", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a011", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "ivy.taylor@yahoo.com", "Ivy Taylor", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a012", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "jack.anderson@gmail.com", "Jack Anderson", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a013", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "kate.thomas@hotmail.com", "Kate Thomas", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a014", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "leo.white@gmail.com", "Leo White", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a015", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "mia.harris@outlook.com", "Mia Harris", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a016", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "noah.martin@yahoo.com", "Noah Martin", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a017", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "olivia.clark@gmail.com", "Olivia Clark", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a018", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "paul.lewis@hotmail.com", "Paul Lewis", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a019", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "ryan.walker@gmail.com", "Ryan Walker", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "33a1a09d-1645-480d-a9d2-a19192b9a020", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "sophia.hall@outlook.com", "Sophia Hall", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "af5bdb0e-1645-480d-a9d2-a19192b9a21d", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "default@taskmanager.com", "Default User", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" },
                    { "b11c749d-006b-4ef7-b47c-c19a2f8028f5", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "john.doe@gmail.com", "John Doe", "ibA1+a9j0Dy8AK1ilOHNoklST1UJ1/TbB0mm4P02YEQ=" }
                });

            migrationBuilder.InsertData(
                table: "UserTasks",
                columns: new[] { "Id", "CreatedAt", "Description", "DueDate", "Status", "Title", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { new Guid("ca703080-692a-43c3-8822-22a00e572001"), new DateTime(2026, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Configure middleware and token validation parameters in Program.cs", new DateTime(2026, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Implement JWT Authentication", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572002"), new DateTime(2026, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Create core project layers: Domain, Application, Infrastructure, and API", new DateTime(2026, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Setup Clean Architecture Scaffold", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572003"), new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cover CreateUserTaskCommandHandler using Moq and FluentAssertions framework", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Write Application Unit Tests", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572004"), new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Switch EF Core provider from In-Memory engine over to physical local instance", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Configure SQL Server Database", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572005"), new DateTime(2026, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Extract OnModelCreating inline statements into separate Fluent API mapping files", new DateTime(2026, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Apply Entity Configurations", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572006"), new DateTime(2026, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Register AddHttpContextAccessor dependency hierarchy inside bootstrap configuration", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Fix CurrentUserService DI Error", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572007"), new DateTime(2026, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Intercept operational requests globally to trigger automated FluentValidation checks", new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Create MediatR Validation Behavior", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572008"), new DateTime(2026, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Initialize standalone workspace framework containing unified routing contexts", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Build Angular 21 Architecture Shell", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572009"), new DateTime(2026, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Import Aura visual design structure configurations into global styles pipeline", new DateTime(2026, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Integrate PrimeNG Styling Presets", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572010"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rebuild legacy component classes using lightweight functional signalStore blocks", new DateTime(2026, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Refactor UserSession NgRx Store", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572011"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Enforce strict boolean casting properties on state authentication selector signals", new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Implement Double-Bang Operator Fix", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572012"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Consolidate inline layouts, scss blocks, and lifecycle logics inside a single file", new DateTime(2026, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Unify Frontend Single File Components", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572013"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Explicitly declare core navigation modules within component metadata arrays", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Fix RouterLink Unknown Reference Error", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572014"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Import CommonModule references into datatable grid rendering files", new DateTime(2026, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Resolve DatePipe Compilation Warnings", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572015"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drop legacy packages since PrimeNG v21 utilizes native fluid CSS transitions", new DateTime(2026, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Remove Obsolete Animations Package", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572016"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Append missing rootDir configurations to satisfy compile tracking properties", new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Patch tsconfig app output boundaries", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572017"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Configure explicit withHashLocation routing strategies into core app configurations", new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Fix Deep Linking MIME Type Failures", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572018"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Swap destructuring if directives with native hidden layout property bindings", new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Stabilize Paginator State Contexts", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572019"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Map data indicators directly to async loading state control signals", new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Hook Native Table Loading Overlays", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572020"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Introduce database level Skip and Take operations returning unified total counts", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Optimize Server Side Task Pagination", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572021"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Expose query parameters for page filtering through minimal API parameters", new DateTime(2026, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Create Paged Task Query Endpoints", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572022"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Design input forms encapsulating textareas and calendar controls", new DateTime(2026, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Build Task Creation Dialog Modal", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572023"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Leverage existing paginated user lists to fetch assignees during typing loops", new DateTime(2026, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Integrate Task Autocomplete Searches", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572024"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Declare explicit list formatting items using custom template components", new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Fix Object Object String Serialization", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572025"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trace login success handler endpoints to stop pushing null references", new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Debug User Session Identity Storage", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572026"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bind unified toast listeners to capture transactional feedback from APIs", new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Configure Global Toast Interceptors", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572027"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Write advanced match validators preventing password mismatch signup loops", new DateTime(2026, 7, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Enforce Cross-Field Form Controls", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572028"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Enforce multi-tenant where boundaries inside data layer repository scripts", new DateTime(2026, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Secure Server Data Query Scopes", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572029"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Append precise launchUrls to force automated swagger route launches", new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Clean launchSettings profiles config", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" },
                    { new Guid("ca703080-692a-43c3-8822-22a00e572030"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Draft slide decks highlighting software choices, DDD patterns and AI metrics", new DateTime(2026, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Prepare Tech Exercise Presentation", null, "af5bdb0e-1645-480d-a9d2-a19192b9a21d" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572001"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572002"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572003"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572004"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572005"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572006"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572007"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572008"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572009"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572010"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572011"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572012"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572013"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572014"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572015"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572016"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572017"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572018"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572019"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572020"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572021"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572022"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572023"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572024"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572025"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572026"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572027"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572028"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572029"));

            migrationBuilder.DeleteData(
                table: "UserTasks",
                keyColumn: "Id",
                keyValue: new Guid("ca703080-692a-43c3-8822-22a00e572030"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "1e45e0ff-b929-447a-bb09-99d5773ff271");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a004");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a005");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a006");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a007");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a008");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a009");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a010");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a011");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a012");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a013");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a014");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a015");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a016");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a017");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a018");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a019");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "33a1a09d-1645-480d-a9d2-a19192b9a020");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "b11c749d-006b-4ef7-b47c-c19a2f8028f5");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: "af5bdb0e-1645-480d-a9d2-a19192b9a21d");
        }
    }
}
