using oop4;
using System.Data;

namespace oop04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*#region th_question1
            /*
             * hide implements of method 
             * to reduce redundancy
            #endregion
            */

            /* #region th_question2
             /*
              * because each class implements method in a  different way
              * i use abstraction to make every class implement in its own way
              * but the same signature
              * 
             #endregion*/

            /*#region question2
            /*
             *abstract class:with inheritance(is a relationship)
             *               has fields
             *               has property,abstract method,method,constructor
             *               allow public,private,protected
             *               
             *interface: not allowed to use fields,constructor
             *           has abstract method,default interface method 
             *           allow public , private for (default interface methid)
            #endregion*/

            /* #region question2
              *when classes(not is a relationship) need the same method with different implementation
             #endregion*/

            /* #region question3
               /*
                * inherit from one class 
                * implments one or more interfaces
             #endregion
             */

            #region practical
            DeliveryAddress address = new DeliveryAddress("---", ",,,", 1);
            StandardShipment standard = new StandardShipment("SH001","laptop",3,95,address,"ready");
            ExpressShipment express = new ExpressShipment("SH001", "laptop", 3, 95, address, "ready", 50);
            InternationalShipment inter=new InternationalShipment("SH001", "laptop", 3, 95, address, "ready","000",30);
            DeliveryCenter center = new DeliveryCenter();

            center.AddShipment(standard); 
            center.AddShipment(inter);
            center.AddShipment(express);
            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsurance();

            ITrackable[] array =
            {
                standard,
                express,
                inter
            };
           foreach(ITrackable track in array)
            {
                Console.WriteLine(track.GetTrackingStatus());
            }

            IInsurable[] array2=
             {
                standard,
                express,
                inter
            };
            foreach(IInsurable insur in array2)
            {
                Console.WriteLine(insur.CalculateInsurance());
            }
            #endregion



        }
    }
}
