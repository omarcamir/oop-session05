using AssignmentS004OOP.Interface;

namespace AssignmentS004OOP.Delivery
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($"tracking status of {shipment.GetType().Name} is : {shipment.GetTrackingStatus()}");
        }
        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance of {shipment.GetType().Name} is : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
