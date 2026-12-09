#region TheoreticalQuestions
//Q1 Abstraction
/* a)  
 * Abstraction means hiding the implementation details and showing only the essential features. We focus on what an object does, not how it does it.*/

/* b) 
 * It reduces complexity, so the code is easier to read and maintain. It forces every class to follow a common contract. It makes the system easy to extend. It also supports loose coupling and polymorphism. */



//Q2 Abstract Classes vs. Interfaces
/*a) 
 * An abstract class can have fields, constructors, implemented methods and abstract members. It represents an "is-a" relationship with shared code, and a class can inherit from only one. 
 * An interface is only a contract. It has no fields or constructors, and the class provides the whole implementation. It represents "can-do" abilities, and a class can implement many. */

/*b)
 When unrelated classes need the same ability. when they have a can do relation, Also when a class needs more than one contract, or when there is no shared code or state to put in a base class.
 */

/*c)
 A class cannot inherit from multiple abstract classes, A class can implement multiple interfaces.
 */


#endregion

#region Practical

using oop_session04;
using oop_session04.shipments;

void separator() => Console.WriteLine(new string('=', 42));

// a, b, c: create the shipments
StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Alexandria", "Corniche", 10));
ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir", 5), 30);
InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 7), "Germany", 100);

// d: add to the delivery center
DeliveryCenter center = new DeliveryCenter();
center.CenterName = "Main Center";
center.AddShipment(std);
center.AddShipment(exp);
center.AddShipment(intl);

// e: print all shipment details
separator();
Console.WriteLine("Delivery Center");
separator();
Console.WriteLine("Standard Shipment\n");
std.PrintShipment();
Console.WriteLine(new string('-', 42));
Console.WriteLine("\nExpress Shipment\n");
exp.PrintShipment();
Console.WriteLine(new string('-', 42));
Console.WriteLine("\nInternational Shipment\n");
intl.PrintShipment();

// f: tracking status of every shipment
separator();
Console.WriteLine("Tracking Status\n");
center.PrintTrackingStatuses();

// g: insurance of every shipment
separator();
Console.WriteLine("Insurance\n");
Console.Write("Standard Shipment "); DeliveryReport.PrintInsurance(std);
Console.Write("Express Shipment "); DeliveryReport.PrintInsurance(exp);
Console.Write("International Shipment "); DeliveryReport.PrintInsurance(intl);

// h: ITrackable[] array
separator();
Console.WriteLine("Using ITrackable[]...\n");
ITrackable[] trackables = { std, exp, intl };
foreach (ITrackable t in trackables)
    DeliveryReport.PrintShipment(t);

// i: IInsurable[] array
separator();
Console.WriteLine("Using IInsurable[]...\n");
IInsurable[] insurables = { std, exp, intl };
foreach (IInsurable i in insurables)
    DeliveryReport.PrintInsurance(i);

separator();
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");




#endregion