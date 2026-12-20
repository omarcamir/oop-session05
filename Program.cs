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





        }
    }
}
