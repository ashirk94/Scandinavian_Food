namespace Scandinavian_Food.Models
{
    public record Milestone(
        string Label,
        string Date,
        string Title,
        string Summary,
        IReadOnlyList<string> Built,
        IReadOnlyList<string> Learned);

    public record Era(string Name, string Period, string Intro, IReadOnlyList<Milestone> Milestones);

    /// <summary>
    /// How the app grew, reconstructed from the original lab branches (lab1–lab7) and later commits.
    /// </summary>
    public static class ProjectHistory
    {
        public static IReadOnlyList<Era> Eras { get; } = new List<Era>
        {
            new Era("CS 295N", "Fall 2021 · Lane Community College",
                "The project began as a weekly lab assignment. Each lab lived on its own Git branch and was merged " +
                "into main through a GitHub pull request, so the history below follows those branches.",
                new List<Milestone>
                {
                    new Milestone("Lab 1", "October 3, 2021", "A first page",
                        "Created the site from the ASP.NET Core MVC template (.NET Core 3.1) with a title and a short " +
                        "description of what it would become: images, recipes and information about Scandinavian food.",
                        new[] { "Project scaffolding and .gitignore", "Home page with title and description" },
                        new[] { "How an MVC project is organized: controllers, views, models and the shared layout",
                                "Working in Git with a branch per assignment and pull requests on GitHub" }),

                    new Milestone("Lab 2", "October 10, 2021", "Controllers, views and navigation",
                        "Added Recipes and References controllers, pages for books and links, an Overview page, " +
                        "a placeholder Forum and navigation between them.",
                        new[] { "RecipesController and ReferencesController", "Several views per controller", "Navigation in the shared layout" },
                        new[] { "Conventional routing from URL to controller action", "Returning views from actions",
                                "Generating links with tag helpers instead of hard-coding URLs" }),

                    new Milestone("Lab 3", "October 21–22, 2021", "A working forum, stored in text files",
                        "The forum came to life: users could add posts and register a name, and everything was saved " +
                        "to posts.txt and users.txt through small static data classes.",
                        new[] { "ForumPost and User models", "File-based storage with StreamReader/StreamWriter",
                                "Forms that post back to controller actions" },
                        new[] { "Model binding and HTML forms", "Validation with data annotations such as [Required]",
                                "File I/O in C#, and why flat files don't scale for real data" }),

                    new Milestone("Lab 4", "October 22, 2021", "Styling with Bootstrap",
                        "Restyled the home page and forum with Bootstrap: a banner, large buttons, a centered layout " +
                        "and a table of users.",
                        new[] { "Bootstrap layout and components", "Custom CSS for colours and spacing" },
                        new[] { "Responsive grids and utility classes", "Separating presentation (CSS) from markup" }),

                    new Milestone("Lab 5", "November 20, 2021", "The quiz and the first unit tests",
                        "Added a multiple-choice quiz with its scoring logic in a model class, plus a separate xUnit " +
                        "test project to check it.",
                        new[] { "Quiz page and QuizState model", "InfoSiteTests xUnit project" },
                        new[] { "Writing unit tests with xUnit", "Keeping logic out of views so it can be tested",
                                "Comparing values with the [Compare] validation attribute" }),

                    new Milestone("Lab 6", "December 5, 2021", "A real database",
                        "Moved forum posts out of text files and into SQL Server (LocalDB) with Entity Framework Core, " +
                        "including the project's first migration.",
                        new[] { "ForumPostContext (DbContext)", "Initial EF Core migration", "Connection string in appsettings.json" },
                        new[] { "Object-relational mapping with EF Core", "Creating and applying migrations",
                                "Registering a DbContext with dependency injection" }),

                    new Milestone("Lab 7", "December 6, 2021", "Repositories and testable controllers",
                        "Put the data access behind repository interfaces for posts and users and wrote controller " +
                        "tests that use mocked repositories instead of a database.",
                        new[] { "IRepository, PostRepository and UserRepository", "Controller unit tests with Moq" },
                        new[] { "The repository pattern", "Depending on interfaces through dependency injection",
                                "Mocking dependencies to test controllers in isolation" })
                }),

            new Era("CS 296N", "2022 · Lane Community College",
                "The second course rebuilt the site as Scandinavian Food, a full app with accounts, roles and a " +
                "relational data model, and put it online.",
                new List<Milestone>
                {
                    new Milestone("2022", "Winter–Summer 2022", "Accounts, roles and a richer forum",
                        "Added ASP.NET Core Identity with registration, log-in and an Admin role, replies and ratings " +
                        "on posts, admin pages for managing users and content, and an async repository. The site was " +
                        "deployed to Azure App Service with an Azure SQL database.",
                        new[] { "ASP.NET Core Identity with a seeded admin", "Replies and ratings related to posts",
                                "Admin user and content management", "Deployment to Azure" },
                        new[] { "Authentication vs. authorization, and role-based access",
                                "Modelling one-to-many relationships in EF Core", "Async/await in data access",
                                "Keeping secrets such as passwords out of source control", "Deploying an app to the cloud" })
                }),

            new Era("Modernization", "2026",
                "Revisited years later as a portfolio project: brought up to date, fixed, and redesigned.",
                new List<Milestone>
                {
                    new Milestone("2026", "December 2026", "Modernized and redesigned",
                        "Upgraded to .NET 10, replaced Azure SQL with a local SQLite database, and added a demo mode " +
                        "that seeds sample data. Fixed long-standing bugs, tightened security, fact-checked and rebuilt " +
                        "the quiz, and replaced Bootstrap with a hand-written design system.",
                        new[] { ".NET 10 and EF Core 10 with SQLite", "Demo mode with public demo accounts",
                                "Anti-forgery validation on every form, admin-only moderation pages",
                                "A data-driven quiz with explanations", "A responsive, accessible redesign with dark mode",
                                "More unit tests, including startup seeding" },
                        new[] { "Upgrading a project across five major .NET versions",
                                "Finding and fixing bugs in code written while learning",
                                "Designing a small CSS design system without a framework" })
                })
        };
    }
}
