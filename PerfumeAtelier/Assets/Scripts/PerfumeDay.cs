using System;
using System.Collections.Generic;
using System.Linq;

// Customers speak in clues. Recipes stay separate from the text shown to the player.
public class PerfumeDay
{
    public class Note
    {
        public readonly string Name;
        public readonly string Family;
        public readonly string Description;

        public Note(string name, string family, string description)
        {
            Name = name;
            Family = family;
            Description = description;
        }
    }

    public static readonly Note[] Guide =
    {
        new Note("Bergamot", "CITRUS",
            "A twist of bitter peel.\nThe bright spark in\nEarl Grey that wakes\nyou up in seconds."),
        new Note("Rose", "FLORAL",
            "Velvet petals with a\nhint of honey. Imagine\na love letter with a\npressed flower inside."),
        new Note("Lavender", "HERBAL",
            "A dry purple sprig\ntucked in a pillow.\nClean sheets and a\nquiet mind."),
        new Note("Vanilla", "GOURMAND",
            "Creamy, almost edible.\nThink of golden custard\nand the warmth of an\noven just switched off."),
        new Note("Cedar", "WOODY",
            "Dry and resinous.\nLike a freshly sharpened\npencil or the inside of\nan old timber chest."),
        new Note("Musk", "SKIN",
            "Soft and close to the\nskin. The trace of a hug\nthat lingers in fabric\nlong after a goodbye.")
    };

    public class Order
    {
        public readonly string Name;
        public readonly string Request;
        public readonly Note[] Recipe;
        public readonly string[] Reactions;

        public Order(string name, string story, string first, string second, string third,
            string zero, string one, string two, string three)
        {
            Name = name;
            Request = story;
            Reactions = new[] { zero, one, two, three };

            Recipe = new[] { first, second, third }
                .Select(bottle => Guide.Single(note => note.Name == bottle)).ToArray();
            if (Recipe.Distinct().Count() != NotesPerBlend)
                throw new ArgumentException($"Check the three notes for {name}.");
        }
    }

    public const int NotesPerBlend = 3;
    public static readonly Order[] Orders =
    {
        new Order("Mia",
            "It's our first date. I'd love a bouquet, a little dessert\nand something they'll remember when I lend them my scarf.",
            "Rose", "Vanilla", "Musk",
            "I said first date, not first day at the office!",
            "One spark. Let's see if we can get some chemistry.",
            "Almost! I think I'd save this for the second date.",
            "Perfect! Now I just need the courage to say hello."),

        new Order("Leo",
            "Before sunrise I pack tea with a twist of zest.\nI want the scent of the forest and the calm of bedtime, too.",
            "Bergamot", "Cedar", "Lavender",
            "The hikers will think we took a wrong turn at the spa.",
            "I get a hint of the trail. We're still in the car park.",
            "So close. I can almost feel the wind on the ridge.",
            "That's the first breath of air above the clouds!"),

        new Order("Nora",
            "Picture a bookshop with a bakery next door.\nA secret admirer left a gift between the pages.\nMake the whole place feel as restful as a Sunday nap.",
            "Vanilla", "Lavender", "Rose",
            "This would wake up the entire poetry section.",
            "I like the opening line. Can we rewrite the rest?",
            "Lovely. Just one page missing from the story.",
            "A window seat, a good book and rain on the glass!"),

        new Order("Felix",
            "My first solo. Give me a jolt to open the show,\nthe smell of the old stage boards under my feet,\nthen a finish only someone leaning in could catch.",
            "Cedar", "Musk", "Bergamot",
            "I think the band and I are in different keys.",
            "One good note. Can we build a tune around it?",
            "Almost in tune. I can hear the crowd settling down.",
            "Give me the spotlight. I'm opening the show!"),

        new Order("Camille",
            "I want two things from our wedding table, one for\nthe vase and one for the plates. For the last note,\nthink of our chalet's timber beams, not the bed linen.",
            "Rose", "Vanilla", "Cedar",
            "This smells like we booked a different venue.",
            "One little ember. I was hoping for a roaring fire.",
            "Nearly there. The candles are lit, but I miss the fire.",
            "We'll remember our wedding every time we wear this.")
    };

    private readonly List<Note> blend = new List<Note>();
    private readonly List<int> scores = new List<int>();
    public IReadOnlyList<Note> Blend => blend;
    public IReadOnlyList<int> Scores => scores;
    public bool Finished => scores.Count == Orders.Length;
    public bool Ready => blend.Count == NotesPerBlend;
    public Order Current => Orders[scores.Count];
    public int Matches => blend.Count(note => Current.Recipe.Contains(note));

    public bool Add(Note note)
    {
        if (Finished || Ready || note == null || blend.Contains(note))
            return false;

        blend.Add(note);
        return true;
    }

    public void ClearBlend() => blend.Clear();

    // Only advancing to the next order commits the score. Retries are free.
    public void Serve()
    {
        if (Finished || !Ready)
            return;

        scores.Add(Matches);
        ClearBlend();
    }
}
