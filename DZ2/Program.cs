using Drink_and_Studens;
using System;
using System.Text;

namespace DZ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 1
            Console.WriteLine("Задание 1:"); ;
            Console.WriteLine("Тип данных – максимальное значение – минимальное значение");
            // Будем использовать MaxValue и MinValue для получения граничных значений
            // Целочисленные типы данных
            Console.WriteLine($"sbyte  – {sbyte.MaxValue} – {sbyte.MinValue}");
            Console.WriteLine($"byte   – {byte.MaxValue} – {byte.MinValue}");
            Console.WriteLine($"short  – {short.MaxValue} – {short.MinValue}");
            Console.WriteLine($"ushort – {ushort.MaxValue} – {ushort.MinValue}");
            Console.WriteLine($"int    – {int.MaxValue} – {int.MinValue}");
            Console.WriteLine($"uint   – {uint.MaxValue} – {uint.MinValue}");
            Console.WriteLine($"long   – {long.MaxValue} – {long.MinValue}");
            Console.WriteLine($"ulong  – {ulong.MaxValue} – {ulong.MinValue}");

            // Вещественные типы данных (типы с плавающей точкой)
            Console.WriteLine($"float  – {float.MaxValue} – {float.MinValue}");
            Console.WriteLine($"double – {double.MaxValue} – {double.MinValue}");
            Console.WriteLine($"decimal – {decimal.MaxValue} – {decimal.MinValue}");

            // Логический тип данных
            Console.WriteLine($"bool   – {bool.TrueString} – {bool.FalseString}");
            //bool.TrueString возвращает строку "True"
            //bool.FalseString возвращает строку "False"
            //Для типа bool используются строковые представления

            // Символьный тип данных
            Console.WriteLine($"char   – {(int)char.MaxValue} – {(int)char.MinValue}" + "\n");
            //Для типа char выполняется приведение к int для отображения числовых значений


            //ZADANIE 2
            Console.WriteLine("Задание 2:");
            Console.WriteLine("(Нужно введенные данные пользователя распечатать в правильном формате)" + "\n");
            Console.WriteLine("Ввод данных пользователя:");

            // Ввод данных от пользователя
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.Write("Введите какое сегодня число: ");
            int dayToday = int.Parse(Console.ReadLine());
            Console.Write("Введите какой сегодня месяц: ");
            int monethToday = int.Parse(Console.ReadLine());
            Console.Write("Введите какой сейчас год: ");
            int yearToday = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш день рождения: ");
            int day = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш месяц рождения: ");
            int moneth = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш год рождения: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш PIN-код: ");
            string pin = Console.ReadLine();

            // Расчет возвраста пользователя
            int age = 0;
            int promegytochoe = yearToday - year;
            if (moneth < monethToday)
            {
                age = promegytochoe;
            }
            else
            {
                if (day >= dayToday)
                {
                    age = promegytochoe;
                }
                else
                {
                    age = promegytochoe - 1;
                }

            }

            // Альтернативный вариант вывода
            Console.WriteLine("\t" + "Данные о пользователе: ");
            Console.WriteLine("\t" + $"-> Имя:     {name}");
            Console.WriteLine("\t" + $"-> Город:   {city}");
            Console.WriteLine("\t" + $"-> Возраст: {age} ");
            Console.WriteLine("\t" + $"-> PIN-код: {pin}" + "\n");

            //ZADANIE 3
            Console.WriteLine("Задание 3:");
            Console.WriteLine("(Нужно преобразовать строчные буквы на заглавные и наоборот)");
            Console.WriteLine("Введите любую строку из букв (слово, словосочетание, текст):" + "\n");
            string input = Console.ReadLine();
            StringBuilder sb = new StringBuilder(); // Создание объекта для эффективного построения строки
            // StringBuilder - эффективное построение строки
            foreach (char c in input) // Перебор каждого символа в введенной строке
            {
                if (char.IsLower(c)) // Проверка: является ли символ строчной буквой?
                                     // IsLower() - проверка на строчную букву
                    sb.Append(char.ToUpper(c)); // Если ДА: преобразуем в заглавную и добавляем
                                                // ToUpper() - преобразование в заглавную букву
                else if (char.IsUpper(c)) // Проверка: является ли символ заглавной буквой?
                                          // IsUpper() - проверка на заглавную букву
                    sb.Append(char.ToLower(c)); // Если ДА: преобразуем в строчную и добавляем
                                                // ToLower() - преобразование в строчную букву
                else
                    sb.Append(c); // Если НЕТ (цифры, пробелы, знаки препинания): оставляем как есть
            }
            string result = sb.ToString(); // Преобразуем StringBuilder обратно в строку
            // StringBuilder.Append() - добавление символа в результат
            // StringBuilder.ToString() - преобразование в строку
            Console.WriteLine("Преобразованная строка:");
            Console.WriteLine(result + "\n"); // Выведет ответ

            //ZADANIE 4
            Console.WriteLine("Задание 4:");
            Console.WriteLine("(Необходимо найти количество вхождений)" + "\n");

            Console.WriteLine("Введите строку:");
            string stroka = Console.ReadLine() ?? "";
            // ?? "" - оператор null-объединения: если ReadLine() вернет null, то присвоится пустая строка

            Console.WriteLine("Введите подстроку для поиска:");
            string podstroka = Console.ReadLine() ?? "";

            int count = 0; // Инициализируем счетчик найденных вхождений
            int index = 0; // Инициализируем переменную для отслеживания текущей позиции поиска в строке

            // Начинаем цикл поиска всех вхождений подстроки
            while ((index = stroka.IndexOf(podstroka, index, StringComparison.Ordinal)) != -1)
            //StringComparison.Ordinal: Бинарное сравнение: Сравнивает коды символов напрямую
            {
                count++; // Увеличиваем счетчик найденных вхождений на 1
                // Перемещаем позицию поиска за пределы только что найденной подстроки
                // чтобы избежать повторного нахождения того же вхождения
                index += podstroka.Length; //+= — это сокращенная запись для операции сложения с присваиванием. 
                //Length - возврат количества знаков в текущей строке
            }
            Console.WriteLine($"\nКоличество вхождений подстроки '{podstroka}': {count}" + "\n");

            //ZADANIE 5
            Console.WriteLine("Задание 5:");
            Console.WriteLine("(Найти количество бутылок, которые нужно купить, чтобы экономия покрыла стоимость отпуска)" + "\n");

            Console.Write("Введите стандартную цену одной бутылки виски: " + "\n");
            double normPrice = int.Parse(Console.ReadLine());
            Console.Write("Введите скидку в Duty Free: " + "\n");
            double salePrice = int.Parse(Console.ReadLine());
            Console.Write("Введите стоимость отпуска: " + "\n");
            double holidayPrice = int.Parse(Console.ReadLine());

            double ekonomya = normPrice * (salePrice / 100);
            Console.WriteLine(holidayPrice / ekonomya + "\n");


            //ZADANIE 6
            Console.WriteLine("Задание 6:");
            Console.WriteLine("(Задача про структуры напитков и людей, которые употребляют эти напитки)" + "\n");

            // Создаем напитки
            Drink water = new Drink();
            water.Name = "Вода";
            water.AlcoholPercent = 0;

            Drink beer = new Drink();
            beer.Name = "Пиво";
            beer.AlcoholPercent = 5;

            Drink wine = new Drink();
            wine.Name = "Вино";
            wine.AlcoholPercent = 12;

            Drink vodka = new Drink();
            vodka.Name = "Водка";
            vodka.AlcoholPercent = 40;

            Drink juice = new Drink();
            juice.Name = "Сок";
            juice.AlcoholPercent = 0;

            // Создаем массив из 5 студентов
            Student[] students = new Student[5];

            // Заполняем массив студентов
            students[0] = new Student();
            students[0].LastName = "Студент";
            students[0].FirstName = "1";
            students[0].Id = 1;
            students[0].BirthDate = new DateTime(2000, 5, 15);
            students[0].AlcoholCategory = 'a';
            students[0].DrinkVolume = 2500;
            students[0].StudentDrink = vodka;

            students[1] = new Student();
            students[1].LastName = "Студент";
            students[1].FirstName = "2";
            students[1].Id = 2;
            students[1].BirthDate = new DateTime(2001, 8, 22);
            students[1].AlcoholCategory = 'b';
            students[1].DrinkVolume = 1500;
            students[1].StudentDrink = beer;

            students[2] = new Student();
            students[2].LastName = "Студент";
            students[2].FirstName = "3";
            students[2].Id = 3;
            students[2].BirthDate = new DateTime(1999, 12, 5);
            students[2].AlcoholCategory = 'c';
            students[2].DrinkVolume = 500;
            students[2].StudentDrink = wine;

            students[3] = new Student();
            students[3].LastName = "Студент";
            students[3].FirstName = "4";
            students[3].Id = 4;
            students[3].BirthDate = new DateTime(2002, 3, 30);
            students[3].AlcoholCategory = 'd';
            students[3].DrinkVolume = 2000;
            students[3].StudentDrink = water;

            students[4] = new Student();
            students[4].LastName = "Студент";
            students[4].FirstName = "5";
            students[4].Id = 5;
            students[4].BirthDate = new DateTime(2000, 7, 10);
            students[4].AlcoholCategory = 'b';
            students[4].DrinkVolume = 1000;
            students[4].StudentDrink = juice;

            // Расчет общих объемов
            double totalVolume = 0;
            double totalAlcohol = 0;

            for (int i = 0; i < students.Length; i++)
            {
                totalVolume += students[i].DrinkVolume;
                totalAlcohol += students[i].DrinkVolume * (students[i].StudentDrink.AlcoholPercent / 100);
            }

            // Вывод результатов
            Console.WriteLine("ОБЩАЯ СТАТИСТИКА:");
            Console.WriteLine("Всего выпито жидкости: " + totalVolume + " мл");
            Console.WriteLine("Всего выпито алкоголя: " + totalAlcohol.ToString("0.0") + " мл");
            Console.WriteLine();

            Console.WriteLine("СТАТИСТИКА СТУДЕНТОВ:");
            Console.WriteLine("Фамилия\t\tОбъем(мл)\t% жидкости\t% алкоголя");

            for (int i = 0; i < students.Length; i++)
            {
                Student s = students[i];
                double studentAlcohol = s.DrinkVolume * (s.StudentDrink.AlcoholPercent / 100);
                double percentVolume = (s.DrinkVolume / totalVolume) * 100;
                double percentAlcohol = totalAlcohol > 0 ? (studentAlcohol / totalAlcohol) * 100 : 0;

                string category = "";
                if (s.AlcoholCategory == 'a') category = "алкоголик";
                else if (s.AlcoholCategory == 'b') category = "любитель";
                else if (s.AlcoholCategory == 'c') category = "по праздникам";
                else if (s.AlcoholCategory == 'd') category = "не пьет";

                Console.WriteLine(s.LastName + "\t\t" +
                                s.DrinkVolume + "\t\t" +
                                percentVolume.ToString("0.0") + "%\t\t" +
                                percentAlcohol.ToString("0.0") + "%");
                Console.WriteLine("  (" + s.FirstName + ", " + category + ", " + s.StudentDrink.Name + ")");
            }

            Console.ReadLine();
        }
    }
}
