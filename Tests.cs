using Xunit;

namespace Samples.FactoryMethod
{
    public sealed class FactoryMethodTests
    {
        [Fact]
        public void Text_batch()
        {
            Assert.Equal("id=1\nid=2", new TextExport().Render([1, 2]));
        }

        [Fact]
        public void Json_row()
        {
            Assert.Equal("{\"id\":2}", new JsonExport().Render([2]));
        }
    }
}

namespace Samples.AbstractFactory
{
    public sealed class AbstractFactoryTests
    {
        [Fact]
        public void English_pair()
        {
            Assert.Equal("Paid | Receipt 12", Notice.Create(new English(), 12));
        }

        [Fact]
        public void Persian_pair()
        {
            Assert.Equal("پرداخت شد | رسید 12", Notice.Create(new Persian(), 12));
        }
    }
}

namespace Samples.Builder
{
    public sealed class BuilderTests
    {
        [Fact]
        public void Bounds_page_size()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ExportBuilder("A").PageSize(101));
        }

        [Fact]
        public void Snapshot_is_independent()
        {
            var builder = new ExportBuilder("A");
            var first = builder.Build();
            builder.PageSize(10);
            Assert.Equal(25, first.Limit);
        }
    }
}

namespace Samples.Prototype
{
    public sealed class PrototypeTests
    {
        [Fact]
        public void Retains_tags()
        {
            Assert.Equal("crm", Assert.Single(new Campaign(["crm"]).Copy().Tags));
        }

        [Fact]
        public void Copies_list()
        {
            var original = new Campaign(["a"]);
            original.Copy().Tags.Clear();
            Assert.Single(original.Tags);
        }
    }
}

namespace Samples.Singleton
{
    public sealed class SingletonTests
    {
        [Fact]
        public void Shares_instance()
        {
            Assert.Same(StatusCatalog.Instance, StatusCatalog.Instance);
        }

        [Fact]
        public void Handles_unknown()
        {
            Assert.Equal("Unknown", StatusCatalog.Instance.Label(9));
        }
    }
}

namespace Samples.Adapter
{
    public sealed class AdapterTests
    {
        [Fact]
        public void Converts_exactly()
        {
            var gateway = new LegacyGateway();
            new PaymentAdapter(gateway).Pay(1.01m);
            Assert.Equal(101, gateway.LastAmount);
        }

        [Fact]
        public void Rejects_precision_loss()
        {
            var adapter = new PaymentAdapter(new LegacyGateway());
            Assert.Throws<ArgumentOutOfRangeException>(() => adapter.Pay(1.001m));
        }
    }
}

namespace Samples.Bridge
{
    public sealed class BridgeTests
    {
        [Fact]
        public void Urgent_email()
        {
            Assert.Equal("Email / Urgent: x", new Urgent(new Email()).Send("x"));
        }

        [Fact]
        public void Plain_sms()
        {
            Assert.Equal("SMS / x", new Notice(new Sms()).Send("x"));
        }
    }
}

namespace Samples.Composite
{
    public sealed class CompositeTests
    {
        [Fact]
        public void Nested_sum()
        {
            Assert.Equal(3, new Bundle(new Fee(1), new Bundle(new Fee(2))).Total);
        }

        [Fact]
        public void Empty_bundle()
        {
            Assert.Equal(0, new Bundle().Total);
        }
    }
}

namespace Samples.Decorator
{
    public sealed class DecoratorTests
    {
        [Fact]
        public void Discount_includes_fee()
        {
            Assert.Equal(95m, new HalfPrice(new WithFee(new Quote(180), 10)).Price);
        }

        [Fact]
        public void Fee_after_discount()
        {
            Assert.Equal(100m, new WithFee(new HalfPrice(new Quote(180)), 10).Price);
        }
    }
}

namespace Samples.Facade
{
    public sealed class FacadeTests
    {
        [Fact]
        public void Known_customer()
        {
            Assert.Equal("Mina / 2 orders", new CustomerSummary(new Customers(), new Orders()).Describe(7));
        }

        [Fact]
        public void Missing_customer()
        {
            Assert.Equal("Unknown customer", new CustomerSummary(new Customers(), new Orders()).Describe(8));
        }
    }
}

namespace Samples.Flyweight
{
    public sealed class FlyweightTests
    {
        [Fact]
        public void Reuses_template()
        {
            var pool = new Templates();
            Assert.Same(pool.Get("Hi"), pool.Get("Hi"));
        }

        [Fact]
        public void Recipient_is_external()
        {
            var template = new Templates().Get("Hi");
            Assert.NotEqual(template.Render("A"), template.Render("B"));
        }
    }
}

namespace Samples.Proxy
{
    public sealed class ProxyTests
    {
        [Fact]
        public void Denied_never_loads()
        {
            var reports = new Reports();
            Assert.Equal("Denied", new GuardedReports(reports, false).Read());
            Assert.Equal(0, reports.Reads);
        }

        [Fact]
        public void Allows_read()
        {
            Assert.Equal("Sales", new GuardedReports(new Reports(), true).Read());
        }
    }
}

namespace Samples.ChainOfResponsibility
{
    public sealed class ChainOfResponsibilityTests
    {
        [Fact]
        public void Passes_to_next()
        {
            var chain = new Handler("A", _ => false, new Handler("B", _ => true));
            Assert.Equal("B", chain.Route("x"));
        }

        [Fact]
        public void Exhausted_chain()
        {
            Assert.Equal("Unassigned", new Handler("A", _ => false).Route("x"));
        }
    }
}

namespace Samples.Command
{
    public sealed class CommandTests
    {
        [Fact]
        public void Creation_defers_work()
        {
            var ticket = new Ticket();
            _ = new Assign(ticket, "Ali");
            Assert.Null(ticket.Owner);
        }

        [Fact]
        public void Execution_assigns()
        {
            var ticket = new Ticket();
            new Assign(ticket, "Ali").Execute();
            Assert.Equal("Ali", ticket.Owner);
        }
    }
}

namespace Samples.Interpreter
{
    public sealed class InterpreterTests
    {
        [Fact]
        public void Includes_boundary()
        {
            Assert.True(new OrdersAtLeast(3).Match(new Customer("A", 3)));
        }

        [Fact]
        public void Rejects_wrong_region()
        {
            var rule = new And(new Region("A"), new OrdersAtLeast(3));
            Assert.False(rule.Match(new Customer("B", 5)));
        }
    }
}

namespace Samples.Iterator
{
    public sealed class IteratorTests
    {
        [Fact]
        public void Stops_early()
        {
            var pages = new Pages([1], [2]);
            Assert.Equal(1, pages.Items().First());
            Assert.Equal(1, pages.Visited);
        }

        [Fact]
        public void Skips_empty_pages()
        {
            var pages = new Pages([], [3, 4]);
            Assert.Equal(new[] { 3, 4 }, pages.Items());
        }
    }
}

namespace Samples.Mediator
{
    public sealed class MediatorTests
    {
        [Fact]
        public void No_receipt_without_stock()
        {
            var receipts = new Receipts();
            Assert.False(new Checkout(new Stock(0), receipts).Place());
            Assert.Equal(0, receipts.Count);
        }

        [Fact]
        public void Reserves_once()
        {
            var service = new Checkout(new Stock(1), new Receipts());
            Assert.True(service.Place());
            Assert.False(service.Place());
        }
    }
}

namespace Samples.Memento
{
    public sealed class MementoTests
    {
        [Fact]
        public void Restores_previous_text()
        {
            var draft = new Draft("a");
            var saved = draft.Save();
            draft.Edit("b");
            draft.Restore(saved);
            Assert.Equal("a", draft.Text);
        }

        [Fact]
        public void Snapshots_are_independent()
        {
            var draft = new Draft("a");
            var first = draft.Save();
            draft.Edit("b");
            var second = draft.Save();
            draft.Restore(first);
            draft.Restore(second);
            Assert.Equal("b", draft.Text);
        }
    }
}

namespace Samples.Observer
{
    public sealed class ObserverTests
    {
        [Fact]
        public void Repeated_settlement()
        {
            var payment = new Payment();
            var calls = 0;
            payment.Settled += () => calls++;
            payment.Settle();
            payment.Settle();
            Assert.Equal(1, calls);
        }

        [Fact]
        public void Unsubscribed_handler()
        {
            var payment = new Payment();
            var calls = 0;
            void Handle() => calls++;
            payment.Settled += Handle;
            payment.Settled -= Handle;
            payment.Settle();
            Assert.Equal(0, calls);
        }
    }
}

namespace Samples.State
{
    public sealed class StateTests
    {
        [Fact]
        public void No_refund_before_capture()
        {
            var payment = new Payment();
            Assert.Throws<InvalidOperationException>(payment.Refund);
            Assert.Equal("Pending", payment.Status);
        }

        [Fact]
        public void No_double_refund()
        {
            var payment = new Payment();
            payment.Capture();
            payment.Refund();
            Assert.Throws<InvalidOperationException>(payment.Refund);
            Assert.Equal("Refunded", payment.Status);
        }
    }
}

namespace Samples.Strategy
{
    public sealed class StrategyTests
    {
        [Fact]
        public void Falls_back_to_email()
        {
            Assert.Equal("Email", new Reminder(new PreferSms()).Route(new Contact(false)));
        }

        [Fact]
        public void Policy_controls_route()
        {
            var contact = new Contact(true);
            Assert.Equal("SMS", new Reminder(new PreferSms()).Route(contact));
            Assert.Equal("Email", new Reminder(new EmailOnly()).Route(contact));
        }
    }
}

namespace Samples.TemplateMethod
{
    public sealed class TemplateMethodTests
    {
        [Fact]
        public void Skips_blank_rows()
        {
            Assert.Equal("VIP", Assert.Single(new Tags().Import([" ", " vip "])));
        }

        [Fact]
        public void Host_normalization()
        {
            Assert.Equal("example.org", Assert.Single(new Hosts().Import([" EXAMPLE.ORG "])));
        }
    }
}

namespace Samples.Visitor
{
    public sealed class VisitorTests
    {
        [Fact]
        public void Charge_increases_net()
        {
            Assert.Equal(7, new Charge(7).Accept(new NetRevenue()));
        }

        [Fact]
        public void Refund_decreases_net()
        {
            Assert.Equal(-3, new Refund(3).Accept(new NetRevenue()));
        }
    }
}
