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
        }
    }
}
