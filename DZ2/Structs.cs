using System;

namespace Drink_and_Studens
{
    // Структура напитка
    public struct Drink
    {
        public string Name;
        public double AlcoholPercent;
    }

    // Структура студента
    public struct Student
    {
        public string LastName;
        public string FirstName;
        public int Id;
        public DateTime BirthDate;
        public char AlcoholCategory;
        public double DrinkVolume;
        public Drink StudentDrink;
    }
}
