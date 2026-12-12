using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class StandardShipment : Shipment 
    {
        
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
                
        }

        // use the base class EstimatedCost property without any changes
        public override decimal EstimatedCost => base.EstimatedCost;

        // Override PrintShipment method to include additional information
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
        }




    }



}
