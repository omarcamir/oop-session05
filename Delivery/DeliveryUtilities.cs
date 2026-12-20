namespace AssignmentOOP005.Delivery
{
    internal static class DeliveryUtilities
    {

        public static void PrintSeparator()
        {
            Console.WriteLine("\n==========================================");
        }
        //public static void PrintSystemTitle()
        //{
        //    Console.WriteLine("\nDelivery Center");
        //}

        public static void PrintSystemTitle()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("\nDelivery Center");
            DeliveryUtilities.PrintSeparator();
        }

    }
}
