using AssignmentS004OOP.Delivery;
using AssignmentS004OOP.Interface;

namespace AssignmentS004OOP.Shipments
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {


        }
        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5);

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Ready.";
        //}
        public override string GetTrackingStatus()
        {
            return "In Transit";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");

            Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {this.EstimatedCost}");

        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override StandardShipment CopyShipment()
        {
            return new StandardShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination);
        }
        public override StandardShipment ShallowCopy()
        {
            return (StandardShipment)MemberwiseClone();
        }
        public override StandardShipment DeepCopy()
        {
            DeliveryAddress address = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new StandardShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, address);
        }
    }
}
