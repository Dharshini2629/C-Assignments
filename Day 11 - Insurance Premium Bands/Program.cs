//Day 11 - Assignment     Set 3 – Insurance Premium Bands

#region Task 1

// Task 1 Calculate BMI and classify it using a switch expression with property and relational patterns.

//namespace ConsoleApp1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.Write("Enter weight in kg: ");
//            double weight = Convert.ToDouble(Console.ReadLine());

//            Console.Write("Enter height in meters: ");
//            double height = Convert.ToDouble(Console.ReadLine());

//            double bmi = weight / (height * height);

//            string category = bmi switch
//            {
//                <= 0 => "Invalid BMI",
//                < 18.5 => "Underweight",
//                < 25 => "Normal Weight",
//                < 30 => "Overweight",
//                _ => "Obese"
//            };
//            Console.WriteLine($"\nBMI: {bmi:F2}");
//            Console.WriteLine($"BMI Category: {category}");
//        }
//    }
//}

#endregion


#region Task 2
//2.	Create an init-only Applicant class with required members and a record version; compare the output of printing both.
//namespace ConsoleApp1
//{
//    internal class Program
//    {
//        class Applicant
//        {
//            public required string Name { get; init; }
//            public required int Age { get; init; }
//            public required double BMI { get; init; }
//            public required bool IsSmoker { get; init; }
//        }
//        record ApplicantRecord(
//            string Name,
//            int Age,
//            double BMI,
//            bool IsSmoker
//        );
//        static void Main(string[] args) {
//            Applicant applicant = new Applicant
//            {
//                Name = "Jack",
//                Age = 25,
//                BMI = 22.5,
//                IsSmoker = false
//            };

//            ApplicantRecord record = new ApplicantRecord(
//                "Jack", 25, 22.5, false
//            );
//            Console.WriteLine("Applicant Class:");
//            Console.WriteLine(applicant);

//            Console.WriteLine("\nApplicant Record:");
//            Console.WriteLine(record);
//        }
//    }
//}

#endregion

#region Task 3
//3.	Use nullable value types (int?) for optional fields (e.g., prior claims) and the null-coalescing operators ?? and ??=.

// namespace ConsoleApp1{
//class Applicant
//{
//    public string Name { get; set; }
//    public int? PriorClaims { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        Applicant applicant1 = new Applicant
//        {
//            Name = "Jack",
//            PriorClaims = 2
//        };

//        Applicant applicant2 = new Applicant
//        {
//            Name = "Dharsh",
//            PriorClaims = null
//        };

//        int claims1 = applicant1.PriorClaims ?? 0;
//        int claims2 = applicant2.PriorClaims ?? 0;

//        Console.WriteLine("?? operator :");
//        Console.WriteLine($"{applicant1.Name} - Prior Claims: {claims1}");
//        Console.WriteLine($"{applicant2.Name} - Prior Claims: {claims2}");

//        applicant2.PriorClaims ??= 1;

//        Console.WriteLine("??= operator :");
//        Console.WriteLine($"{applicant2.Name} - Prior Claims: {applicant2.PriorClaims}");
//    }
//}
#endregion

#region Task 4
//4.	Process eight applicants with a loop; handle command-line arguments for the batch file name and a validation mode.

//class Applicant
//{
//    public string Name;
//    public int Age;
//    public double Weight;
//    public double Height;
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        string fileName = args.Length > 0 ? args[0] : "applicants.txt";
//        bool validationMode = args.Length > 1 &&
//                              args[1].Equals("--validate",
//                              StringComparison.OrdinalIgnoreCase);

//        Console.WriteLine("Insurance Applicant Processing");
//        Console.WriteLine("Batch File: " + fileName);
//        Console.WriteLine("Validation Mode: " + validationMode);

//        Applicant[] applicants =
//        {
//            new Applicant { Name = "Jack", Age = 25, Weight = 70, Height = 1.75 },
//            new Applicant { Name = "Dharsh", Age = 30, Weight = 55, Height = 1.60 },
//            new Applicant { Name = "Laksh", Age = 40, Weight = 90, Height = 1.70 },
//            new Applicant { Name = "Dhana", Age = 22, Weight = 48, Height = 1.58 },
//            new Applicant { Name = "Rocky", Age = 35, Weight = 85, Height = 1.72 },
//            new Applicant { Name = "Ajay", Age = 28, Weight = 60, Height = 1.65 },
//            new Applicant { Name = "Tom", Age = 45, Weight = 100, Height = 1.80 },
//            new Applicant { Name = "Anu", Age = 32, Weight = 65, Height = 1.68 }
//        };

//        Console.WriteLine("Applicant Details:");

//        for (int i = 0; i < applicants.Length; i++)
//        {
//            Applicant a = applicants[i];

//            double bmi = a.Weight / (a.Height * a.Height);

//            Console.WriteLine("\nApplicant " + (i + 1));
//            Console.WriteLine("Name: " + a.Name);
//            Console.WriteLine("Age: " + a.Age);
//            Console.WriteLine("BMI: " + bmi.ToString("F2"));

//            if (validationMode)
//            {
//                if (a.Age <= 0 || a.Height <= 0 || a.Weight <= 0)
//                    Console.WriteLine("Status: Invalid Data");
//                else
//                    Console.WriteLine("Status: Valid Data");
//            }
//        }
//    }
//}

#endregion

#region Task 5

// 5.	Explain value types versus reference types and show the effect of copying a struct and a class.

//namespace ConsoleApp1{
//struct ApplicantStruct
//{
//    public int Age;
//}
//class ApplicantClass
//{
//    public int Age;
//}

//class Program
//{
//    static void Main(string[] args) { 
//        ApplicantStruct applicant1 = new ApplicantStruct();
//        applicant1.Age = 25;

//        ApplicantStruct applicant2 = applicant1;

//        applicant2.Age = 30;

//        Console.WriteLine("STRUCT (Value Type):");
//        Console.WriteLine("Applicant1 Age: " + applicant1.Age);
//        Console.WriteLine("Applicant2 Age: " + applicant2.Age);

//        ApplicantClass person1 = new ApplicantClass();
//        person1.Age = 25;

//        ApplicantClass person2 = person1;

//        person2.Age = 30;

//        Console.WriteLine("\nCLASS (Reference Type):");
//        Console.WriteLine("Person1 Age: " + person1.Age);
//        Console.WriteLine("Person2 Age: " + person2.Age);
//    }
//}
#endregion

