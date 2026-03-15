namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  Deck  –  52 cards, Fisher-Yates shuffle
// ─────────────────────────────────────────────────────

public class Deck
{
    private readonly List<Card> _cards = new();
    private readonly Random     _rng   = new();

    public int Count => _cards.Count;

    public Deck() => Reset();

    /// <summary>Re-populate all 52 cards (face-down) and shuffle.</summary>
    public void Reset()
    {
        _cards.Clear();
        foreach (Suit suit in Enum.GetValues<Suit>())
        foreach (Rank rank in Enum.GetValues<Rank>())
            _cards.Add(new Card(suit, rank, faceUp: false));

        Shuffle();
    }

    private void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = _rng.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    /// <summary>Remove and return the top card, or null if empty.</summary>
    public Card? Deal()
    {
        if (_cards.Count == 0) return null;
        var card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return card;
    }
}
