# Part 2 - Object-oriented design

![Class diagram](class-diagram.png)

## OOP concepts

- **Encapsulation:** setters are private. State changes go through methods that validate first (`Update`, `Cancel`, `Complete`), so an object cannot be left half-changed or invalid.
- **Abstraction and inheritance:** `Person` is the base of `Member` and `Trainer`; `MembershipPlan` is the base of the three plans.
- **Polymorphism:** `Describe()` and the plan properties are overridden. Code that works with `MembershipPlan` never checks which plan it has.
- **Interfaces:** `IEntity` gives every stored object an `Id`.

## Events

`FitnessClass` raises `Cancelled` (and `Changed`) with a message. The class does not know who listens or how members are notified, so it stays independent of email or SMS code.

## Why records

`ContactInfo` and `TimeSlot` are **values**, not entities: they have no identity, two instances with the same data are equal, and they should be immutable. A `record` provides value equality for free. `FitnessClass.Update` relies on it (`slot != Slot`) to detect a schedule change. Both validate in the constructor, so an invalid value cannot exist.

`Member` or `Booking` are not records because two different members with the same data are still two different members.

## Assumption

The plan class limit applies per calendar month, based on the class date.
