namespace AssignmentS004OOP.Delivery
{
    public class DeliveryAddress
    {
        private string city;
        private string street;

        private int buildingNumber;

        public string City
        {
            get { return city; }
            set { city = value; }
        }

        public string Street
        {
            get { return street; }
            set { street = value; }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            set { buildingNumber = value; }
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public DeliveryAddress()
        {
            this.city = "Unknown";
            this.street = "Unknown";
            this.buildingNumber = 0;
        }

        public string GetFullAddress()
        {
            return $"City: {city}, Street: {street}, Building Number: {buildingNumber}";
        }
    }

}
