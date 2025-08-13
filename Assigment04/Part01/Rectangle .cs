using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment04.Part01
{
    internal class Rectangle
    {
        #region Properties

        public int Width { get; set; }
        public int Height { get; set; }
        #endregion

        #region Constructors
        public Rectangle()
        {
            Width = 0; Height = 0;
        }

        public Rectangle(int width, int height)
        {
            Width = width; Height = height;
        }

        public Rectangle(int value)
        {
            Width = value; Height = value;
        }
        #endregion

        #region Methods
        public override string ToString() => $"Width = {Width}, Height = {Height}"; //فرحانه اني اتعلمتها^^)
        #endregion
    }
}
