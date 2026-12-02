using System.Collections.Generic;

public static class PotionBook
{

    static readonly Dictionary<string, string> potions = new Dictionary<string, string>()
    {
        { "Feather+Jewelry",              "Dramatic potion" },
        { "Feather+MandrakeRoot",        "Anti-Awkwardness potion" },
        { "Feather+VoodooDoll",          "Dream Weaver potion" },
        { "Feather+ZombieHand",          "Chicken Whisperer potion" },
        { "Jewelry+MandrakeRoot",        "Cold Shoulder potion" },
        { "Jewelry+VoodooDoll",          "Love Me Not potion" },
        { "Jewelry+ZombieHand",          "Confidence potion" },
        { "MandrakeRoot+VoodooDoll",    "Golden Voice potion" },
        { "MandrakeRoot+ZombieHand",    "Productivity potion" },
        { "VoodooDoll+ZombieHand",      "Sock potion" },
    };

    
    static string MakeKey(string a, string b)
    {
        a = a.ToLower().Trim();
        b = b.ToLower().Trim();
        return string.CompareOrdinal(a, b) < 0 ? a + "+" + b : b + "+" + a;
    }

    
    public static string Brew(string ingredientA, string ingredientB)
    {
        string key = MakeKey(ingredientA, ingredientB);
        if (potions.TryGetValue(key, out string potionName))
            return potionName;
        return "mystery sludge"; 
    }
}