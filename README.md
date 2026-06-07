# Agent Pipeline in .NET

Companion repo for the article *[Uncle Bob's Agent Pipeline: From Informal Specs to Mutation-Tested .NET Code](https://adrianbailador.github.io/blog/62-unclebob-agent-pipeline-dotnet/)*.

This is **not** an agent runner — it's the *artifact* that Robert C. Martin's described pipeline (Specifier → Coder → Refactorer → Architect) would produce for one small task: a product discount domain. Every layer the article describes is here and verifiable: Gherkin specs, acceptance tests bound to them, unit tests, property tests, and a mutation-testing config that proves the suite actually catches bugs.

---

## What it covers

- **`Domain`** — `Product` and `ProductDiscount`, written exactly as shown in the article: small methods, cyclomatic complexity kept low, no duplication
- **Acceptance tests** — Reqnroll `.feature` files (Gherkin) with bound step definitions; this is the formal contract the Coder implements against
- **Unit tests** — xUnit + FluentAssertions, covering internals the Gherkin doesn't reach (boundary values, validation)
- **Property tests** — FsCheck, verifying invariants across generated inputs (`effective price never exceeds base price`, `never negative`, `removing a discount restores the base price`...)
- **Mutation testing** — a Stryker.NET config that mutates the domain and proves the suite kills the mutants

---

## Project structure

```
src/
└── Domain/
    ├── DomainException.cs
    ├── DiscountType.cs
    ├── ProductDiscount.cs       # value object — Percentage / FixedAmount factories
    └── Product.cs               # entity — ApplyDiscount, RemoveDiscount, EffectivePrice

tests/
└── AgentPipelineDotnet.Tests/
    ├── Features/                # Gherkin — the formal spec, written before any code
    │   ├── DiscountValueObject.feature
    │   ├── ApplyDiscount.feature
    │   └── DiscountExpiry.feature
    ├── Steps/                   # Reqnroll bindings — acceptance tests from Gherkin
    │   ├── DiscountValueObjectSteps.cs
    │   ├── ApplyDiscountSteps.cs
    │   └── DiscountExpirySteps.cs
    ├── ProductDiscountTests.cs  # unit tests — internals the Gherkin doesn't reach
    ├── ProductTests.cs
    └── ProductPropertyTests.cs  # property tests — invariants across generated inputs

stryker-config.json              # mutation testing — the Architect's verification pass
```

---

## Run it

```bash
# restore & build
dotnet restore
dotnet build

# run everything — acceptance, unit, and property tests together
dotnet test
```

You should see **37 passed**: Gherkin-bound acceptance scenarios, unit tests, and FsCheck properties (each property runs 100 generated cases by default).

---

## Run mutation testing (the Architect's pass)

This is the part that's CPU-intensive, exactly as the article describes.

```bash
dotnet tool restore
dotnet tool run dotnet-stryker -f stryker-config.json
```

On this domain it finishes in well under a minute and reports something close to:

```
Killed:   42
Survived:  5

The final mutation score is 87.50 %
```

### What the survivors tell you

A first run on this codebase actually surfaced **8 survivors at 81.25%**. Three of them were real gaps — exactly the kind of thing Uncle Bob describes the Architect agent finding and closing:

| Survivor | What it implied | Test added to kill it |
|----------|----------------|----------------------|
| `value > 100` mutated to `value >= 100` in `ProductDiscount.Percentage` | No test exercised the boundary — a discount of exactly `100` | `Percentage_AtUpperBoundaryOf100_IsAccepted` |
| `appliedAt ?? DateTime.UtcNow` mutated to `appliedAt` in `Product.ApplyDiscount` | No test verified the *default* — omitting `appliedAt` silently stored `null` and the mutant still passed | `ApplyDiscount_WithoutExplicitAppliedAt_DefaultsToNow` |
| `ValidateExpiry(expiresAfterDays)` removed entirely from `ProductDiscount.FixedAmount` | The expiry validation was only tested through `Percentage`, never `FixedAmount` | `Expiry_NotPositive_ThrowsDomainException_ForFixedAmount` |

Adding those three tests took the score from 81.25% to **87.50%**.

The remaining 5 survivors are all **string-literal mutations inside exception messages** (`"Percentage discount must be..."` → `""`). They don't represent missing behaviour — the exception still throws, only its text changes — and asserting on exact exception message strings would make the suite brittle for no real safety gain. This is the judgment call the article describes: not every survivor is worth killing, and knowing *which* ones matter is the actual skill being exercised at this stage.

Open the HTML report Stryker generates under `StrykerOutput/<timestamp>/reports/mutation-report.html` to see the full mutant-by-mutant breakdown yourself.

---

## Reading the pipeline backwards through the code

If you want to see the transformation chain the article describes, read the repo in this order:

1. **`tests/.../Features/*.feature`** — the Gherkin. This is what the Specifier agent would hand to the Coder; it describes *what*, never *how*.
2. **`tests/.../Steps/*.cs`** — the acceptance tests bound to that Gherkin. The Coder writes these first, with empty bodies, then makes them pass.
3. **`tests/.../Product*Tests.cs`** — unit tests for internals the Gherkin can't see: validation boundaries, internal calculations.
4. **`src/Domain/*.cs`** — the implementation. Notice `Product.EffectivePrice` is split into three small methods (`EffectivePrice`, `IsDiscountActive`, `ApplyDiscountTo`), each with cyclomatic complexity ≤ 3 — this is what the Refactorer stage produces from a single tangled method.
5. **`tests/.../ProductPropertyTests.cs`** — property tests verifying invariants the example-based tests can't exhaustively cover.
6. **`stryker-config.json`** — the Architect's final pass, proving the whole suite actually catches regressions rather than just running green.

---

## License

MIT
