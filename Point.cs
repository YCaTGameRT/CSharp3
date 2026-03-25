using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    public class Point {
        private int _x, _y;
        public Point() {
            
        }
        public Point(int x, int y) {
            int _x = x;
            int _y = y;
        }
        public static Point operator ++(Point p) {
            p._x++;
            p._y++;
            return p;
        }
        public static Point operator --(Point p) {
            p._x--;
            p._y--;
            return p;
        }
        public static Point operator -(Point p) {
            p._x = -p._x;
            p._y = -p._y;
            return p;
        }
        public static Point operator +(Point p1, Point p2) {
            return new Point (p1._x + p2._x, p1._y + p2._y);
        }
        public static Point operator *(Point p1, int a) { //Point * int != int * Point
            p1._x *= a;
            p1._y *= a;
            return p1;
        }
        public static bool operator ==(Point p1, Point p2) {
            if (p1._x == p2._x && p1._y == p2._y) {
                return true;
            }
            else {
                return false;
            }
        }
        public static bool operator !=(Point p1, Point p2) {
            if (p1._x == p2._x && p1._y == p2._y) {
                return false;
            }
            else {
                return true;
            }
        }
        public static bool operator true(Point p) {
            return p._x > 0 && p._y > 0;
        }
        public static bool operator false(Point p) {
            return !(p._x > 0 && p._y > 0);
        }
        public static Point operator &(Point p1, Point p2) {
            if ((p1._x > 0 && p1._y > 0) && (p2._x > 0 && p2._y > 0)) {
                return p2;
            }
            else {
                return new Point();
            }
        }
        public static Point operator |(Point p1, Point p2) {
            if ((p1._x > 0 && p1._y > 0) || (p2._x > 0 && p2._y > 0)) {
                return p2;
            }
            else {
                return new Point();
            }
        }
    }
}
