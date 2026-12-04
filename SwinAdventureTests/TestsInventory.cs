using Iteration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwinAdventureTests
{
    public class TestsInventory
    {
        [TestFixture]
        public class InventoryTests
        {
            private Inventory inventory;
            private Item hammer;
            private Item wrench;

            [SetUp]
            public void SetUp()
            {
                inventory = new Inventory();
                hammer = new Item(new string[] { "hammer", "tool" }, "a Hammer", "A heavy-duty tool.");
                wrench = new Item(new string[] { "wrench", "spanner" }, "a Wrench", "Used for tightening bolts.");

                inventory.Put(hammer);
                inventory.Put(wrench);
            }

            [Test]
            public void TestInventoryHasItem()
            {
                Assert.IsTrue(inventory.HasItem("hammer"));
                Assert.IsTrue(inventory.HasItem("wrench"));
            }

            [Test]
            public void TestInventoryDoesNotHaveItem()
            {
                Assert.IsFalse(inventory.HasItem("screwdriver"));
            }

            [Test]
            public void TestFetchItem()
            {
                var fetchedItem = inventory.Fetch("hammer");
                Assert.AreEqual(hammer, fetchedItem);
            }

            [Test]
            public void TestTakeItem()
            {
                var item = inventory.Take("wrench");
                Assert.AreEqual(wrench, item);
                Assert.IsFalse(inventory.HasItem("wrench"));
            }

            [Test]
            public void TestItemList()
            {
                string expectedList = "a Hammer (hammer)\na Wrench (wrench)";
                Assert.AreEqual(expectedList, inventory.ItemList);
            }
        }
    }
}
