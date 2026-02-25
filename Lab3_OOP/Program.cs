using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    class Program
    {
        static void Main()
        {
            InputHandler input = new InputHandler();
            MatrixCalculator mCalc = new MatrixCalculator();
            VectorCalculator vCalc = new VectorCalculator();

            Console.WriteLine("<<< MATRIX INPUT >>>");
            Matrix A = input.inputMatrix(1);
            Matrix B = input.inputMatrix(2);

            Matrix mResult = mCalc.add(A, B);

            Console.WriteLine("\nMatrix Result:");
            mResult.display();

            Console.WriteLine("\n<<< VECTOR INPUT >>>");
            Vector v1 = input.inputVector(1);
            Vector v2 = input.inputVector(2);

            Vector vResult = vCalc.add(v1, v2);

            Console.WriteLine("\nVector Result:");
            vResult.display();
        }
    }
}
