// W1
{
    Console.Write("Please enter your name: ");
    string name = Console.ReadLine();

    if (name == "Mim" || name == "Laurie" || name == "Temi")
    {
        Console.WriteLine("Hi " + name);
    }
    else
    {
        Console.WriteLine("Hmm, I don't know you, sorry.");
    }
}

// W2
{
    Console.Write("Please enter your 1st number: ");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.Write("Please enter your 2nd number: ");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
    Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
    Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

    if (num2 != 0)
    {
        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
        Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
    }
    else
    {
        Console.WriteLine($"{num1} / {num2} = ERROR");
        Console.WriteLine($"{num1} % {num2} = ERROR");
    }
}

// W3
{
    Console.Write("Please enter the amount in £: ");
    float gbp = Convert.ToSingle(Console.ReadLine());
    float eur = gbp * 8.67f;
    Console.WriteLine($"£{gbp} is €{eur}");
}

// W4
{
    Console.Write("Please enter a percentage: ");
    float percent = Convert.ToSingle(Console.ReadLine());

    if (percent < 0 || percent > 100)
    {
        Console.WriteLine($"ERROR! {percent} is not between 0 and 100!");
    }
    else
    {
        Console.WriteLine("Thank you.");
        // here we can continue using the percent variable
        // knowing that it contains a good value between 0-100
    }
}

// E1
{
    LoginDetails details = new LoginDetails();
    Console.Write("Please enter your username: ");
    details.username = Console.ReadLine();
    Console.Write("Please enter your password: ");
    details.password = Console.ReadLine();
    
    if (details.username == "admin" && details.password == "w34kPa55w0rd")
    {
        Console.WriteLine("You are now logged in");
    }
    else
    {
        Console.WriteLine("Incorrect login details");
    }

    class LoginDetails
    {
        public string username;
        public string password;
    }
}

// E2
{
    Console.Write("Please enter your 1st number: ");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.Write("Please enter your 2nd number: ");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.Write("Please enter your 3rd number: ");
    int num3 = Convert.ToInt32(Console.ReadLine());

    Console.Write(num1 + " is ");
    if (num1 % 2 == 1) Console.WriteLine("odd");
    else               Console.WriteLine("even");
    if (num1 > 10)     Console.WriteLine(num1 + " is also bigger than 10");

    Console.Write(num2 + " is ");
    if (num2 % 2 == 1) Console.WriteLine("odd");
    else               Console.WriteLine("even");
    if (num2 > 10)     Console.WriteLine(num2 + " is also bigger than 10");

    Console.Write(num3 + " is ");
    if (num3 % 2 == 1) Console.WriteLine("odd");
    else               Console.WriteLine("even");
    if (num3 > 10)     Console.WriteLine(num3 + " is also bigger than 10");
}

// E3
{
    Console.Write("Please enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    if (age < 13)      Console.WriteLine("You are a child");
    else if (age < 20) Console.WriteLine("You are a teenager");
    else if (age < 65) Console.WriteLine("You are an adult");
    else               Console.WriteLine("You are a senior");
}

// E4
{
    Console.Write("Enter a character to analyse: ");
    char character = Convert.ToChar(Console.ReadLine().Trim().ToLower());

    // Checking ranges based on the ASCII table https://www.asciitable.com/

    if (character >= 'a' && character <= 'z')
    {
        Console.WriteLine("That's a letter");
    }
    else if (character >= '0' && character <= '9')
    {
        Console.WriteLine("That's a digit")
    }
    else
    {
        Console.WriteLine("That's a symbol");
    }
}

// E5
{
    Random rng = new Random();

    Lottery numbers = new Lottery();
    numbers.n1 = rng.Next(1, 51);
    numbers.n2 = rng.Next(1, 51);
    numbers.n3 = rng.Next(1, 51);
    numbers.n4 = rng.Next(1, 51);
    numbers.n5 = rng.Next(1, 51);
    numbers.n6 = rng.Next(1, 51);

    Console.Write("Please enter your lottery number: ");
    int number = Convert.ToInt32(Console.ReadLine());

    if (number == numbers.n1 || number == numbers.n2 ||
        number == numbers.n3 || number == numbers.n4 ||
        number == numbers.n5 || number == numbers.n6)
    {
        Console.WriteLine("WINNER!");
    }
    else
    {
        Console.WriteLine("THE GAME IS RIGGED!");
    }

    class Lottery
    {
        public int n1;
        public int n2;
        public int n3;
        public int n4;
        public int n5;
        public int n6;
    }
}

// E6
{
    Console.Write("Enter amount of minutes: ");
    int minutes = Convert.ToInt32(Console.ReadLine());

    if (minutes < 0)
    {
        Console.WriteLine("ERROR: invalid number of minutes");
    }
    else if (minutes < 60)
    {
        Console.WriteLine($"Formatted: {minutes} minutes");
    }
    else if (minutes < 600)
    {
        float hours = minutes / 60f;
        Console.WriteLine($"Formatted: {hours:F1} hours");
    }
    else
    {
        float hours = minutes / 60f;
        Console.WriteLine($"Formatted: {hours:F0} hours");
    }
}

// E7
{
    Console.WriteLine("ZODIAC CALCULATOR");
    Console.WriteLine("=================");
    Console.Write("Please enter a year: ");
    int year = Convert.ToInt32(Console.ReadLine());
    int zodiac = year % 12;

    switch (zodiac)
    {
        case 0:  Console.WriteLine($"{year} => Monkey");  break;
        case 1:  Console.WriteLine($"{year} => Rooster"); break;
        case 2:  Console.WriteLine($"{year} => Dog");     break;
        case 3:  Console.WriteLine($"{year} => Pig");     break;
        case 4:  Console.WriteLine($"{year} => Rat");     break;
        case 5:  Console.WriteLine($"{year} => Ox");      break;
        case 6:  Console.WriteLine($"{year} => Tiger");   break;
        case 7:  Console.WriteLine($"{year} => Rabbit");  break;
        case 8:  Console.WriteLine($"{year} => Dragon");  break;
        case 9:  Console.WriteLine($"{year} => Snake");   break;
        case 10: Console.WriteLine($"{year} => Horse");   break;
        case 11: Console.WriteLine($"{year} => Goat");    break;
        default: Console.WriteLine("Unreachable branch"); break;
    }
}

// E8
{
    Console.Write("Please enter how many apples you want to buy: ");
    int amountOfApples = Convert.ToInt32(Console.ReadLine());

    string response = $"Ok, ordering {amountOfApples} apple";

    if (amountOfApples != 1)
    {
        response += "s";
    }

    Console.WriteLine(response);
}

// E9
{
    Console.Write("Which planet are you interested in? ");
    string planet = Console.ReadLine().Trim();
    float speedOfLightMetresPerSecond = 299_792_458f;
    float minutes = 0;

    switch (planet.ToLower())
    {
        // Distances are in km but the speed of light is in metres, so we need to multiply by 1000
        // The speed of light is per second, so we divide by 60 to get the time in minutes
        case "earth":  minutes =   149_600_000f / speedOfLightMetresPerSecond / 60 * 1000; break;
        case "mars":   minutes =   227_900_000f / speedOfLightMetresPerSecond / 60 * 1000; break;
        case "saturn": minutes = 1_433_500_000f / speedOfLightMetresPerSecond / 60 * 1000; break;
        default: break; // nothing to do, minutes will stay as 0 which we check for next
    }

    if (minutes == 0)
    {
        Console.WriteLine($"Sorry, I don't know about '{planet}'");
    }
    else
    {
        Console.WriteLine($"It takes light {minutes:N2} minutes to reach {planet} from the sun");
    }
}

// T1
{
    Console.Write("Please enter a number to see its text representation: ");
    int number = Convert.ToInt32(Console.ReadLine());

    if (number < 0 || number > 99)
    {
        Console.WriteLine("Sorry, I don't know that number!")
    }
    else
    {
        string result = "";

        // There might be a nicer way to express this which results in slightly less code
        // but this is nice and simple, I just do special individual cases for 0-19

        if (number < 20)
        {
            if      (number ==  0) result = "Zero";
            else if (number ==  1) result = "One";
            else if (number ==  2) result = "Two";
            else if (number ==  3) result = "Three";
            else if (number ==  4) result = "Four";
            else if (number ==  5) result = "Five";
            else if (number ==  6) result = "Six";
            else if (number ==  7) result = "Seven";
            else if (number ==  8) result = "Eight";
            else if (number ==  9) result = "Nine";
            else if (number == 10) result = "Ten";
            else if (number == 11) result = "Eleven";
            else if (number == 12) result = "Twelve";
            else if (number == 13) result = "Thirteen";
            else if (number == 14) result = "Fourteen";
            else if (number == 15) result = "Fifteen";
            else if (number == 16) result = "Sixteen";
            else if (number == 17) result = "Seventeen";
            else if (number == 18) result = "Eighteen";
            else                   result = "Nineteen";
        }
        else
        {
            int tens = number / 10;
            int ones = number % 10;

            string result = "";

            if      (tens == 2) result = "Twenty";
            else if (tens == 3) result = "Thirty";
            else if (tens == 4) result = "Forty";
            else if (tens == 5) result = "Fifty";
            else if (tens == 6) result = "Sixty";
            else if (tens == 7) result = "Seventy";
            else if (tens == 8) result = "Eighty";
            else                result = "Ninety";

            if      (ones == 1) result += " one";
            else if (ones == 2) result += " two";
            else if (ones == 3) result += " three";
            else if (ones == 4) result += " four";
            else if (ones == 5) result += " five";
            else if (ones == 6) result += " six";
            else if (ones == 7) result += " seven";
            else if (ones == 8) result += " eight";
            else if (ones == 9) result += " nine";
            // ones could be 0, but we don't need to do anything, so no need for else here
        }

        Console.WriteLine(result);
    }
}

// T2
{
    Random rng = new Random();

    // 1 == rock
    // 2 == paper
    // 3 == scissor
    int ai = rng.Next(1, 4);

    Console.Write("Rock, Paper, or Scissors? ");
    string input = Console.ReadLine().Trim().ToLower();

    int user = 0;

    if      (input == "r" || input == "rock")     user = 1;
    else if (input == "p" || input == "paper")    user = 2;
    else if (input == "s" || input == "scissors") user = 3;

    if (user == 0)
    {
        Console.WriteLine("Error: You need to pick rock, paper, or scissors");
    }
    else
    {
        if      (ai == 1) Console.WriteLine("The computer picked Rock");
        else if (ai == 2) Console.WriteLine("The computer picked Paper");
        else              Console.WriteLine("The computer picked Scissors");

        if (user == ai)
        {
            Console.WriteLine("It was a draw!");
        }
        else
        {
            if ((user == 1 && ai == 3) || (user == 2 && ai == 1) || (user == 3 && ai == 2))
            {
                Console.WriteLine("You win!");
            }
            else
            {
                Console.WriteLine("You lose");
            }
        }
    }
}

// T3
{
    Console.Write("Please enter a year: ");
    int year = Convert.ToInt32(Console.ReadLine());

    bool by4   = year %   4 == 0;
    bool by100 = year % 100 == 0;
    bool by400 = year % 400 == 0;

    if (by400 || (by4 && !by100))
    {
        Console.WriteLine("That's a leap year!");
    }
    else
    {
        Console.WriteLine("That isn't a leap year");
    }
}