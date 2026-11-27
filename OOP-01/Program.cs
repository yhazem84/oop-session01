using OOP_01;
#region Theoretical Questions
#region Q1
// a) the original variable will be the same value before modification and the new copy will have the modified value as they are two different variables in the stack
// b) the two variables will have the same modified value as they refer to the same reference in heap
#endregion
#region Q2
// a) 1. the data is public (not hidden)
//    2. they are all accessable without being controlled 
//    3. the data may be put wrong causing logical error (like weight with negative value) or be put without any validations
// b) private fields and public properties will make the data hidden and controlled access to them preventing any logical error
#endregion
#endregion
#region Practical
int size = 3;
DeliveryCenter? deliveryCenter = new DeliveryCenter(size);
Shipment[]? shipment = new Shipment[size];
DeliveryAddress[] deliveryAddress = new DeliveryAddress[size];
#region Data Input

for (int i = 0; i < size; i++)
{
    shipment[i] = new Shipment();
    deliveryAddress[i] = new DeliveryAddress();


    Console.WriteLine($"Enter Shipment No. {i + 1} Data");
    Console.Write("Tracking Code: ");
    shipment[i].SetTrackingCode(Console.ReadLine());
    Console.Write("Description: ");
    shipment[i].Description = Console.ReadLine();
    Console.Write("Weight: ");
    shipment[i].Weight = int.Parse(Console.ReadLine());
    Console.Write("DeliveryFee: ");
    shipment[i].SetDeliveryFee(decimal.Parse(Console.ReadLine()));
    Console.Write("City: ");
    deliveryAddress[i].city = Console.ReadLine();
    Console.Write("Street: ");
    deliveryAddress[i].street = Console.ReadLine();
    Console.Write("Building Number: ");
    deliveryAddress[i].buildingNumber = int.Parse(Console.ReadLine());
    shipment[i].Destination = deliveryAddress[i];
    deliveryCenter.Shipment[i] = shipment[i];

    Console.WriteLine();
    Console.WriteLine("Shipment added successfully");
    Console.WriteLine("------------------------------");


} 
#endregion

#region Print
for (int i = 0; i < size; i++)
{
    deliveryCenter.Shipment[i].PrintShipment();
    Console.WriteLine("------------------------------");
} 
#endregion

#region Search by Tracking Code
Console.Write("Enter Tracking Code: ");
string trackingCode = Console.ReadLine();
if (deliveryCenter[trackingCode] is not null)
{
    Console.WriteLine($"Found: {deliveryCenter[trackingCode].TrackingCode} - {deliveryCenter[trackingCode].Description}");
}
else
{
    Console.WriteLine("Shipment not found");
}
#endregion
    Console.WriteLine("------------------------------");

#region Delivery Address
DeliveryAddress d1 = new DeliveryAddress(15,"Tahrir Street","Cairo");
DeliveryAddress d2 = d1;
d2.buildingNumber = 20;
d2.street = "Makram Ebeid Street";
Console.WriteLine("---Struct Copy Test---");
Console.WriteLine($"Original Address: {d1}");
Console.WriteLine($"Copied Address: {d2}");
#endregion
#endregion