var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddCoreInfrastructure(builder.Configuration, options =>
{
    options.UseServiceClientServiceLocation();
    options.DeadLetterServiceClientRejections();

    options.UseKafka(builder.Configuration["Kafka:ConnectionString"]!)
        .AutoProvision();

    // Commands and events have their own topics, so a listener never receives its own messages back.
    options.ListenToKafkaTopic("shipments.commands").UseDurableInbox();
    options.PublishMessage<ShipmentFinalized>().ToKafkaTopic("shipments.events").UseDurableOutbox();
    options.PublishMessage<ShipmentNotDelivered>().ToKafkaTopic("shipments.events").UseDurableOutbox();

    // Shipment processing runs over durable local queues, so a crash can't leave a shipment pending.
    options.Policies.UseDurableLocalQueues();
});
services.AddHealthChecks();

// Service clients
services.AddCustomerManagementServiceClient(builder.Configuration);

// Services
services.AddScoped<IOrderShipmentLookup, OrderShipmentLookup>();
services.AddScoped<IEventStoreRepository<Shipment>, MartenRepository<Shipment>>();

// Marten
services.AddMarten(builder.Configuration, options =>
    options.ConfigureProjections());

// App
var app = builder.Build();
app.UseRouting();
app.UseHealthChecks();

await app.RunAsync();