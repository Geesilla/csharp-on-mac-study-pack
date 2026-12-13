// W1
{
    for (int counter = 1; counter <= 10; counter += 1)
    {
        Console.Write(counter + " ");
    }

    Console.WriteLine();

    int i = 1;
    while (i <= 10)
    {
        Console.Write(i + " ");
        i += 1;
    }

    Console.WriteLine();
}

// W2
{
    Console.Write("Please enter a number: ");
    int n = Convert.ToInt32(Console.ReadLine());

    // NOTE: if the user enters a value less than 1, what happens?
    //       maybe try adding some input validation so they have
    //       to enter a number greater than 1

    for (int counter = 1; counter <= n; counter += 1)
    {
        Console.Write(counter + " ");
    }

    Console.WriteLine();
}

// W3
{
    while (true)
    {
        string input = Console.ReadLine().ToUpper();

        if (input == "CYA" || input == "BYE" || input == "GOODBYE")
        {
            Console.WriteLine("@: Ok, nice chatting! :)");
            break;
        }
        else if (input == "U ALRIGHT?" || input == "HOW ARE YOU?")
        {
            Console.WriteLine("@: It's a pleasure to serve");
        }
        else
        {
            Console.WriteLine("@: Sorry, I don't know how to repsond to that yet :(");
        }
    }
}

// W4
{
    Console.Write("Please enter 1st number: ");
    int n1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Please enter 2nd number: ");
    int n2 = Convert.ToInt32(Console.ReadLine());

    // Rather than repeating the code here, you could swap n1 and n2
    
    if (n1 > n2)
    {
        for (int counter = n1; counter >= n2; counter -= 1)
        {
            Console.Write(counter + " ");
        }
    }
    else
    {
        for (int counter = n1; counter <= n2; counter += 1)
        {
            Console.Write(counter + " ");
        }
    }
}

// E1
{
    Console.Write("Even numbers up to 100 are: ");
    for (int i = 0; i <= 100; i += 2)
    {
        Console.Write(i + " ");
    }
}

// E2
{
    Console.Write("Please enter a number: ");
    int n = Convert.ToInt32(Console.ReadLine());

    int sum = 0;

    for (int i = 1; i < n; i += 1)
    {
        sum = sum + i;
    }

    Console.WriteLine("The sum from 1 to " + n + "is " + sum);
}

// E3
{
    Console.Write("Please enter a number: ");
    int n = Convert.ToInt32(Console.ReadLine());
    Console.Write("Would you like to add or multiply? ");
    string op = Console.ReadLine().ToLower();

    if (op == "add")
    {
        int result = 0;
        for (int i = 1; i < n; i += 1)
        {
            result = result + i;
        }
        Console.WriteLine("The sum from 1 to " + n + "is " + result);
    }
    else
    {
        int result = 1;
        for (int i = 1; i < n; i += 1)
        {
            result = result * i;
        }
        Console.WriteLine("The product from 1 to " + n + "is " + result);
    }
}

// E4
{
    int test1 = GetValueBetween( 1,  10); 
    int test2 = GetValueBetween(10, 100); 
    int test3 = GetValueBetween( 5,  50); 

    int GetValueBetween(int min, int max)
    {
        while (true)
        {
            Console.Write("Please enter a number between " + min + " and " + max);
            int input = Convert.ToInt32(Console.ReadLine());
            if (input >= min && input <= max)
            {
                return input;
            }
        }
    }
}

// E5
{
    OutputStringDetails("Hello 123!");
    OutputStringDetails("Hello");
    OutputStringDetails("HTREJ");
    OutputStringDetails("");
    OutputStringDetails("  3");

    void OutputStringDetails(string input)
    {
        Console.WriteLine(input);
        Console.WriteLine("Length is " + input.Length);

        int lowerCount = 0;
        int upperCount = 0;
        bool anySpaces = false;

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (char.IsUpper(c))
                upperCount += 1;
            else if (char.IsLower(c))
                lowerCount += 1;
            else if (c == ' ')
                anySpaces = true;
        }

        Console.WriteLine("There were " + upperCount + " uppercase characters");
        Console.WriteLine("There were " + lowerCount + " lowercase characters");
        Console.WriteLine("Were there any spaces? " + anySpaces);
    }
}

// E7
{
    string country = "";

    while (true)
    {
        Console.Write("Please input the country you were born in: ");
        country = Console.ReadLine().ToUpper().Trim();

        if (country.Length < 4)
        {
            Console.WriteLine("Sorry, that doesn't seem right, please try again.");
        }
        else
        {
            break;
        }
    }

    Console.WriteLine(country);
}

// E8
{
    int floor = SimulateElevator("uuuddu");
    Console.WriteLine($"Elevator ended on floor: {floor}");

    int SimulateElevator(string instructions)
    {
        int floor = 0;

        for (int i = 0; i < instructions.Length; i++)
        {
            char c = instructions[i];

            if (c == 'u')
            {
                floor += 1;
            }
            else if (c == 'd')
            {
                floor -= 1;
            }
        }

        return floor;
    }
}

// T1
{
    Numbers lotto = GenerateLotteryNumbers();
    Console.WriteLine($"Numbers are: {lotto.n1} {lotto.n2} {lotto.n3} {lotto.n4}");

    Numbers GenerateLotteryNumbers()
    {
        Random rng = new Random();

        Numbers result = new Numbers();

        while (true)
        {
            result.n1 = rng.Next(1, 51);
            result.n2 = rng.Next(1, 51);
            result.n3 = rng.Next(1, 51);
            result.n4 = rng.Next(1, 51);

            // if any of the combinations are the same
            // then we continue, which jumps to the
            // next iteration of the while loop
            if (n1 == n2) continue;
            if (n1 == n3) continue;
            if (n1 == n4) continue;
            if (n2 == n3) continue;
            if (n2 == n4) continue;
            if (n3 == n4) continue;

            // if none of them matched we can return the result
            return result;
        }
    }

    class Numbers
    {
        public int n1;
        public int n2;
        public int n3;
        public int n4;
    }
}

// T3
{
    for (int lineNumber = 1; lineNumber <= 5; lineNumber++)
    {
        for (int starCounter = 0; starCounter < lineNumber; starCounter++)
        {
            Console.Write("*");
        }

        Console.WriteLine();
    }
}

// T7
{
    for (int i = 99; i > 0; i--)
    {
        Console.WriteLine(i + " bottles of beer on the wall, " + i + " bottles of beer.");
        Console.WriteLine("Take one down, pass it around, " + (i - 1) + " bottles of beer on the wall.");
    }
}