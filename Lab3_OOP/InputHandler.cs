using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class InputHandler
    {
        public Matrix inputMatrix(int num)
        {
            Console.WriteLine($"\n[MATRIX #{num}]");
            Console.WriteLine();

            Console.Write("Enter rows: ");
            int r = int.Parse(Console.ReadLine());

            Console.Write("Enter columns: ");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine();

            Matrix m = new Matrix(r, c);

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write($"Value [{i},{j}]: ");
                    double val = double.Parse(Console.ReadLine());
                    m.setValue(i, j, val);
                }
            }

            return m;
        }

        public Vector inputVector(int num)
        {
            Console.WriteLine($"\n[VECTOR #{num}]");
            Console.WriteLine();

            Console.Write("Enter vector size: ");
            int size = int.Parse(Console.ReadLine());

            Vector v = new Vector(size);

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Value [{i}]: ");
                v.setValue(i, double.Parse(Console.ReadLine()));
            }

            return v;
        }
    }
}
