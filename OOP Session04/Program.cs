using OOP_Session04.interfaces;
using OOP_Session04.shipments;

namespace OOP_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1
            #region Q1
            //a) value type : actual value will copid |||| reference type : will copy the address of the value
            //b) no its copy reference of the abject so we have to names carry same address of object
            //c) copy object you copy values inside object while copy reference you copy address of object
            #endregion
            #region Q2
            //a) shallow copy : ceriate nwe obj and copy value type fields only while reference type fields will copy address only

            //b) deep copy : create new obj and copy value type fields and reference type fields as well 

            //c) they will point to same object in memory so if you change value of one object it will affect the other object as well

            //d) they will ceriate new object and copy values inside refrence type fields as well so if you change value of one object it will not affect the other object as well

            // e) when an object contains reference type fields such as arrays or other objects that need to be modified independently without affecting the original object
            #endregion
            #region Q3
            //a)static members are shared among all instances of a class, while instance members are unique to each instance of a class
            //b) static methods can be called without creating an instance of the class we use it wjen we need to make method shared all over instances and it can't access instance members of the class
            //c) static constructor initializes static members of a class It executes automatically once before the class is first used
            //d) static class is a class that can only contain static members and cannot be instantiated 
            #endregion
            #region Q4
            //a) extention method : it allow you to add new methods to existing types without modifying the original type or creating a new derived type
            //b) this 
            //c) static class
            //d) static 
            //e) no
            #endregion
            #region Q5
            //a) allow you to split class definationinto multiple files
            //b) to organize large classes
            //c) method declaration and implementation can be in different files
            //d)nothing happen compiler remove decleration and all calls of it in compilation time
            #endregion
            #endregion


        }
    }
}
