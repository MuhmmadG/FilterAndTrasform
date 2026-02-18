using System;
using System.Collections.Generic;
using System.Text;

namespace FilterAndTransform
{
   public delegate bool FilterDelegate(int number);
   public delegate int TransformDelegate(int number);
}
