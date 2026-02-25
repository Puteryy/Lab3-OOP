using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class VectorRepository
    {
        private List<Vector> vectors = new List<Vector>();

        public void addVector(Vector v)
        {
            vectors.Add(v);
        }

        public Vector getVector(int index)
        {
            return vectors[index];
        }
    }
}

