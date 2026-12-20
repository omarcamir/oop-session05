using AssignmentS004OOP.Delivery;

namespace AssignmentS004OOP.Shipments
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public static int TotalShipmentsCreated = 0;

        public string TrackingCode
        {
            get
            {
                return this.trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.trackingCode = value;
                }
            }
        }
        public string Description
        {
            get
            {
                return this.description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.description = value;
                }

            }

        }
        public decimal Weight
        {
            get
            {
                return this.weight;
            }
            set
            {
                if (value > 0)
                {
                    this.weight = value;

                }

            }

        }
        public decimal DeliveryFee
        {
            get
            {
                return this.deliveryFee;
            }
            private set
            {

                if (value > 0)
                {
                    this.deliveryFee = value;

                }
            }
        }

        //public virtual decimal EstimatedCost => this.deliveryFee + (this.weight * 5);
        public abstract decimal EstimatedCost { get; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.TrackingCode = trackingCode;
            this.Description = description;
            this.Weight = weight;
            this.DeliveryFee = deliveryFee;
            this.Destination = destination;
            TotalShipmentsCreated++;

        }

        public Shipment(string trackingCode) : this(trackingCode, "unknown", 1, 50, new DeliveryAddress())
        {

        }
        public Shipment() : this("trackingCode", "unknown", 1, 50, new DeliveryAddress())
        {

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;

            }
        }

        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine($"TrackingCode: {this.trackingCode}");
        //    Console.WriteLine($"Description: {description}");
        //    Console.WriteLine($"Weight: {weight}");
        //    Console.WriteLine($"Delivery Fee: {deliveryFee}");
        //    Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
        //    Console.WriteLine($"Estimated Cost: {this.EstimatedCost}");
        //}
        public abstract void PrintShipment();

        public void WeightUpdate(decimal weight)
        {
            if (weight > 0)
            {
                this.Weight = weight;
            }
        }
        public void WeightUpdate(decimal weight, decimal extraPackingWeight)
        {
            if (weight > 0 && extraPackingWeight >= 0)
            {
                this.Weight = weight + extraPackingWeight;
            }
        }

        //internal object GetTrackingStatus()
        //{
        //    throw new NotImplementedException();
        //}
        public abstract string GetTrackingStatus();

        public abstract Shipment CopyShipment();
        public abstract Shipment ShallowCopy();
        public abstract Shipment DeepCopy();

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
    }



}
