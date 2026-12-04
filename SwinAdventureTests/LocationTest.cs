using Iteration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwinAdventureTests
{
    internal class LocationTest
    {
        private Player _player;
        private Location _location;
        private Item _gem;
        private LookCommand _lookCommand;

        [SetUp]
        public void Setup()
        {
            // Initialize player, location, items, and LookCommand
            _player = new Player("Explorer", "a brave adventurer");
            _location = new Location(new string[] { "forest" }, "a dark forest", "a dense and dark forest");
            _player.CurrentLocation = _location;

            _gem = new Item(new string[] { "gem" }, "a gem", "a small shiny red gem");
            _location.Items.Put(_gem); // Add the gem to the location

            _lookCommand = new LookCommand();
        }

        // Location Tests
        [Test]
        public void TestLocationIdentifiesItself()
        {
            Assert.IsTrue(_location.AreYou("forest"));
        }

        [Test]
        public void TestLocationLocatesItem()
        {
            Assert.AreEqual(_gem, _location.Locate("gem"));
        }

        [Test]
        public void TestLocationDoesNotLocateNonexistentItem()
        {
            Assert.IsNull(_location.Locate("sword"));
        }

        [Test]
        public void TestLocationFullDescription()
        {
            string expectedDescription = $"a dark forest: a dense and dark forest\nItems in this location:\na gem (gem)";
            Assert.AreEqual(expectedDescription, _location.FullDescription);
        }

        // Player Tests with Location
        [Test]
        public void TestPlayerLocatesItemInLocation()
        {
            Assert.AreEqual(_gem, _player.Locate("gem"));
        }

        [Test]
        public void TestPlayerLocatesNothingInEmptyLocation()
        {
            Assert.IsNull(_player.Locate("sword"));
        }

        [Test]
        public void TestPlayerFullDescriptionIncludesLocation()
        {
            string expectedDescription = $"You are Explorer, a brave adventurer. You are carrying:\n\n" +
                                         $"a dark forest: a dense and dark forest\nItems in this location:\na gem (gem)";
            Assert.AreEqual(expectedDescription, _player.FullDescription);
        }

        // LookCommand Tests with Location
        [Test]
        public void TestLookAtLocation()
        {
            string[] text = { "look"};
            string result = _lookCommand.Execute(_player, text);
            string expectedDescription = $"a dark forest: a dense and dark forest\nItems in this location:\na gem (gem)";
            Assert.AreEqual(expectedDescription, result);
        }

        [Test]
        public void TestLookAtItemInLocation()
        {
            string[] text = { "look", "at", "gem" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual(_gem.FullDescription, result);
        }

        [Test]
        public void TestLookAtNonexistentItemInLocation()
        {
            string[] text = { "look", "at", "sword" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("I cannot find the sword", result);
        }

        [Test]
        public void TestInvalidLookCommandWithLocation()
        {
            string[] text = { "look", "around", "extra" };
            string result = _lookCommand.Execute(_player, text);
            Assert.AreEqual("I don’t know how to look like that", result);
        }
    }
}
