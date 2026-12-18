namespace Scandinavian_Food.Models.Nordic
{
    public record Dish(string Name, string Description);

    public record Country(
        string Code,
        string Name,
        string NativeName,
        bool IsScandinavian,
        string Intro,
        IReadOnlyList<Dish> Dishes);

    /// <summary>
    /// The countries the site covers. Scandinavia proper is Norway, Sweden and Denmark;
    /// Finland and Iceland are their Nordic neighbours. New features (quiz questions,
    /// forum topics) can refer to a country by its code.
    /// </summary>
    public static class NordicCountries
    {
        public const string Norway = "NO";
        public const string Sweden = "SE";
        public const string Denmark = "DK";
        public const string Finland = "FI";
        public const string Iceland = "IS";

        public static IReadOnlyList<Country> All { get; } = new List<Country>
        {
            new Country(Norway, "Norway", "Norge", true,
                "Coastal and mountain cooking built on fish, lamb, dairy and flatbreads.",
                new[]
                {
                    new Dish("Lefse", "soft potato flatbread"),
                    new Dish("Brunost", "sweet, caramelized whey cheese"),
                    new Dish("Fårikål", "lamb and cabbage stew, the national dish"),
                    new Dish("Lutefisk", "dried fish soaked in lye")
                }),
            new Country(Sweden, "Sweden", "Sverige", true,
                "Home cooking, pickled fish and a serious coffee-and-pastry culture called fika.",
                new[]
                {
                    new Dish("Köttbullar", "meatballs with cream sauce and lingonberries"),
                    new Dish("Kanelbullar", "cinnamon buns"),
                    new Dish("Gravlax", "salmon cured with salt, sugar and dill"),
                    new Dish("Surströmming", "fermented Baltic herring")
                }),
            new Country(Denmark, "Denmark", "Danmark", true,
                "Rye bread, pork and pastry, and the open-faced sandwich in all its forms.",
                new[]
                {
                    new Dish("Smørrebrød", "open-faced sandwiches on rye"),
                    new Dish("Frikadeller", "pan-fried pork meatballs"),
                    new Dish("Æbleskiver", "round pancake puffs"),
                    new Dish("Rødgrød med fløde", "red berry pudding with cream")
                }),
            new Country(Finland, "Finland", "Suomi", false,
                "Rye, forest berries, mushrooms and fish from thousands of lakes.",
                new[]
                {
                    new Dish("Karjalanpiirakka", "rye pastries filled with rice porridge"),
                    new Dish("Lohikeitto", "creamy salmon soup"),
                    new Dish("Ruisleipä", "dark sourdough rye bread")
                }),
            new Country(Iceland, "Iceland", "Ísland", false,
                "North Atlantic fish, lamb and dairy, shaped by a short growing season.",
                new[]
                {
                    new Dish("Skyr", "thick, strained cultured dairy"),
                    new Dish("Plokkfiskur", "fish and potato stew"),
                    new Dish("Hangikjöt", "smoked lamb")
                })
        };

        public static Country Get(string code) => All.FirstOrDefault(c => c.Code == code);
    }
}
