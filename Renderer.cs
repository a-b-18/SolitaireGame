namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  Renderer  –  draws the full game board to stdout
// ─────────────────────────────────────────────────────

public static class Renderer
{
    // Inner width (between │ borders)
    private const int W = 72;

    // ── Public entry point ────────────────────────────

    public static void DrawBoard(GameState gs, ScoreTracker score, string message = "")
    {
        Console.Clear();
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Top();

        // Title / score bar
        Row($"  ♠ CONSOLE SOLITAIRE ♠   Score: {score.CurrentScore,-5} | Moves: {score.MoveCount,-4} | Time: {score.ElapsedDisplay}  | Hi: {score.HighScore}");
        Div();

        // ── Stock + Waste + Foundations ───────────────
        Row("");
        string stockLabel = gs.Stock.Count > 0
            ? $"[####]({gs.Stock.Count,2})"
            : " [EMPTY]    ";
        string wasteLabel = gs.WasteTop != null ? gs.WasteTop.Display : "[    ]";

        // Foundation tops (or empty slot label per suit)
        string[] suitSymbols = { "♠", "♥", "♦", "♣" };
        string[] fDisp = new string[4];
        for (int i = 0; i < 4; i++)
        {
            var pile = gs.Foundation[i];
            fDisp[i] = pile.Count > 0 ? pile[^1].Display : $"[ {suitSymbols[i]}  ]";
        }

        Row($"  STOCK          WASTE        FOUNDATIONS");
        Row($"  {stockLabel}   {wasteLabel}     {fDisp[0]}  {fDisp[1]}  {fDisp[2]}  {fDisp[3]}");
        Row("");
        Div();

        // ── Tableau ───────────────────────────────────
        Row("");
        Row("   Col:   1       2       3       4       5       6       7");
        Row("         ─────   ─────   ─────   ─────   ─────   ─────   ─────");

        int maxHeight = gs.Tableau.Max(c => c.Count);
        if (maxHeight == 0) maxHeight = 1; // show empty row

        for (int row = 0; row < maxHeight; row++)
        {
            var sb = new System.Text.StringBuilder("  ");
            for (int col = 0; col < 7; col++)
            {
                var column = gs.Tableau[col];
                sb.Append("  ");
                sb.Append(row < column.Count ? column[row].Display : "      ");
            }
            Row(sb.ToString());
        }

        Row("");
        Div();

        // ── Row numbers for face-up stacks ────────────
        Row("  FACE-UP ROWS  (use row number to move a sub-stack):");
        var rowInfo = new System.Text.StringBuilder("   Col:   1       2       3       4       5       6       7");
        Row(rowInfo.ToString());

        var rowNums = new System.Text.StringBuilder("  Rows: ");
        for (int col = 0; col < 7; col++)
        {
            int start = gs.FaceUpStartIndex(col);
            int count = gs.Tableau[col].Count;
            if (count == 0)
                rowNums.Append("  --     ");
            else
                rowNums.Append($"  {start + 1}~{count}    ");
        }
        Row(rowNums.ToString());
        Row("");
        Div();

        // ── Menu ──────────────────────────────────────
        Row("  [1] Draw from stock        [2] Waste  → Tableau     [3] Waste → Foundation");
        Row("  [4] Tableau → Tableau      [5] Tableau → Foundation  [6] Foundation → Tableau");
        Row("  [7] Auto-Move to Foundation [N] New Game  [S] Score History  [Q] Quit");
        Row("");

        // ── Message / feedback ────────────────────────
        if (!string.IsNullOrWhiteSpace(message))
        {
            Row($"  ► {message}");
            Row("");
        }

        Bot();
    }

    // ── Score history screen ──────────────────────────

    public static void DrawScoreHistory(ScoreTracker score)
    {
        Console.Clear();
        Top();
        Row("  SCORE HISTORY");
        Div();
        Row($"  Games played: {score.GamesPlayed}   Wins: {score.TotalWins}   High score: {score.HighScore}");
        Div();

        if (score.History.Count == 0)
        {
            Row("  No games recorded yet.");
        }
        else
        {
            // Show last 10 in reverse
            var recent = score.History.Reverse().Take(10).ToList();
            Row("  # │ Result │ Score │ Moves │  Time  │    Date");
            Row("  ──┼────────┼───────┼───────┼────────┼──────────────");
            for (int i = 0; i < recent.Count; i++)
            {
                var e = recent[i];
                string dur = $"{(int)e.Duration.TotalMinutes:D2}:{e.Duration.Seconds:D2}";
                string res = e.Won ? " WIN " : "LOSS ";
                Row($"  {i + 1,2}│  {res} │ {e.Score,5} │  {e.Moves,3}  │ {dur} │ {e.Date:MM/dd HH:mm}");
            }
        }

        Row("");
        Bot();
        Console.Write("\n  Press any key to return...");
        Console.ReadKey(true);
    }

    // ── Win screen ────────────────────────────────────

    public static void DrawWinScreen(ScoreTracker score)
    {
        Console.Clear();
        Top();
        Row("");
        Row("           🎉  C O N G R A T U L A T I O N S !  🎉");
        Row("");
        Row("                  You won the game!");
        Row("");
        Row($"         Final Score : {score.CurrentScore}");
        Row($"         Moves Made  : {score.MoveCount}");
        Row($"         Time        : {score.ElapsedDisplay}");
        Row($"         High Score  : {score.HighScore}");
        Row("");
        Bot();
        Console.Write("\n  Press any key to play again, or Q to quit: ");
    }

    // ── Border helpers ────────────────────────────────

    private static void Top() => Console.WriteLine("╔" + new string('═', W) + "╗");
    private static void Bot() => Console.WriteLine("╚" + new string('═', W) + "╝");
    private static void Div() => Console.WriteLine("╠" + new string('═', W) + "╣");

    private static void Row(string content)
    {
        // Truncate if over inner width, then right-pad
        if (content.Length > W) content = content[..W];
        Console.WriteLine("║" + content.PadRight(W) + "║");
    }
}
