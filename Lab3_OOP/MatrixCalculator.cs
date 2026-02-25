using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class MatrixCalculator
    {
        private DimensionValidator validator = new DimensionValidator();
        public Matrix add(Matrix A, Matrix B)
        {
            if (!validator.validateMatrixAddition(A, B))
            {
                System.Console.WriteLine("Matrix sizes not compatible!");
                return null;
            }

            Matrix result = new Matrix(A.getRows(), A.getCols());

            for (int i = 0; i < A.getRows(); i++)
                for (int j = 0; j < A.getCols(); j++)
                    result.setValue(i, j,
                        A.getValue(i, j) + B.getValue(i, j));

            return result;
        }
    }
}
