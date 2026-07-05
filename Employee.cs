// This file defines a generic Employee class.
// The class takes a type parameter <T>, meaning it can store data of any type.
// The "Things" property is a List<T>, so it will match whatever type the class is created with.

using System;
using System.Collections.Generic;

namespace GenericEmployeeAssignment
{
    // Declare a generic class Employee that accepts a type parameter <T>
    public class Employee<T>
    {
        // Property that stores the employee's first name
        public string FirstName { get; set; }

        // Property that stores the employee's last name
        public string LastName { get; set; }

        // Generic list property that stores "things" of type T
        public List<T> Things { get; set; }
    }
}
