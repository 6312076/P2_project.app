using System;
using System.Collections.Generic;
using System.Text;

namespace P2_project.app
{
    public class Payroll
    {
        public List<Employee> Employees { get; set; }

        public Payroll()
        {
            Employees = new List<Employee>();
        }
        //we barely went over the streamreader in class. had to refresh memory on it. also had to look up how to split a string and parse it into the correct data types. (i love the comment ideas they make me look like a professional)

        public void LoadEmployeesFromFile(string fileName)
        {
            Employees.Clear();

            StreamReader reader = null;

            try
            {
                reader = new StreamReader(fileName);

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (line != null)
                    {
                        string[] parts = line.Split(',');

                        uint id = uint.Parse(parts[0]);
                        string lastName = parts[1];
                        string firstName = parts[2];
                        decimal wage = decimal.Parse(parts[3]);

                        Employee employee = new Employee(lastName, firstName, id, wage);
                        Employees.Add(employee);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading employees from {fileName}: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }

        public bool AddTimeWorkedToEmployee(int employeeNumber, TimeStamp timeWorked)
        {
            for (int i = 0; i < Employees.Count; i++)
            {
                if (Employees[i].IdNumber == employeeNumber)
                {
                    Employees[i].AddTime(timeWorked);
                    return true;
                }
            }

            return false;
        }

// same here. I think its funny how the comment suggestion knows exactly what is going on. i love it

        public void ProcessTimeWorkedFile(string fileName)
        {
            StreamReader reader = null;

            try
            {
                reader = new StreamReader(fileName);

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (line != null)
                    {
                        string[] parts = line.Split(',');

                        int employeeNumber = int.Parse(parts[0]);
                        TimeStamp timeWorked = TimeStamp.Parse(parts[1]);

                        AddTimeWorkedToEmployee(employeeNumber, timeWorked);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing time worked file: {ex.Message}");
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
        }
        public static List<Employee> SortEmployeeListByEmployeeNumberDesc(List<Employee> employeeList)
        {
            List<Employee> sorted = new List<Employee>(employeeList);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int maxIndex = i;

                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].IdNumber > sorted[maxIndex].IdNumber)
                    {
                        maxIndex = j;
                    }
                }

                Employee temp = sorted[i];
                sorted[i] = sorted[maxIndex];
                sorted[maxIndex] = temp;
            }

            return sorted;
        }

        public static List<Employee> SortEmployeeListByPayDesc(List<Employee> employeeList)
        {
            List<Employee> sorted = new List<Employee>(employeeList);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int maxIndex = i;

                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].Pay > sorted[maxIndex].Pay)
                    {
                        maxIndex = j;
                    }
                }

                Employee temp = sorted[i];
                sorted[i] = sorted[maxIndex];
                sorted[maxIndex] = temp;
            }

            return sorted;
        }

        public static List<Employee> SortEmployeeListByFirstNameDesc(List<Employee> employeeList)
        {
            List<Employee> sorted = new List<Employee>(employeeList);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int maxIndex = i;

                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].FirstName.CompareTo(sorted[maxIndex].FirstName) > 0)
                    {
                        maxIndex = j;
                    }
                }

                Employee temp = sorted[i];
                sorted[i] = sorted[maxIndex];
                sorted[maxIndex] = temp;
            }

            return sorted;
        }

        public static List<Employee> SortEmployeeListByTimeWorkedAsc(List<Employee> employeeList)
        {
            List<Employee> sorted = new List<Employee>(employeeList);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].TimeWorked.ToTotalSeconds() < sorted[minIndex].TimeWorked.ToTotalSeconds())
                    {
                        minIndex = j;
                    }
                }

                Employee temp = sorted[i];
                sorted[i] = sorted[minIndex];
                sorted[minIndex] = temp;
            }

            return sorted;
        }

        //used chatgpt to help with this method. I was having trouble with the formatting and the calculations for total time and pay. I also had to look up how to use a Func delegate to pass in the sorting method. I think it turned out pretty well! (also used the help from the comment suggestion thing its really awesome xd)
        public string GenerateReport(string title, Func<List<Employee>, List<Employee>> sortUsing)
        {
            StringBuilder report = new StringBuilder();

            List<Employee> sortedEmployees = sortUsing(Employees);

            TimeStamp totalTime = new TimeStamp();
            decimal totalPay = 0;

            report.AppendLine(title);
            report.AppendLine();

            report.AppendLine($"{"Emp #",-5} {"Last Name",-19} {"First Name",-15} {"Time Worked",-12} {"Hourly Wage",11} {"Pay",12}");
            report.AppendLine($"{"-----",-5} {"-------------------",-19} {"---------------",-15} {"------------",-12} {"-----------",11} {"------------",12}");

            for (int i = 0; i < sortedEmployees.Count; i++)
            {
                Employee employee = sortedEmployees[i];

                report.AppendLine($"{employee.IdNumber,-5} {employee.LastName,-19} {employee.FirstName,-15} {employee.TimeWorked,-12} {employee.HourlyWage,11:C} {employee.Pay,12:C}");

                totalTime = totalTime.Add(employee.TimeWorked);
                totalPay += employee.Pay;
            }

            report.AppendLine();
            report.AppendLine($"Total Time Worked: {totalTime}");
            report.AppendLine($"Total Pay: {totalPay:C}");

            return report.ToString();
        }

        public void SaveToFile(string fileName, string report)
        {
            StreamWriter writer = null;

            try
            {
                Console.WriteLine($"Saving report to: {fileName}");

                writer = new StreamWriter(fileName);
                writer.Write(report);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                }
            }
        }

        public void PrintToScreen(string report)
        {
            Console.WriteLine(report);
        }
    }
}
