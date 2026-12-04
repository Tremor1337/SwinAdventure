using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iteration
{
    public class MoveCommand : Command
    {
        public MoveCommand() : base(new string[] { "move", "go", "head", "leave" })
        {
        }

        public override string Execute(Player p, string[] text)
        {
            if (text.Length != 2)
            {
                return "I don’t know how to move like that.";
            }

            string direction = text[1].ToLower();
            Console.WriteLine($"Trying to move {direction}");  // Debugging statement

            GameObject potentialPath = p.CurrentLocation.Locate(direction);
            if (potentialPath is Path path)
            {
                p.CurrentLocation = path.Destination;
                return $"You head {direction} to {path.Destination.Name}.";
            }
            else
            {
                Console.WriteLine($"No path found for {direction}");  // Debugging statement
                return "There is no path in that direction.";
            }
        }


    }
}
