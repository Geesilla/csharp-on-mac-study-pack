W1();
W2();
W3();
E1();
E2();
E3();
E4();
E5();
E8();
T1();

void W1()
{
    List<float> numbers = new List<float>();

    while (numbers.Count < 5)
    {
        Console.Write("Please enter number (" + (numbers.Count+1) + "/5): ");
        float input = Convert.ToSingle(Console.ReadLine());
        numbers.Add(input);
    }

    float total = 0;
    foreach (float number in numbers)
    {
        total += number;
    }
    float average = total / numbers.Count;
    Console.WriteLine("The average is: " + average);
}

void W2()
{
    List<string> shoppingList = new List<string>();

    while (true)
    {
        Console.Write("Please something you need to buy: ");
        string item = Console.ReadLine().Trim();

        if (item.ToLower() == "quit")
        {
            break;
        }

        shoppingList.Add(item);
    }

    shoppingList.Sort();

    Console.WriteLine();
    Console.WriteLine("===================");
    Console.WriteLine("== SHOPPING LIST ==");
    Console.WriteLine("===================");

    foreach (string item in shoppingList)
    {
        Console.WriteLine(" > " + item);
    }
}

void W3()
{
    List<int> numbers = new List<int>();

    while (true)
    {
        Console.Write("Please enter a number (0 to stop): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n == 0)
        {
            break;
        }

        numbers.Add(n);
    }

    float sum = 0;  // try changing this to int, what happens?
    foreach (int n in numbers)
    {
        sum += n;
    }
    float average = sum / numbers.Count;

    // I used this to help learn how to format to 2 decimal places:
    // https://stackoverflow.com/questions/164926/how-do-i-display-a-decimal-value-to-2-decimal-places
    Console.WriteLine("Average is " + average.ToString("0.00"));
}

void E1()
{
    List<int> numbers = new List<int>();

    while (true)
    {
        Console.Write("Please enter a number (0 to stop): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n == 0)
        {
            break;
        }

        numbers.Add(n);
    }

    Console.WriteLine("The largest number was " + LargestInList(numbers);

    int LargestInList(List<int> nums)
    {
        // TODO: think about what would happen here if the list is empty
        int largest = nums[0];

        foreach (int n in nums)
        {
            if (n > largest)
            {
                largest = n;
            }
        }

        return largest;
    }
}

void E2()
{
    List<int> numbers = new List<int>();

    while (true)
    {
        Console.Write("Please enter a number (0 to stop): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n == 0)
        {
            break;
        }

        numbers.Add(n);
    }

    Console.WriteLine("Collection contained a 5: " + DoesListContain(numbers, 5));
    Console.WriteLine("Collection contained a 9: " + DoesListContain(numbers, 9));
    Console.WriteLine("Collection contained a 1: " + DoesListContain(numbers, 1));

    bool DoesListContain(List<int> nums, int toFind)
    {
        foreach (int n in nums)
        {
            if (n == toFind)
            {
                return true;
            }
        }

        return false;
    }
}

void E3()
{
    List<string> colours = new List<string> { "red", "green", "blue", "pink", "orange", "black", "white" };
    string favourite = "";

    while (true)
    {
        Console.Write("What's your favourite colour? ");
        favourite = Console.ReadLine().Trim();

        if (colours.Contains(favourite.ToLower()))
        {
            break;
        }

        Console.WriteLine("I don't think that's a colour, try again!")
    }

    Console.WriteLine("Nice! " + favourite + " is a lovely colour.");
}

void E4()
{
    List<float> input = new List<float> { 1, 5, 3, 3, 7 };
    List<float> blurred = Blur(input);

    foreach (float value in blurred)
    {
        Console.Write(value + " ");
    }

    Console.WriteLine();

    List<float> Blue(List<float> values)
    {
        List<float> result = new List<float>();

        // TODO: try to improve this so it works for small collections!

        // average the 1st and 2nd
        result.Add((values[0] + values[1]) / 2);

        // average all the values with two neighbours
        for (int i = 1; i < values.Count - 2; i += 1)
        {
            result.Add((values[i-1] + values[i] + values[i+1]) / 3);
        }

        // average the second to last and last
        result.Add((values[values.Count-2] + values[values.Count-1]) / 2);

        return result;
    }
}

void E5()
{
    List<float> test1 = new List<float> { 1, 5, 3, 30, 7 };
    List<float> test2 = new List<float> { 1, -5, 3, 3, 7 };
    List<float> test3 = new List<float> { 1, 5, -3, 3, 7 };
    List<float> test4 = new List<float> { 9, 5, 3, 3, 70 };
    
    Console.WriteLine("Sum of lowest 2 values: " + SumOfLowest2(test1));
    Console.WriteLine("Sum of lowest 2 values: " + SumOfLowest2(test2));
    Console.WriteLine("Sum of lowest 2 values: " + SumOfLowest2(test3));
    Console.WriteLine("Sum of lowest 2 values: " + SumOfLowest2(test4));

    float SumOfLowest2(List<float> values)
    {
        // TODO: how would you add protection in case the list doesn't have enough values?
        // TODO: this is very inefficient, is there a better way to do this without sorting?
        values.Sort();
        return values[0] + values[1];
    }
}

void E8()
{
    List<float> test1 = new List<float> { 1, 5, 3, 30, 7 };
    List<float> test2 = new List<float> { 1, -5, 3, 3, 7 };
    List<float> test3 = new List<float> { 1, 5, -3, 3, 7 };
    List<float> test4 = new List<float> { 9, 5, 3, 3, 70 };
    
    Console.WriteLine(FormatPhoneNumber(new List<int>{0, 7, 9, 8, 7, 1, 2, 3, 4, 5, 6}));
    Console.WriteLine(FormatPhoneNumber(new List<int>{0, 1, 1, 4, 2, 2, 5, 5, 5, 5, 5}));
    Console.WriteLine(FormatPhoneNumber(new List<int>{0, 1, 2, 3, 4, 5, 6, 7, 8, 9}));
    Console.WriteLine(FormatPhoneNumber(new List<int>{0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1}));

    string FormatPhoneNumber(List<int> number)
    {
        if (numbers.Count < 11) return "Invalid number, not enough digits!";
        if (numbers.Count > 11) return "Invalid number, too many digits!";

        if (numbers[1] == 7)
        {
            string mobile = "";
            mobile += numbers[0];
            mobile += numbers[1];
            mobile += numbers[2];
            mobile += numbers[3];
            mobile += numbers[4];
            mobile += "-"
            mobile += numbers[5];
            mobile += numbers[6];
            mobile += numbers[7];
            mobile += "-"
            mobile += numbers[8];
            mobile += numbers[9];
            mobile += numbers[10];
            return mobile;
        }
        else
        {
            string other = "";
            other += numbers[0];
            other += numbers[1];
            other += numbers[2];
            other += numbers[3];
            other += "-"
            other += numbers[4];
            other += numbers[5];
            other += numbers[6];
            other += "-"
            other += numbers[7];
            other += numbers[8];
            other += numbers[9];
            other += numbers[10];
            return mobile;
        }
    }
}

void T1()
{
    List<int> input = new List<int> {10, 20, 30, 40, 50, 60, 70, 80, 90, 15, 25, 35, 45, 55, 65, 75, 85, 95 };

    foreach (int value in OddPositions(input))
    {
        Console.Write(value + " ");
    }

    Console.WriteLine();

    List<int> OddPositions(List<int> list)
    {
        List<int> result = new List<int>();

        for (int i = 1; i < list.Count; i += 2)
        {
            result.Add(list[i]);
        }

        return result;
    }
}