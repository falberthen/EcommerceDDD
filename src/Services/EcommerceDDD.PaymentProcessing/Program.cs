var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddCoreInfrastructure(builder.Configuration, options =>
{
    options.UseServiceClientServiceLocation();
    options.DeadLetterServiceClientRejections();

    options.UseKafka(builder.Configuration["Kafka:ConnectionString"]!)
        .AutoProvision();

    // Commands and events have their own topics, so a listener never receives its own messages back.
    options.ListenToKafkaTopic("payments.commands").UseDurableInbox();
    options.PublishMessage<PaymentFinalized>().ToKafkaTopic("payments.events").UseDurableOutbox();
    options.PublishMessage<CustomerReachedStoreCreditLimit>().ToKafkaTopic("payments.events").UseDurableOutbox();

    // Payment processing runs over durable local queues, so a crash can't leave a payment pending.
    options.Policies.UseDurableLocalQueues();
});
services.AddHealthChecks();

// Service clients
services.AddCustomerManagementServiceClient(builder.Configuration);

// Services
services.AddScoped<ICustomerStoreCreditChecker, CustomerStoreCreditChecker>();
services.AddScoped<IOrderPaymentLookup, OrderPaymentLookup>();
services.AddScoped<IEventStoreRepository<Payment>, MartenRepository<Payment>>();

// Marten
services.AddMarten(builder.Configuration, options =>
    options.ConfigureProjections());

// App
var app = builder.Build();
app.UseRouting();
app.UseHealthChecks();

await app.RunAsync();