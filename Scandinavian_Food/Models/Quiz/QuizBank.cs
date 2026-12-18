namespace Scandinavian_Food.Models.Quiz
{
    /// <summary>The quiz questions. Each answer comes with a short explanation shown after grading.</summary>
    public static class QuizBank
    {
        public static IReadOnlyList<QuizQuestion> Questions { get; } = new List<QuizQuestion>
        {
            new QuizQuestion(1,
                "Lutefisk, a holiday dish in Norway and Sweden, is made from what?",
                new[]
                {
                    new QuizOption("A", "Fermented herring"),
                    new QuizOption("B", "Dried whitefish soaked in lye"),
                    new QuizOption("C", "Salmon cured with dill"),
                    new QuizOption("D", "Fermented shark")
                },
                "B",
                "Lutefisk starts as stockfish, usually air-dried cod or ling. It is soaked in water, then in a lye " +
                "solution, then rinsed again before cooking, which gives it its jelly-like texture. Fermented shark " +
                "(hákarl) is an Icelandic dish."),

            new QuizQuestion(2,
                "What is Swedish surströmming?",
                new[]
                {
                    new QuizOption("A", "Fermented Baltic herring"),
                    new QuizOption("B", "Smoked eel"),
                    new QuizOption("C", "A rye crispbread"),
                    new QuizOption("D", "Reindeer sausage")
                },
                "A",
                "Surströmming is lightly salted Baltic herring left to ferment, then canned. It is traditionally " +
                "eaten in late summer, often outdoors because of its famously strong smell."),

            new QuizQuestion(3,
                "Gravlax is salmon that has been...",
                new[]
                {
                    new QuizOption("A", "Smoked over juniper"),
                    new QuizOption("B", "Poached in cream"),
                    new QuizOption("C", "Cured with salt, sugar and dill"),
                    new QuizOption("D", "Dried on wooden racks")
                },
                "C",
                "The name comes from grav (grave) and lax (salmon): fishermen once salted salmon and buried it in " +
                "the sand. Today it is cured in the fridge with salt, sugar and dill for a few days."),

            new QuizQuestion(4,
                "Which jam is traditionally served with Swedish meatballs (köttbullar)?",
                new[]
                {
                    new QuizOption("A", "Cloudberry"),
                    new QuizOption("B", "Lingonberry"),
                    new QuizOption("C", "Strawberry"),
                    new QuizOption("D", "Blueberry")
                },
                "B",
                "Köttbullar are classically served with cream sauce, potatoes, pickled cucumber and lingonberry " +
                "jam, whose tartness cuts through the rich sauce."),

            new QuizQuestion(5,
                "The most common kind of Norwegian lefse today is made mainly from...",
                new[]
                {
                    new QuizOption("A", "Rye flour"),
                    new QuizOption("B", "Oats"),
                    new QuizOption("C", "Barley"),
                    new QuizOption("D", "Potatoes")
                },
                "D",
                "Potato lefse (potetlefse) is the familiar soft kind, rolled thin and cooked on a griddle. Older " +
                "styles were made mostly from flour, and some regions still make them."),

            new QuizQuestion(6,
                "Smørrebrød, Denmark's open-faced sandwich, is traditionally built on...",
                new[]
                {
                    new QuizOption("A", "Dense rye bread"),
                    new QuizOption("B", "A white baguette"),
                    new QuizOption("C", "A potato flatbread"),
                    new QuizOption("D", "A crispbread cracker")
                },
                "A",
                "Rugbrød, a dark, sour rye bread, is the sturdy base. It is buttered and topped with anything from " +
                "pickled herring to roast beef, and eaten with a knife and fork."),

            new QuizQuestion(7,
                "What gives Norwegian brunost (brown cheese) its colour and sweet, caramel-like flavour?",
                new[]
                {
                    new QuizOption("A", "Added caramel syrup"),
                    new QuizOption("B", "Smoking over birch wood"),
                    new QuizOption("C", "Boiling whey until its milk sugars caramelize"),
                    new QuizOption("D", "Aging in oak barrels")
                },
                "C",
                "Brunost is made by boiling whey, often with milk or cream added, for hours until the water " +
                "evaporates and the milk sugar caramelizes. Strictly speaking it is a whey product, not a true cheese."),

            new QuizQuestion(8,
                "Sweden celebrates Kanelbullens dag (Cinnamon Bun Day) on which date?",
                new[]
                {
                    new QuizOption("A", "4 October"),
                    new QuizOption("B", "13 December"),
                    new QuizOption("C", "6 June"),
                    new QuizOption("D", "21 June")
                },
                "A",
                "Cinnamon Bun Day was started in 1999 by Sweden's Home Baking Council and falls on 4 October. " +
                "13 December is Lucia, when saffron buns (lussekatter) are the treat of choice.")
        };
    }
}
