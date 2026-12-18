using AssignmentS004OOP.Interface;
using AssignmentS004OOP.Shipments;

namespace AssignmentS004OOP.Delivery
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] != null &&
                            shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }
                }

                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine("----------------------");
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (var shipment in shipments)
            {
                if (shipment != null && shipment is ITrackable trackable)
                {
                    Console.WriteLine($"Tracking Status of {shipment.TrackingCode}: {trackable.GetTrackingStatus()}");


                }

            }
        }
    }
}
