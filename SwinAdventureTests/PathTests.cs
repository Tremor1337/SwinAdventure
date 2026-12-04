using NUnit.Framework;
using Iteration;

namespace SwinAdventureTests
{
    [TestFixture]
    public class PathTests
    {
        private Location _room1;
        private Location _room2;
        private Iteration.Path _northPath;
        private Player _player;
        private MoveCommand _moveCommand;

        [SetUp]
        public void Setup()
        {
            _room1 = new Location(new string[] { "room1", "chamber" }, "Room 1", "A small, dimly lit room.");
            _room2 = new Location(new string[] { "room2", "hall" }, "Room 2", "A bright, open space.");

            _northPath = new Iteration.Path(new string[] { "north", "north path" }, "North Path", "A path leading north.", _room2);
            _room1.AddPath(_northPath);

            _player = new Player("Hero", "the brave");
            _player.CurrentLocation = _room1;

            _moveCommand = new MoveCommand();
        }

        [Test]
        public void TestPlayerMovesNorthToRoom2()
        {
            string result = _moveCommand.Execute(_player, new string[] { "move", "north" });
            Assert.AreEqual("You head north to Room 2.", result);
            Assert.AreEqual(_room2, _player.CurrentLocation);
        }

        

        [Test]
        public void TestInvalidDirectionKeepsPlayerInSameLocation()
        {
            string result = _moveCommand.Execute(_player, new string[] { "move", "west" });
            Assert.AreEqual("There is no path in that direction.", result);
            Assert.AreEqual(_room1, _player.CurrentLocation);
        }

        [Test]
        public void TestValidMoveCommandSynonyms()
        {
            // Test alternative synonyms for the "move" command
            string result1 = _moveCommand.Execute(_player, new string[] { "go", "north" });
            Assert.AreEqual("You head north to Room 2.", result1);

            _player.CurrentLocation = _room1; // Reset the player's location

            string result2 = _moveCommand.Execute(_player, new string[] { "head", "north" });
            Assert.AreEqual("You head north to Room 2.", result2);
        }

        [Test]
        public void TestPathIsLocatedByLocation()
        {
            Assert.AreEqual(_northPath, _room1.Locate("north"));
            Assert.IsNull(_room1.Locate("west"));
        }
    }
}
