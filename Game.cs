namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  Game  –  main loop, menu processing, input handling
// ─────────────────────────────────────────────────────

public class Game
{
    private readonly GameState   _gs    = new();
    private readonly ScoreTracker _score = new();
    private readonly Deck        _deck  = new();

    private string _message = "";

    // ── Entry point ───────────────────────────────────

    public void Run()
    {
        Console.Title = "Console Solitaire";
        StartNewGame();

        while (true)
        {
            Renderer.DrawBoard(_gs, _score, _message);
            _message = "";

            Console.Write("\n  Enter choice: ");
            string? input = Console.ReadLine()?.Trim().ToUpper();

            if (string.IsNullOrEmpty(input)) continue;

            switch (input[0])
            {
                case '1': HandleDraw();                 break;
                case '2': HandleWasteToTableau();       break;
                case '3': HandleWasteToFoundation();    break;
                case '4': HandleTableauToTableau();     break;
                case '5': HandleTableauToFoundation();  break;
                case '6': HandleFoundationToTableau();  break;
                case '7': HandleAutoMove();             break;
                case 'N': StartNewGame(); _message = "New game started!"; break;
                case 'S': Renderer.DrawScoreHistory(_score); break;
                case 'Q': return;
                default:  _message = $"Unknown option '{input}'. Enter 1-7, N, S or Q."; break;
            }

            // Check win condition after every action
            if (_gs.IsWon())
            {
                _score.RecordGame(won: true);
                Renderer.DrawWinScreen(_score);
                var key = Console.ReadKey(true).KeyChar.ToString().ToUpper();
                if (key == "Q") return;
                StartNewGame();
                _message = "New game started — good luck!";
            }
        }
    }

    // ── New game ──────────────────────────────────────

    private void StartNewGame()
    {
        _score.StartNewGame();
        _gs.Initialize(_deck);
    }

    // ── Menu handlers ─────────────────────────────────

    // [1] Draw from stock
    private void HandleDraw()
    {
        var result = _gs.DrawFromStock();
        _score.Apply(result);
        _message = result.Message;
    }

    // [2] Waste → Tableau
    private void HandleWasteToTableau()
    {
        if (_gs.WasteTop == null) { _message = "Waste is empty."; return; }

        int col = PromptColumn("Move waste card to which column? (1-7): ");
        if (col < 0) return;

        var result = _gs.MoveWasteToTableau(col);
        _score.Apply(result);
        _message = result.Message;
    }

    // [3] Waste → Foundation
    private void HandleWasteToFoundation()
    {
        var result = _gs.MoveWasteToFoundation();
        _score.Apply(result);
        _message = result.Message;
    }

    // [4] Tableau → Tableau
    private void HandleTableauToTableau()
    {
        int fromCol = PromptColumn("From column (1-7): ");
        if (fromCol < 0) return;

        var column  = _gs.Tableau[fromCol];
        int faceUpStart = _gs.FaceUpStartIndex(fromCol);

        int fromRow = -1; // default: top card only
        if (faceUpStart < column.Count - 1)
        {
            // Multiple face-up cards; ask which row to start from
            Console.Write($"  Start from row (rows {faceUpStart + 1}–{column.Count}, Enter for top card {column.Count}): ");
            string? rowInput = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(rowInput))
            {
                fromRow = column.Count - 1; // top card
            }
            else if (int.TryParse(rowInput, out int r) && r >= faceUpStart + 1 && r <= column.Count)
            {
                fromRow = r - 1; // convert 1-based to 0-based
            }
            else
            {
                _message = "Invalid row number — move cancelled.";
                return;
            }
        }

        int toCol = PromptColumn("To column (1-7): ");
        if (toCol < 0) return;

        var result = _gs.MoveTableauStack(fromCol, fromRow, toCol);
        _score.Apply(result);
        _message = result.Message;
    }

    // [5] Tableau → Foundation
    private void HandleTableauToFoundation()
    {
        int col = PromptColumn("Move top card of which column to foundation? (1-7): ");
        if (col < 0) return;

        var result = _gs.MoveTableauToFoundation(col);
        _score.Apply(result);
        _message = result.Message;
    }

    // [6] Foundation → Tableau  (penalty -15)
    private void HandleFoundationToTableau()
    {
        int suitIdx = PromptSuit("Which foundation suit? (S=Spades H=Hearts D=Diamonds C=Clubs): ");
        if (suitIdx < 0) return;

        int toCol = PromptColumn("To which column? (1-7): ");
        if (toCol < 0) return;

        var result = _gs.MoveFoundationToTableau(suitIdx, toCol);
        _score.Apply(result);
        _message = result.Message;
    }

    // [7] Auto-Move
    private void HandleAutoMove()
    {
        var (moves, pts) = _gs.AutoMoveToFoundation();
        if (moves == 0)
        {
            _message = "No cards can be auto-moved to foundation right now.";
        }
        else
        {
            // Auto-move counts as one "action" in score tracking
            _score.Apply(new MoveResult(true, pts, ""));
            _message = $"Auto-moved {moves} card(s) to foundation. ({(pts >= 0 ? "+" : "")}{pts} pts)";
        }
    }

    // ── Input helpers ─────────────────────────────────

    /// <summary>Prompt for a column number 1-7; returns 0-based index, or -1 on cancel.</summary>
    private static int PromptColumn(string prompt)
    {
        Console.Write($"  {prompt}");
        string? input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input)) return -1;
        if (int.TryParse(input, out int col) && col >= 1 && col <= 7)
            return col - 1; // 0-based
        return -1;
    }

    /// <summary>Prompt for a suit letter; returns 0-based Suit index, or -1 on cancel.</summary>
    private static int PromptSuit(string prompt)
    {
        Console.Write($"  {prompt}");
        string? input = Console.ReadLine()?.Trim().ToUpper();
        return input switch
        {
            "S" => (int)Suit.Spades,
            "H" => (int)Suit.Hearts,
            "D" => (int)Suit.Diamonds,
            "C" => (int)Suit.Clubs,
            _   => -1
        };
    }
}
