using System;
using System.Collections.Generic;
using System.Text;

namespace P2_project.app
{
    public class Employee
    {
        public uint IdNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public TimeStamp TimeWorked { get; set; }
        public decimal HourlyWage { get; set; }

       
        public decimal Pay
        {
            get
            {
                return (decimal)TimeWorked.TotalHours * HourlyWage;
            }
        }

       
        public Employee()
        {
            IdNumber = 0;
            FirstName = "";
            LastName = "";
            TimeWorked = new TimeStamp();
            HourlyWage = 0;
        }

        
        public Employee(string lastName, string firstName, uint employeeNumber, decimal hourlyWage)
        {
            LastName = lastName;
            FirstName = firstName;
            IdNumber = employeeNumber;
            HourlyWage = hourlyWage;
            TimeWorked = new TimeStamp();
        }

        public void AddTime(TimeStamp time)
        {
            TimeWorked = TimeWorked.Add(time);
        }
        // needed to look up what the correct formatting was for this one.
        public override string ToString()
        {
            return $"{IdNumber,-8} {LastName,-20} {FirstName,-15} {TimeWorked,-12} {HourlyWage,10:C} {Pay,10:C}";
        }
    }
}
