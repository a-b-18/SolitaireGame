namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  MoveResult  –  returned by every move attempt
// ─────────────────────────────────────────────────────

public record MoveResult(bool Success, int Points, string Message);

// ─────────────────────────────────────────────────────
//  GameState  –  tableau, foundation, stock/waste
// ─────────────────────────────────────────────────────

public class GameState
{
    // 7 tableau columns  (index 0-6 → display as 1-7)
    public List<Card>[] Tableau    { get; } = Enumerable.Range(0, 7).Select(_ => new List<Card>()).ToArray();

    // 4 foundation piles (indexed by (int)Suit: Spades=0 Hearts=1 Diamonds=2 Clubs=3)
    public List<Card>[] Foundation { get; } = Enumerable.Range(0, 4).Select(_ => new List<Card>()).ToArray();

    // Stock (face-down pile you draw from)
    public Stack<Card> Stock { get; } = new();

    // Waste (drawn cards, top is playable)
    public List<Card> Waste { get; } = new();

    public Card? WasteTop => Waste.Count > 0 ? Waste[^1] : null;

    // ── Initialisation ────────────────────────────────

    public void Initialize(Deck deck)
    {
        foreach (var col in Tableau)    col.Clear();
        foreach (var pile in Foundation) pile.Clear();
        Stock.Clear();
        Waste.Clear();

        deck.Reset(); // shuffle fresh

        // Deal tableau: column i gets i+1 cards; only the last is face-up
        for (int col = 0; col < 7; col++)
        {
            for (int row = 0; row <= col; row++)
            {
                var card = deck.Deal()!;
                card.FaceUp = (row == col);
                Tableau[col].Add(card);
            }
        }

        // Remaining 24 cards → stock
        Card? c;
        while ((c = deck.Deal()) != null)
            Stock.Push(c);
    }

    // ── Stock / Waste ─────────────────────────────────

    /// <summary>Draw one card from stock to waste, or recycle waste if stock empty.</summary>
    public MoveResult DrawFromStock()
    {
        if (Stock.Count == 0)
        {
            if (Waste.Count == 0)
                return new(false, 0, "Stock and waste are both empty!");

            // Recycle waste → stock (no points, small penalty)
            RecycleWaste();
            return new(true, -10, "Waste recycled back to stock. (-10 pts)");
        }

        var card = Stock.Pop();
        card.FaceUp = true;
        Waste.Add(card);
        return new(true, 0, $"Drew {card.Display} from stock.");
    }

    private void RecycleWaste()
    {
        // Reverse waste back into stock
        for (int i = Waste.Count - 1; i >= 0; i--)
        {
            var card = Waste[i];
            card.FaceUp = false;
            Stock.Push(card);
        }
        Waste.Clear();
    }

    // ── Placement Rules ───────────────────────────────

    private static bool CanPlaceOnTableau(Card card, Card? topOfColumn, bool columnEmpty)
    {
        if (columnEmpty)     return card.Rank == Rank.King;
        if (!topOfColumn!.FaceUp) return false;
        return card.IsRed != topOfColumn.IsRed
            && (int)card.Rank == (int)topOfColumn.Rank - 1;
    }

    private static bool CanPlaceOnFoundation(Card card, List<Card> pile)
    {
        if (pile.Count == 0) return card.Rank == Rank.Ace;
        var top = pile[^1];
        return top.Suit == card.Suit && (int)card.Rank == (int)top.Rank + 1;
    }

    // ── Waste Moves ───────────────────────────────────

    public MoveResult MoveWasteToTableau(int col)
    {
        if (WasteTop == null)
            return new(false, 0, "Waste pile is empty.");

        var card = WasteTop;
        var column = Tableau[col];

        if (!CanPlaceOnTableau(card, column.Count > 0 ? column[^1] : null, column.Count == 0))
            return new(false, 0, $"Cannot place {card.Display} on column {col + 1}.");

        Waste.RemoveAt(Waste.Count - 1);
        column.Add(card);
        return new(true, 5, $"Moved {card.Display} to column {col + 1}. (+5 pts)");
    }

    public MoveResult MoveWasteToFoundation()
    {
        if (WasteTop == null)
            return new(false, 0, "Waste pile is empty.");

        var card = WasteTop;
        var pile = Foundation[(int)card.Suit];

        if (!CanPlaceOnFoundation(card, pile))
            return new(false, 0, $"{card.Display} cannot go to foundation yet.");

        Waste.RemoveAt(Waste.Count - 1);
        pile.Add(card);
        return new(true, 10, $"Moved {card.Display} to foundation. (+10 pts)");
    }

    // ── Tableau → Tableau ─────────────────────────────

    /// <summary>
    /// Move a stack starting at <paramref name="fromRowIndex"/> in <paramref name="fromCol"/>
    /// to <paramref name="toCol"/>.  Use fromRowIndex = -1 to move only the top card.
    /// </summary>
    public MoveResult MoveTableauStack(int fromCol, int fromRowIndex, int toCol)
    {
        var src  = Tableau[fromCol];
        var dest = Tableau[toCol];

        if (src.Count == 0)
            return new(false, 0, $"Column {fromCol + 1} is empty.");

        // Default to moving just the top card
        if (fromRowIndex < 0) fromRowIndex = src.Count - 1;

        if (fromRowIndex >= src.Count)
            return new(false, 0, "Row index out of range.");

        var movingCard = src[fromRowIndex];
        if (!movingCard.FaceUp)
            return new(false, 0, "That card is face-down.");

        if (!CanPlaceOnTableau(movingCard, dest.Count > 0 ? dest[^1] : null, dest.Count == 0))
            return new(false, 0, $"Cannot place {movingCard.Display} on column {toCol + 1}.");

        // Transfer the sub-stack
        var stack = src.GetRange(fromRowIndex, src.Count - fromRowIndex);
        src.RemoveRange(fromRowIndex, src.Count - fromRowIndex);
        dest.AddRange(stack);

        // Flip new top in source column if face-down
        int pts = 0;
        if (src.Count > 0 && !src[^1].FaceUp)
        {
            src[^1].FaceUp = true;
            pts += 5;
        }

        return new(true, pts, pts > 0
            ? $"Moved stack to column {toCol + 1} and flipped a card. (+{pts} pts)"
            : $"Moved stack to column {toCol + 1}.");
    }

    // ── Tableau → Foundation ──────────────────────────

    public MoveResult MoveTableauToFoundation(int fromCol)
    {
        var col = Tableau[fromCol];

        if (col.Count == 0)
            return new(false, 0, $"Column {fromCol + 1} is empty.");

        var card = col[^1];
        if (!card.FaceUp)
            return new(false, 0, "Top card is face-down.");

        var pile = Foundation[(int)card.Suit];
        if (!CanPlaceOnFoundation(card, pile))
            return new(false, 0, $"{card.Display} cannot go to foundation yet.");

        col.RemoveAt(col.Count - 1);
        pile.Add(card);

        int pts = 10;
        if (col.Count > 0 && !col[^1].FaceUp)
        {
            col[^1].FaceUp = true;
            pts += 5;
        }

        return new(true, pts, $"Moved {card.Display} to foundation. (+{pts} pts)");
    }

    // ── Foundation → Tableau (penalty) ───────────────

    public MoveResult MoveFoundationToTableau(int suitIndex, int toCol)
    {
        var pile = Foundation[suitIndex];
        var dest = Tableau[toCol];

        if (pile.Count == 0)
            return new(false, 0, "That foundation pile is empty.");

        var card = pile[^1];
        if (!CanPlaceOnTableau(card, dest.Count > 0 ? dest[^1] : null, dest.Count == 0))
            return new(false, 0, $"Cannot place {card.Display} on column {toCol + 1}.");

        pile.RemoveAt(pile.Count - 1);
        dest.Add(card);
        return new(true, -15, $"Moved {card.Display} back to column {toCol + 1}. (-15 pts)");
    }

    // ── Auto-Move ─────────────────────────────────────

    /// <summary>Repeatedly move any eligible card to its foundation pile.</summary>
    public (int moves, int points) AutoMoveToFoundation()
    {
        int totalMoves  = 0;
        int totalPoints = 0;
        bool moved;

        do
        {
            moved = false;

            // Try waste
            if (WasteTop != null)
            {
                var r = MoveWasteToFoundation();
                if (r.Success) { totalMoves++; totalPoints += r.Points; moved = true; continue; }
            }

            // Try each tableau column
            for (int c = 0; c < 7; c++)
            {
                var r = MoveTableauToFoundation(c);
                if (r.Success) { totalMoves++; totalPoints += r.Points; moved = true; break; }
            }
        }
        while (moved);

        return (totalMoves, totalPoints);
    }

    // ── Win Condition ─────────────────────────────────

    public bool IsWon() => Foundation.All(p => p.Count == 13);

    // ── Helpers ───────────────────────────────────────

    /// <summary>Returns the index of the first face-up card in a tableau column.</summary>
    public int FaceUpStartIndex(int col)
    {
        for (int i = 0; i < Tableau[col].Count; i++)
            if (Tableau[col][i].FaceUp) return i;
        return Tableau[col].Count;
    }
}
