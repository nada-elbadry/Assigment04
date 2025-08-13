using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment04.Part01
{
    internal class Calculator
    {
        #region New syntax 
        public int Add(int a, int b) => a + b;
        public int Add(int a, int b, int c) => a + b + c;
        public double Add(double a, double b) => a + b;
        #endregion
        //public int Add(int a, int b)
        //{
        //    return a + b;
        //}

        //public int Add(int a, int b, int c)
        //{
        //    return a + b + c;
        //}

        //public double Add(double a, double b)
        //{
        //    return a + b;
        //}


    }
}
