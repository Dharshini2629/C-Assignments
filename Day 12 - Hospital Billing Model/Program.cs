// Day 12 - Assignment     Set 3 – Hospital Billing Model

#region Task 1

//namespace ConsoleApp1 {
//    abstract class Visit
//    {
//        public string PatientName;
//        public double BaseCharge;
//        protected Visit(string name, double charge)
//        {
//            PatientName = name;
//            BaseCharge = charge;
//        }
//        public abstract double CalculateBill();
//        public static Visit CreateVisit(string type, string name)
//        {
//            switch (type.ToLower())
//            {
//                case "outpatient":
//                    return new OutpatientVisit(name);

//                case "inpatient":
//                    return new InpatientVisit(name);

//                case "emergency":
//                    return new EmergencyVisit(name);

//                default:
//                    throw new ArgumentException("Invalid visit type");
//            }
//        }
//    }
//    class OutpatientVisit : Visit
//    {
//        public OutpatientVisit(string name)
//            : base(name, 500)
//        {
//        }
//        public static Visit Create(string name)
//        {
//            return new OutpatientVisit(name);
//        }

//        public override double CalculateBill()
//        {
//            return BaseCharge + 200;
//        }
//    }
//    class InpatientVisit : Visit
//    {
//        public InpatientVisit(string name)
//            : base(name, 2000)
//        {
//        }

//        public override double CalculateBill()
//        {
//            return BaseCharge + 1500;
//        }
//    }
//    class EmergencyVisit : Visit
//    {
//        public EmergencyVisit(string name)
//            : base(name, 3000)
//        {
//        }
//        public override double CalculateBill()
//        {
//            return BaseCharge + 2500;
//        }
//    }
//    class ConsoleApp1
//    {
//        static void Main(string[] args)
//        {
//            Visit v1 = Visit.CreateVisit("outpatient", "Rocky");
//            Visit v2 = Visit.CreateVisit("inpatient", "Jacky");
//            Visit v3 = Visit.CreateVisit("emergency", "Laksh");

//            Console.WriteLine("HOSPITAL BILL");
//            Console.WriteLine(v1.PatientName + " - Rs." + v1.CalculateBill());
//            Console.WriteLine(v2.PatientName + " - Rs." + v2.CalculateBill());
//            Console.WriteLine(v3.PatientName + " - Rs." + v3.CalculateBill());
//        }
//    }
//}

#endregion

#region Task -2

// 2.	Create Patient and Doctor classes associated with a Visit by composition; show overloading for two CalculateBill variants.
//class Patient
//{
//    public int PatientId;
//    public string PatientName;
//    public int Age;
//    public Patient(int id, string name, int age)
//    {
//        PatientId = id;
//        PatientName = name;
//        Age = age;
//    }
//}
//class Doctor
//{
//    public int DoctorId;
//    public string DoctorName;
//    public string Specialization;
//    public Doctor(int id, string name, string specialization)
//    {
//        DoctorId = id;
//        DoctorName = name;
//        Specialization = specialization;
//    }
//}
//class Visit
//{
//    public Patient patient;
//    public Doctor doctor;
//    public double BaseCharge;
//    public Visit(Patient p, Doctor d, double charge)
//    {
//        patient = p;
//        doctor = d;
//        BaseCharge = charge;
//    }
//    public double CalculateBill()
//    {
//        return BaseCharge + 500;
//    }
//    public double CalculateBill(double discount)
//    {
//        double total = BaseCharge + 500;
//        return total - (total * discount / 100);
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Patient p = new Patient(101, "Jack", 25);
//        Doctor d = new Doctor(201, "Dr. Rocky", "Cardiology");
//        Visit v = new Visit(p, d, 2000);
//        Console.WriteLine("Hospital Visiting Details");
//        Console.WriteLine("Patient ID: " + p.PatientId);
//        Console.WriteLine("Patient Name: " + p.PatientName);
//        Console.WriteLine("Age: " + p.Age);

//        Console.WriteLine("Doctor ID: " + d.DoctorId);
//        Console.WriteLine("Doctor Name: " + d.DoctorName);
//        Console.WriteLine("Specialization: " + d.Specialization);

//        Console.WriteLine("Basic Bill: Rs." + v.CalculateBill());

//        Console.WriteLine("Bill after 10% discount: Rs."
//                          + v.CalculateBill(10));
//    }
//}

#endregion

#region Task 3

// 3.Show constructor chaining(this and base) and static versus instance constructors.
//class Patient
//{
//    public string Name;
//    public int Age;
//    public Patient(string name) : this(name, 0)
//    {
//        Console.WriteLine("One parameter constructor");
//    }
//    public Patient(string name, int age)
//    {
//        Name = name;
//        Age = age;

//        Console.WriteLine("Two parameter constructor");
//    }
//}
//class Visit
//{
//    public string PatientName;
//    public static string HospitalName;

//    // Static constructor
//    static Visit()
//    {
//        HospitalName = "City Hospital";
//        Console.WriteLine("Static constructor called");
//    }
//    // Instance constructor
//    public Visit(string name)
//    {
//        PatientName = name;
//        Console.WriteLine("Visit constructor called");
//    }
//}

//class InpatientVisit : Visit
//{
//    public int Days;
//    // Constructor using base
//    public InpatientVisit(string name, int days) : base(name)
//    {
//        Days = days;
//        Console.WriteLine("Inpatient constructor called");
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("HOSPITAL BILLING SYSTEM");

//        Patient p = new Patient("Jack");

//        Console.WriteLine("Patient: " + p.Name);
//        Console.WriteLine("Age: " + p.Age);

//        InpatientVisit v = new InpatientVisit("Laksh", 3);

//        Console.WriteLine("Hospital: " + Visit.HospitalName);
//        Console.WriteLine("Patient: " + v.PatientName);
//        Console.WriteLine("Stay Days: " + v.Days);
//    }
//}


#endregion

#region Task 4

//4.	Use an abstract class for the shared billing logic and an interface for the Payable behaviour; justify the decision.

//// Interface for payment behaviour
//interface IPayable
//{
//    void MakePayment();
//    string GetPaymentStatus();
//}
//// Abstract class for shared billing logic
//abstract class Visit
//{
//    public string PatientName;
//    public double BaseCharge;

//    protected Visit(string name, double charge)
//    {
//        PatientName = name;
//        BaseCharge = charge;
//    }

//    // Common billing logic
//    public double AddServiceCharge(double amount)
//    {
//        return amount + 500;
//    }

//    public abstract double CalculateBill();
//}

//// Outpatient visit
//class OutpatientVisit : Visit, IPayable
//{
//    public OutpatientVisit(string name)
//        : base(name, 1000)
//    {
//    }

//    public override double CalculateBill()
//    {
//        return AddServiceCharge(BaseCharge);
//    }

//    public void MakePayment()
//    {
//        Console.WriteLine("Outpatient payment completed");
//    }

//    public string GetPaymentStatus()
//    {
//        return "Paid";
//    }
//}

//// Inpatient visit
//class InpatientVisit : Visit, IPayable
//{
//    public InpatientVisit(string name)
//        : base(name, 3000)
//    {
//    }

//    public override double CalculateBill()
//    {
//        return AddServiceCharge(BaseCharge + 2000);
//    }

//    public void MakePayment()
//    {
//        Console.WriteLine("Inpatient payment completed");
//    }

//    public string GetPaymentStatus()
//    {
//        return "Paid";
//    }
//}

//// Emergency visit
//class EmergencyVisit : Visit, IPayable
//{
//    public EmergencyVisit(string name)
//        : base(name, 5000)
//    {
//    }
//    public override double CalculateBill()
//    {
//        return AddServiceCharge(BaseCharge + 1500);
//    }
//    public void MakePayment()
//    {
//        Console.WriteLine("Emergency payment completed");
//    }
//    public string GetPaymentStatus()
//    {
//        return "Paid";
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        OutpatientVisit v1 = new OutpatientVisit("Jack");
//        InpatientVisit v2 = new InpatientVisit("Laksh");
//        EmergencyVisit v3 = new EmergencyVisit("Ajay");

//        Console.WriteLine("HOSPITAL BILLING SYSTEM");

//        Console.WriteLine(v1.PatientName + ": Rs." + v1.CalculateBill());
//        v1.MakePayment();
//        Console.WriteLine("Status: " + v1.GetPaymentStatus());

//        Console.WriteLine();
//        Console.WriteLine(v2.PatientName + ": Rs." + v2.CalculateBill());
//        v2.MakePayment();
//        Console.WriteLine("Status: " + v2.GetPaymentStatus());

//        Console.WriteLine();

//        Console.WriteLine(v3.PatientName + ": Rs." + v3.CalculateBill());
//        v3.MakePayment();
//        Console.WriteLine("Status: " + v3.GetPaymentStatus());
//    }
//}
#endregion

#region Task 5

// 5.Produce a bill summary through one polymorphic loop and explain one case where inheritance would be wrongly used.
// Abstract parent class
//abstract class Visit
//{
//    public string PatientName;

//    public Visit(string name)
//    {
//        PatientName = name;
//    }

//    public abstract double CalculateBill();
//}

//// Outpatient visit
//class OutpatientVisit : Visit
//{
//    public OutpatientVisit(string name) : base(name)
//    {
//    }

//    public override double CalculateBill()
//    {
//        return 500 + 200;
//    }
//}

//// Inpatient visit
//class InpatientVisit : Visit
//{
//    public InpatientVisit(string name) : base(name)
//    {
//    }

//    public override double CalculateBill()
//    {
//        return 2000 + 1500;
//    }
//}

//// Emergency visit
//class EmergencyVisit : Visit
//{
//    public EmergencyVisit(string name) : base(name)
//    {
//    }

//    public override double CalculateBill()
//    {
//        return 3000 + 2500;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Creating different visit objects
//        List<Visit> visits = new List<Visit>();
//        visits.Add(new OutpatientVisit("Jack"));
//        visits.Add(new InpatientVisit("Laksh"));
//        visits.Add(new EmergencyVisit("Ajay"));
//        double total = 0;

//        Console.WriteLine("HOSPITAL BILL SUMMARY");
//        // One polymorphic loop
//        foreach (Visit v in visits)
//        {
//            double bill = v.CalculateBill();

//            Console.WriteLine(
//                v.PatientName + " : Rs." + bill
//            );

//            total += bill;
//        }
//        Console.WriteLine("Total Hospital Revenue: Rs." + total);
//    }
//}

#endregion


