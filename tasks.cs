using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppJoud22
{
    internal class Tasks
    {
        public static string[] Task3_PatientBMI(string patientName, double height, double weight)
        {
        


            double bmi = weight / (height * height);

            string grade = "";

            if (bmi < 18.5)
                grade= "Underweight";
            else if (bmi < 25)
                grade= "Normal Weight";
            else if (bmi < 30)
                grade= "Overweight";
            else
                grade="Obese";

            return new string[] {
                 "\nName: " + patientName,
           " Height:" + height + " m",
            "Weight: " + weight + " kg",
            "BMI: " + bmi, 
            grade


            };

        }
    }
}
        
           
    
        



    
    