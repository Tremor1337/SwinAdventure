using Iteration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwinAdventureTests
{
    public class TestsPlayer
    {
        [TestFixture]
        public class PlayerTests
        {
            private Player player;
            private Item hammer;

            [SetUp]
            public void SetUp()
            {
                player = new Player("Engineer", "A skilled worker");
                hammer = new Item(new string[] { "hammer", "tool" }, "a Hammer", "A heavy-duty tool.");
                player.Inventory.Put(hammer);
            }

            [Test]
            public void TestPlayerIdentifySelf()
            {
                Assert.IsTrue(player.AreYou("me"));
                Assert.IsTrue(player.AreYou("inventory"));
            }

            [Test]
            public void TestPlayerLocatesSelf()
            {
                var foundPlayer = player.Locate("me");
                Assert.AreEqual(player, foundPlayer);
            }

            [Test]
            public void TestPlayerLocatesItem()
            {
                var foundItem = player.Locate("hammer");
                Assert.AreEqual(hammer, foundItem);
            }

            [Test]
            public void TestPlayerDoesNotLocateNonexistentItem()
            {
                var foundItem = player.Locate("screwdriver");
                Assert.IsNull(foundItem);
            }

            [Test]
            public void TestPlayerFullDescription()
            {
                string expectedDescription = "You are Engineer, A skilled worker. You are carrying:\na Hammer (hammer)";
                Assert.AreEqual(expectedDescription, player.FullDescription);
            }
        }
    }
}
