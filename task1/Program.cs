using System;

abstract class SupportHandler
{
    protected SupportHandler? nextHandler;

    public void SetNext(SupportHandler next)
    {
        nextHandler = next;
    }

    public abstract bool Handle(int choice);
}

class AccountSupportHandler : SupportHandler
{
    public override bool Handle(int choice)
    {
        if (choice == 1)
        {
            Console.WriteLine("\nВас направлено до підтримки акаунта.");
            Console.WriteLine("Допомога: відновлення пароля, зміна пошти, проблеми входу.");
            return true;
        }

        return nextHandler != null && nextHandler.Handle(choice);
    }
}

class TechnicalSupportHandler : SupportHandler
{
    public override bool Handle(int choice)
    {
        if (choice == 2)
        {
            Console.WriteLine("\nВас направлено до технічної підтримки.");
            Console.WriteLine("Допомога: помилки програми, баги, проблеми з роботою сервісу.");
            return true;
        }

        return nextHandler != null && nextHandler.Handle(choice);
    }
}

class PaymentSupportHandler : SupportHandler
{
    public override bool Handle(int choice)
    {
        if (choice == 3)
        {
            Console.WriteLine("\nВас направлено до фінансової підтримки.");
            Console.WriteLine("Допомога: оплата, підписка, повернення коштів.");
            return true;
        }

        return nextHandler != null && nextHandler.Handle(choice);
    }
}

class OperatorSupportHandler : SupportHandler
{
    public override bool Handle(int choice)
    {
        if (choice == 4)
        {
            Console.WriteLine("\nВас буде з'єднано з оператором.");
            Console.WriteLine("Будь ласка, очікуйте відповідь спеціаліста.");
            return true;
        }

        return false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        SupportHandler accountSupport = new AccountSupportHandler();
        SupportHandler technicalSupport = new TechnicalSupportHandler();
        SupportHandler paymentSupport = new PaymentSupportHandler();
        SupportHandler operatorSupport = new OperatorSupportHandler();

        accountSupport.SetNext(technicalSupport);
        technicalSupport.SetNext(paymentSupport);
        paymentSupport.SetNext(operatorSupport);

        bool isHandled = false;

        while (!isHandled)
        {
            Console.WriteLine("=== Система підтримки користувачів ===");
            Console.WriteLine("1 - Проблеми з акаунтом");
            Console.WriteLine("2 - Технічна проблема");
            Console.WriteLine("3 - Питання оплати");
            Console.WriteLine("4 - З'єднання з оператором");
            Console.Write("Ваш вибір: ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("\nНекоректний ввід. Спробуйте ще раз.\n");
                continue;
            }

            isHandled = accountSupport.Handle(choice);

            if (!isHandled)
            {
                Console.WriteLine("\nВідповідний рівень підтримки не знайдено. Меню повторюється.\n");
            }
        }

        Console.WriteLine("\nЗвернення успішно оброблено.");
    }
}