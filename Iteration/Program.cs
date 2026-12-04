using System;

namespace Iteration
{
    class Program
    {
        static void Main(string[] args)
        {
            // Get player details
            Console.Write("Enter player's name: ");
            string playerName = Console.ReadLine();

            Console.Write("Enter player's description: ");
            string playerDesc = Console.ReadLine();

            Player player = new Player(playerName, playerDesc);

            // Create items and add to player's inventory
            Item sword = new Item(new string[] { "sword", "a bronze sword", "a sturdy bronze sword" }, "Sword", "A strong and reliable bronze sword.");
            Item shield = new Item(new string[] { "shield", "a wooden shield", "a strong wooden shield" }, "Shield", "A sturdy wooden shield, offering good protection.");

            player.Inventory.Put(sword);
            player.Inventory.Put(shield);

            // Create a bag and add to player's inventory
            Bag bag = new Bag(new string[] { "bag", "a leather bag", "a small leather bag" }, "Leather Bag", "A small leather bag that can hold items.");
            player.Inventory.Put(bag);

            // Create another item and add to the bag
            Item potion = new Item(new string[] { "potion", "a healing potion", "a vial of healing potion" }, "Potion", "A healing potion that restores health.");
            bag.Inventory.Put(potion);

            // Create castle-themed locations and paths
            Location throneRoom = new Location(new string[] { "throne room" }, "Throne Room", "A grand room with a golden throne at the far end.");
            Location dungeon = new Location(new string[] { "dungeon" }, "Dungeon", "A dark, damp dungeon with iron bars and chains.");
            Location armory = new Location(new string[] { "armory" }, "Armory", "A room filled with weapons and armor neatly arranged on racks.");
            Location library = new Location(new string[] { "library" }, "Library", "A quiet room lined with tall bookshelves filled with ancient tomes.");
            Location kitchen = new Location(new string[] { "kitchen" }, "Kitchen", "A bustling kitchen with the smell of freshly baked bread.");

            // Add paths between the locations
            Path pathToDungeon = new Path(new string[] { "north" }, "Dungeon Path", "A dark path leading to the dungeon.", dungeon);
            Path pathToThroneRoom = new Path(new string[] { "south" }, "Throne Path", "A path leading back to the grand throne room.", throneRoom);
            Path pathToArmory = new Path(new string[] { "west" }, "West Path", "A path leading to the armory.", armory);
            Path pathToLibrary = new Path(new string[] { "east" }, "East Path", "A path leading to the library.", library);
            Path pathToKitchen = new Path(new string[] { "north" }, "Kitchen Path", "A corridor leading to the castle kitchen.", kitchen);

            // Add paths to throneRoom and other locations
            throneRoom.AddPath(pathToDungeon);
            throneRoom.AddPath(pathToArmory);
            armory.AddPath(pathToLibrary);
            library.AddPath(pathToKitchen);
            dungeon.AddPath(pathToThroneRoom);

            // Add items to the castle rooms
            throneRoom.Items.Put(new Item(new string[] { "crown" }, "Golden Crown", "A shiny golden crown adorned with gems."));
            throneRoom.Items.Put(new Item(new string[] { "scepter" }, "Royal Scepter", "A royal scepter made of pure gold."));

            dungeon.Items.Put(new Item(new string[] { "chains" }, "Iron Chains", "A pair of rusty iron chains hanging from the walls."));
            dungeon.Items.Put(new Item(new string[] { "key" }, "Skeleton Key", "A large skeleton key, it looks important."));

            armory.Items.Put(new Item(new string[] { "armor" }, "Steel Armor", "A suit of steel armor, polished to a shine."));
            armory.Items.Put(new Item(new string[] { "crossbow" }, "Crossbow", "A sturdy crossbow with a quiver of arrows."));

            library.Items.Put(new Item(new string[] { "book" }, "Ancient Tome", "An old book filled with mysterious writings."));
            library.Items.Put(new Item(new string[] { "map" }, "Treasure Map", "A worn-out map with an 'X' marking a treasure location."));

            kitchen.Items.Put(new Item(new string[] { "bread" }, "Loaf of Bread", "A freshly baked loaf of bread, still warm."));
            kitchen.Items.Put(new Item(new string[] { "cheese" }, "Wheel of Cheese", "A large wheel of cheese, smelling faintly of herbs."));

            // Set player's initial location
            player.CurrentLocation = throneRoom;

            // Initialize the command processor
            CommandProcessor processor = new CommandProcessor();
            processor.AddCommand(new LookCommand());
            processor.AddCommand(new MoveCommand());

            // Command loop
            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                string[] commandArgs = input.Split(' ');

                Console.WriteLine(processor.Execute(player, commandArgs));
            }
        }
    }
}
