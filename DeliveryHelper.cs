using Assignment6;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    // we made it static class because we don't need to create an instance of it, we just need to use its methods
    // we didn't study it yet but we will study it in the next session and I have a background in programming so I know it and I want to use it here to make the code cleaner and more organized
}
