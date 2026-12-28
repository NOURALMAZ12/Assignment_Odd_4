```csharp
using System;
using System.Collections.Generic;

// ======================================================
// Q4 & Q5: Create ITrackable and IInsurable Interfaces
// ======================================================

// Q4: Create ITrackable Interface
public interface ITrackable
{
    string GetTrackingStatus();
}

// Q5: Create IInsurable Interface
public interface IInsurable
{
    decimal CalculateInsurance();
}


// ======================================================
// Q1 & Q2: Create Abstract Shipment Class
// ======================================================

// Q1: Make Shipment an Abstract Class
// Q2: Add Abstract EstimatedCost and PrintShipment Methods

public class DeliveryAddress
{
    public string City { get; set; }
    public string Country { get; set; }

    public DeliveryAddress(string city, string country)
    {
        City = city;
        Country = country;
    }
}

public abstract class Shipment : ITrackable, IInsurable
{
    public string TrackingCode { get; }
    public string Description { get; }
    public decimal Weight { get; }
    public decimal DeliveryFee { get; }

    public DeliveryAddress Destination { get; }

    public string Status { get; set; } = "Ready";

    // Constructor with Validation
    protected Shipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Tracking code is required");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required");

        if (weight <= 0)
            throw new ArgumentException("Weight must be positive");

        if (fee < 0)
            throw new ArgumentException("Fee cannot be negative");

        TrackingCode = code;
        Description = description;
        Weight = weight;
        DeliveryFee = fee;

        Destination = destination ??
            throw new ArgumentNullException(nameof(destination));
    }

    // Q2: Abstract Property
    public abstract decimal EstimatedCost { get; }

    // Q2: Abstract Method
    public abstract void PrintShipment();

    // Q5: Abstract Insurance Method
    public abstract decimal CalculateInsurance();

    // Q4: Implement GetTrackingStatus()
    public string GetTrackingStatus()
    {
        string verb = Status == "Delivered" ? "has been" : "is";

        return $"Shipment {TrackingCode} {verb} {Status}.";
    }
}


// ======================================================
// Q3: Update All Shipment Types
// ======================================================

// Q3: Create StandardShipment
// Insurance = 5% of EstimatedCost

public class StandardShipment : Shipment
{
    public StandardShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        DeliveryAddress dest)
        : base(code, desc, weight, fee, dest)
    {
    }

    // Override EstimatedCost
    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5;

    // Override CalculateInsurance
    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.05m;

    // Override PrintShipment
    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");

        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0} EGP\n");
    }
}


// Q3: Create ExpressShipment
// Insurance = 8% of EstimatedCost

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; }

    public ExpressShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        DeliveryAddress dest,
        decimal extraFee)
        : base(code, desc, weight, fee, dest)
    {
        ExtraFee = extraFee;
    }

    // Override EstimatedCost
    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + ExtraFee;

    // Override CalculateInsurance
    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.08m;

    // Override PrintShipment
    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment\n");

        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee:0} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0} EGP\n");
    }
}


// Q3: Create InternationalShipment
// Insurance = 12% of EstimatedCost

public class InternationalShipment : Shipment
{
    public decimal CustomsFee { get; }

    public InternationalShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        DeliveryAddress dest,
        decimal customsFee)
        : base(code, desc, weight, fee, dest)
    {
        CustomsFee = customsFee;
    }

    // Override EstimatedCost
    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + CustomsFee;

    // Override CalculateInsurance
    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.12m;

    // Override PrintShipment
    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment\n");

        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination Country : {Destination.Country}");
        Console.WriteLine($"Estimated Cost : {EstimatedCost:0} EGP\n");
    }
}


// ======================================================
// Q6: Create DeliveryReport
// ======================================================

public class DeliveryReport
{
    // Q6: PrintShipment() using ITrackable
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    // Q6: PrintInsurance() using IInsurable
    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine(
            $"{Name(shipment)} Insurance : {shipment.CalculateInsurance():0.00} EGP"
        );
    }

    // Get Shipment Name
    static string Name(IInsurable s)
    {
        return s.GetType().Name.Replace(
            "Shipment",
            " Shipment"
        );
    }
}


// ======================================================
// Q7: Update DeliveryCenter
// Add PrintTrackingStatuses() using ITrackable
// ======================================================

public class DeliveryCenter
{
    private readonly List<Shipment> shipments = new();

    // Add Shipment
    public void AddShipment(Shipment s)
    {
        shipments.Add(s);
    }

    // Print All Shipments
    public void PrintAll()
    {
        foreach (Shipment s in shipments)
        {
            s.PrintShipment();

            Console.WriteLine(
                "------------------------------------------"
            );
        }
    }

    // Q7: Print Tracking Statuses using ITrackable
    public void PrintTrackingStatuses()
    {
        foreach (ITrackable t in shipments)
        {
            Console.WriteLine(t.GetTrackingStatus());
        }
    }
}


// ======================================================
// Q8: Main() Checklist (a → i)
// ======================================================

class Program
{
    static void Main()
    {
        const string line =
            "==========================================";

        // Q8 (a): Create StandardShipment
        StandardShipment s1 = new StandardShipment(
            "SH001",
            "Laptop",
            3,
            80,
            new DeliveryAddress("Cairo", "Egypt")
        );

        // Q8 (b): Create ExpressShipment
        // Set Status to Out for Delivery
        ExpressShipment s2 = new ExpressShipment(
            "SH002",
            "Phone",
            2,
            60,
            new DeliveryAddress("Giza", "Egypt"),
            30
        )
        {
            Status = "Out for Delivery"
        };

        // Q8 (c): Create InternationalShipment
        // Set Status to Delivered
        InternationalShipment s3 = new InternationalShipment(
            "SH003",
            "Parts",
            8,
            150,
            new DeliveryAddress("Berlin", "Germany"),
            70
        )
        {
            Status = "Delivered"
        };

        // Q8 (d): Create DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // Q8 (e): Add all Shipments to DeliveryCenter
        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        // Q8 (f): Print All Shipments
        Console.WriteLine(
            $"{line}\nDelivery Center\n{line}\n"
        );

        center.PrintAll();

        // Q8 (g): Print Tracking Statuses
        Console.WriteLine(
            $"{line}\nTracking Status\n"
        );

        center.PrintTrackingStatuses();

        // Create DeliveryReport
        DeliveryReport report = new DeliveryReport();

        // Q8 (h): Print Insurance for all Shipments
        Console.WriteLine(
            $"{line}\nInsurance\n"
        );

        foreach (Shipment s in new Shipment[] { s1, s2, s3 })
        {
            report.PrintInsurance(s);
        }

        // Q8 (i): Create ITrackable Array
        Console.WriteLine(
            $"{line}\nITrackable[] Array"
        );

        ITrackable[] trackables = { s1, s2, s3 };

        foreach (ITrackable t in trackables)
        {
            report.PrintShipment(t);
        }

        // Create IInsurable Array
        Console.WriteLine(
            $"{line}\nIInsurable[] Array"
        );

        IInsurable[] insurables = { s1, s2, s3 };

        foreach (IInsurable i in insurables)
        {
            report.PrintInsurance(i);
        }

        // Final Message
        Console.WriteLine(
            $"{line}\nInterface Polymorphism Demonstrated Successfully."
        );
    }
}