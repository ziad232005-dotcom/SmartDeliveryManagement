# C# OOP Assignment 02 – Theoretical Answers

## Question 1

### a) What is the difference between a class and a struct?

- A **class** is a reference type. When we assign one class variable to another, both variables refer to the same object.
- A **struct** is a value type. When we assign one struct variable to another, the values are copied into the new variable. Changing the copy does not change the original.

### b) Why are classes more suitable than structs for large applications?

Classes are useful for larger application objects because they support inheritance and allow different variables to refer to the same object. They are suitable for objects that have data and behavior and may need to be extended with child classes. Structs are usually better for small values such as an address or coordinate.

## Question 2

Given:

```csharp
public class Shipment
{
    public string TrackingCode { get; set; }
}

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }
}
```

### a) Which class is the parent class?

`Shipment` is the parent (base) class.

### b) Which class is the child class?

`ExpressShipment` is the child (derived) class because it inherits from `Shipment`.

### c) What members are inherited by ExpressShipment?

`ExpressShipment` inherits the public `TrackingCode` property from `Shipment`. In the full practical assignment, it also inherits the other accessible members of `Shipment`, such as `Description`, `Weight`, `DeliveryFee`, `Destination`, `EstimatedCost`, `UpdateDeliveryFee()`, and `PrintShipment()`.

Private fields of the parent class are not directly accessible by the child class.

### d) Why is inheritance better than duplicating the same code in multiple classes?

Inheritance lets us write common data and methods once in the parent class and reuse them in child classes. This reduces repeated code and makes updates easier. Each child class can add its own properties or change virtual behavior when needed.
