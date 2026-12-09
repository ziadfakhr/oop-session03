using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem.Models
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        
        public DeliveryAddress Destination { get; private set; }

        // Virtual
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid Description");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than 0");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery Fee must be greater than 0");

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Overload 1
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Overload 2
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        
        protected void PrintField(string label, string value, int labelWidth = 14)
        {
            Console.WriteLine(label.PadRight(labelWidth) + ": " + value);
        }

        
        protected void PrintBaseFields(int labelWidth = 14)
        {
            PrintField("Tracking Code", TrackingCode, labelWidth);
            PrintField("Description", Description, labelWidth);
            PrintField("Weight", $"{Weight} KG", labelWidth);
            PrintField("Delivery Fee", $"{DeliveryFee} EGP", labelWidth);
            PrintField("Destination", Destination.GetFullAddress(), labelWidth);
        }

        // Virtual
        public virtual void PrintShipment()
        {
            PrintBaseFields();
            PrintField("Estimated Cost", $"{EstimatedCost} EGP");
        }
    }
}