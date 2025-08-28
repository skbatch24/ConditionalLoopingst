using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalLoopingst
{
    /*
     * Conditional Looping : Statement will execute based on some condition.
     * Looping: is to repeat a same statement number of times.
     * Looping: will have 3 things which are mandetory
     * 1)Initialization: means from where program has to start.
     * 2)Condition: till where it has to execute based on the condition.
     * 3)Itteration:increment/decrement : means either it will 
     * incrase the value or decrease the value.
     * 
     * Conditional Looping are of
     * 1)for 
     * 2)while
     * 3)do while
     * 4)foreach
     * 
     * for: is also a condition looping statements
     * which consits of initializtion,condition and itteration:
     * syntax to define for loop:
     * for(initalization;condition;itteration)
     * {
     * statements;
     * }
     * 
     * Break statement:
     * purpose : immediately exists the loop when a condition is met.
     * break is a like a singal inside for loop.
     * 
     * Continue Statement:
     * purpose skips the current iteration and moves to the next one.
     * 
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i <= 10; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                //exit the loop when i is 5.
               
                Console.WriteLine(i);
            }
        }
    }
}
