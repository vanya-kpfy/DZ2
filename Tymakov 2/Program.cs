using Strucks2;
using System;

namespace Tymakov_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 3.1
            Console.WriteLine("Задание 3.1:");
            Console.WriteLine("(создать перечислимый тип данных - счет(текущий и сберегательный))" + "\n");

            // создать переменную типа перечисления, присвоить ей значение и вывести эти значения
            AccountType firstAccount = AccountType.CurrentAccount;
            AccountType secondAccount = AccountType.SavingsAccount;

            Console.WriteLine($"currentAccount = {(int)firstAccount} \nsavingsAccount = {(int)secondAccount}" + "\n");


            //ZADANIE 3.2
            Console.WriteLine("Задание 3.2:");
            Console.WriteLine("(создать структуру данных, которая хранит информацию о банковском счете)" + "\n");

            // Создаем переменную типа BankAccount
            BankAccount account;

            // Заполняем структуру значениями
            account.Number = "40817810659910004321";
            account.Type = "Текущий";
            account.Balance = 1500430.75m;

            // Печатаем результат
            Console.WriteLine("Информация о банковском счете:");
            Console.WriteLine($"Номер счета: {account.Number}");
            Console.WriteLine($"Тип счета: {account.Type}");
            Console.WriteLine($"Баланс: {account.Balance} руб." + "\n");


            //DOMASHEE ZADANIE 3.1
            Console.WriteLine("Домашнее задание 3.1:");
            Console.WriteLine("(создать структуру работник)" + "\n");

            // Заполнить структуру данными
            Employee employee1 = new Employee();
            employee1.Name = "Student1";
            employee1.University = University.КГУ;

            Employee employee2 = new Employee();
            employee2.Name = "Student2";
            employee2.University = University.КАИ;

            Employee employee3 = new Employee();
            employee3.Name = "Student3";
            employee3.University = University.КХТИ;

            // Распечатать
            Console.WriteLine("Список работников:");
            Console.WriteLine("Имя: " + employee1.Name + ", ВУЗ: " + employee1.University);
            Console.WriteLine("Имя: " + employee2.Name + ", ВУЗ: " + employee2.University);
            Console.WriteLine("Имя: " + employee3.Name + ", ВУЗ: " + employee3.University);
        }
    }
}
