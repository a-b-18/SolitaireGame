namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  Enumerations
// ─────────────────────────────────────────────────────

public enum Suit { Spades = 0, Hearts = 1, Diamonds = 2, Clubs = 3 }

public enum Rank
{
    Ace = 1, Two, Three, Four, Five, Six, Seven,
    Eight, Nine, Ten, Jack, Queen, King
}

// ─────────────────────────────────────────────────────
//  Card
// ─────────────────────────────────────────────────────

public class Card
{
    public Suit Suit  { get; }
    public Rank Rank  { get; }
    public bool FaceUp { get; set; }

    public Card(Suit suit, Rank rank, bool faceUp = false)
    {
        Suit   = suit;
        Rank   = rank;
        FaceUp = faceUp;
    }

    public bool IsRed   => Suit is Suit.Hearts or Suit.Diamonds;
    public bool IsBlack => !IsRed;

    public string SuitSymbol => Suit switch
    {
        Suit.Hearts   => "♥",
        Suit.Diamonds => "♦",
        Suit.Clubs    => "♣",
        Suit.Spades   => "♠",
        _             => "?"
    };

    public string RankLabel => Rank switch
    {
        Rank.Ace   => "A",
        Rank.Ten   => "10",
        Rank.Jack  => "J",
        Rank.Queen => "Q",
        Rank.King  => "K",
        _          => ((int)Rank).ToString()
    };

    /// <summary>Fixed 6-char display: [A ♥] or [10♠] or [????]</summary>
    public string Display
    {
        get
        {
            if (!FaceUp) return "[????]";
            // Rank is 1 or 2 chars; pad to 2 so total is always 6: [XX♥]
            string r = RankLabel.PadRight(2);
            return $"[{r}{SuitSymbol}]";
        }
    }

    public override string ToString() => Display;
}
