using AssignmentS004OOP.Delivery;
using AssignmentS004OOP.Interface;

namespace AssignmentS004OOP.Shipments
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get
            {
                return this.destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.destinationCountry = value;

                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return this.customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    this.customsFee = value;

                }
            }

        }

        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5) + this.CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.DestinationCountry = destinationCountry;
            this.CustomsFee = customsFee;

        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");

            Console.WriteLine($"Destination Country: {this.DestinationCountry}");
            Console.WriteLine($"Customs Fee: {this.CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report");
            Console.WriteLine($"Country: {this.DestinationCountry}");
            Console.WriteLine($"Customs Fee: {this.CustomsFee}");

        }

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} has been Delivered.";
        //}

        public override string GetTrackingStatus()
        {
            return "Delivered";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override InternationalShipment CopyShipment()
        {
            return new InternationalShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination, this.DestinationCountry, this.CustomsFee);
        }

        public override InternationalShipment ShallowCopy()
        {
            return (InternationalShipment)MemberwiseClone();
        }
        public override InternationalShipment DeepCopy()
        {
            DeliveryAddress address = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new InternationalShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, address, this.DestinationCountry, this.CustomsFee);
        }
    }
}
