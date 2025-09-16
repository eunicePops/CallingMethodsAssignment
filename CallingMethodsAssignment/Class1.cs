using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallingMethodsAssignment
{
     class MathsOperations
    {
        //Constructor of the class MathsOperation
        public MathsOperations() { 
        }

        //Method 1 - Multiply by 3 
        public int MultiplyBy3(int number)
        {
            return number * 3;
        }

        //Method 2 - Square the number 
        public int Square(int number)
        {
            return number * number;
        }
        //Method 3 - Add 10 to the number
        public int Add10(int number)
        {
            return number + 10;
        }
    }
}
