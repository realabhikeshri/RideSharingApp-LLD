using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharingApp_LLD.Models
{
    public abstract class User
    {
        public string Id { get; }
        public string Name { get; }

        protected User(string id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
