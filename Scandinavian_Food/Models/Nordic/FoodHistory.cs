namespace Scandinavian_Food.Models.Nordic
{
    public record FoodEra(
        string Period,
        string Title,
        string Summary,
        IReadOnlyList<string> OnTheTable,
        IReadOnlyList<string> Countries,
        string DidYouKnow);

    /// <summary>
    /// A short history of Scandinavian and Nordic food, oldest first. Popular origin stories
    /// that historians treat as uncertain are worded as such.
    /// </summary>
    public static class FoodHistory
    {
        public static IReadOnlyList<FoodEra> Eras { get; } = new List<FoodEra>
        {
            new FoodEra("c. 5400–4000 BC", "Shell heaps and the first farms",
                "Southern Scandinavia's Stone Age people lived by hunting, fishing and gathering. The Ertebølle " +
                "culture of Denmark left enormous heaps of oyster and mussel shells along the coast. Around " +
                "4000 BC farming arrived, bringing barley, wheat, cattle and sheep.",
                new[] { "Oysters and mussels", "Fish and seal", "Wild berries and hazelnuts", "Early barley" },
                new[] { NordicCountries.Denmark, NordicCountries.Sweden },
                "Danish archaeologists call these shell heaps køkkenmøddinger, \"kitchen middens\"."),

            new FoodEra("c. 793–1066", "The Viking Age: food that keeps",
                "Long winters meant food had to last, so it was dried, salted, smoked or fermented. Stockfish, " +
                "cod air-dried on wooden racks in northern Norway, could keep for years and was traded far " +
                "beyond Scandinavia. Everyday meals were barley porridge, flatbread and ale, and settlers in " +
                "Iceland made skyr.",
                new[] { "Stockfish", "Barley porridge and flatbread", "Skyr", "Ale and mead" },
                new[] { NordicCountries.Norway, NordicCountries.Iceland, NordicCountries.Sweden, NordicCountries.Denmark },
                "Stockfish from Lofoten has been traded for more than a thousand years, and it is still dried " +
                "outdoors on wooden racks."),

            new FoodEra("1200s–1500s", "Herring, stockfish and the Hanseatic League",
                "German Hanseatic merchants ran a trading office at Bryggen in Bergen from the mid-1300s, " +
                "swapping grain for northern Norway's stockfish. Further south, autumn herring markets on the " +
                "coast of Scania, then part of Denmark, drew traders from across Europe, and the catch was " +
                "salted in barrels and shipped far and wide.",
                new[] { "Salted herring", "Stockfish", "Imported grain and beer", "Salted butter" },
                new[] { NordicCountries.Norway, NordicCountries.Denmark, NordicCountries.Sweden },
                "Bryggen, the old Hanseatic wharf in Bergen, is now a UNESCO World Heritage Site."),

            new FoodEra("1700s", "Potatoes and coffee arrive",
                "Failed harvests made a hardy new crop valuable. In Sweden, Jonas Alströmer promoted potatoes " +
                "from the 1720s, and in Norway rural clergy known as \"potato priests\" urged farmers to grow " +
                "them. Coffee arrived too, and became so popular that Sweden banned it several times between " +
                "1756 and 1823.",
                new[] { "Potatoes", "Coffee", "Rye and barley bread", "Salted and fermented fish" },
                new[] { NordicCountries.Sweden, NordicCountries.Norway },
                "Potatoes went on to anchor everyday dishes such as potato lefse and potato dumplings: " +
                "raspeballer in Norway, kroppkakor in Sweden."),

            new FoodEra("1800s", "Dairies, open sandwiches and emigrants",
                "In 1863 Anne Hov, a dairymaid in Norway's Gudbrandsdalen valley, added cream to whey cheese " +
                "and created the richer brunost still sold today. In Copenhagen, smørrebrød grew into a lunch " +
                "tradition with its own restaurants by the late 1800s. Millions of emigrants took " +
                "lutefisk and lefse to North America, where church lutefisk dinners carry on.",
                new[] { "Brunost", "Smørrebrød", "Lutefisk and lefse in the American Midwest", "Wienerbrød" },
                new[] { NordicCountries.Norway, NordicCountries.Denmark, NordicCountries.Sweden },
                "Danish pastry is called wienerbrød, \"Viennese bread\", in Danish. The usual story is that " +
                "Austrian bakers brought the technique to Copenhagen during a bakers' strike in 1850."),

            new FoodEra("1900s", "Fika, cinnamon buns and meatballs go global",
                "Cinnamon buns became a Swedish favourite in the 1920s, once sugar, butter and flour were " +
                "plentiful again after the First World War, and the coffee break called fika became part of " +
                "daily life. Iceland revived its old midwinter foods as þorramatur in 1958. In 1985 IKEA began " +
                "selling Swedish meatballs in its stores, putting them on plates around the world.",
                new[] { "Kanelbullar and fika", "Þorramatur", "Köttbullar", "Fårikål" },
                new[] { NordicCountries.Sweden, NordicCountries.Iceland, NordicCountries.Norway },
                "Norwegians voted fårikål, lamb and cabbage stew, their national dish in the 1970s, and again " +
                "in 2014."),

            new FoodEra("2000s–today", "New Nordic",
                "Noma opened in Copenhagen in 2003, and in 2004 a group of Nordic chefs signed the New Nordic " +
                "Food Manifesto, calling for seasonal, local and foraged ingredients. Noma was named the world's " +
                "best restaurant in 2010. Everyday traditions thrive too: Sweden's Cinnamon Bun Day began in " +
                "1999, and Finland chose rye bread as its national food in 2017.",
                new[] { "Foraged herbs and berries", "Pickled and fermented vegetables", "Rye bread", "Seasonal seafood" },
                new[] { NordicCountries.Denmark, NordicCountries.Sweden, NordicCountries.Finland },
                "The manifesto's first point asks Nordic food to express the purity, freshness, simplicity " +
                "and ethics associated with the region.")
        };
    }
}
