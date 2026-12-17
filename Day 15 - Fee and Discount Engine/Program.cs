//           Set 3 – Fee and Discount Engine

#region Task 1

//1.Build discount rules as Func<decimal, decimal> delegates and chain them with Aggregate; verify the order of application.

//namespace Fee_and_Discount_Engine
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // original value 
//            decimal fee = 50000m;

//            // Create func  with delegate

//            Func<decimal, decimal> earlyBird = amount => amount * 0.90m;  // 10% discount

//            Func<decimal, decimal> sibling = amount => amount * 0.95m;  // 5% discount

//            Func<decimal, decimal> scholarship = amount => amount * 0.80m;  // 20% discount

//            // rules for discount
//            List<Func<decimal, decimal>> discounts =
//                new List<Func<decimal, decimal>>
//                {
//                earlyBird,
//                sibling,
//                scholarship
//                };

//            // apply discount with aggregate
//            decimal finalFee = discounts.Aggregate(
//                fee,
//                (currentFee, discount) => discount(currentFee)
//            );
//            Console.WriteLine("Original Fee: " + fee);
//            Console.WriteLine("After Early Bird: " + earlyBird(fee));
//            Console.WriteLine("Final Fee: " + finalFee);
//        }
//    }
//}

#endregion

#region Task 2
// 2.	Use expression-bodied members and lambda parameters with default values and modifiers.
//class Program
//{
//    // Expression-bodied member - to write method / propert with =>
//    static decimal CalculateFee(decimal fee)
//        => fee * 0.90m;
//    // Delegate for ref lambda
//    delegate void FeeOperation(ref decimal fee);

//    static void Main(string[] args)
//    {
//        // default parameter -> lambda
//        var calculateDiscount =
//            (decimal fee, decimal discount = 10m)
//            => fee - (fee * discount / 100);

//        Console.WriteLine("Fee with default discount: " + calculateDiscount(50000m));

//        Console.WriteLine("Fee with 20% discount: " + calculateDiscount(50000m, 20m));

//        // Lambda with ref modifier
//        FeeOperation applyScholarship = (ref decimal fee) =>
//        {
//            fee = fee - 5000m;
//        };

//        decimal studentFee = 50000m;
//        applyScholarship(ref studentFee);

//        Console.WriteLine("Fee after scholarship: " + studentFee);

//        Console.WriteLine("Fee after early bird: "
//            + CalculateFee(50000m));
//    }
//}

#endregion

#region Task 3
//3.	Explain the difference between IEnumerable and IQueryable using a query example, and the performance pitfalls of calling ToList() too early.

// IEnumerable - to access and process a collection of data one item at a time. i.e array . list
// IQueryable - to query data from external data sources , like from db , we use LINQ
//using System.Collections.Generic;
//using System.Linq;
//class Student
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public decimal Fee { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student { Id = 1, Name = "Laksh", Fee = 20000 },
//            new Student { Id = 2, Name = "Dharsh", Fee = 35000 },
//            new Student { Id = 3, Name = "Ajay", Fee = 40000 },
//            new Student { Id = 4, Name = "Rocky", Fee = 25000 },
//            new Student { Id = 5, Name = "Jack", Fee = 50000 }
//        };
//        // 1. IEnumerable Example
//        Console.WriteLine("IEnumerable Result:");

//        IEnumerable<Student> enumerableResult =
//            students.Where(s => s.Fee > 30000);

//        foreach (Student s in enumerableResult)
//        {
//            Console.WriteLine(s.Name + " - " + s.Fee);
//        }
//        // 2. IQueryable Example
//        Console.WriteLine("\nIQueryable Result:");

//        IQueryable<Student> queryableResult =
//            students.AsQueryable()
//                    .Where(s => s.Fee > 30000);

//        foreach (Student s in queryableResult)
//        {
//            Console.WriteLine(s.Name + " - " + s.Fee);
//        }
//        // 3. ToList() Early Example
//        Console.WriteLine("\nToList() Early Example:");

//        List<Student> allStudents = students.ToList();

//        var earlyResult = allStudents
//            .Where(s => s.Fee > 30000)
//            .ToList();

//        foreach (Student s in earlyResult)
//        {
//            Console.WriteLine(s.Name + " - " + s.Fee);
//        }
//        // 4. Deferred Execution Example
//        Console.WriteLine("\nDeferred Execution:");

//        IEnumerable<Student> deferredResult =
//            students.Where(s => s.Fee > 30000);

//        Console.WriteLine("Query created.");

//        // Query executes when iterated
//        foreach (Student s in deferredResult)
//        {
//            Console.WriteLine(s.Name + " - " + s.Fee);
//        }
//        // 5. ToList() Example
//        Console.WriteLine("\nToList() Example:");

//        List<Student> finalResult =
//            students.Where(s => s.Fee > 30000).ToList();

//        Console.WriteLine("Total students: " + finalResult.Count);
//    }
//}

#endregion

#region Task 4
//4.	Use LINQ to group students by class and compute total fee, average discount and highest discount in a single query.
//using System.Collections.Generic;
//using System.Linq;
//class Student
//{
//    public string Name { get; set; }
//    public string ClassName { get; set; }
//    public decimal Fee { get; set; }
//    public decimal Discount { get; set; }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        // Student details
//        List<Student> students = new List<Student>
//        {
//            new Student { Name = "Laksh", ClassName = "10th", Fee = 50000, Discount = 5000 },
//            new Student { Name = "Dharsh", ClassName = "10th", Fee = 45000, Discount = 4000 },
//            new Student { Name = "Jack", ClassName = "10th", Fee = 40000, Discount = 6000 },

//            new Student { Name = "Rocky", ClassName = "11th", Fee = 60000, Discount = 7000 },
//            new Student { Name = "Reena", ClassName = "11th", Fee = 55000, Discount = 5000 },
//            new Student { Name = "Antony", ClassName = "11th", Fee = 50000, Discount = 8000 },

//            new Student { Name = "Ajay", ClassName = "12th", Fee = 70000, Discount = 10000 },
//            new Student { Name = "Sid", ClassName = "12th", Fee = 65000, Discount = 9000 },
//            new Student { Name = "Ram", ClassName = "12th", Fee = 60000, Discount = 7500 }
//        };

//        // Group students by class and calculate statistics
//        var result = students
//            .GroupBy(s => s.ClassName)
//            .Select(g => new
//            {
//                ClassName = g.Key,
//                TotalFee = g.Sum(s => s.Fee),
//                AverageDiscount = g.Average(s => s.Discount),
//                HighestDiscount = g.Max(s => s.Discount)
//            });
//        // Display results
//        Console.WriteLine("CLASS FEE REPORT");
//        foreach (var item in result)
//        {
//            Console.WriteLine("Class: " + item.ClassName);
//            Console.WriteLine("Total Fee: " + item.TotalFee);
//            Console.WriteLine("Average Discount: " + item.AverageDiscount);
//            Console.WriteLine("Highest Discount: " + item.HighestDiscount);
//            Console.WriteLine();
//        }
//    }
//}

#endregion

#region Task 5
//5.	Refactor a supplied procedural class into delegates, lambdas and LINQ without changing the behaviour.

#region Before Refactoring
// Before refactoring – Procedural  (use loops and  conditions)
//using System.Collections.Generic;
//class Student
//{
//    public string Name { get; set; }
//    public decimal Fee { get; set; }
//    public bool IsEarlyBird { get; set; }
//    public bool HasSibling { get; set; }
//    public bool HasScholarship { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student
//            {
//                Name = "Dharsh",
//                Fee = 50000,
//                IsEarlyBird = true,
//                HasSibling = true,
//                HasScholarship = false
//            },
//            new Student
//            {
//                Name = "Rocky",
//                Fee = 60000,
//                IsEarlyBird = false,
//                HasSibling = true,
//                HasScholarship = true
//            },
//            new Student
//            {
//                Name = "Laksh",
//                Fee = 40000,
//                IsEarlyBird = true,
//                HasSibling = false,
//                HasScholarship = true
//            }
//        };

//        foreach (Student s in students)
//        {
//            decimal discount = 0;
//            if (s.IsEarlyBird) discount += s.Fee * 0.10m;
//            if (s.HasSibling) discount += s.Fee * 0.05m;
//            if (s.HasScholarship) discount += s.Fee * 0.20m;

//            decimal finalFee = s.Fee - discount;
//            Console.WriteLine("Student: " + s.Name);
//            Console.WriteLine("Original Fee: " + s.Fee);
//            Console.WriteLine("Discount: " + discount);
//            Console.WriteLine("Final Fee: " + finalFee);
//            Console.WriteLine();
//        }
//    }
//}

#endregion

#region After Refactoring
//using System.Collections.Generic;
//using System.Linq;
//class Student
//{
//    public string Name { get; set; }
//    public decimal Fee { get; set; }
//    public bool IsEarlyBird { get; set; }
//    public bool HasSibling { get; set; }
//    public bool HasScholarship { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Student records
//        List<Student> students = new List<Student>
//        {
//            new Student
//            {
//                Name = "Dharsh",
//                Fee = 50000,
//                IsEarlyBird = true,
//                HasSibling = true,
//                HasScholarship = false
//            },

//            new Student
//            {
//                Name = "Laksh",
//                Fee = 60000,
//                IsEarlyBird = false,
//                HasSibling = true,
//                HasScholarship = true
//            },

//            new Student
//            {
//                Name = "Rocky",
//                Fee = 40000,
//                IsEarlyBird = true,
//                HasSibling = false,
//                HasScholarship = true
//            }
//        };

//        // Discount delegates
//        Func<decimal, decimal> earlyBird =  fee => fee * 0.10m;
//        Func<decimal, decimal> sibling =fee => fee * 0.05m;
//        Func<decimal, decimal> scholarship =fee => fee * 0.20m;

//        // Calculate student fee using LINQ
//        var result = students.Select(s =>
//        {
//            decimal discount = 0;

//            if (s.IsEarlyBird) discount += earlyBird(s.Fee);
//            if (s.HasSibling) discount += sibling(s.Fee);
//            if (s.HasScholarship) discount += scholarship(s.Fee);
//            return new
//            {
//                s.Name,
//                OriginalFee = s.Fee,
//                Discount = discount,
//                FinalFee = s.Fee - discount
//            };
//        });
//        foreach (var item in result)
//        {
//            Console.WriteLine("Student: " + item.Name);
//            Console.WriteLine("Original Fee: " + item.OriginalFee);
//            Console.WriteLine("Discount: " + item.Discount);
//            Console.WriteLine("Final Fee: " + item.FinalFee);
//            Console.WriteLine();
//        }
//    }
//}

#endregion

#endregion