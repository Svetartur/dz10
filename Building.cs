using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace dz10
{
    class Building : IEnumerable<Apartment>
    {
        List<Apartment> apartments = new List<Apartment>();

        public void AddApartment(Apartment a)
        {
            apartments.Add(a);
        }

        public IEnumerator<Apartment> GetEnumerator()
        {
            foreach (var a in apartments)
                yield return a;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
