using System;
using System.Collections.Generic;
using System.Text;


namespace SmartDeliveryManagementSystem.Models
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra Fee cannot be negative.");

            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();

            PrintBaseFields();
            PrintField("Extra Fee", $"{ExtraFee} EGP");
            PrintField("Estimated Cost", $"{EstimatedCost} EGP");
        }
    }
}