using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_OOP
{
    public class Vector
    {
        private int size;
        private double[] data;

        public Vector(int size)
        {
            this.size = size;
            data = new double[size];
        }

        public double getValue(int i)
        {
            return data[i];
        }

        public void setValue(int i, double value)
        {
            data[i] = value;
        }

        public void display()
        {
            for (int i = 0; i < size; i++)
                Console.Write(data[i] + " ");
            Console.WriteLine();
        }

        public int getSize() => size;
    }
}