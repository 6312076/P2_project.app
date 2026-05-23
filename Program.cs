namespace P2_project.app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Payroll payroll = new Payroll();

            string name = "David Coulombe";
            string id = "6312076";
            string date = DateTime.Now.ToShortDateString();

            
            payroll.LoadEmployeesFromFile("C:\\Users\\dvdco\\source\\repos\\P2_project.app\\LargeEmployees.csv");
            payroll.ProcessTimeWorkedFile("C:\\Users\\dvdco\\source\\repos\\P2_project.app\\LargeEmployeesHours.csv");

            RunReport(payroll,
                $"Report [Large]: Sort Employee List By Employee Number Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByEmployeeNumberDesc,
                "LargeEmployeeNumberDescendingOrder.txt");

            RunReport(payroll,
                $"Report [Large]: Sort Employee List By First Name Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByFirstNameDesc,
                "LargeFirstNameDescendingOrder.txt");

            RunReport(payroll,
                $"Report [Large]: Sort Employee List By TimeWorked Ascending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByTimeWorkedAsc,
                "LargeTimeOrder.txt");

            RunReport(payroll,
                $"Report [Large]: Sort Employee List By Pay Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByPayDesc,
                "LargePayDescendingOrder.txt");

            
            payroll.LoadEmployeesFromFile("C:\\Users\\dvdco\\source\\repos\\P2_project.app\\employees.csv");
            //Console.WriteLine($"Employees loaded: {payroll.Employees.Count}"); i used this to verify that the employees were being loaded correctly,. but I left it commented out to avoid cluttering the output. ps: i love the comment suggestions lol
            payroll.ProcessTimeWorkedFile("C:\\Users\\dvdco\\source\\repos\\P2_project.app\\employeesHours.csv");

            RunReport(payroll,
                $"Report: Sort Employee List By Employee Number Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByEmployeeNumberDesc,
                "EmployeeNumberDescendingOrder.txt");

            RunReport(payroll,
                $"Report: Sort Employee List By First Name Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByFirstNameDesc,
                "FirstNameDescendingOrder.txt");

            RunReport(payroll,
                $"Report: Sort Employee List By TimeWorked Ascending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByTimeWorkedAsc,
                "TimeOrder.txt");

            RunReport(payroll,
                $"Report: Sort Employee List By Pay Descending\nCreated by {name} ({id}) on {date}",
                Payroll.SortEmployeeListByPayDesc,
                "PayDescendingOrder.txt");
        }

        public static void RunReport(
            Payroll payroll,
            string header,
            Func<List<Employee>, List<Employee>> sortMethod,
            string fileName)
        {
            string report = payroll.GenerateReport(header, sortMethod);
            payroll.PrintToScreen(report);
            payroll.SaveToFile(fileName, report);
        }
    }
}
