using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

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

            DeliveryAddress address1 =new DeliveryAddress("Cairo", "Maadi", 15);
            DeliveryAddress address2 = address1;

         
            address2.city = "Giza";
            address2.street = "October";
            address2.BuildingNumber = 20;

            Console.WriteLine(address1.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress());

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

    }
}
