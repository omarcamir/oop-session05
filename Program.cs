using AssignmentOOP005.Delivery;
using AssignmentOOP005.Shipments.Extension;
using AssignmentS004OOP.Delivery;
using AssignmentS004OOP.Shipments;

namespace AssignmentOOP005
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 05 – Smart Delivery Management");

            //Console.WriteLine("\n Part 01 : Theoretical Questions");

            //Q1 Object Copying

            //a) What happens when you assign one object variable to another object variable?
            //Answer: 
            //it gets the same reference, it means that both refers to the same object. 
            // if you changed the values of one of them the other one gets the same changes.
            //----------------------


            //b) Does assigning one object to another create a new object? Explain.
            //Answer: 
            //No, it just copies the reference address which refers to the actual data in Heap
            //----------------------


            //c) What is the difference between copying an object and copying its reference ?
            //Answer: 

            //Copying the object: is to get a copy from the original data (Values).
            //Copying the reference: is to get a refrence of the address which refers to the original data , so both point to the same object
            //----------------------


            //==========================================================================================

            //Q2 Shallow Copy vs Deep Copy


            //a) What is a Shallow Copy?
            //Answer:
            // Shallow Copy is to create a new object which copies all value type fields.
            // but if the object contains refrence type fields it only copies their refrences. 
            //----------------------

            //b) What is a Deep Copy?
            //Answer: 
            // Deep Copy is to create a new object which copies value type fields and also copies a new object from reference type fields.
            //----------------------

            //c) What happens to reference-type members when a Shallow Copy is created?
            //Answer: 
            // it copies thier reference address only
            //----------------------

            //d) What happens to reference-type members when a Deep Copy is created?
            //Answer: it copies a new object from the reference type members
            //----------------------

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //Answer: when we have reference types inside the class, so it copies all fields into a new object which has its news address
            // so if you changed the orignal one it doesn't change the copy

            // We have an Employee class contains value type fields  : string Name, int Age
            // and also have refernce types fields like : Address empAddress; 

            // Employee e1 = new Employee ("Ahmed", 30, new Address("Cairo") );
            //----------------------


            //==========================================================================================

            //Q3 Static Members

            //a) What is a static field, and how is it different from an instance field ?
            //Answer:
            //  static field: is one copy shared for all object, you create it once then it exist for the lifetime of the app.
            //  instance field: every object has its own copy, you create it for each object,and it's exist for the lifetime of object.
            //----------------------


            //b) What is a static method? Can a static method directly access instance members?
            //Answer:
            // static method is a member belongs the the class itself not the object
            // it cannot access instance members directly 
            //----------------------


            //c) What is a static constructor, and when is it executed ?
            //Answer:
            // it's the constructor which we can't call it manually and it doesn't have access modifier or parameters
            // it runs automatically before any static member work.
            // it's used for only one time.
            // it's unique we can't create overloading.
            //----------------------


            //d) What is a static class? Can you create an object from a static class?
            //Answer:
            // static class is a class all it members are static members
            // No we can't create an object from a static class
            //----------------------

            //==========================================================================================

            //Q4 Extension Methods

            //  a) What is an Extension Method?
            //Answer:
            //  it means adding method to the classes or types which I have no access to edit it
            //  
            //----------------------
            // b) What keyword must be used in the first parameter of an extension method?
            //Answer:
            //  this
            //  
            //----------------------
            // c) Where must an extension method be declared?
            //Answer:
            //  inside a static class, and also to be static method
            //  
            //----------------------
            // d) Can an extension method access private members of the class it extends?
            //Answer:
            //  no the extension method accesses public members only not private or protected
            //  
            //----------------------

            //==========================================================================================

            //Q5 Partial Classes and Partial Methods

            //  a) What is a Partial Class?
            //Answer:
            //  it's a class seprated into different parts (different files).
            //  
            //----------------------
            //  b) Why would a developer split one class into multiple files?
            //Answer:
            // to allow the team members to work on the same class without conflicts
            // 
            //----------------------
            //  c) What is a Partial Method?
            //Answer:
            //  it's a method that its declaration can be in a part of a class and its implemetation in another part.
            //  
            //----------------------
            //  d) What happens if a declared partial method has no implementation?
            //Answer:
            // it's okay the app runs normally because it's declaration and calls are removed by the compiler
            //  
            //----------------------

            Console.WriteLine("\n Part 02 : Practical Questions");



            //1 Object Copying
            Console.WriteLine("\n 1 Object Copying");

            Shipment shipment1 = new StandardShipment("trk123", "Desc", 40, 56.6m, new DeliveryAddress("Cairo", "26july st", 23));

            Shipment shipment2 = shipment1;
            Shipment shipment3 = shipment1.CopyShipment();


            Console.WriteLine($"shp1 hash code: {shipment1.GetHashCode()}"); //12479570
            Console.WriteLine($"shp2 hash code: {shipment2.GetHashCode()}"); //12479570
            Console.WriteLine($"shp3 hash code: {shipment3.GetHashCode()}"); //28016690


            Console.WriteLine("========================");
            Console.WriteLine("\n 2 Shallow Copy");

            Shipment shipmentA = new StandardShipment("trk123", "Desc", 40, 56.6m, new DeliveryAddress("Cairo", "26july st", 23));

            Shipment shipmentB = shipmentA;
            Shipment shipmentC = shipmentA.ShallowCopy();


            Console.WriteLine($"shpA hash code: {shipmentA.GetHashCode()}"); //28672654
            Console.WriteLine($"shpB hash code: {shipmentB.GetHashCode()}"); //28672654
            Console.WriteLine($"shpC hash code: {shipmentC.GetHashCode()}"); //37200188

            Console.WriteLine("==================");

            Console.WriteLine($"DeliveryAddress (shpA) hash code: {shipmentA.Destination.GetHashCode()}"); //13840400
            Console.WriteLine($"DeliveryAddress (shpB) hash code: {shipmentB.Destination.GetHashCode()}"); //13840400
            Console.WriteLine($"DeliveryAddress (shpC) hash code: {shipmentC.Destination.GetHashCode()}"); //13840400

            Console.WriteLine("==================");

            shipmentC.Destination.City = "Giza";
            shipmentC.Destination.Street = "Faisal";
            shipmentC.Destination.BuildingNumber = 300;

            Console.WriteLine($"DeliveryAddress (shpA) hash code: {shipmentA.Destination.GetFullAddress()}");
            //DeliveryAddress(shpA) hash code: City: Giza, Street: Faisal, Building Number: 300
            Console.WriteLine($"Update DeliveryAddress (shpC) hash code: {shipmentC.Destination.GetFullAddress()}");
            //Update DeliveryAddress(shpC) hash code: City: Giza, Street: Faisal, Building Number: 300

            // both are updated

            Console.WriteLine("========================");
            Console.WriteLine("\n 3 Deep Copy");


            Shipment sh1 = new StandardShipment(
                    "SH001",
                    "Electronics",
                    3,
                    50,
                    new DeliveryAddress("Cairo", "26july st", 23)
                );

            Shipment sh2 = sh1.DeepCopy();

            Console.WriteLine($"ref sh1 == ref sh2?  {ReferenceEquals(sh1, sh2)}");
            Console.WriteLine($"ref Destination sh1 == ref Destination sh2? {ReferenceEquals(sh1.Destination, sh2.Destination)}");

            sh2.Destination.City = "Giza";

            Console.WriteLine(sh1.Destination.City);
            Console.WriteLine(sh2.Destination.City);

            Console.WriteLine("========================");
            Console.WriteLine("\n 4 Static Field");

            Shipment s1 = new StandardShipment("trk123", "Desc", 40, 56.6m, new DeliveryAddress("Cairo", "26july st", 23));
            Shipment s2 = new ExpressShipment("trk123", "Desc", 40, 56.6m, new DeliveryAddress("Cairo", "26july st", 23), 45m);
            Shipment s3 = new InternationalShipment("trk123", "Desc", 40, 56.6m, new DeliveryAddress("Cairo", "26july st", 23), "test", 34m);


            Console.WriteLine($"TotalShipmentsCreated : {Shipment.TotalShipmentsCreated}");

            Console.WriteLine("========================");
            Console.WriteLine("\n 5 Static Constructor");


            //Shipment System Initialized


            Console.WriteLine("========================");
            Console.WriteLine("\n 6 Static Method");

            Console.WriteLine($"Total Shipments Created: {Shipment.TotalShipmentsCreated}");


            Console.WriteLine("========================");
            Console.WriteLine("\n 7 Static Class");

            //DeliveryUtilities.PrintSeparator();
            //DeliveryUtilities.PrintSystemTitle();
            //DeliveryUtilities.PrintSeparator();


            DeliveryUtilities.PrintSystemTitle();


            Console.WriteLine("========================");
            Console.WriteLine("\n8 Extension Methods\r\n");


            Console.WriteLine(shipment1.GetSummary());

            Console.WriteLine($"Shipment 1 Is Delivered: {shipment1.IsDelivered()}");
            Console.WriteLine($"Shipment 2 Is Delivered: {shipment2.IsDelivered()}");



            Console.WriteLine("========================");
            Console.WriteLine("\n9 Partial Method\r\n");

            Shipment shipmentX = new StandardShipment(
                "SH001",
                "Electronics",
                3,
                50,
                new DeliveryAddress("Cairo", "26 July", 23)
            );

            shipmentX.UpdateTrackingStatus("Out For Delivery");

        }
    }
}
