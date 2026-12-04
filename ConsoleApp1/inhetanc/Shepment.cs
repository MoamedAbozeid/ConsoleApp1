using System;

public class Shipment
{
	public Class1()
	{
        {

    private string trackingCode;

    private string description;

    private decimal weight;

    private decimal deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode

    {

        get

        {

            return trackingCode;

        }

        set

        {

            if (!string.IsNullOrWhiteSpace(value))

            {

                trackingCode = value;

            }

        }

    }

    public string Description

    {

        get

        {

            return description;

        }

        set

        {

            if (!string.IsNullOrWhiteSpace(value))

            {

                description = value;

            }

        }

    }

    public decimal Weight

    {

        get

        {

            return weight;

        }

        set

        {

            if (value > 0)

            {

                weight = value;

            }

        }

    }

    public decimal DeliveryFee

    {

        get

        {

            return deliveryFee;

        }

        set

        {

            if (value > 0)

            {

                deliveryFee = value;

            }

        }

    }

    public virtual decimal EstimatedCost

    {

        get

        {

            return DeliveryFee + (Weight * 5);

        }

    }

    public Shipment(string trackingCode)

    {

        TrackingCode = trackingCode;

        Description = "Unknown";

        Weight = 1;

        DeliveryFee = 50;

        Destination = new DeliveryAddress();

    }

    public Shipment(

        string trackingCode,

        string description,

        decimal weight,

        decimal deliveryFee,

        DeliveryAddress destination)

    {

        TrackingCode = trackingCode;

        Description = description;

        Weight = weight;

        DeliveryFee = deliveryFee;

        Destination = destination;

    }

    public void UpdateDeliveryFee(decimal newFee)

    {

        if (newFee > 0)

        {

            DeliveryFee = newFee;

        }

    }

    public virtual void PrintShipment()

    {

        Console.WriteLine($"Tracking Code : {TrackingCode}");

        Console.WriteLine($"Description   : {Description}");

        Console.WriteLine($"Weight        : {Weight} KG");

        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");

        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

    }

}
	}
}
