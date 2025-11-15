using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class Rectangular : Figure
    {
        private double _width;
        private double _length;

        public double Width
        {
            get => _width;
            set
            {
                if (value <= 0)
                    throw new Exception("Width mənfi və ya 0 ola bilməz!");
                _width = value;
            }
        }

        public double Length
        {
            get => _length;
            set
            {
                if (value <= 0)
                    throw new Exception("Length mənfi və ya 0 ola bilməz!");
                _length = value;
            }
        }

        public Rectangular(double width, double length)
        {
            Width = width;
            Length = length;
        }

        public override double CalcArea()
        {
            return Width * Length;
        }
    }

}
