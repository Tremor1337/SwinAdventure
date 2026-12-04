using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iteration
{
    public class Player : GameObject, IHaveInventory
    {
        private Inventory _inventory;
        private Location _location;
        private CommandProcessor _commandProcessor;
        public Player(string name, string desc) : base(new string[] { "me", "inventory" }, name, desc)
        {
            _inventory = new Inventory();
            _commandProcessor = new CommandProcessor();
        }
        public CommandProcessor CommandProcessor
        {
            get { return _commandProcessor; }
        }

        public Inventory Inventory
        {
            get { return _inventory; }
        }

        public Location CurrentLocation
        {
            get { return _location; }
            set { _location = value; }
        }

        public override GameObject Locate(string id)
        {
            if (AreYou(id))
            {
                return this;
            }

            GameObject item = _inventory.Fetch(id);
            if (item != null)
            {
                return item;
            }

            return _location?.Locate(id);
        }

        public override string FullDescription
        {
            get
            {
                string playerDescription = $"You are {Name}, {Description}. You are carrying:\n{_inventory.ItemList}";

                // Check if _location is null
                if (_location != null)
                {
                    return playerDescription + "\n" + _location.FullDescription;
                }
                else
                {
                    return playerDescription; // Return only player description if no location is set
                }
            }
        }
    }


}
