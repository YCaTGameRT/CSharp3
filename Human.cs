using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp3 {
    public abstract class Human {
        public abstract void Hello(); //обязательно override
        public virtual void Hi() { //обязательно ить начальную реалезацию
            /*
            System.Object obj = new System.Object();
            object obj = new System.Object();
            */
        }
    }
}
