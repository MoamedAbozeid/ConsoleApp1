using System.ComponentModel;

namespace instructor
{
    public struct Shipment
    {

        private string description;
        private double weight;
        private decimal deliveryFee;

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("invalid value");
                }
                else
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set { deliveryFee = value; }
        }

        public Shipment(string description, double weight, decimal deliveryFee)
        {
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
        }
     public string GettoString()
        {
            return $"Description: {description}, Weight: {weight}, Delivery Fee: {deliveryFee}";
        }







}
}