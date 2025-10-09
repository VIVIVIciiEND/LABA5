//[модификаторы] тип_возвращаемого_значения
//название_метода([параметры])
//{
//    //тело метода
//}
//void SayHello()
//{
//    Console.WriteLine("Helllo");
//}
//void SayHello() => Console.WriteLine("Hello");
//SayHello();
//=====================================================
void Game() 
{
    string Mygame = "valorant";
    Console.WriteLine(Mygame);
}
Game();
//=====================================================
//Console.Write("введите свое имя: ");
//string?  name = Console.ReadLine();
//Console.Write("введите ваш язык ( русский , немецкий , английский ) : ");
//string language = Console.ReadLine()!.ToLower();
//void SayHelloRu() => Console.WriteLine($"привет {name}");
//void SayHelloEn () => Console.WriteLine($"Hello {name}");
//void SayHelloDe () => Console.WriteLine($"Guten Tag {name}");
//switch (language)
//{
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("язык не найден"); ;break;
//}
//=======================================================
//void Print(string message) {  Console.WriteLine(message); }
//Print(message: "hello");
//Console.WriteLine("как тебя зовут ?");
//Console.Write("введите свое имя");
//string? name = Console.ReadLine();
//Print(message: $"твое имя :{name}");

//void sum(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine($"{x}+{y}= {result}");
//}
//sum(10, 20);
//Console.Write("введите x");
//int x = Convert.ToInt32(Console.ReadLine());
//Console.Write("введите y");
//int y = Convert.ToInt32(Console.ReadLine());
//sum(x, y);
//=========================================================
void PrintPerson(string personName, int age)
{
    Console.WriteLine($"name : {personName} , age: {age}");
}
Console.Write("введите имя");
string personName  = Console.ReadLine();
Console.Write("введите возраст");
int age = Convert.ToInt32(Console.ReadLine());
PrintPerson(personName, age);
//=========================================================
//void Person(string name, int age = 18, string vuz = "вф волгу") =>
//    Console.WriteLine($"имя :{name}\nвозраст : {age}\nвуз : {vuz}");
//Person(name: "ali");
//Person(name: "IVAN");
//Person(name: "DIMA" , age:20 , vuz:"мгу");
//Person(age: 30, name: "иван");
//Person(vuz: "мгу", age: 20, name: "дмитрий");
//string GetMessage()
//{
//    return "hello";
//}
//Console.WriteLine(GetMessage());
//int sum(int a , int b)
//{
//    return a + b;
//}
//sum(10, 20);
//int number= Convert.ToInt32(Console.ReadLine());
//void CheckValue(int number)
//{
//    if ( number < 0)
//    {
//        Console.WriteLine("отрицательное число");
//        return;
//    }
//    Console.WriteLine("положительное число");
//}
//CheckValue(number);
//string GetMesage()
//{
//    return "hello";
//}
//string message = GetMesage();
//Console.WriteLine(message);
//void PrintMessage( string message)
//{
//    Console.WriteLine(message);
//}
//PrintMessage(GetMesage());
//=========================================================
//string GetMessage() => "hello";
//int sum( int x , int y ) => x + y;
//=========================================================
//void PrintPerson( string name , int age)
//{
//    if ( age > 120 || age < 1)
//    {
//        Console.WriteLine("недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"имя {name} возраст {age}");
//}
//PrintPerson(name: " алексей", age: 32);
//PrintPerson(name: "du", age: 1234);
//=========================================================
//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"случайное число {number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"случайное число {randomDouble}"); 
//=========================================================
//void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в  консольный прогноз погоды");
//void ShowGoodbyeMessage() => Console.WriteLine("спасибо за использоание нашег прогноза хорошего дня");
//string GetWeather()
//{
//    string[] weathers = ["солнечная", "облачно", "дождь", "снег", "гроза"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index]; 
//}
//ShowWelcomeMessage();
//string currentWeather = GetWeather();
//Console.WriteLine($"Погода на сегодня {currentWeather}");
//ShowGoodbyeMessage();
//=========================================================
//int Factorial( int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(n: 4);
//int factorial2 = Factorial(n: 5);
//int factorial3 = Factorial(n: 6);
//Console.WriteLine(factorial);
//Console.WriteLine(factorial2);
//Console.WriteLine(factorial3);
//void Compare(int[] numbers1, int[] numbers2)
//{
//    int numbers1Sum = Sum(numbers1);
//    int numbers2Sum = Sum(numbers2);
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers1 больше ");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else 
//        Console.WriteLine("раынй")
//    int Sum(int[] numbers)
//    {
//        int result = 0;
//        foreach (int number in numbers)
//            result += number;
//        return result;
//    }
//}
//int[] numbers1 = [1, 2, 3];
//int[] numbers2 = [3, 4, 5, 6, 7];
//Compare(numbers1, numbers2);
//int Sum(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;
//    foreach ( int number in numbers)
//    {
//        if (IsPassed(number, lim:limit)) result += number;
//    }
//    return result;
//    bool IsPassed(int number)
//    {
//        return number > limit;
//    }
//}
//int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
//int[] numbers2 = [3, -4, 5, -6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sun(numbers2));
//=========================================================