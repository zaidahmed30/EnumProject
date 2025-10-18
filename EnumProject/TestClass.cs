using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumProject
{
    public enum Days : byte
    {
        Monday = 1,
        Tuesday = 11,
        Wednesday = 21,
        Thursday = 31,
        Friday = 41
    }

    public class TestClass
    {
        public static Days MeetingDate { get; set; } = (Days)1;
        static void Main()
        {
            //Days d = Days.Friday;
            //Console.WriteLine((int)d);

            //To print all the values of enum
            //foreach (byte i in Enum.GetValues(typeof(Days)))
            //    Console.WriteLine(i + ": " + (Days)i);
            //foreach (string s in Enum.GetNames(typeof(Days)))
            //    Console.WriteLine(s);

            Console.WriteLine(MeetingDate);
            MeetingDate = Days.Friday;
            Console.WriteLine(MeetingDate);

        }
    }
}
