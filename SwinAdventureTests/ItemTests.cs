using System;
using System.Collections.Generic;
using NUnit.Framework;
using System.Security.Cryptography;
using Iteration;

namespace SwinAdventureTests
{
    [TestFixture]
    public class ItemTests
    {
        private Item hammer;

        [SetUp]
        public void Init()
        {
            // Initialize the hammer Item before each test
            hammer = new Item(new string[] { "hammer", "tool" }, "a Hammer", "A heavy-duty tool.");
        }

        [Test]
        public void TestItemIsIdentifiable()
        {
            // Using the 'hammer' initialized in SetUp
            Assert.IsTrue(hammer.AreYou("hammer"));
            Assert.IsTrue(hammer.AreYou("tool"));
            Assert.IsFalse(hammer.AreYou("nail"));
        }

        [Test]
        public void TestShortDescription()
        {
            // Asserts the ShortDescription property using the 'hammer' initialized in SetUp
            Assert.AreEqual("a Hammer (hammer)", hammer.ShortDescription);
        }

        [Test]
        public void TestFullDescription()
        {
            // Asserts the FullDescription property using the 'hammer' initialized in SetUp
            Assert.AreEqual("A heavy-duty tool.", hammer.FullDescription);
        }
    }
}
