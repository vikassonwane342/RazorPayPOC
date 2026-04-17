import React from "react";
import { createOrder, verifyPayment } from "../services/paymentService";
import { useNavigate } from "react-router-dom";

function Home() {
  const navigate = useNavigate();

  const handlePayment = async () => {
    try {
      const order = await createOrder(500);

      const options = {
        key: order.key,
        amount: order.amount * 100,
        currency: "INR",
        name: "Demo App",
        description: "Test Payment",
        order_id: order.orderId,

        handler: async function (response:any) {
          try {
            await verifyPayment({
              orderId: response.razorpay_order_id,
              paymentId: response.razorpay_payment_id,
              signature: response.razorpay_signature
            });

            navigate("/success");
          } catch {
            navigate("/failure");
          }
        },

        modal: {
          ondismiss: function () {
            navigate("/failure");
          }
        },

        prefill: {
          name: "Test User",
          email: "test@test.com"
        },

        theme: {
          color: "#3399cc"
        }
      };

      const rzp = new window.Razorpay(options);
      rzp.open();

    } catch (err) {
      console.error(err);
      navigate("/failure");
    }
  };

  return (
    <div style={{ textAlign: "center", marginTop: "100px" }}>
      <h2>Razorpay Payment Demo</h2>
      <button onClick={handlePayment}>
        Pay ₹500
      </button>
    </div>
  );
}

export default Home;