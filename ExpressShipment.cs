using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class ExpressShipment : StandardShipment
    {
        public ExpressShipment(
            string trackingCode,
            decimal extraFees) : base(trackingCode)
        {
            ExtraFees = extraFees;
        }

        private decimal extraFees ;

        public decimal ExtraFees
        {
            get { return extraFees; }
            set 
            {
                extraFees = (value > 0) ? value : 0;
            }
        }

        // Override 
        public override decimal EstimatedCost
        {
            get { return (DeliveryFee + (Weight * 5) + extraFees); }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fees: {ExtraFees:C}");
        }




    }
}
