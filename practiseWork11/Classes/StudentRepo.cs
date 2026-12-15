using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Documents;


namespace practiseWork11.Classes
{
    public class StudentRepo
    {
        private List<string> _students = new List<string>();
        public StudentRepo(List<string> students)
        {
            _students = students;
        }
        public void AddName(string FIO)
        {
            _students.Add(FIO);
        }
        public void RemoveName(string FIO)
        {
            _students.Remove(FIO);
        }
        public void Clear(List<string> Students)
        {
            _students.Clear();
        }
        public void GetNames(ListBox listBox)
        {
            for (int i = 0; i < _students.Count; i++)
            {
                listBox.Items.Add(_students[i]);
            }

        }
        public void Count(TextBlock printResult)
        {

            printResult.Text = $"{_students.Count()}";
        }

        public string PrintNames()
        {
            return PrintNames(",");
        }

        public string PrintNames(string separator)
        {
            return PrintNames(separator, false, false);
        }

        public string PrintNames(char separator)
        {
            return PrintNames(separator.ToString());
        }

        public string PrintNames(string separator, bool sort)
        {
            return PrintNames(separator, sort, false);
        }

        public string PrintNames(string separator, bool sort, bool reverse)
        {
            var names = _students.Select(name => name.Trim()).ToList();
            if (sort) names.Sort();
            if (reverse) names.Reverse();

            if (string.IsNullOrEmpty(separator)) separator = ",";
            return string.Join(separator, names);
        }

        public string PrintNames(string separator, int maxCount)
        {
            if (string.IsNullOrEmpty(separator)) separator = ",";
            var names = _students.Take(maxCount).Select(name => name.Trim());
            return string.Join(separator, names);
        }
    }
}
