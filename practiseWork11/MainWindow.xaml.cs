using System.Windows;
using System.Windows.Controls;
using practiseWork11.Classes;

namespace practiseWork11
{
    public partial class MainWindow : Window
    {
        private readonly StudentRepo students = new StudentRepo();

        public MainWindow()
        {
            InitializeComponent();
            UpdateList();
        }

        private void UpdateList()
        {
            listBox.ItemsSource = students.GetNames();
            studentCount.Text = "Студентов: " + students.Count;
            methodName.Text = "";
            printResult.Text = students.Count == 0 ? "Список студентов пуст" : "";
        }

        private void addClick(object sender, RoutedEventArgs e)
        {
            if (!students.AddName(FIO.Text))
            {
                MessageBox.Show(string.IsNullOrWhiteSpace(FIO.Text)
                    ? "Введите ФИО" : "Такой студент уже есть в списке");
                return;
            }
            FIO.Clear();
            UpdateList();
        }

        private void clearList_Click(object sender, RoutedEventArgs e)
        {
            students.Clear();
            maxCount.Clear();
            comboBox.SelectedIndex = 0;
            razdelitel.Clear();
            UpdateList();
        }

        private void clearStudentButton(object sender, RoutedEventArgs e)
        {
            if (listBox.SelectedItem is string fio)
            {
                students.RemoveName(fio);
                UpdateList();
            }
            else MessageBox.Show("Выберите студента в списке");
        }

        private void printList_Click(object sender, RoutedEventArgs e)
        {
            methodName.Text = "";
            if (students.Count == 0)
            {
                printResult.Text = "Список студентов пуст";
                return;
            }

            string separator = razdelitel.Text;
            bool sort = sortOnFIO.IsChecked == true;
            bool backwards = reverse.IsChecked == true;
            string parameters;

            if (!string.IsNullOrWhiteSpace(maxCount.Text))
            {
                if (!int.TryParse(maxCount.Text, out int limit) || limit <= 0)
                {
                    printResult.Text = "Введите целое число больше нуля";
                    return;
                }
                printResult.Text = students.PrintNames(separator, limit);
                parameters = "string separator, int maxCount";
            }
            else if (backwards)
            {
                printResult.Text = students.PrintNames(separator, sort, true);
                parameters = "string separator, bool sort, bool reverse";
            }
            else if (sort)
            {
                printResult.Text = students.PrintNames(separator, true);
                parameters = "string separator, bool sort";
            }
            else
            {
                printResult.Text = students.PrintNames(separator);
                parameters = "string separator";
            }
            methodName.Text = "Вызван метод PrintNames(" + parameters + ")";
        }

        private void comboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBox.SelectedItem is ComboBoxItem item)
                razdelitel.Text = item.Tag as string ?? "";
        }
    }
}
