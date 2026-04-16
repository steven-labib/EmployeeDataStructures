using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures
{
    public class Employee : IComparable<Employee>
    {
        private static int _counter = 0;

        public int ID { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        public string DepartementName { get; set; }
        public string Name { get; set; }

        public Employee(int age, double salary, string departementName, string name)
        {
            ID = ++_counter;
            Age = age;
            Salary = salary;
            DepartementName = departementName;
            Name = name;
        }


        public int CompareTo(Employee? obj)
        {
            if (obj == null)
                return 1;
            return this.ID.CompareTo(obj.ID);
        }


        public override bool Equals(object? obj)
        {
            if (obj is Employee emp)
            {
                return (this.ID == emp.ID) &&
                       (this.Name == emp.Name) &&
                       (this.DepartementName == emp.DepartementName);
            }
            else
            {
                return false;
            }
        }


        // Must override GetHashCode when overriding Equals
        public override int GetHashCode()
        {
            return HashCode.Combine(ID, Name, DepartementName);
        }


        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, Age: {Age}, Salary: {Salary}, Departement Name: {DepartementName}";
        }
    }
}
