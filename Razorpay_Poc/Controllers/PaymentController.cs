using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Razorpay_Poc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {

        private readonly IDbConnection _dbConnection;
        private readonly IConfiguration _config;

        public PaymentController(IDbConnection dbConnection, IConfiguration config)
        {
            _dbConnection = dbConnection;
            _config = config;
        }

        // ✅ 1. Create Order
        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] decimal amount)
        {
            var key = _config["Razorpay:Key"];
            var secret = _config["Razorpay:Secret"];

            var client = new RazorpayClient(key, secret);

                var options = new Dictionary<string, object>
            {
                { "amount", amount * 100 }, // paise
                { "currency", "INR" },
                { "receipt", Guid.NewGuid().ToString() }
            };

            var order = client.Order.Create(options);
            string orderId = order["id"].ToString();

            // 🔹 Save Order in DB


            string query = @"INSERT INTO Orders (OrderId, Amount, Status,Currency)
                         VALUES (@OrderId, @Amount, 'Created', 'INR')";

            await _dbConnection.ExecuteAsync(query, new
            {
                OrderId = orderId,
                Amount = amount
            });

            return Ok(new
            {
                orderId = orderId,
                key = key,
                amount = amount
            });
        }


        // 🔹 Model
        public class PaymentVerifyModel
        {
            public string OrderId { get; set; }
            public string PaymentId { get; set; }
            public string Signature { get; set; }
        }


        // ✅ 2. Verify Payment
        [HttpPost("verify-payment")]
        public async Task<IActionResult> VerifyPayment([FromBody] PaymentVerifyModel model)
        {
            var secret = _config["Razorpay:Secret"];

            string payload = model.OrderId + "|" + model.PaymentId;
            string generatedSignature = GenerateSignature(payload, secret);

 
            if (generatedSignature == model.Signature)
            {
                // 🔹 Save Payment
                string insertPayment = @"INSERT INTO Payments (OrderId, PaymentId, Signature, Status)
                                     VALUES (@OrderId, @PaymentId, @Signature, 'Success')";

                await _dbConnection.ExecuteAsync(insertPayment, new
                {
                    model.OrderId,
                    model.PaymentId,
                    model.Signature
                });

                // 🔹 Update Order
                string updateOrder = @"UPDATE Orders SET Status = 'Paid'
                                   WHERE OrderId = @OrderId";

                await _dbConnection.ExecuteAsync(updateOrder, new
                {
                    model.OrderId
                });

                return Ok("Payment Success");
            }
            else
            {
                string insertPayment = @"INSERT INTO Payments (OrderId, PaymentId, Signature, Status)
                                     VALUES (@OrderId, @PaymentId, @Signature, 'Failed')";

                await _dbConnection.ExecuteAsync(insertPayment, new
                {
                    model.OrderId,
                    model.PaymentId,
                    model.Signature
                });

                // 🔹 Update Order
                string updateFailedOrder = @"UPDATE Orders SET Status = 'Failed'
                                   WHERE OrderId = @OrderId";

                await _dbConnection.ExecuteAsync(updateFailedOrder, new
                {
                    model.OrderId
                });

                return BadRequest("Payment Failed");
            }
        }

        // 🔐 Signature Generator
        private string GenerateSignature(string payload, string secret)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secret);
            var messageBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(messageBytes);

            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

    }
}
