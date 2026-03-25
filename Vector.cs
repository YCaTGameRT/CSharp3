using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    public class Vector {
        private Point[] _points;
        public Vector(Point[] points) {
            _points = points;
        }
        public Point this[int index] {
            get {
                return _points[index];
            }
            set {
                _points[index] = value;
            }
        }
    }
}
