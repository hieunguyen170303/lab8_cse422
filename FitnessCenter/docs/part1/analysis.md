# Part 1 - Coding style and clean code

## 1. Problems in the original code

| # | Category | Problem | Fix |
|---|----------|---------|-----|
| 1 | Naming | `member_mgr` uses snake_case and an abbreviation | PascalCase, full words |
| 2 | Naming | `n`, `calc`, `t`, `m`, `x` do not express intent | `MemberNames`, `CalculateFee`, `planType`, `months`, `subtotal` |
| 3 | Magic numbers | Plan types 1/2/3, prices and discount rates are hard-coded | `PlanType` enum and named constants |
| 4 | Encapsulation | `n` is a public mutable field | Private list, read-only view, validated `AddMember` |
| 5 | Structure | One class both stores members and calculates fees (SRP) | `MemberRegistry` and `MembershipFeeCalculator` |
| 6 | Validation | An unknown plan returns 0; `months <= 0` is accepted | Throw `ArgumentOutOfRangeException` |
| 7 | Data type | `double` is used for money | `decimal` |

## 2. Logic error in the discount calculation

The three `if` statements are independent, so discounts stack. For 12 months or more,
all of 5%, 10% and 15% are applied one after another:

`0.95 x 0.90 x 0.85 = 0.72675`, a 27.325% discount instead of 15%.

For 6-11 months the discount is 14.5% instead of 10%.

Example, Basic plan for 12 months:

| | Fee (VND) |
|---|---|
| Original code | 4,360,500 |
| Correct | 5,100,000 |

**Fix:** apply exactly one tier, checking the highest threshold first (switch expression).
