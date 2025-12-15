using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace dz10
{
    class Apartment : IEnumerable<string>
    {
        List<string> residents = new List<string>();

        public void AddResident(string name)
        {
            residents.Add(name);
        }

        public IEnumerator<string> GetEnumerator()
        {
            return residents.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

}
