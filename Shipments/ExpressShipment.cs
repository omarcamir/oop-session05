using AssignmentS004OOP.Delivery;
using AssignmentS004OOP.Interface;

namespace AssignmentS004OOP.Shipments
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return this.extraFee; }
            set
            {
                if (value >= 0)
                {
                    this.extraFee = value;

                }
            }
        }
        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5) + this.ExtraFee;


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.ExtraFee = extraFee;


        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {this.EstimatedCost}");
            Console.WriteLine($"Extra Fee: {this.ExtraFee}");
        }

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} Out for Delivery";
        //}

        public override string GetTrackingStatus()
        {
            return "Out For Delivery";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override ExpressShipment CopyShipment()
        {
            return new ExpressShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination, this.ExtraFee);
        }

        public override ExpressShipment ShallowCopy()
        {
            return (ExpressShipment)MemberwiseClone();
        }
        public override ExpressShipment DeepCopy()
        {
            DeliveryAddress address = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new ExpressShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, address, this.ExtraFee);
        }
    }
}
