
using System;

namespace Assignment6
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        private string centerName;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            count = 0;
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < count)
                    shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length || shipment == null)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }

        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    // Shift elements to the left
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        // Print All Shipments
        public void PrintAllShipments()
        {
            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            foreach (var shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    
                }
            }
        }
    }
}
