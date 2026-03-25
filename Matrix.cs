using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    public class Matrix {
        private double[,] _matrix;
        public int Rows { get; }
        public int Cols { get; }
        public Matrix(double[,] matrix) {
            _matrix = matrix;
        }
        public double this[int r, int c] {
            get {
                return _matrix[r, c];
            }
            set {
                _matrix[r, c] = value;
            }
        }
    }
}
