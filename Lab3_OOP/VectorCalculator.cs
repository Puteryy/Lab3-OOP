using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class VectorCalculator
    {
        private DimensionValidator validator = new DimensionValidator();
    public Vector add(Vector A, Vector B)
        {
            if (!validator.validateVectorAddition(A, B))
            {
                System.Console.WriteLine("Vector sizes not compatible!");
                return null;
            }

            Vector result = new Vector(A.getSize());

            for (int i = 0; i < A.getSize(); i++)
                result.setValue(i,
                    A.getValue(i) + B.getValue(i));

            return result;
        }
    }
}

