namespace Scandinavian_Food.Models.DataLayer
{
    /// <summary>
    /// Settings for demo mode, bound from the "DemoMode" configuration section.
    /// </summary>
    public class DemoOptions
    {
        public const string SectionName = "DemoMode";

        /// <summary>Use the demo database and seed sample users, posts and a demo admin.</summary>
        public bool Enabled { get; set; }

        /// <summary>Delete and re-create the demo database every time the app starts.</summary>
        public bool ResetOnStartup { get; set; } = true;
    }
}
