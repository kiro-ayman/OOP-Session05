using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class Driver
    {
        public Driver(int driverID, string name, int phoneNumber)
        {
            DriverID = driverID;
            Name = name;
            PhoneNumber = phoneNumber;
        }

        public int DriverID { get; set; }
        public string Name { get; set; }
        public int PhoneNumber { get; set; }


    }
}
