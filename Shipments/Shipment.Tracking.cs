namespace AssignmentS004OOP.Shipments
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string trackingStatus;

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

        public string TrackingStatus
        {
            get
            {
                return this.trackingStatus;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.trackingStatus = value;
                }
            }
        }

        public abstract string GetTrackingStatus();

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}