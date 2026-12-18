# Design patterns in C#

[راهنمای فارسی](README.fa.md) · [Tests](Tests.cs)

23 GoF patterns, each in a standalone program. Follow a payment through **State**, route its notification with **Strategy**, then compare **Decorator** and **Proxy**. Each example runs entirely in memory.

Each sample is a standalone .NET 10 file-based app. Run these commands in the repository root with the .NET 10 SDK. Only the test suite requires NuGet packages.

```sh
dotnet run -p:PublishAot=false --file FactoryMethod.cs
dotnet test Examples.Tests.csproj
```

### Which pattern fits?

| Decision | Compare |
| --- | --- |
| Who creates the object? | Factory Method lets a subclass choose one product. Abstract Factory keeps a family of products consistent. |
| Who chooses behavior? | Strategy is selected by the caller. State changes as the payment progresses. |
| Why wrap a service? | Adapter translates a contract. Decorator adds behavior. Proxy controls access. |
| Who coordinates work? | Observer broadcasts a change to subscribers. Mediator explicitly directs the next step. |
| What changes often? | Composite handles nested data. Visitor adds operations over a stable set of types. |

## Creational

[Factory Method](#factorymethod) · [Abstract Factory](#abstractfactory) · [Builder](#builder) · [Prototype](#prototype) · [Singleton](#singleton)

### FactoryMethod

**Factory Method** — An exporter owns the batch loop. Each subclass chooses its row formatter through CreateFormatter. Add a tab-separated format without duplicating the loop. For one format, a function is simpler.

[FactoryMethod.cs](FactoryMethod.cs) · `dotnet run -p:PublishAot=false --file FactoryMethod.cs` → `id=42`

### AbstractFactory

**Abstract Factory** — A notice must use a matching subject and body. One factory supplies both language-specific products. Add another language and check both parts. A resource file is usually enough if only strings vary.

[AbstractFactory.cs](AbstractFactory.cs) · `dotnet run -p:PublishAot=false --file AbstractFactory.cs` → `Paid | Receipt 12`

### Builder

A CRM export needs a tenant and an optional page size. Validate each step and return an immutable request. Change the builder after the first build and verify that earlier requests are stable.

[Builder.cs](Builder.cs) · `dotnet run -p:PublishAot=false --file Builder.cs` → `acme / 50`

### Prototype

Create campaigns from a template. Copy the mutable list to prevent edits from leaking into the original. If tags become mutable objects, copying the list alone will no longer suffice.

[Prototype.cs](Prototype.cs) · `dotnet run -p:PublishAot=false --file Prototype.cs` → `Template: 1, copy: 2`

### Singleton

Share one immutable catalog of status labels in the process. Static initialization creates the instance. Avoid per-user state here. A service registered with a container often makes lifetime and testing clearer.

[Singleton.cs](Singleton.cs) · `dotnet run -p:PublishAot=false --file Singleton.cs` → `Settled`

## Structural

[Adapter](#adapter) · [Bridge](#bridge) · [Composite](#composite) · [Decorator](#decorator) · [Facade](#facade) · [Flyweight](#flyweight) · [Proxy](#proxy)

### Adapter

The old gateway expects cents. The new client passes decimal amounts. Convert exactly at the boundary and reject fractions of a cent. Try an amount beyond the integer range.

[Adapter.cs](Adapter.cs) · `dotnet run -p:PublishAot=false --file Adapter.cs` → `Sent: 1234 cents`

### Bridge

Urgency and delivery channel change independently. A notice owns the message format and delegates delivery to a channel. Try all four combinations before adding a third channel.

[Bridge.cs](Bridge.cs) · `dotnet run -p:PublishAot=false --file Bridge.cs` → `SMS / Urgent: overdue`

### Composite

A bill can contain individual fees or nested bundles. Both expose Total. A recursive traversal works for trees. If a fee appears twice, it is charged twice.

[Composite.cs](Composite.cs) · `dotnet run -p:PublishAot=false --file Composite.cs` → `Total: 17`

### Decorator

Wrap a quote with a flat fee and a discount. Both wrappers preserve the quote interface. Reverse the order and compare 95 with 100. The order encodes a pricing decision.

[Decorator.cs](Decorator.cs) · `dotnet run -p:PublishAot=false --file Decorator.cs` → `Price: 95`

### Facade

The UI needs one summary assembled from customer and order data. The facade coordinates reads and handles missing customers. Keep the individual components usable outside this workflow.

[Facade.cs](Facade.cs) · `dotnet run -p:PublishAot=false --file Facade.cs` → `Mina / 2 orders`

### Flyweight

Thousands of messages can share a template while keeping recipient names outside it. Compare references for equal templates. Bound the catalog if the set of templates can grow indefinitely.

[Flyweight.cs](Flyweight.cs) · `dotnet run -p:PublishAot=false --file Flyweight.cs` → `Hello, Mina`

### Proxy

A proxy gates the call before the report is loaded. Inspect the read count after a denied request. In a real API obtain permissions from a trusted authorization service.

[Proxy.cs](Proxy.cs) · `dotnet run -p:PublishAot=false --file Proxy.cs` → `Denied / reads: 0`

## Behavioral

[Chain of Responsibility](#chainofresponsibility) · [Command](#command) · [Interpreter](#interpreter) · [Iterator](#iterator) · [Mediator](#mediator) · [Memento](#memento) · [Observer](#observer) · [State](#state) · [Strategy](#strategy) · [Template Method](#templatemethod) · [Visitor](#visitor)

### ChainOfResponsibility

**Chain of Responsibility** — Pass a ticket along a chain until a team accepts it. The first match wins, so put specialist handlers before the fallback. Remove the fallback to see the unassigned result.

[ChainOfResponsibility.cs](ChainOfResponsibility.cs) · `dotnet run -p:PublishAot=false --file ChainOfResponsibility.cs` → `Billing`

### Command

Queue a ticket assignment for later execution. A command stores the request separately from its caller. Check the owner before and after draining the queue. This example has no durable delivery.

[Command.cs](Command.cs) · `dotnet run -p:PublishAot=false --file Command.cs` → `Owner: Sara`

### Interpreter

Model a small CRM filter language as an expression tree. Each node evaluates against one customer. Add an Or node. Parsing text is outside the scope of this example.

[Interpreter.cs](Interpreter.cs) · `dotnet run -p:PublishAot=false --file Interpreter.cs` → `Matches: True`

### Iterator

Expose paged results as a single lazy sequence. The caller can stop after the first result. Use the counter to see how many pages were visited. Try an empty first page.

[Iterator.cs](Iterator.cs) · `dotnet run -p:PublishAot=false --file Iterator.cs` → `First: 1, pages: 1`

### Mediator

Checkout coordinates a stock reservation and a receipt. Neither component needs to know the other. Exhaust stock and verify that the mediator suppresses the second receipt. Production failures need recovery.

[Mediator.cs](Mediator.cs) · `dotnet run -p:PublishAot=false --file Mediator.cs` → `Receipts: 1`

### Memento

Save a draft before editing and restore it without exposing the underlying state to the history stack. Try two undo operations. Snapshots consume memory, so long histories need a limit.

[Memento.cs](Memento.cs) · `dotnet run -p:PublishAot=false --file Memento.cs` → `Draft: Hello`

### Observer

Publish a local settlement event once to subscribers. Unsubscribe one handler before settlement and compare the counts. These callbacks run synchronously inside the process.

[Observer.cs](Observer.cs) · `dotnet run -p:PublishAot=false --file Observer.cs` → `Notifications: 1`

### State

A payment can be refunded only after capture. Each state controls the next legal step. Attempt a second refund and check the final status. For a tiny fixed flow an enum and switch may be enough.

[State.cs](State.cs) · `dotnet run -p:PublishAot=false --file State.cs` → `Refunded`

### Strategy

Choose how to route a reminder at runtime. The sender uses the same contract for either routing policy. Compare with State, where transitions are driven by the object itself.

[Strategy.cs](Strategy.cs) · `dotnet run -p:PublishAot=false --file Strategy.cs` → `SMS`

### TemplateMethod

**Template Method** — All imports trim and discard empty rows. Each subclass normalizes its own field. Move trimming to a subclass and see which shared behavior becomes inconsistent.

[TemplateMethod.cs](TemplateMethod.cs) · `dotnet run -p:PublishAot=false --file TemplateMethod.cs` → `CRM,VIP`

### Visitor

Calculate net revenue across charges and refunds. Each entry dispatches to its specific visitor method. Add a second report without editing the entries. Adding an entry type requires updating every visitor.

[Visitor.cs](Visitor.cs) · `dotnet run -p:PublishAot=false --file Visitor.cs` → `Net: 75`

---

[Object-oriented C#](https://github.com/H-Amini/csharp-oop) · [SOLID in C#](https://github.com/H-Amini/csharp-solid)
