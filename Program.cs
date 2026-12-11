using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using static C50_GSat_OOP01.Program.Shipment;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //Because deliveryadress is a value type, when a deliveryadress variable is copied into another variable, a new copy of the data is created and it doesn'taffect the original variable

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //Because customer is a reference type, when a customer variable is copied into another variable, both variables point to the same object in memory and the changes will be affected on both
            #endregion

            #region question 2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            //1. The fields are publiC which can be accessed directly from outside the class
            //2. There are no properties or methods to control access to the fields, which means that there is no way to validate getter or setter on the values.
            //3. The class does not provide any methods to perform operations on the data

            //b) How can private fields and public properties improve this design?
            //Private fields prevent direct access from outside the class. Public properties allowing for validation to be implemented when getting or setting the values.
            #endregion

            #region deliveryadress

            DeliveryAddress address1 =new DeliveryAddress("Cairo", "Maadi", 15);
            DeliveryAddress address2 = address1;

         
            address2.city = "Giza";
            address2.street = "October";
            address2.BuildingNumber = 20;

            Console.WriteLine(address1.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress());
            #endregion

            #region building in main

            
            DeliveryCenter center = new DeliveryCenter();

 
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for Shipment {i + 1}");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                int weight = int.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Shipment shipment = new Shipment();

                shipment.setDescription(description);
                shipment.setWeight(weight);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added");
                else
                    Console.WriteLine("Delivery Center is full");
            }

            Console.WriteLine("All Shipments:");

            for (int i = 0; i < 3; i++)
            {
                Shipment s = center[i];

                Console.WriteLine($"Shipment {i + 1}");
                Console.WriteLine($"Tracking Code: {s.getTrackingCode()}");
                Console.WriteLine($"Description: {s.getDescription()}");
                Console.WriteLine($"Weight: {s.getweight()}");
                Console.WriteLine($"Delivery Fee: {s.getDeliveryFee()}");
                Console.WriteLine($"Estimated Cost: {s.EstimatedCost}");
            }

            Console.WriteLine("Enter tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (!string.IsNullOrEmpty(found.getTrackingCode()))
            {
                Console.WriteLine("\nShipment Found!");
                Console.WriteLine($"Tracking Code: {found.getTrackingCode()}");
                Console.WriteLine($"Description: {found.getDescription()}");
                Console.WriteLine($"Weight: {found.getweight()}");
                Console.WriteLine($"Delivery Fee: {found.getDeliveryFee()}");
                Console.WriteLine($"Estimated Cost: {found.EstimatedCost}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            #endregion
        }
        #region part 2:q1
        public struct DeliveryAddress
        {
            public String city;
            public String street;
            public int BuildingNumber;
            
            public DeliveryAddress(String City,String Street,int buildingNumber)
            {
                city = City;
                street = Street;
                BuildingNumber = buildingNumber;
            }
            public string GetFullAddress()
            {
                return $"{street} {BuildingNumber}, {city}";
            }

        }

        #endregion

            #region part 2 :q2

        public struct Shipment
        {
            private string TrackingCode;

            private string Description;

            private int Weight;

            private decimal DeliveryFee;

            public DeliveryAddress Destination;
            private object get;

            public string getTrackingCode()
            {
                return TrackingCode;
            }
            public string getDescription()
            {
                return Description;
            }
            public int getweight()
            {
                return Weight;
            }
            public decimal getDeliveryFee()
            {
                return DeliveryFee;
            }

            private void setTrackingCode(string trackingcode)
            {
                if (string.IsNullOrWhiteSpace(trackingcode))
                {
                    Console.WriteLine("Tracking code cannot be null or empty");
                }
                else
                    TrackingCode = trackingcode;
            }
            public void setDescription(string description) {
                if (string.IsNullOrWhiteSpace(description)) 
                { 
                    Console.WriteLine("Description cannot be null or empty");
                }
                else
                    Description = description;
            }
            public void setWeight(int weight)
            {
                if (weight >0)
                {
                    Weight = weight;
                }
                else
                    Console.WriteLine("Weight must be greater than zero");
            }
            private void setDeliveryFee(decimal deliveryfee)
            {
                if (deliveryfee > 0)
                {
                    DeliveryFee = deliveryfee;
                }
                else
                    Console.WriteLine("Delivery fee must be greater than zero");
            }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }


            public struct DeliveryCenter
            {
            private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
                {
                    shipments = new Shipment[10];
                    count = 0;
                }

                public Shipment this[int index]
                {
                    get
                    {
                        if (index >= 0 && index < count)
                            return shipments[index];

                        return default;
                    }

                    set
                    {
                        if (index >= 0 && index < count)
                            shipments[index] = value;
                    }
                }

                public Shipment this[string trackingCode]
                {
                    get
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (shipments[i].getTrackingCode() == trackingCode)
                                return shipments[i];
                        }

                        return default;
                    }
                }

                public bool AddShipment(Shipment shipment)
                {
                    if (count >= 10)
                        return false;

                    shipments[count] = shipment;
                    count++;

                    return true;
                }

            }

        }
        #endregion

    }
}
