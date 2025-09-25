namespace Strucks2
{
    // Задание 3.1
    enum AccountType
    {
        CurrentAccount = 403,    // текущий счет
        SavingsAccount = 316   // сберегательный счет
    }

    // Задание 3.2

    // Структура данных для банковского счета
    struct BankAccount
    {
        public string Number;     // номер счета
        public string Type;       // тип счета
        public decimal Balance;   // баланс
    }

    // Домашнее задание 3.1
    // Создать перечислимый тип ВУЗ{КГУ, КАИ, КХТИ}
    enum University
    {
        КГУ,
        КАИ,
        КХТИ
    }

    // Создать структуру работник с двумя полями: имя, ВУЗ
    struct Employee
    {
        public string Name;
        public University University;
    }
}
