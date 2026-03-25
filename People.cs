using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    public class People {
        public string Name { get; set; }
        public int Age { get; set; }
        public People(string name, int age) {
            Name = name;
            Age = age;
        }
        public virtual void Hi() {
            Console.Write($"Name: {Name}\n");
            Console.Write($"Age: {Age}\n");
        }
    }
}
