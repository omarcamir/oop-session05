using AssignmentS004OOP.Delivery;

namespace AssignmentS004OOP.Shipments
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment()
        {
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {this.EstimatedCost}");
        }

        public override string GetTrackingStatus()
        {
            return "Completed";
        }
        public override CompletedShipment CopyShipment()
        {
            return new CompletedShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination);
        }

        public override CompletedShipment ShallowCopy()
        {
            return (CompletedShipment)MemberwiseClone();
        }
        public override CompletedShipment DeepCopy()
        {
            DeliveryAddress address = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new CompletedShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, address);
        }
    }
}
