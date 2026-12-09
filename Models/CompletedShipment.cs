using System;
using System.Collections.Generic;
using System.Text;


namespace SmartDeliveryManagementSystem.Models
{
    
    public sealed class CompletedShipment : Shipment
    {
        private DateTime deliveredAt;

        public DateTime DeliveredAt
        {
            get { return deliveredAt; }
            private set { deliveredAt = value; }
        }

        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            DateTime deliveredAt)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (deliveredAt > DateTime.Now)
                throw new ArgumentException("Delivered date cannot be in the future.");

            DeliveredAt = deliveredAt;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();

            PrintBaseFields();
            PrintField("Delivered At", DeliveredAt.ToString("yyyy-MM-dd"));
            PrintField("Estimated Cost", $"{EstimatedCost} EGP");
        }
    }
}