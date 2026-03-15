namespace SolitaireGame;

// ─────────────────────────────────────────────────────
//  ScoreEntry  –  a completed game's result
// ─────────────────────────────────────────────────────

public record ScoreEntry(int Score, int Moves, TimeSpan Duration, bool Won, DateTime Date)
{
    public override string ToString()
    {
        string result   = Won ? "WIN " : "LOSS";
        string duration = $"{(int)Duration.TotalMinutes:D2}:{Duration.Seconds:D2}";
        return $"[{result}]  Score: {Score,5}  Moves: {Moves,3}  Time: {duration}  Date: {Date:MM/dd HH:mm}";
    }
}

// ─────────────────────────────────────────────────────
//  ScoreTracker
// ─────────────────────────────────────────────────────

public class ScoreTracker
{
    private int              _score;
    private int              _moves;
    private DateTime         _startTime;
    private readonly List<ScoreEntry> _history = new();

    public int  CurrentScore => _score;
    public int  MoveCount    => _moves;
    public int  HighScore    => _history.Count > 0 ? _history.Max(e => e.Score) : 0;
    public int  TotalWins    => _history.Count(e => e.Won);
    public int  GamesPlayed  => _history.Count;

    public TimeSpan Elapsed     => DateTime.Now - _startTime;
    public string   ElapsedDisplay
    {
        get
        {
            var e = Elapsed;
            return $"{(int)e.TotalMinutes:D2}:{e.Seconds:D2}";
        }
    }

    public IReadOnlyList<ScoreEntry> History => _history;

    // ── Game lifecycle ────────────────────────────────

    public void StartNewGame()
    {
        _score     = 0;
        _moves     = 0;
        _startTime = DateTime.Now;
    }

    /// <summary>Apply a point delta and count as a move if non-zero.</summary>
    public void Apply(MoveResult result)
    {
        if (!result.Success) return;
        _score = Math.Max(0, _score + result.Points);
        _moves++;
    }

    /// <summary>Record the finished game into history.</summary>
    public void RecordGame(bool won)
    {
        _history.Add(new ScoreEntry(_score, _moves, Elapsed, won, DateTime.Now));
    }
}
