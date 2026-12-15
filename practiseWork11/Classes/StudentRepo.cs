using System;
using System.Collections.Generic;
using System.Linq;

namespace practiseWork11.Classes
{
    public class StudentRepo
    {
        private readonly List<string> _students = new List<string>();

        public StudentRepo()
        {
            _students.Add("Петров Иван Олегович");
            _students.Add("Алексеева Анна Игоревна");
            _students.Add("Смирнов Павел Андреевич");
            _students.Add("Волкова Мария Денисовна");
            _students.Add("Орлов Олег Антонович");
        }

        public int Count => _students.Count;

        public bool AddName(string fio)
        {
            if (string.IsNullOrWhiteSpace(fio)) return false;
            fio = fio.Trim();
            if (_students.Contains(fio, StringComparer.CurrentCultureIgnoreCase)) return false;
            _students.Add(fio);
            return true;
        }

        public void RemoveName(string fio)
        {
            _students.Remove(fio);
        }

        public void Clear()
        {
            _students.Clear();
        }

        public List<string> GetNames()
        {
            return _students.ToList();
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
