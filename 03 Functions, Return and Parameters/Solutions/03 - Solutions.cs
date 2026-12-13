// W1
{
    Console.Write("Please enter your 1st number: ");
    int num1 = ReadInt();

    Console.Write("Please enter your 2nd number: ");
    int num2 = ReadInt();

    Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

    int ReadInt()
    {
        return Convert.ToInt32(Console.ReadLine());
    }
}

// W2
{
    int num1 = ReadInt("Please enter your 1st number: ");
    int num2 = ReadInt("Please enter your 2nd number: ");
    Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

    int ReadInt(string instructionToUser)
    {
        Console.Write(instructionToUser);
        return Convert.ToInt32(Console.ReadLine());
    }
}

// W3
{
    Console.WriteLine("3 squared is " + Square(3));
    Console.WriteLine("7 squared is " + Square(7));

    Console.Write("Enter a number: ");
    int number = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"{number} squared is { Square(number) }");

    int Square(int n)
    {
        return n * n;
    }
}

// W4
{
    Console.Write("Please enter a number: ");
    int number = Convert.ToInt32(Console.ReadLine());

    if (IsOdd(number))
    {
        Console.WriteLine(number + " is odd");
    }
    else
    {
        Console.WriteLine(number + " is even");
    }

    bool IsOdd(int n)
    {
        return n % 2 == 1;
    }
}

// W5
{
    Console.Write("Please enter 1st number: ");
    int n1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Please enter 2nd number: ");
    int n2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Please enter 3rd number: ");
    int n3 = Convert.ToInt32(Console.ReadLine());

    if (DoesDivideBoth(n1, n2, n3))
    {
        Console.WriteLine($"Both {n2} and {n3} divide fully into {n1}");
    }
    else
    {
        Console.WriteLine($"{n2} and {n3} do not both divide fully into {n1}");
    }

    bool DoesDivideBoth(int a, int b, int c)
    {
        if (a % b != 0) return false;  // b does not divide equally into a, so return false
        if (a % c != 0) return false;  // c does not divide equally into a, so return false
        return true; // if we got here without returning then both b and c must divide equally into a
    }
}

// E1
{
    Console.Write("Please enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());
    age = Clamp(age, 0, 150);

    int Clamp(int value, int min, int max)
    {
        if (value < min)
        {
            return min;
        }
        else if (value > max)
        {
            return max;
        }
        else
        {
            return value;
        }
    }
}

// E3
{
    Console.WriteLine("What are you currently doing? ");
    string current = Console.ReadLine();
    string next = WhatIsAfter(current);
    Console.WriteLine("Next you should: " + next);

    string WhatIsAfter(string current)
    {
        switch (current)
        {
            case "Shower": return "Play with cat";
            case "Play with cat": return "Work";
            case "Work": return "Make dinner";
            case "Make dinner": return "Eat dinner and watch something";
            case "Eat dinner and watch something": return "Work on project";
            case "Work on project": return "Read a book";
            case "Read a book": return "Sleep";
            case "Sleep": return "Shower";
            default: return "I'm not sure!";
        }
    }
}

// E4
{
    ImperialHeight height = GetImpreialHeight();
    float metres = ConvertImperialHeightToMetres(height);
    DisplayHeight(metres);

    ImperialHeight GetImpreialHeight()
    {
        ImperialHeight height = new ImperialHeight();
        Console.Write("How many feet tall are you? ");
        height.feet = Convert.ToInt32(Console.ReadLine());
        Console.Write("How many inches tall are you? ");
        height.inches = Convert.ToInt32(Console.ReadLine());
        return height;
    }

    float ConvertImperialHeightToMetres(ImperialHeight height)
    {
        return height.feet * 0.3048f + height.inches * 0.0254f;
    }

    void DisplayHeight(float metres)
    {
        Console.WriteLine("You are " + metres.ToString("F2") + " metres tall.");
    }

    class ImperialHeight
    {
        public int feet;
        public int inches;
    }
}

// E5
{
    string s1 = TruncateStringIfNecessary("Path",     6); // returns "Path"
    string s2 = TruncateStringIfNecessary("Braid",    5); // returns "Braid"
    string s3 = TruncateStringIfNecessary("LIMBO",    4); // returns "L..."
    string s4 = TruncateStringIfNecessary("NUVAVULT", 6); // returns "NUV..."
    string s5 = TruncateStringIfNecessary("Portal",   5); // returns "Po..."
    string s6 = TruncateStringIfNecessary("Terraria", 3); // returns "..."
    string s7 = TruncateStringIfNecessary("FEZ",      2); // returns "ERROR: minimum length is 3"

    string TruncateStringIfNecessary(string input, int maxLength)
    {
        if (input.Length <= maxLength)
        {
            return input;
        }

        if (maxLength < 3)
        {
            return "ERROR: minimum length is 3";
        }

        return input.Substring(0, maxLength - 3) + "...";
    }
}

// E6
{
    Console.WriteLine(GetInsideString("   heart   "));

    string GetInsideString(string input)
    {
        string trimmed = input.Trim();
        return trimmed.Substring(1, trimmed.Length - 2);
    }
}

// E7
{
    Console.WriteLine(RegistrationToYear("WF68 BON"));

    int RegistrationToYear(string registration)
    {
        string digits = registration.Substring(2, 2);

        int year = int.Parse(digits);

        if (year >= 50)
        {
            year -= 50;
        }

        return 2000 + year;
    }
}

// T1
{
    Point click = new Point();
    click.x = 123;
    click.y = 234;

    Rectangle button = new Rectangle();
    button.topLeft.x = 100;
    button.topLeft.y = 200;
    button.width = 100;
    button.height = 50;

    if (IsInside(click, button))
    {
        Console.WriteLine("Button was clicked");
    }

    bool IsInside(Point p, Rectangle r)
    {
        if (p.x < r.topLeft.x)            return false;
        if (p.x > r.topLeft.x + r.width)  return false;
        if (p.y < r.topLeft.y)            return false;
        if (p.y > r.topLeft.y + r.height) return false;
        return true;
    }

    class Point
    {
        public float x;
        public float y;
    }

    class Rectangle
    {
        public Point topLeft = new Point();
        public float width;
        public float height;
    }
}

// T3
{
    Data data = GetData();
    EncryptData(data);
    string output = GenerateOuput(data);
    Console.WriteLine(output);

    Data GetData()
    {
        Data result = new Data();
        result.n1 = GetSingleDigit("Please enter the first digit: ");
        result.n2 = GetSingleDigit("Please enter the second digit: ");
        result.n3 = GetSingleDigit("Please enter the third digit: ");
        return result;
    }

    void EncryptData(Data d)
    {
        // swap the digits
        int temp = d.n1;
        d.n1 = d.n3;
        d.n3 = temp;

        // add 5 and keep only the units digit
        d.n1 = (d.n1 + 5) % 10;
        d.n2 = (d.n2 + 5) % 10;
        d.n3 = (d.n3 + 5) % 10;
    }

    string GenerateOuput(Data d)
    {
        return $"Encrypted: {d.n1} {d.n2} {d.n3}";
    }

    int GetSingleDigit(string prompt)
    {
        Console.Write(prompt);
        int digit = Convert.ToInt32(Console.ReadLine());

        if (digit > 9) return 9;
        if (digit < 0) return 0;
        return digit;
    }

    class Data
    {
        public int n1;
        public int n2;
        public int n3;
    }
}