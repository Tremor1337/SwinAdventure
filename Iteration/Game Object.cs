using Iteration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iteration
{
    public abstract class GameObject : IdentifiableObject
    {
        private string _name;
        private string _description;

        public GameObject(string[] ids, string name, string desc) : base(ids)
        {
            _name = name;
            _description = desc;
        }

        public string Name
        {
            get { return _name; }
        }

        public string Description
        {
            get { return _description; }
        }

        public virtual string ShortDescription
        {
            get { return $"{Name} ({FirstID})"; }
        }

        public virtual string FullDescription
        {
            get { return Description; }
        }
        public virtual GameObject Locate(string id)
        {
            return null; 
        }
    }

}
