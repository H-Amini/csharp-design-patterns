[راهنمای فارسی](README.fa.md)

# Software design patterns

A design pattern describes a reusable approach to a recurring design problem. These 23 classic patterns address three kinds of decisions about objects — how to create them, connect them and coordinate their behavior.

## How to use this repository

- **Goal:** learn when a pattern fits, not just memorize its name.
- **Structure:** each pattern has its own C# file (e.g. `FactoryMethod.cs`, `Adapter.cs`) plus tests in `Tests.cs`.
- **Best way to study:** read a pattern summary below, open the matching `.cs` file, then run tests.

### Run the examples

With the .NET 10 SDK installed:

```sh
dotnet test
```

### Quick pattern selection guide

| If your problem is... | Start with |
| --- | --- |
| Choosing which object to create | Factory Method / Abstract Factory / Builder |
| Making incompatible APIs work together | Adapter / Facade |
| Adding behavior without changing the original class | Decorator / Proxy |
| Handling many similar objects efficiently | Flyweight |
| Modeling tree structures | Composite |
| Encapsulating requests / undo / queues | Command / Memento |
| Notifying multiple objects about changes | Observer |
| Replacing large `if/switch` by behavior/state | Strategy / State |

## Creational patterns

Who creates an object, and which choices belong together?

[Factory Method](#topic-factorymethod) · [Abstract Factory](#topic-abstractfactory) · [Builder](#topic-builder) · [Prototype](#topic-prototype) · [Singleton](#topic-singleton)

<a name="topic-factorymethod"></a>

### Factory Method

Factory Method lets a general process defer the choice of which concrete product to create to its specialized subtypes.

**Where does it help?** A reporting workflow can keep preparation and delivery consistent while each report type chooses a suitable document writer. It fits when the main variation is the creation of a single product.

<a name="topic-abstractfactory"></a>

### Abstract Factory

An Abstract Factory creates a family of related products designed to work together. Choosing the factory selects the family as a whole.

**Where does it help?** A multi-cloud service may need a matching storage client, queue and identity provider for each deployment. Selecting them as a family reduces accidental combinations across environments.

<a name="topic-builder"></a>

### Builder

Builder assembles a complex object in deliberate steps. Separating construction from the final representation allows several valid combinations.

**Where does it help?** A custom report may require selecting columns, dates, filters and sort order. The pattern helps when options are numerous or when one choice depends on an earlier one.

<a name="topic-prototype"></a>

### Prototype

Prototype creates a new object by copying an existing one and adapting the differences. Its central decision is which data must be independent and which data can be shared.

**Where does it help?** Marketing teams often start a campaign from an earlier campaign and change its audience and schedule. Sharing a mutable audience list could accidentally change both campaigns.

<a name="topic-singleton"></a>

### Singleton

Singleton provides one instance of a type within a defined scope, typically one application process, and a common access point.

**Where does it help?** An expensive, read-only catalog of reference rules can serve many requests. A service running across multiple servers can still have one instance per process, so this pattern alone cannot guarantee a single job execution across the cluster.

## Structural patterns

How can components fit together as a larger whole?

[Adapter](#topic-adapter) · [Bridge](#topic-bridge) · [Composite](#topic-composite) · [Decorator](#topic-decorator) · [Facade](#topic-facade) · [Flyweight](#topic-flyweight) · [Proxy](#topic-proxy)

<a name="topic-adapter"></a>

### Adapter

Adapter connects components with incompatible contracts by translating inputs, results or interaction conventions into the form the consumer expects.

**Where does it help?** A payment provider may accept rials while a store prices goods in tomans. Currency units, precision and the meaning of payment statuses all need explicit treatment at that boundary.

<a name="topic-bridge"></a>

### Bridge

Bridge separates an abstraction from the mechanism that implements it so the two dimensions can evolve independently.

**Where does it help?** In a notification service, urgency and delivery channel can vary independently. Adding mobile push alongside email and SMS should leave the definitions of ordinary and urgent notices intact.

<a name="topic-composite"></a>

### Composite

Composite represents part–whole relationships as a tree. An operation that makes sense at both levels can treat an individual item and a group uniformly.

**Where does it help?** Examples include the size of a file or folder, the price of an item or nested bundle, and the budget of an organizational unit. The group’s result depends on its members.

<a name="topic-decorator"></a>

### Decorator

Decorator adds behavior by wrapping an object while preserving its external contract. Several wrappers can be combined independently.

**Where does it help?** Discounts and service fees can be layered onto a base price. Order matters because applying a discount before adding a fee can produce a different total from discounting the entire bill.

<a name="topic-facade"></a>

### Facade

Facade offers a simple entry point to a complex subsystem. A client can request a meaningful operation without coordinating the internal components itself.

**Where does it help?** A customer profile may combine contact details, the latest order and unresolved tickets. A facade can provide a single customer summary to the user interface.

<a name="topic-flyweight"></a>

### Flyweight

Flyweight reduces memory use by separating reusable, stable data from the context unique to each of many objects.

**Where does it help?** Bulk notifications can share a template while each recipient retains a name and order number. When there is little repeated data, the cost of managing shared objects can outweigh the savings.

<a name="topic-proxy"></a>

### Proxy

Proxy stands in for a service under the same contract and controls when and under what conditions the underlying service is accessed.

**Where does it help?** Common uses include permission checks before reading confidential reports, loading large images on demand and accessing remote services. Decorator is a closer fit when the main goal is combining optional behaviors.

## Behavioral patterns

How do participants make decisions and share responsibility?

[Chain of Responsibility](#topic-chainofresponsibility) · [Command](#topic-command) · [Interpreter](#topic-interpreter) · [Iterator](#topic-iterator) · [Mediator](#topic-mediator) · [Memento](#topic-memento) · [Observer](#topic-observer) · [State](#topic-state) · [Strategy](#topic-strategy) · [Template Method](#topic-templatemethod) · [Visitor](#topic-visitor)

<a name="topic-chainofresponsibility"></a>

### Chain of Responsibility

A request travels through an ordered chain of handlers. Each handler can respond, stop processing or pass the request to the next handler.

**Where does it help?** A support desk resolves common questions and escalates specialist issues. In expense approval, each manager’s spending authority determines whether the request can be approved or must move up the chain.

<a name="topic-command"></a>

### Command

Command represents a request for action as a distinct unit. The request can be issued at a different time or place from where it is executed.

**Where does it help?** Scheduled invoice delivery, queued order processing and editor histories are common uses. Supporting undo also requires enough information to restore the previous state or reverse the action.

<a name="topic-interpreter"></a>

### Interpreter

Interpreter defines how expressions in a small language acquire meaning and are evaluated. Simple expressions combine into more complex ones.

**Where does it help?** A customer segment such as “based in Mashhad and more than three purchases” combines two conditions with a logical operation. This works for small filter languages and discount rules. Larger grammars usually warrant dedicated parsing tools.

<a name="topic-iterator"></a>

### Iterator

Iterator provides sequential access to a collection while keeping its storage details and traversal position out of the consumer’s responsibilities.

**Where does it help?** Typical uses include scanning transaction histories, processing large files and reading paginated results. When data is fetched on demand, a search can stop at the first match and avoid later reads.

<a name="topic-mediator"></a>

### Mediator

Mediator centralizes the rules for interactions among components so each participant needs less direct knowledge of the others.

**Where does it help?** During checkout, a stock reservation affects when payment and receipt issuance can proceed. A mediator can make this sequence explicit. Moving unrelated decisions into it risks creating an oversized coordinator.

<a name="topic-memento"></a>

### Memento

Memento captures an object’s state for later restoration while keeping its internal details private from the component that stores the history.

**Where does it help?** It supports undo in editors, recovering earlier drafts and restoring settings. Restoring a draft cannot reverse external effects such as an email that has already been sent.

<a name="topic-observer"></a>

### Observer

Observer establishes a one-to-many relationship. When an event occurs, interested subscribers are notified and can react independently.

**Where does it help?** Receipt generation, sales reporting and customer notifications may all need to know that a payment was confirmed. Reliable delivery through failures requires additional mechanisms beyond the subscription relationship.

<a name="topic-state"></a>

### State

State lets an object’s current state determine its behavior, the actions it accepts and the transitions available to it.

**Where does it help?** Canceling an order before dispatch may release inventory. After delivery, the customer usually needs a return process. Loan applications and support tickets have similar stage-dependent rules.

<a name="topic-strategy"></a>

### Strategy

Strategy provides interchangeable approaches to one task. A policy or context selects the approach while the goal stays the same.

**Where does it help?** Shipping prices may use a flat rate, distance or weight. Strategy expresses a choice among methods. State explains how behavior changes as a process moves between stages.

<a name="topic-templatemethod"></a>

### Template Method

Template Method fixes the sequence of a workflow and lets specialized variants supply the details of selected steps.

**Where does it help?** A customer import always reads, validates and stores records in that order, while spreadsheets and text files require different reading steps. A fixed template is less suitable when the sequence itself changes often.

<a name="topic-visitor"></a>

### Visitor

Visitor separates an operation from the types of data it processes. The operation can provide distinct behavior for each type.

**Where does it help?** It suits stable transaction categories with frequent new reports, such as net revenue and tax summaries. Introducing a new transaction category is more expensive because every report must account for it.

## Choosing between similar patterns

**Factory Method or Abstract Factory?** One delegates the creation of a product to a specialized type. The other keeps a family of related products consistent.

**Adapter, Decorator or Proxy?** Choose Adapter to translate a contract, Decorator to add behavior and Proxy to control access.

**Observer or Mediator?** Observer announces an event to interested subscribers. Mediator coordinates participants and decides what happens next.

---

[Object-oriented programming](https://github.com/H-Amini/csharp-oop) · [The five SOLID principles](https://github.com/H-Amini/csharp-solid)
