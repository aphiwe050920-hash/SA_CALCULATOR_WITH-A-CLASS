using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_CALCULATOR_WITH_A_CLASS
{
    public class calculator
    {
        //so today we are required to create a calculator which will include a class that will provide calculator characteristics and actions

        //private attributes(declaring our inputs- use private access modifier to protect data from outside code)encapsulation
        private int num1;
        private int num2;   

        //property structures(assigning values to our private attributes and acts as a body guard to protect data)
        public int propnum1
        {
            get { return num1; }
            set { num1 = value; }
        }
        public int propnum2
        {
            get { return num2; }
            set { num2 = value; }
        }

        //default constructor(setting default value for out attributes)
        public calculator()
        {
            propnum1 = 0;
            propnum2= 0;
        }

        //parameterised constructor(assign values to property structures)
        public calculator(int n1,int n2)
        {
            propnum1 = n1;
            propnum2 = n2;
        }


        //now i must create methods(actions)

        public int ADD()
        {
            int sum;
            sum = propnum1 + propnum2;
            return sum;
        }
        public int SUB()
        {
            int sum;
            sum= propnum1 - propnum2;
            return sum;
        }
        public double DIV()
        {
            double sum;
            sum=propnum1 / propnum2;
            return sum;
        }
        public int MULTI()
        {
            int sum;
            sum = propnum1 * propnum2;
            return sum;
        }
          public int MOD()
        {
            int sum;
            sum = propnum1 % propnum2;
            return sum;
        }





    }
}
