using Assignment7;

namespace Assignment6;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 01 : Theoretical Questions
        //Q01
        // a)method overloading is the ability to define multiple methods with the same name but different parameter lists (number, type, or order of parameters) within the same class
        //   method overriding is the ability of a derived class to provide a specific implementation of a method that is already defined in its base class. The method in the derived class must have the same name, return type, and parameter list as the method in the base class
        // b) static binding is the process of resolving method calls at compile time based on the declared type of the object. It is used for method overloading and is determined by the compiler
        //    dynamic binding is the process of resolving method calls at runtime based on the actual type of the object. It is used for method overriding and is determined by the runtime environment

        //Q02
        // a)sealed kayword is used to prevent a class from being inherited or a method from being overridden. It is used to restrict further derivation and ensure that the implementation remains unchanged
        // b)sealed classes are used when you want to create a class that cannot be extended or modified. This can be useful for security reasons, to enforce encapsulation
        //   sealed methods are used when you want to prevent a derived class from overriding a specific method. This can be useful when you want to provide a final implementation of a method that should not be changed by subclasses
        // c) sealed methods can't be overridden in derived classes, but they can still be called and used. Sealed methods can be useful when you want to provide a specific implementation of a method that should not be changed by subclasses, but still allow the method to be used in the base class or other derived classes
        #endregion

        #region Part 02 : Practical
        //Smart Delivery Management System 

        // 5  Class Relationships 
        // we didn't study it yet but we will study it in the next session


        // we didn;t make driver 
        // 1. Create DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        Console.Write("Enter Center Name: ");
        center.CenterName = Console.ReadLine();

        // 2. Create StandardShipment
        Console.Write("Enter Tracking Code: ");
        string standardCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string standardDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal standardWeight = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter Delivery Address:");
        DeliveryAddress standardAddress =  ReadAddress();   // console.ReadLine(); dosen't work in this case so we need to create a method to read the address

        StandardShipment standard = new StandardShipment(standardCode);

        standard.Description = standardDescription;
        standard.Weight = standardWeight;
        standard.Destination = standardAddress;

        // 3. Create ExpressShipment
        Console.Write("Enter Tracking Code: ");
        string expressCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string expressDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal expressWeight = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Delivery Fee: ");
        decimal expressFee = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Extra Fees: ");
        decimal extraFees = decimal.Parse(Console.ReadLine());

        DeliveryAddress expressAddress = ReadAddress();

        ExpressShipment express = new ExpressShipment(
            expressCode,
            extraFees
        );

        // 4. Create InternationalShipment
        Console.Write("Enter Tracking Code: ");
        string internationalCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string internationalDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal internationalWeight = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Delivery Fee: ");
        decimal internationalFee = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Destination Country: ");
        string country = Console.ReadLine();

        Console.Write("Enter Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress internationalAddress = ReadAddress();

        InternationalShipment international =
            new InternationalShipment(
                internationalCode,
                country,
                customsFee
            );

        // 5. Add Shipments to DeliveryCenter
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // 6. Print All Shipments
        Console.WriteLine(" All Shipments ");
        Console.WriteLine("Center Name: " + center.CenterName);

        center.PrintAllShipments();

        // 7. print shipment details
        Console.WriteLine(" Shipment Details ");
        foreach (var shipment in new Shipment[] { standard, express, international })
        {
            DeliveryHelper.PrintShipmentDetails(shipment);
        }

        // 8. two weightupdate
        Console.WriteLine(" Update Shipment Weight ");
        standard.WeightUpdate(standard.Weight + 2);
        standard.WeightUpdate(standard.Weight + 2 , 3);

        // 9. Shipment[] holding mixed types 
        Shipment[] mixedShipments = new Shipment[] { standard, express, international };
        foreach (var shipment in mixedShipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
        }


        //// 9. Search using String Indexer
        //Console.WriteLine(" Search Shipment ");

        //Console.Write("Enter Tracking Code to Search: ");
        //string searchCode = Console.ReadLine();

        //Shipment found = center[searchCode];

        //if (found != null)
        //{
        //    Console.WriteLine("\nShipment Found:");
        //    found.PrintShipment();
        //}
        //else
        //{
        //    Console.WriteLine("Shipment Not Found!");
        //}

        //// 10. Remove Shipment
        //Console.WriteLine(" Remove Shipment ");

        //Console.Write("Enter Tracking Code to Remove: ");
        //string removeCode = Console.ReadLine();

        //bool removed = center.RemoveShipment(removeCode);

        //if (removed)
        //    Console.WriteLine("Shipment Removed Successfully!");
        //else
        //    Console.WriteLine("Shipment Not Found!");

        //// 11. Print Remaining Shipments
        //Console.WriteLine(" Remaining Shipments ");

        //center.PrintAllShipments();

        //Console.ReadKey(); // Wait for user input before closing the console window 


        // Read Delivery Address
        static DeliveryAddress ReadAddress()
        {
            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.Write("Enter Street: ");
            string street = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            return new DeliveryAddress(city, street, buildingNumber);
        }




        #endregion
    }
}
