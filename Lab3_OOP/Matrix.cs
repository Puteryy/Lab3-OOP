using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class Matrix
    {
        private int rows;
        private int cols;
        private Row[] rowData;

        public Matrix(int r, int c)
        {
            rows = r;
            cols = c;
            rowData = new Row[rows];

            for (int i = 0; i < rows; i++)
                rowData[i] = new Row(cols);
        }

        public double getValue(int i, int j)
        {
            return rowData[i].getValue(j);
        }

        public void setValue(int i, int j, double value)
        {
            rowData[i].setValue(j, value);
        }

        public void display()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write(getValue(i, j) + " ");
                Console.WriteLine();
            }
        }

        public int getRows() => rows;
        public int getCols() => cols;
    }
}
