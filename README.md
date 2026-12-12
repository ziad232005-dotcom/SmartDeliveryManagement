# Smart Delivery Management System – OOP Assignment 02

A beginner-friendly C# Console Application based on OOP Assignment 01 and OOP Assignment 02.

## Files

- `Program.cs` – Main flow, user input, searching, removing, and the struct-copy demonstration.
- `DeliveryAddress.cs` – The `DeliveryAddress` struct, its constructor, and `GetFullAddress()`.
- `Shipment.cs` – The parent `Shipment` class, private fields, properties, validation, overloaded constructors, cost, fee update, and printing.
- `StandardShipment.cs` – Child class for standard shipments.
- `ExpressShipment.cs` – Child class with `ExtraFee` and an overridden cost.
- `InternationalShipment.cs` – Child class with destination country, customs fee, and an overridden cost.
- `DeliveryCenter.cs` – Private array of 20 shipments, integer and string indexers, add, remove, and print methods.
- `TheoreticalAnswers.md` – Answers to the two theoretical questions.

## Concepts used

The project uses basic C# concepts from the assignments: classes, structs, fields, properties, constructors, constructor chaining, access modifiers, inheritance, `virtual` / `override`, arrays, indexers, `if`, `for`, `while`, and simple methods.

It does not use LINQ, `List<T>`, interfaces, abstract classes, delegates, or other collection frameworks.

## Run in Visual Studio

1. Extract the ZIP file.
2. Open `SmartDeliveryManagement.csproj` in Visual Studio.
3. Run with `Ctrl + F5`.

## Notes

- `DeliveryAddress` remains a struct as required.
- `Shipment` and `DeliveryCenter` are classes as required by Assignment 02.
- Invalid values for `Description`, `Weight`, `DeliveryFee`, `ExtraFee`, `DestinationCountry`, and `CustomsFee` do not replace the previous valid value.
- The input methods repeat until valid values are entered.
- The `DeliveryCenter` stores up to 20 shipments in a private array.
