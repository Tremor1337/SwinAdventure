using System;
using System.Collections.Generic;


namespace Iteration
{
    public class IdentifiableObject
    {
        private List<string> _identifiers; 
        
        public IdentifiableObject(string[] idents)
        {
            _identifiers = new List<string>();
            foreach (var identifier in idents) 
            {
                _identifiers.Add(identifier.ToLower()); 
            }
        }

        
        public bool AreYou(string id)
        {
            return _identifiers.Contains(id.ToLower()); 
        }

        
        public string FirstID
        {
            get
            {
                return _identifiers.Count > 0 ? _identifiers[0] : ""; 
            }
        }

        
        public void AddIdentifier(string id)
        {
            _identifiers.Add(id.ToLower()); 
        }
    }
}