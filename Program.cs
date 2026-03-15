using SolitaireGame;

// Set up console for best Unicode rendering
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

try
{
    Console.WindowWidth  = Math.Max(Console.WindowWidth,  80);
    Console.WindowHeight = Math.Max(Console.WindowHeight, 45);
}
catch { /* ignore if terminal doesn't support resize */ }

new Game().Run();
