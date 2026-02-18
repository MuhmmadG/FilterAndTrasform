using System;
using System.Collections.Generic;
using System.Text;

namespace FilterAndTransform
{
    public class Tarsfrom
    {
        public Tarsfrom() 
        {
            transformAction = DoubleNumber; // Assigning the method to the delegate
        }
        public TransformDelegate transformAction { get; set; }
        int DoubleNumber(int number) => number * 1;   
        int Square(int number) => number * number;
    }
}
