#region Q1
//question 1
//A) When assigning one object variable to another both will point to the same place in heap
//B) no the new object will point to the old one in memory
//C) copying an object creates a new place in heap but doesnt point to the same old object
#endregion

#region Q2
//question 2
//A) Shallow Copy creates a new object and copies value-type and on the reference type it makes the reference variable point to the same place n heap
//B) Deep Copy creates a new object and creates independent copies of all reference-type objects inside it
//C) In a Shallow Copy reference type members still point to the same shared object in memory
//D) In a Deep Copy new separate objects are allocated for reference-type members
//E) When an object contains  reference type data like a DeliveryAddress or a list of items and we want to modify the copy
#endregion

#region Q3
//question 3
//A)  static field belongs to the class itself and is shared across all instances and an instance field belongs to each individual object separately
//B)  static method belongs to the class and is called using the class name
//C)  static constructor initializes static fields and runs automatically once before the class is used for the first time
//D)  static class can only contain static members and cannot be instantiated using new or inherited
#endregion

using ConsoleApp5;
using System;

#region Del_adress
public class DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    private int _buildingNumber;
    public int BuildingNumber
    {
        get
        {
            return _buildingNumber;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("building number cant be negative !!");
                _buildingNumber = 0;
            }
            else
            {
                _buildingNumber = value;
            }
        }
    }

    public DeliveryAddress(string City, string Street, int BuildingNumber)
    {
        this.City = City;
        this.Street = Street;
        this._buildingNumber = 0;
        this.BuildingNumber = BuildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{City} , {Street} , {BuildingNumber}";
    }
}
#endregion

#region Driver
public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
#endregion

#region shipment
public abstract class Shipment
{
    public static int TotalShipmentsCreated;

    private string _TrackingCode;
    private string _Description;
    private decimal _weight;
    private decimal _DeliveryFee;
    private DeliveryAddress _Destination;

    public string TrackingStatus { get; protected set; } = "In Transit";

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    public string TrackingCode
    {
        get
        {
            return _TrackingCode;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid TrackingCode.");
            }
            else
            {
                _TrackingCode = value;
            }
        }
    }

    public string Description
    {
        get
        {
            return _Description;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Description.");
            }
            else
            {
                _Description = value;
            }
        }
    }

    public decimal Weight
    {
        get
        {
            return _weight;
        }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid Weight.");
            }
            else
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get
        {
            return _DeliveryFee;
        }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid DeliveryFee.");
            }
            else
            {
                _DeliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination
    {
        get
        {
            return _Destination;
        }
        set
        {
            _Destination = value;
        }
    }

    public abstract decimal EstimatedCost { get; }

    public Shipment()
    {
        TotalShipmentsCreated++;
    }

    public Shipment(string trackingCode) : this()
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : this()
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        Weight = newWeight + extraPackingWeight;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        TrackingStatus = newStatus;
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }

    public Shipment ShallowCopy()
    {
        return (Shipment)this.MemberwiseClone();
    }

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)this.MemberwiseClone();
        if (this.Destination != null)
        {
            copy.Destination = new DeliveryAddress(
                this.Destination.City,
                this.Destination.Street,
                this.Destination.BuildingNumber
            );
        }
        return copy;
    }

    public Shipment CopyShipment()
    {
        return DeepCopy();
    }

    public abstract void PrintShipment();
}
#endregion

#region StandardShipment
public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
#endregion

#region ExpressShipment
public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal _ExtraFee;
    public decimal ExtraFee
    {
        get
        {
            return _ExtraFee;
        }
        set
        {
            if (value >= 0)
            {
                _ExtraFee = value;
            }
            else
            {
                Console.WriteLine("invalid extrafee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _ExtraFee; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
        TrackingStatus = "Out For Delivery";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Out for Delivery.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}
#endregion

#region InternationalShipment
public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private string _DestinationCountry;
    private decimal _CustomsFee;

    public string DestinationCountry
    {
        get
        {
            return _DestinationCountry;
        }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _DestinationCountry = value;
            }
            else
            {
                Console.WriteLine("invalid value");
            }
        }
    }

    public decimal CustomsFee
    {
        get
        {
            return _CustomsFee;
        }
        set
        {
            if (value >= 0)
            {
                _CustomsFee = value;
            }
            else
            {
                Console.WriteLine("invalid customs fee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
        TrackingStatus = "Delivered";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code      : {TrackingCode}");
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report generated for {TrackingCode} to {DestinationCountry}");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}
#endregion

#region PriorityInternationalShipment
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"Priority Customs Report generated for {TrackingCode} to {DestinationCountry}");
    }
}
#endregion

#region CompletedShipment
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }
}
#endregion

#region DeliveryCenter
public class DeliveryCenter
{
    public string CenterName { get; set; }
    public Driver Driver { get; set; }
    private Shipment[] _shipments = new Shipment[20];

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= _shipments.Length)
            {
                return null;
            }
            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
            {
                _shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return null;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    return _shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            return false;
        }

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==================================================\n");

        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
            }
        }
    }

    public void PrintTrackingStatuses()
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] is ITrackable t)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
    }
}
#endregion

#region DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}
#endregion

#region DeliveryReport
public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        if (shipment is StandardShipment)
        {
            Console.WriteLine($"Standard Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
        else if (shipment is ExpressShipment)
        {
            Console.WriteLine($"Express Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
        else if (shipment is InternationalShipment)
        {
            Console.WriteLine($"International Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
#endregion

#region DeliveryUtilities
public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
        Console.WriteLine("--------------------------------------------------");
    }

    public static void PrintSystemTitle()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("Smart Delivery Management System");
        Console.WriteLine("==================================================");
    }
}
#endregion

#region Program
class Program
{
    static void Main()
    {
        DeliveryUtilities.PrintSystemTitle();

        Console.WriteLine("Creating Shipments..");
        StandardShipment S = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Nasr City", 15));
        Console.WriteLine("Standard Shipment Created");

        ExpressShipment E = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Smouha", 10), 30);
        Console.WriteLine("Express Shipment Created");

        InternationalShipment I = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Giza", "Dokki", 5), "Germany", 100);
        Console.WriteLine("International Shipment Created");

        Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
        DeliveryUtilities.PrintSeparator();

        Console.WriteLine("Object Copying");
        Shipment assignedShipment = S;
        Console.WriteLine($"Original Shipment : {S.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
        Console.WriteLine($"Same Object: {ReferenceEquals(S, assignedShipment)}");
        DeliveryUtilities.PrintSeparator();

        Console.WriteLine("Shallow Copy");
        Shipment shallowCopy = S.ShallowCopy();
        Console.WriteLine($"Original Shipment Address: {S.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        shallowCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address: {S.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(S.Destination, shallowCopy.Destination)}");
        DeliveryUtilities.PrintSeparator();

        S.Destination.City = "Cairo";

        Console.WriteLine("Deep Copy");
        Shipment deepCopy = S.DeepCopy();
        Console.WriteLine($"Original Shipment Address: {S.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        deepCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address: {S.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
        Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(S.Destination, deepCopy.Destination)}");
        DeliveryUtilities.PrintSeparator();

        Console.WriteLine("Tracking Status");
        E.UpdateTrackingStatus("Out For Delivery");
        DeliveryUtilities.PrintSeparator();

        Console.WriteLine("Static Utilities");
        DeliveryCenter D = new DeliveryCenter();
        D.CenterName = "Cairo Main Center";
        D.Driver = new Driver(1, "Ahmed Mohamed", "01012345678");
        D.AddShipment(S);
        D.AddShipment(E);
        D.AddShipment(I);
        D.PrintAllShipments();
        Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
        DeliveryUtilities.PrintSeparator();

        Console.WriteLine("Assignment Completed");
    }
}
#endregion