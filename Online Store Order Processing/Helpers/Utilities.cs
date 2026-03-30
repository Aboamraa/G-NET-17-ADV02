using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced___Online_Store_Order_Processing.Helpers
{
    public static class Utilities
    {
        public static void PrintList<TItems>(List<TItems> items)
        {
            foreach (var item in items)
                Console.WriteLine(item);
        }

        public static List<TItems> Search<TItems>(List<TItems> items, Func<TItems, bool> filterCondition)
        {
            List<TItems> result = new();

            foreach (var item in items)
                if (filterCondition.Invoke(item))
                    result.Add(item);
            return result;
        }

        
    }
}
