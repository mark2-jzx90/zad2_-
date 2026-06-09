using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad2_Phone
{
    class phoneBook
    {
        //статический список для хранения всех контактов
        static List<Contact> phoneBookList = new List<Contact>();

        //получить все контакты
        static public List<Contact> GetPhoneBook()
        {
            return phoneBookList;
        }

        //Добавить контакт (1 перегрузка  через объект)
        static public bool AddPhone(Contact contact)
        {
            //проверка на дубликат по номеру телефона (LINQ)
            var items = phoneBookList.Where(p => p.Phone == contact.Phone);
            if (items.Count() == 0)
            {
                phoneBookList.Add(contact);
                return true;
            }
            return false;
        }

        //Добавить контакт (2 перегрузка через имя  и телефон)
        static public bool AddPhone(string name, string phone)
        {
            Contact contact = new Contact();
            contact.Name = name;
            contact.Phone = phone;
            return AddPhone(contact);
        }

        //поиск по имени linq
        static public List<Contact> poiskContactName(string name)
        {
            //если имя пустое то возвращаем пустой список
            if (string.IsNullOrWhiteSpace(name))
                return new List<Contact>();

            //поиск с игнорированием регистра (LINQ)
            return phoneBookList.Where(p => p.Name.ToLower() == name.ToLower()).ToList();
        }
       

        //удаление по индексу (перегрузка 3)
        static public void DeleteContactindex(int index)
        {
            //проверка что индекс в допустимом диапазоне
            if (index >= 0 && index < phoneBookList.Count)
            {
                phoneBookList.RemoveAt(index);
            }
        }

        //удаление по объекту (перегрузка 4)
        static public void DeleteContact(Contact contact)
        {
            //удаление все совпадения (LINQ)
            phoneBookList.RemoveAll(c => c.Name == contact.Name && c.Phone == contact.Phone);
        }
    }
}

