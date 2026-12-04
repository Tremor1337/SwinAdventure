using NUnit.Framework;
using Iteration;
namespace SwinAdventureTests
{
    [TestFixture]
    public class LookCommandTests
    {
        private Player _player;
        private Item _gem;
        private Bag _bag;
        private LookCommand _lookCommand;

        [SetUp]
        public void Setup()
        {
            _player = new Player("Test Player", "a tester of the game");
            _gem = new Item(new string[] { "gem" }, "a gem", "a shiny red gem");
            _bag = new Bag(new string[] { "bag" }, "a small bag", "a small leather bag");
            _lookCommand = new LookCommand();
        }

        [Test]
        public void TestLookAtMe()
        {
            string[] text = { "look", "at", "inventory" };
            string result = _lookCommand.Execute(_player, text);
            Assert.IsTrue(result.Contains("You are carrying:"));
        }

        [Test]
        public void TestLookAtGem()
        {
            _player.Inventory.Put(_gem);
            string[] text = { "look", "at", "gem" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual(_gem.FullDescription, result);
        }

        [Test]
        public void TestLookAtUnk()
        {
            string[] text = { "look", "at", "unknown" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("I cannot find the unknown", result);
        }

        [Test]
        public void TestLookAtGemInMe()
        {
            _player.Inventory.Put(_gem);
            string[] text = { "look", "at", "gem", "in", "inventory" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual(_gem.FullDescription, result);
        }

        [Test]
        public void TestLookAtGemInBag()
        {
            _bag.Inventory.Put(_gem);
            _player.Inventory.Put(_bag);
            string[] text = { "look", "at", "gem", "in", "bag" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual(_gem.FullDescription, result);
        }

        [Test]
        public void TestLookAtGemInNoBag()
        {
            string[] text = { "look", "at", "gem", "in", "bag" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("I cannot find the bag", result);
        }

        [Test]
        public void TestLookAtNoGemInBag()
        {
            _player.Inventory.Put(_bag);
            string[] text = { "look", "at", "gem", "in", "bag" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("I cannot find the gem", result);
        }

        [Test]
        public void TestInvalidLook()
        {
            string[] text = { "look"};
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("You aren't in any specific location", result);
        }
    }
}
