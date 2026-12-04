using System;
using System.Collections.Generic;
using System.IO;

namespace Iteration
{
    public class Location : GameObject
    {
        private Inventory _items;
        private List<Path> _paths;
        public Location(string[] ids, string name, string desc) : base(ids, name, desc)
        {
            _items = new Inventory();
            _paths = new List<Path>();
        }

        public GameObject Locate(string id)
        {
            // First check the location itself
            if (AreYou(id))
            {
                return this;
            }

            // Then check the inventory for items
            GameObject item = _items.Fetch(id);
            if (item != null)
            {
                return item;
            }

            // Finally, check the paths
            foreach (Path path in _paths)
            {
                if (path.AreYou(id))
                {
                    return path;
                }
            }

            return null;
        }


        public override string FullDescription
        {
            get
            {
                return $"{Name}: {Description}\nItems in this location:\n{_items.ItemList}";
            }
        }

        public Inventory Items
        {
            get { return _items; }
        }
        public void AddPath(Path path)
        {
            _paths.Add(path);
        }
    }
}
