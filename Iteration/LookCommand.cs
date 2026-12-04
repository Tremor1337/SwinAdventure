using System;

namespace Iteration
{
    public class LookCommand : Command
    {
        public LookCommand() : base(new string[] { "look" })
        {
        }

        public override string Execute(Player p, string[] text)
        {
            if (text.Length == 1)
            {
                return p.CurrentLocation?.FullDescription ?? "You aren't in any specific location";
            }

            if (text.Length != 3 && text.Length != 5)
            {
                return "I don’t know how to look like that"; // Standardized error message
            }

            if (text[0].ToLower() != "look" || text[1].ToLower() != "at")
            {
                return "I don’t know how to look like that"; // Standardized error message
            }

            string itemId = text[2];
            IHaveInventory container;

            if (text.Length == 3)
            {
                container = p;
            }
            else
            {
                if (text[3].ToLower() != "in")
                {
                    return "I don’t know how to look like that"; // Standardized error message
                }

                string containerId = text[4];
                container = FetchContainer(p, containerId);

                if (container == null)
                {
                    return $"I cannot find the {containerId}";
                }
            }

            return LookAtIn(itemId, container);
        }




        private IHaveInventory FetchContainer(Player p, string containerId)
        {
            if (p.AreYou(containerId))
            {
                return p;
            }

            GameObject container = p.Locate(containerId);
            return container as IHaveInventory;
        }

        private string LookAtIn(string thingId, IHaveInventory container)
        {
            GameObject item = container.Locate(thingId);

            if (item != null)
            {
                return item.FullDescription;
            }

            return $"I cannot find the {thingId}";
        }
    }
}
