new W1();
new W2();
new E1();
new E3();
new E4();
new T3();

class W1
{
    public W1()
    {
        string contents = "";

        while (true)
        {
            Console.Write("Please enter a number (0 to stop): ");
            int input = Convert.ToInt32(Console.ReadLine());

            if (input == 0)
            {
                break;
            }

            contents += input + " ";
        }

        File.WriteAllText("numbers.txt", contents.Trim());
    }
}

class W2
{
    public W2()
    {
        if (File.Exists("numbers.txt") == false)
        {
            Console.WriteLine("Sorry, numbers.txt doesn't exist");
            return;
        }

        // Load the file and get it into the format we want
        string data = File.ReadAllText("numbers.txt").Trim();
        List<string> parts = data.Split().ToList();
        List<int> numbers = new List<int>();

        foreach (string part in parts)
        {
            int n = Convert.ToInt32(part);
            numbers.Add(n);
        }

        // Output the stats
        Console.WriteLine("Amount : " + numbers.Count);
        Console.WriteLine("Average: " + numbers.Average());
        Console.WriteLine("Sum    : " + numbers.Sum());
        Console.WriteLine("Min    : " + numbers.Min());
        Console.WriteLine("Max    : " + numbers.Max());
    }
}

class E1
{
    public E1()
    {
        if (File.Exists("numbers.txt") == false)
        {
            Console.WriteLine("Sorry, numbers.txt doesn't exist");
            return;
        }

        // Load the file and get it into the format we want
        string data = File.ReadAllText("numbers.txt").Trim();
        List<string> parts = data.Split().ToList();
        List<int> numbers = new List<int>();

        foreach (string part in parts)
        {
            int n = Convert.ToInt32(part);
            numbers.Add(n);
        }

        // Pass it into our IsSorted function
        Console.WriteLine(IsSorted(numbers));
    }

    string IsSorted(List<int> nums)
    {
        bool asc = true;
        bool desc = true;

        for (int i = 0; i < nums.Count - 1; i++)
        {
            int curr = nums[i];
            int next = nums[i + 1];

            if (curr > next) asc = false;
            if (curr < next) desc = false;
        }

        if (asc)  return "Yes - Ascending";
        if (desc) return "Yes - Descending";

        return "No - Not sorted";
    }
}

class E3
{
    // Data
    string filename = "guests.txt";
    List<string> guests;

    // Constructor
    public E3()
    {
        if (File.Exists(filename) == false)
        {
            Console.WriteLine("Your guests.txt file is missing!");
            return;
        }

        // assign into the data member of the class
        // this will be visible to all of our other functions
        // rather than passing it in each time as a parameter
        guests = File.ReadAllLines(filename).ToList();

        while (true)
        {
            string choice = DisplayMenuAndGetChoice();

            if (choice == "A") AddGuest();
            else if (choice == "C") DisplayGuestCount();
            else if (choice == "D") DisplayGuests();
            else if (choice == "R") RemoveGuest();
            else if (choice == "S") SortGuests();
            else if (choice == "Q") break;
            else Console.WriteLine("Sorry, I don't know what you mean");
        }
    }

    // Functions
    string DisplayMenuAndGetChoice()
    {
        Console.WriteLine("GUEST MANAGER v1.3");
        Console.WriteLine("==================");
        Console.WriteLine("A) Add new guest");
        Console.WriteLine("R) Remove a guest");
        Console.WriteLine("C) Display Guest Count");
        Console.WriteLine("D) Display Guests");
        Console.WriteLine("S) Sort Guests");
        Console.WriteLine("Q) Quit application");

        Console.WriteLine();
        Console.Write("What would you like to do? ");
        return Console.ReadLine().ToUpper();
    }

    void AddGuest()
    {
        Console.Write("Who would you like to invite? ");
        string newGuest = Console.ReadLine();
        guests.Add(newGuest);
        Console.Write("Invite Sent :)");

        File.WriteAllLines(filename, guests);

        Console.ReadLine();
        Console.Clear();
    }

    void RemoveGuest()
    {
        Console.Write("Who would you like to remove from the list? ");
        string guest = Console.ReadLine();

        if (guests.Remove(guest))
        {
            Console.Write(guest + " has been uninvited");
            File.WriteAllLines(filename, guests);
        }
        else
        {
            Console.Write(guest + " wasn't on the list!");
        }

        Console.ReadLine();
        Console.Clear();
    }

    void SortGuests()
    {
        Console.WriteLine("Guest list has been sorted");

        guests.Sort();
        File.WriteAllLines(filename, guests);

        Console.ReadLine();
        Console.Clear();
    }

    void DisplayGuestCount()
    {
        Console.WriteLine();
        Console.WriteLine("Guests Count: " + guests.Count);
        Console.ReadLine();
        Console.Clear();
    }

    void DisplayGuests()
    {
        Console.WriteLine();
        Console.WriteLine("Guests:");
        foreach (string guest in guests)
        {
            Console.WriteLine(" -" + guest);
        }
        Console.ReadLine();
        Console.Clear();
    }
}

class E4
{
    // Data
    List<string> history = new List<string>();

    // Constructor
    public E4()
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (input == "") break;

            List<string> parts = input.Split().ToList();
            int n1 = Convert.ToInt32(parts[0]);
            string op = parts[1];
            int n2 = Convert.ToInt32(parts[2]);

            if (op == "+")
            {
                int result = n1 + n2;
                Console.WriteLine(result);
                history.Add(n1 + " + " + n2 + " = " + result);
                SaveToFile();
            }
            else
            {
                Console.WriteLine("Cannot do " + op + " yet");
            }
        }
    }

    // Functions
    void SaveToFile()
    {
        File.WriteAllLines("history.txt", history.TakeLast(5));
    }
}

class T4
{
    // Constructor
    public T3()
    {
        string filename = "chat.txt";

        Console.Write("Please enter your username: ");
        string username = Console.ReadLine();

        List<string> history = new List<string>();

        if (File.Exists(filename))
        {
            history = File.ReadAllText(filename).Trim().Split('\n').ToList();
        }

        Console.WriteLine("Welcome back " + username + ", here are your latest messages:");

        // Find the last message by the current user
        int lastMessageIndex = 0;
        for (int i = history.Count - 1; i >= 0; i--)
        {
            List<string> messageParts = history[i].Split(':').ToList();
            string user = messageParts[3].Trim();
            if (user == username)
            {
                lastMessageIndex = i + 1;
                break;
            }
        }

        // Then show any messages after that
        for (int i = lastMessageIndex; i < history.Count; i++)
        {
            Console.WriteLine(history[i]);
        }

        while (true)
        {
            Console.Write("Leave a message: ");
            string input = Console.ReadLine();

            if (input == "<quit>")
            {
                break;
            }
            else
            {
                string message = DateTime.Now + ": " + username + ": " + input;
                File.AppendAllText(filename, "\n" + message);
            }
        }
    }
}