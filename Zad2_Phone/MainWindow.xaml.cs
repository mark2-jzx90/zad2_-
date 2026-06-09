using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Win32;

namespace Zad2_Phone
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        string fileName = "contacts.txt";

        public MainWindow()
        {
            InitializeComponent();
            PBzagrystchik.Load(phoneBook.GetPhoneBook(), fileName);
            FillListBox();
            Status($"Загружено {phoneBook.GetPhoneBook().Count} контактов");
        }

        // Обновление статуса
        private void Status(string message)
        {
            statusText.Text = message;
        }

        // Заполнение списка
        private void FillListBox()
        {
            listBox.Items.Clear();
            foreach (var item in phoneBook.GetPhoneBook())
            {
                listBox.Items.Add($"{item.Name} - {item.Phone}");
            }
        }

        // Добавление контакта
        private void Add(object sender, RoutedEventArgs e)
        {
            // Проверка имени
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введи имя!", "Ошибка брууух", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введи телефон!", "Ошибка брууух", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Добавление
            bool success = phoneBook.AddPhone(txtName.Text, txtPhone.Text);

            if (success)
            {
                FillListBox();
                Status($"Добавлен: {txtName.Text}");
                txtName.Clear();
                txtPhone.Clear();
            }
            else
            {
                MessageBox.Show("Контакт с таким номером уже существует!", "Ошибка лол!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Показать все
        private void ShowAll(object sender, RoutedEventArgs e)
        {
            FillListBox();
            Status($"Показано {phoneBook.GetPhoneBook().Count} контактов");
        }

        // Поиск
        private void Poisk(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введи имя для поиска!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var results = phoneBook.poiskContactName(txtName.Text);

            if (results.Count == 0)
            {
                MessageBox.Show("Контакты не найдены!", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                listBox.Items.Clear();
                foreach (var item in results)
                {
                    listBox.Items.Add($"{item.Name} - {item.Phone}");
                }
                Status($"Найдено {results.Count} контактов");
            }
        }

        // Удаление по индексу
        private void Delete(object sender, RoutedEventArgs e)
        {
            if (listBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выбери контакт в списке!", "Ошибка лол", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selected = listBox.SelectedItem.ToString();
            string name = selected.Split('-')[0].Trim();

            phoneBook.DeleteContactindex(listBox.SelectedIndex);
            FillListBox();
            Status($"Удалён контакт: {name}");
        }

        // Удаление по объекту
        private void DeleteItem(object sender, RoutedEventArgs e)
        {
            if (listBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери контакт в списке!", "Ошибка лооол", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selected = listBox.SelectedItem.ToString();
            string[] parts = selected.Split('-');
            string name = parts[0].Trim();
            string phone = parts[1].Trim();

            Contact contact = new Contact { Name = name, Phone = phone };
            phoneBook.DeleteContact(contact);
            FillListBox();
            Status($"Удалён контакт: {name}");
        }

        // Сохранение в файл
        private void File_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFileName.Text))
            {
                MessageBox.Show("Введи имя файла!", "Ошибка брух", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PBzagrystchik.Save(phoneBook.GetPhoneBook(), txtFileName.Text);
            Status($"Сохранено {phoneBook.GetPhoneBook().Count} контактов в {txtFileName.Text}");
            MessageBox.Show("Сохранение выполнено!", "Успешный успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void loadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV файлы|*.csv|Текстовые файлы|*.txt|Все файлы|*.*";
            ofd.DefaultExt = ".csv";

            if (ofd.ShowDialog() == true)
            {
                var book = new phoneBook();

                PBzagrystchik.Load(phoneBook.GetPhoneBook(), ofd.FileName);

                FillListBox();
                txtFileName.Text = ofd.FileName;
                MessageBox.Show("Успешно");
            }
        }

        // Выход
        private void Vixod(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Сохранить изменения?", "Выход",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                File_Click(sender, e);
                Close();
            }
            else if (result == MessageBoxResult.No)
            {
                Close();
            }
        }
    }
}
