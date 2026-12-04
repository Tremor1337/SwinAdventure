using NUnit.Framework;
using Iteration;
namespace SwinAdventureTests
{
    [TestFixture]
    public class BagTests
    {
        private Bag _bag;
        private Item _gem;
        private Item _coin;
        private Bag _innerBag;

        [SetUp]
        public void Setup()
        {
            _bag = new Bag(new string[] { "bag", "sack" }, "a bag", "a small leather bag");
            _gem = new Item(new string[] { "gem" }, "a gem", "a shiny red gem");
            _coin = new Item(new string[] { "coin" }, "a coin", "a gold coin");
            _innerBag = new Bag(new string[] { "inner bag", "pouch" }, "an inner bag", "a small cloth pouch");
        }

        [Test]
        public void TestBagLocatesItems()
        {
            _bag.Inventory.Put(_gem);
            Assert.AreEqual(_gem, _bag.Locate("gem"));
        }

        [Test]
        public void TestBagLocatesItself()
        {
            Assert.AreEqual(_bag, _bag.Locate("bag"));
        }

        [Test]
        public void TestBagLocatesNothing()
        {
            Assert.IsNull(_bag.Locate("nonexistent"));
        }

        [Test]
        public void TestBagFullDescription()
        {
            _bag.Inventory.Put(_gem);
            string expectedDescription = $"In the {_bag.Name} you can see:\n{_gem.ShortDescription}";
            Assert.AreEqual(expectedDescription, _bag.FullDescription);
        }

        [Test]
        public void TestBagInBag()
        {
            _bag.Inventory.Put(_innerBag);
            _innerBag.Inventory.Put(_coin);

            Assert.AreEqual(_innerBag, _bag.Locate("inner bag"));
            Assert.AreEqual(_coin, _innerBag.Locate("coin"));
            Assert.IsNull(_bag.Locate("coin"));
        }
    }
}
