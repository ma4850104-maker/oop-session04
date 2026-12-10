/*
Q1 
a:Abstraction means hiding unnecessary details and showing only the important information.
b:Because it makes code easier to understand, reduces complexity, and hides unnecessary details.

Q2
A:Abstract Class can contain fields, constructors, and methods.
Interface contains contracts that classes must implement.

B:When different classes need to share the same methods without sharing the same parent class.
c:No, a class cannot inherit from multiple classes.
Yes, a class can implement multiple interfaces.
=====================================================================
*/



using System;

struct DeliveryAddress
{
    public string City;
    public string Street;
}

interface ITrackable
{
    string GetTrackingStatus();
}

interface IInsurable
{
    decimal CalculateInsurance();
}

abstract class Shipment : ITrackable, IInsurable
{
    public string TrackingCode { get; set; }
    public string Description { get; set; }
    public decimal Weight { get; set; }
    public decimal DeliveryFee { get; set; }
    public DeliveryAddress Destination { get; set; }

    public Shipment(string code, string desc, decimal weight, decimal fee)
    {
        TrackingCode = code;
        Description = desc;
        Weight = weight;
        DeliveryFee = fee;
    }

    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();

    public abstract string GetTrackingStatus();

    public abstract decimal CalculateInsurance();

    public void UpdateWeight(decimal weight)
    {
        Weight = weight;
    }

    public void UpdateWeight(decimal weight, decimal packing)
    {
        Weight = weight + packing;
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc, decimal weight, decimal fee)
        : base(code, desc, weight, fee)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }

    public override string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is Ready.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

class ExpressShipment : Shipment
{
    public decimal ExtraFee;

    public ExpressShipment(string code, string desc, decimal weight,
        decimal fee, decimal extra)
        : base(code, desc, weight, fee)
    {
        ExtraFee = extra;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + ExtraFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }

    public override string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is Out for Delivery.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}

class InternationalShipment : Shipment
{
    public string Country;
    public decimal CustomsFee;

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country, decimal customs)
        : base(code, desc, weight, fee)
    {
        Country = country;
        CustomsFee = customs;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + CustomsFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Destination Country : " + Country);
        Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
    }

    public override string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " has been Delivered.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report");
    }
}

sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string desc,
        decimal weight, decimal fee)
        : base(code, desc, weight, fee)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
    }

    public override string GetTrackingStatus()
    {
        return "Shipment Completed";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country, decimal customs)
        : base(code, desc, weight, fee, country, customs)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report");
    }
}

class Driver
{
    public int DriverId;
    public string FullName;
    public string PhoneNumber;
}

class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine("Insurance: " +
            shipment.CalculateInsurance() + " EGP");
    }
}

class DeliveryCenter
{
    public Driver Driver;

    Shipment[] shipments = new Shipment[20];
    int count = 0;

    public void AddShipment(Shipment s)
    {
        shipments[count] = s;
        count++;
    }

    public Shipment this[int index]
    {
        get { return shipments[index]; }
    }

    public Shipment this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            }

            return null;
        }
    }

    public void RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                count--;
                break;
            }
        }
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("Delivery Center");

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
            Console.WriteLine("----------------------");
        }
    }

    public void PrintTrackingStatuses()
    {
        for (int i = 0; i < count; i++)
        {
            ITrackable s = shipments[i];
            Console.WriteLine(s.GetTrackingStatus());
        }
    }
}

class Program
{
    static void Main()
    {
        StandardShipment s1 =
            new StandardShipment("SH001", "Laptop", 3, 80);

        ExpressShipment s2 =
            new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30);

        InternationalShipment s3 =
            new InternationalShipment("SH003", "Television",
            8, 120, "Germany", 100);

        DeliveryCenter center = new DeliveryCenter();

        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        // Print Shipment Details
        center.PrintAllShipments();

        DeliveryReport report = new DeliveryReport();

        // Print Tracking Status
        Console.WriteLine("\nTracking Status");

        center.PrintTrackingStatuses();

        // Print Insurance
        Console.WriteLine("\nInsurance");

        report.PrintInsurance(s1);
        report.PrintInsurance(s2);
        report.PrintInsurance(s3);

        // ITrackable Array
        ITrackable[] trackList = { s1, s2, s3 };

        Console.WriteLine("\nITrackable Array");

        for (int i = 0; i < trackList.Length; i++)
        {
            Console.WriteLine(trackList[i].GetTrackingStatus());
        }

        // IInsurable Array
        IInsurable[] insuranceList = { s1, s2, s3 };

        Console.WriteLine("\nIInsurable Array");

        for (int i = 0; i < insuranceList.Length; i++)
        {
            Console.WriteLine(insuranceList[i].CalculateInsurance());
        }

        Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
    }
}

