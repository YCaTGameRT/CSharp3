using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    internal sealed class Employee : People {
        public string Position { get; set; }
        public Employee(string name, int age, string position) : base(name, age) {
            Position = position;
        }
        /*
        public void Print() {
            base.Hi();
            Console.Write($"Position: {Position}\n");
        }
        */
        public override void Hi() {
            base.Hi();
            Console.Write($"Position: {Position}\n");
        }
    }
}
