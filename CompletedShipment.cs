using Assignment6;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    // sealed class CompletedShipment
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }
        // Override 
        public override decimal EstimatedCost => 0;
        // Override 
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("This shipment is completed.");
        } 
    

    }
}
