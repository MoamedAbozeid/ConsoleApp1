
using System.ComponentModel;
using System.Drawing;
using System.Dynamic;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Versioning;
using System.Text;
using instructor;
namespace ConsoleApp1
{
    internal class Program

    {
     
        static void Main(string[] args)

        {
            {

                #region Question 1

            السؤال:

                Answer the following questions:

           a) What is the difference between a class and a struct?

             الإجابة:

          // cllass ,struct هما نوعان من أنواع البيانات في C#، لكن هناك اختلافات بينهما

                  //الـ class يعتبر Reference Type، بينما الـ struct يعتبر Value Type.

                  //عند نسخ struct يتم نسخ قيمة البيانات نفسها، لذلك كل متغير يكون له نسخة مستقلة.

            //اما عند نسخ class يتم نسخ الـ Reference الذي يشير إلى الـ Object، لذلك يمكن أن يشير أكثر من متغير إلى نفس الـ Object.

⸻

            b) Why are classes more suitable than structs for large applications?

         الإجابة:

                  //الـ Classes تكون أنسب في التطبيقات الكبيرة لأنها تدعم Inheritance و Polymorphism و Encapsulation بشكل أفضل، وتسمح بإنشاء علاقات بين الكلاسات وإعادة استخدام الكود.

                          //أما ال struct فهي مناسبة أكثر للبيانات الصغيرة التي تمثل قيمة واحدة أو Value Object.

#endregion

            public class Shipment

        {

            public string TrackingCode { get; set; }

        }

        public class ExpressShipment : Shipment

        {

            public decimal ExtraFee { get; set; }

        }
        a) Which class is the parent class?

        الإجابة:

        // الـ Shipment هي الـ Parent Class لأنها الكلاس التي يتم الوراثة منها.

⸻

           b) Which class is the child class?

      الإجابة:

          //   الـ ExpressShipment هي الـ Child Class لأنها ترث من Shipment.

⸻

             c) What members are inherited by ExpressShipment?

          الإجابة:

            //الـ ExpressShipment ترث أعضاء الـ Shipment،  (TrackingCode)وفي هذا المثال ترث

            d) Why is inheritance better than duplicating the same code in multiple classes?

          الإجابة:

                 //الـ Inheritance أفضل من تكرار نفس الكود لأنها تسمح بإعادة استخدام الكود الموجود في الـ Parent Class.

                 //وبذلك نقلل تكرار الكود، ونجعل البرنامج أسهل في التعديل والصيانة، لأن أي تعديل مشترك يمكن عمله في الـ Parent Class بدلًا من تكراره في أكثر من Class.

           #endregion
            #region Question 1 – Shipment Class

        المطلوب:

            Reuse your Shipment class from Assignment 01.

           The class should still contain:

         * TrackingCode → string
          * Description → string
           * Weight → decimal
          * DeliveryFee → decimal
          * Destination → DeliveryAddress

            ويجب الاحتفاظ بكل الـ validation rules الموجودة في Assignment 01.

               كما يجب الاحتفاظ بـ:

             * Constructor Overloading
               *EstimatedCost property
                * UpdateDeliveryFee()
                     * PrintShipment()
            #endregion
        #region Question 2 – StandardShipment

          المطلوب:
            Create a class named StandardShipment that inherits from Shipment.
            The class does not contain any additional properties.
            Create a constructor that initializes all inherited members using constructor chaining.

#endregion
                #region Question 3 – ExpressShipment
          المطلوب:
            Create a class named ExpressShipment that inherits from Shipment.
            The class contains an additional property:
            * ExtraFee → decimal
            The class overrides the EstimatedCost property to include the ExtraFee in the calculation.
            Create a constructor that initializes all inherited members and the ExtraFee using constructor chaining
        Great a constructor that initializes all inherited members and the ExtraFee using constructor chaining
    #endregion
       #region Question 4 – InternationalShipment

المطلوب:

            Create a class named InternationalShipment that inherits from Shipment.

            Add the following properties:
            * DestinationCountry → string
           * CustomsFee → decimal

                 Requirements:

          * DestinationCountry cannot be null, empty, or whitespace.
         * CustomsFee must be greater than or equal to 0.
    * Override the EstimatedCost property to include the customs fee.
        Great a constructor that initializes all inherited members and the new properties using constructor chaining.
    #endregion

    #region Question 5 – DeliveryCenter Class

          المطلوب:

           Extend your DeliveryCenter class.
        * The center can store up to 20 shipments.
      * The Shipment array must be private.
      * Keep the indexers from Assignment 01.
      * Keep the AddShipment() method from Assignment 01.

       Add the following methods:

         RemoveShipment

            Searches for a shipment using its tracking code.

            If found:

            * Remove the shipment.
            * Return true.

             Otherwise:

          * Return false.

           PrintAllShipments

          Print all remaining shipments.


    #endregion

    #region Question 6 – Main Program

         المطلوب:
               #endregion

    #region Question 6 – Main Program

                    المطلوب:

                  في الـ Main يتم إنشاء Delivery Center وإدخال ثلاثة أنواع من الـ Shipments:

                         1. Standard Shipment
                         2. Express Shipment
                        3. International Shipment

                 ثم  يتم عرض الـ shipments، وبعد ذلك البحث عن Shipment باستخدام الـ Tracking Code وحذفه، ثم عرض الـ remaining shipments

                Console.Write("Enter Delivery Center Name: ");

    string centerName = Console.ReadLine();

    DeliveryCenter center =

        new DeliveryCenter(centerName);

    DeliveryAddress address1 =

        new DeliveryAddress(

            "Cairo",

            "Tahrir Street",

            10);

    DeliveryAddress address2 =

        new DeliveryAddress(

            "Giza",

            "Faisal Street",

            20);

    DeliveryAddress address3 =

        new DeliveryAddress(

            "Cairo",

            "Nasr City",

            30);

    // Standard Shipment//l

    StandardShipment standardShipment =

        new StandardShipment(

            "SH001",

            "Laptop",

            3,

            80,

            address1);

    // Express Shipment

    ExpressShipment expressShipment =

        new ExpressShipment(

            "SH002",

            "Mobile Phone",

            2,

            60,

            address2,

            30);

    // International Shipment

    InternationalShipment internationalShipment =

        new InternationalShipment(

            "SH003",

            "Television",

            8,

            120,

            address3,

            "Germany",

            100);

// Add Shipments

if (center.AddShipment(standardShipment))

{

    Console.WriteLine("Shipment Added Successfully.");

}

if (center.AddShipment(expressShipment))

{

    Console.WriteLine("Shipment Added Successfully.");

}

if (center.AddShipment(internationalShipment))

{

    Console.WriteLine("Shipment Added Successfully.");

}

Console.WriteLine();

Console.WriteLine($"Delivery Center: {center.CenterName}");

Console.WriteLine();

Console.WriteLine("=== All Shipments ===");

center.PrintAllShipments();

// Search by Tracking Code

Console.Write("Enter Tracking Code to search: ");

string searchCode = Console.ReadLine();

Shipment foundShipment = center[searchCode];

if (foundShipment != null)

{

    Console.WriteLine("Shipment Found:");

    foundShipment.PrintShipment();

}

else

{

    Console.WriteLine("Shipment Not Found.");

}

// Remove Shipment

Console.WriteLine();

Console.Write("Enter Tracking Code to remove: ");

string removeCode = Console.ReadLine();

if (center.RemoveShipment(removeCode))

{

    Console.WriteLine("Shipment Removed Successfully.");

}

else

{

    Console.WriteLine("Shipment Not Found.");

}

// Remaining Shipments

Console.WriteLine();

Console.WriteLine("Remaining Shipments");

Console.WriteLine("===================");

center.PrintAllShipments();

}
        }

           