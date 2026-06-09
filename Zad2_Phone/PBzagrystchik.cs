using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace Zad2_Phone
{
    class PBzagrystchik
    {
        //загрузка контакктов из файла
        public static void Load(List<Contact> phoneBook, string fileName)
        {
            if (File.Exists(fileName))
            {
                using (StreamReader sr = new StreamReader(fileName))
                {
                    while (!sr.EndOfStream)
                    {
                        string str = sr.ReadLine();

                        if (str.Contains(';'))
                        {
                            string[] parts = str.Split(';');

                            if (parts.Length == 2)
                            {
                                Contact contact = new Contact();
                                contact.Name = parts[0];
                                contact.Phone = parts[1];
                                phoneBook.Add(contact); //добавляю в список
                            }
                        }
                    }
                }
            }
        }

        //сохранение в файл
        public static void Save(List<Contact> phoneBook, string fileName)
        {
            using (StreamWriter sw = File.CreateText(fileName))
            {
                foreach (var item in phoneBook)
                {
                    sw.WriteLine($"{item.Name};{item.Phone}");
                }
            }
        }
    }

}
