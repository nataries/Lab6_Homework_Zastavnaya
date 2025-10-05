//static double Add(double a, double b) => a + b;
//static double Sub(double a, double b) => a - b;
//static double Multi(double a, double b) => a * b;
//static double Div(double a, double b) {
//    if (b == 0) {
//        throw new DivideByZeroException("Деление на ноль невозможно");
//    }
//    return a / b;
//}
//static double Exp(double a, double b)
//{
//    double result = 1;
//    while (b > 0)
//    {
//        result *= a;
//        b--;
//    }
//    return result;
//}



//    while (true)
//    {
//        try
//        {
//            Console.WriteLine("Добро пожаловать в калькулятор!");
//            Console.Write("Напишите exit для выхода или ENTER, если хотите продолжить: ");
//            string word = Console.ReadLine().ToLower();
//            if (word == "exit")
//            {
//                break;
//            }
//            Console.WriteLine("Введите первое число: ");
//            double num1 = double.Parse(Console.ReadLine());

//            Console.WriteLine("Введите второе число: ");
//            double num2 = double.Parse(Console.ReadLine());

//            Console.WriteLine("Введите знак операции (+, -, *, /, ^): ");
//            string? input = Console.ReadLine();
//            double result = 0.0;
//            bool oper = true;
//            switch (input)
//            {
//                case "+": result = Add(num1, num2); break;
//                case "-": result = Sub(num1, num2); break;
//                case "*": result = Multi(num1, num2); break;
//                case "/": result = Div(num1, num2); break;
//                case "^": result = Exp(num1, num2); break;
//                default: Console.WriteLine("Недопустимый оператор");
//                    oper = false;
//                    break;
//            }
//            Console.WriteLine(result);
//        }
//        catch (FormatException ex)
//        {
//            Console.WriteLine($"Ошибка ввода: {ex.Message}");
//        }
//        catch (DivideByZeroException ex) {
//            Console.WriteLine($"Делить на ноль нельзя: {ex.Message}");
//        }
//        finally
//        {
//        Console.WriteLine();
//        }
//    }
//    Console.WriteLine("Работа калькулятора завершена");


//while (true) {
//    try
//    {
//        Console.WriteLine("Введите делимое: ");
//        int num1 = int.Parse(Console.ReadLine());
//        int num2;
//        while (true)
//        {
//            try
//            {
//                Console.WriteLine("Введите делитель: ");
//                num2 = int.Parse(Console.ReadLine());
//                int result = num1 / num2;
//                Console.WriteLine($"{num1 / num2}"); break;
//            }
//            catch (DivideByZeroException ex)
//            {
//                Console.WriteLine("На ноль делить нельзя, введите другой делитель");
//            }
//        }
//    }
//    catch(FormatException) {
//        Console.WriteLine("Ошибка ввода, попробуйте еще раз");
//    }
//}

//while (true) {
//    try
//    {
//        Console.WriteLine("Введите целое число: ");
//        int num = int.Parse(Console.ReadLine());
//        Console.WriteLine($"Вы ввели число {num}"); break;
//    }
//    catch(FormatException) {
//        Console.WriteLine("Недопустимый формат! Введите число");
//    }
//}

try
{
    Console.WriteLine("Введите первое число: ");
    double number1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double number2 = double.Parse(Console.ReadLine());
    Console.WriteLine("Введите операцию (+, -, *, /): ");
    string? operation = Console.ReadLine();
    double result = 0;
    switch (operation)
    {
        case "+":
            result = number1 + number2; //ошибка была в том, что результат присваивался несуществующей переменной res. Исправлено, теперь добавляется в существующую переменную result
            break;
        case "-":
            result = number1 - number2;
            break;
        case "*":
            result = number1 * number2;
            break;
        case "/":
            if (number2 == 0) {
                throw new DivideByZeroException("Делить на ноль нелья"); } //отсутствовала проверка деления на ноль. Добавлено условие с проверкой и запрет деления на 0
            result = number1 / number2;
            break;
        default:
            Console.WriteLine("Неизвестная операция"); break;
    }
}
catch (FormatException ex) //была ошибка обработки формата в блоке catch - пропущено ex, однако в выводе это является ключевым. Был добавлен нужный параметр в скобках
{
    Console.WriteLine($"{ex.Message}");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"{ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"{ex.Message}");
}
finally
{
    Console.WriteLine("Работа калькулятора завершена");
}
