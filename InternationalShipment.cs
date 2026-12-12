using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class InternationalShipment : StandardShipment
    {
        public InternationalShipment(
            string trackingCode,
            
            string destinationCountry,
            decimal customsFee
            ) : base(trackingCode)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string destinationCountry ;

        public string DestinationCountry 
        {
            get { return destinationCountry; }
            set
            { 

                destinationCountry = string.IsNullOrWhiteSpace(value) ? "Invalid" : value; ;
            }
        }

        private decimal customsFee;
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                 customsFee =( value > 0) ? value : 0;
                
            }
        }

        // Override 
        public override decimal EstimatedCost
        {
            get { return (DeliveryFee + (Weight * 5) + customsFee); }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:C}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }


    }
}
