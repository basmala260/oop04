using oop04;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop04
{
    internal struct DeliveryAddress
    {
        #region fields
        private string city;
        private string street;
        private int buildingNumber;
        #endregion

        #region constructor
        public DeliveryAddress(string cit, string str, int number)
        {
            city = cit;
            street = str;
            buildingNumber = number;
        }
        #endregion


        #region method
        public string GetFullAddress()
        {
            return $"city:{city}  street{street} buildingnumber: {buildingNumber}";
        }
        #endregion


        #region set,get
        public string ReturnCity()
        {
            return city;
        }

        public void setCity(string city)
        {
            this.city = city;
        }
        #endregion


    }
}

