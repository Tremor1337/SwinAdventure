using System;
using System.Collections.Generic;
using NUnit.Framework;
using Iteration;


namespace SwinAdventureTests
{
    
    public class UnitTest1
    {
        private IdentifiableObject _adventureObject;

        
        [SetUp]
        public void Initialize()
        {
            _adventureObject = new IdentifiableObject(new string[] { "Fred", "Bob" });
            _adventureObject.AddIdentifier("Fred");
        }

        
        [Test]
        public void ShouldRecognizeIdentifierRegardlessOfCase()
        {
            Assert.IsTrue(_adventureObject.AreYou("fred")); 
        }

        
        [Test]
        public void ShouldNotRecognizeNonExistentIdentifier()
        {
            Assert.IsFalse(_adventureObject.AreYou("wilma")); 
        }

        
        [Test]
        public void ShouldBeCaseInsensitive()
        {
            Assert.IsTrue(_adventureObject.AreYou("FRED")); 
        }

        
        [Test]
        public void ShouldReturnFirstIdentifier()
        {
            Assert.AreEqual("fred", _adventureObject.FirstID); 
        }

        
        [Test]
        public void ShouldNotHaveEmptyFirstIdentifier()
        {
            Assert.AreNotEqual("", _adventureObject.FirstID); 
        }

        
        [Test]
        public void ShouldAddAndRecognizeNewIdentifiers()
        {
            _adventureObject.AddIdentifier("wilma"); 
            Assert.IsTrue(_adventureObject.AreYou("fred")); 
            Assert.IsTrue(_adventureObject.AreYou("bob")); 
            Assert.IsTrue(_adventureObject.AreYou("wilma")); 
        }
    }
}
