namespace AssignmentS004OOP.Shipments
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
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

        public abstract string GetTrackingStatus();
    }
}
