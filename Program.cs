namespace Taskgame8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Console Dungeon Adventure ";
            GameEngine game = new GameEngine();
            game.Start();
        }
    }
}
