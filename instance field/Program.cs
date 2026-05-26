using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace instance_field
{
    class employee
    {
        int eid;
        string ename;
        double esal;
        static string company;
        public employee(int eid, string ename, double esal)
        {
            this.eid = eid;
            this.ename = ename;
            this.esal = esal;
        }
        static employee()
        {
            company = "Microsoft";
        }
        public void employeedisplay()
        {
            Console.WriteLine("Employee id: " + this.eid);
            Console.WriteLine("Employee name: " + this.ename);
            Console.WriteLine("Employee salary: " + this.esal);
        }
        public static void companydisplay()
        {
            Console.WriteLine("Company name: " + company);

        }
        internal class Program
        {
            static void Main(string[] args)
            {
                employee obj = new employee(101, "John", 50000);
                obj.employeedisplay();
                employee eobj = new employee(102, "Smith", 60000);
                eobj.employeedisplay();
                employee e = new employee(103, "manu", 50000);
                e.employeedisplay();
                employee.companydisplay();
            }
        }
    }
}