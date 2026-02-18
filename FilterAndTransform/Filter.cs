using System;
using System.Collections.Generic;
using System.Text;

namespace FilterAndTransform
{
    public class Filter
    {
        public enum FilterType
        {
            IsEven,
            GreaterThan10,
            IsOdd,
            LessThan5
        }
        public Filter(FilterType filterType)
        {
            SetFilter(filterType);
        }
        public void SetFilter(FilterType filterType)
        {
            FilterAction = filterType switch
            {
                FilterType.IsEven => IsEven,
                FilterType.GreaterThan10 => GreaterThan10,
                FilterType.IsOdd => IsOdd,
                FilterType.LessThan5 => LessThan5,
                _ => throw new ArgumentOutOfRangeException(nameof(filterType))
            };
        }

        public Filter()
        { 
                FilterAction = IsEven; // Assigning the method to the delegate
        }
        public FilterDelegate FilterAction { get; set; }
        private bool IsEven(int number) => number % 2 == 0;
        private bool IsOdd(int number) => number % 2 != 0;
        private bool GreaterThan10(int number) => number > 10;
        private bool LessThan5(int number) => number < 5;
    }
}
