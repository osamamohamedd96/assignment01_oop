using assignment01_oop;

namespace assignment01_oop
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

    public class Shipment
    {
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private double weight = 1;
        private decimal deliveryFee = 50;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;

            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                TrackingCode = "UNKNOWN";
            }
        }

        // Constructor 2
        public Shipment(string trackingCode, string description,
            double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;

            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                TrackingCode = "UNKNOWN";
            }

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Print Shipment Information
        public void PrintShipment()
        {
            Console.WriteLine("TrackingCode: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("DeliveryFee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}

// Question 5: DeliveryCenter Class
public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];

    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }

            return null;
        }

        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    // String Indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    return shipments[i];
                }
            }

            return null;
        }
    }

    // Add Shipment
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            return false;
        }

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

internal class Program
{
    #region Q1
    /*
      Question 1
        Consider the following code:

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
        }
        public class Customer
        {
            public string Name;
        }

   a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
       Answer : its still the same cuz each var has the same copy of data

   b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
       Answer :Both variables refer to the same object. updates its value
    */
    #endregion

    #region Q2
    /*
        Question 2
        Consider the following class:

       public class Shipment
       {
          public string Description;
          public double Weight;
          public decimal DeliveryFee;
        }

         a) Identify at least three problems with this design from an encapsulation perspective.

        1 All fields are public, so anyone can access and modify them directly.

        2 There is no validation, so Weight can have a negative value.

        3 The class has no control over how its data is modified, which can lead to invalid data

         b) How can private fields and public properties improve this design?

            public class Shipment
           {
            private string description;
            private double weight;
            private decimal deliveryFee;
           }
    */
    #endregion
    static string ReadText(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid input. Try again.");
            }

        } while (string.IsNullOrWhiteSpace(value));

        return value;
    }

   
    static double ReadWeight(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Invalid weight. Enter a number greater than 0.");
        }
    }

    
    static decimal ReadFee(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Invalid fee. Enter a number greater than 0.");
        }
    }

   public static void Main(string[] args)
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

            string trackingCode = ReadText("TrackingCode: ");
            string description = ReadText("Description: ");
            double weight = ReadWeight("Weight: ");
            decimal deliveryFee = ReadFee("DeliveryFee: ");

            string city = ReadText("City: ");
            string street = ReadText("Street: ");

            int buildingNumber;

            Console.Write("Building Number: ");

            while (!int.TryParse(Console.ReadLine(), out buildingNumber))
            {
                Console.Write("Invalid number. Enter Building Number: ");
            }

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (center.AddShipment(shipment))
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            if (center[i] != null)
            {
                center[i].PrintShipment();
                Console.WriteLine("--------------------");
            }
        }

        string searchCode = ReadText("\nEnter a tracking code to search: ");


        Shipment foundShipment = center[searchCode];

        if (foundShipment != null)
        {
            Console.WriteLine("Shipment found: " + foundShipment.TrackingCode + " - " + foundShipment.Description);
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        Console.WriteLine("--- Struct Copy Test ---");

        DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.City = "Cairo";
        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
        Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
    }
}