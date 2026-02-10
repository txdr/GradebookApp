using System;
using System.Collections.Generic;
using System.Text;

namespace GradebookApp
{
    public class Gradebook
    {

        private readonly List<double> grades = new();

        public void AddGrade(double grade)
        {
            if (grade < 0 || grade > 100)
                throw new ArgumentOutOfRangeException(nameof(grade), "Grades must be numbers withtin 0-100.");

            grades.Add(grade);
        }

        public void AddGrade(IEnumerable<double> grades)
        {
            foreach (double grade in grades)
                AddGrade(grade);
        }

        public double GetAverage()
        {
            return grades.Average();
        }

        public double GetLowest()
        {
            return grades.Min();
        }

        public double GetHigest()
        {
            return grades.Max();
        }

        public int GetCount()
        {
            return grades.Count();
        }

        public void Clear()
        {
            grades.Clear();
        }

    }
}
