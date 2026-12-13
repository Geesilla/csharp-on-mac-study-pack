// W1
{
    Console.Write("What is your name? ");
    string name = Console.ReadLine();
    Console.WriteLine($"Hi {name}, thanks for using this program!");
}

// W2
{
    Console.Write("Enter the first number: ");
    int n1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter the second number: ");
    int n2 = Convert.ToInt32(Console.ReadLine());
    int sum = n1 + n2;
    Console.WriteLine($"{n1} + {n2} = {sum}");
}

// W3
{
    Console.Write("Enter the first number: ");
    float n1 = Convert.ToSingle(Console.ReadLine());
    Console.Write("Enter the second number: ");
    float n2 = Convert.ToSingle(Console.ReadLine());
    float sum = n1 + n2;
    Console.WriteLine($"{n1} + {n2} = {sum}");
}

// W4
{
    Console.Write("What is your age? ");
    int age = Convert.ToInt32(Console.ReadLine());
    int yearOfBirth = DateTime.Now.Year - age;
    Console.WriteLine($"You were probably born in the year {yearOfBirth}");
}

// W5
{
    Console.Write("Please enter a word: ");
    string word = Console.ReadLine();
    Console.WriteLine($"{word}{word}{word}{word}");
}

// E1
{
    Person p1 = new Person();
    Console.Write("Person 1, What is your name? ");
    p1.name = Console.ReadLine();
    Console.Write("Person 1, What is your age? ");
    p1.age = Convert.ToInt32(Console.ReadLine());

    Person p2 = new Person();
    Console.Write("Person 2, What is your name? ");
    p2.name = Console.ReadLine();
    Console.Write("Person 2, What is your age? ");
    p2.age = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($"{p1.name} is {p1.age} years old");
    Console.WriteLine($"{p2.name} is {p2.age} years old");

    class Person
    {
        public string name;
        public int age;
    }
}

// E2 + E3
{
    Person p1 = new Person();

    Console.Write("What is your name? ");
    p1.name = Console.ReadLine();
    Console.Write("What is your age? ");
    p1.age = Convert.ToInt32(Console.ReadLine());
    Console.Write("What is your house number? ");
    p1.address.number = Convert.ToInt32(Console.ReadLine());
    Console.Write("What is your postcode? ");
    p1.address.postcode = Console.ReadLine();

    Console.WriteLine($"{p1.name} is {p1.age} years old and lives at {p1.address.number}, {p1.address.postcode}");

    class Person
    {
        public string name;
        public int age;
        public Address address = new Address();
    }

    class Address
    {
        public int number;
        public string postcode;
    }
}

// E4
{
    Random rng = new Random();
    int n1 = rng.Next(1, 51); 
    int n2 = rng.Next(1, 51); 
    int n3 = rng.Next(1, 51); 
    int n4 = rng.Next(1, 51); 
    int n5 = rng.Next(1, 51); 
    int n6 = rng.Next(1, 51); 
    Console.WriteLine($"Numbers are: {n1} {n2} {n3} {n4} {n5} {n6}");
}

// E5
{
    Console.Write("Enter the lower bound: ");
    lower = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter the upper bound: ");
    upper = Convert.ToInt32(Console.ReadLine());

    Random rng = new Random();
    int n1 = rng.Next(lower, upper + 1); 
    int n2 = rng.Next(lower, upper + 1); 
    int n3 = rng.Next(lower, upper + 1); 

    Console.WriteLine($"Some random numbers between {lower} and {upper} are:");
    Console.WriteLine($"{n1}, {n2}, and {n3}");
}

// E6
{
    Console.WriteLine("---===REACTION SPEED TEST===---");
    Console.WriteLine();
    Console.WriteLine("When I say GO press Enter as quickly as you can...");
    Console.WriteLine();
    Random rng = new Random();
    Thread.Sleep(rng.Next(1000, 5000));
    Console.WriteLine("GO!");
    // you'll need to add the following line to the top of your program to use the Stopwatch:
    // using System.Diagnostics;   
    Stopwatch timer = Stopwatch.StartNew();
    Console.ReadLine();
    Console.WriteLine($"Your time was {timer.ElapsedMilliseconds}ms!");
}

// T1
{
    Calculation c1 = new Calculation();
    Calculation c2 = new Calculation();

    Console.Write("Enter the first number: ");
    c1.num1 = Convert.ToInt32(Console.ReadLine());
    Console.Write($"What would you like to add to {c1.num1}? ");
    c1.num2 = Convert.ToInt32(Console.ReadLine());
    // now we have both numbers we can set the sum
    c1.sum = c1.num1 + c1.num2;

    Console.Write("Enter another number: ");
    c2.num1 = Convert.ToInt32(Console.ReadLine());
    Console.Write($"What would you like to add to {c2.num1}? ");
    c2.num2 = Convert.ToInt32(Console.ReadLine());
    // now we have both numbers we can set the sum
    c2.sum = c2.num1 + c2.num2;

    // and output all the results from both objects
    Console.WriteLine("Thanks!");
    Console.WriteLine($"{c1.num1} + {c1.num2} is {c1.sum}");
    Console.WriteLine($"{c2.num1} + {c2.num2} is {c2.sum}");

    class Calculation
    {
        public int num1;
        public int num2;
        public int sum;
    }
}

// T2
{
    class Circle
    {
        public float x;
        public float y;
        public float radius;
        public float redAmount;
        public float greenAmount;
        public float blueAmount;
    }

    class Rectangle
    {
        public float x;
        public float y;
        public float width;
        public float height;
        public float rotationAngle;
        public float redAmount;
        public float greenAmount;
        public float blueAmount;
    }

    class Hexagon
    {
        public float x;
        public float y;
        public float size;
        public float rotationAngle;
        public float redAmount;
        public float greenAmount;
        public float blueAmount;
    }
}