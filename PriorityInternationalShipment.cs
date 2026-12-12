using Assignment6;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string destinationCountry,
            decimal customsFee
        ) : base(trackingCode, destinationCountry, customsFee)
        {
        }

        // Sealed Override Method
        public sealed override void GenerateCustomsReport()
        {
            \

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:C}");

            Console.WriteLine("Priority Processing: YES");
        }
    }
}
