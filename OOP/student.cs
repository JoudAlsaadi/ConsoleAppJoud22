using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppJoud22.OOP
{
    internal class Student
    {
        public string Name;
         private double _Mark;
        public double FullMark {  get; set; }

        public double mark
        {
             set
            {
                if (value >= 0)
                {
                    _Mark = value;
                }
                else
                {

                    Console.WriteLine("invalid");
                }
             
            }
            get
            {
                return _Mark;
            }

        }


      public double Getmark()
        {
            return _Mark;
        }

        public void Setmark(double m)
        {
            if (m >= 0)
            {
                _Mark = m;
            }
            else
            {

                Console.WriteLine("invalid");
            }
        }
        public Student(string n, double m, int f)
        {

            Name = n;
            _Mark = m;
            FullMark = f;

        }


        public double Getpercentage()
        {

            return _Mark / FullMark * 100;
        }


        public string Getgrade()
        {
            double percentage = Getpercentage();

            if (percentage >= 85)
               return("Excellent");

            else if (percentage >= 75)
                return("Very Good");
            else if (percentage >= 65)
               return(" Good");

            else if (percentage >= 50)
               return("pass");
            else
              return ("Failed");
        }


    }


}
          


    

