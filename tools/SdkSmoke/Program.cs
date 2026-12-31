// Calls the running API through the generated SDK. Fails the build if the SDK and the API disagree.
using Cascade.Client.Api;
using Cascade.Client.Model;

var payments = new PaymentsApi("http://localhost:8080");
var key = $"sdk-{Guid.NewGuid():N}";

var created = await payments.CreatePaymentAsync(
    idempotencyKey: key,
    createPaymentRequest: new CreatePaymentRequest(amount: 1299, currency: "EUR", paymentMethod: "sim_ok", merchantReference: "sdk-smoke"));
var fetched = await payments.GetPaymentAsync(created.Id);

if (fetched.Id != created.Id || fetched.Amount != 1299 || fetched.Status.ToString() != "Succeeded")
    throw new InvalidOperationException($"Unexpected payment from the SDK: {fetched}");

Console.WriteLine($"SDK created and read back payment {fetched.Id} ({fetched.Status}).");
