using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STATICMEMBERS__CJ_MCELHANNON
{
    static class calculate
    {

        public static float result = 0.0f;

        static calculate()
        {
            result = 0.0f;
        }

        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Sub(int a, int b)
        {
            return a - b;
        }
        public static int Mult(int a, int b)
        {
            return a * b;
        }
        public static int Div(int a, int b)
        {
            return a / b;
        }

        //floaters

        public static float Add(float a, float b)
        {
            return  a + b;
        }


        public static float Sub(float a, float b)
        {
            return a - b;
        }


        public static float Mult(float a, float b)
        {
            return a * b;
        }


        public static float Div(float a, float b)
        {
            return a / b;
        }
    }
}
