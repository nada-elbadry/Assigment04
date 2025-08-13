using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assigment04.Part01
{
    internal class ComplexNumber
    {

        #region Properties
        public int Real { get; set; }
        public int Img { get; set; }
        #endregion


        #region Methods
        public override string ToString()
        {
            return $"{Real} + {Img}i";
        }
        #endregion

        #region Constructors
        public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber
            {
                Real = left.Real + right.Real,
                Img = left.Img + right.Img
            };

        }


        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
        {
            return new ComplexNumber
            {
                Real = left.Real - right.Real,
                Img = left.Img - right.Img
            };
        }
        #endregion


    }       
}
