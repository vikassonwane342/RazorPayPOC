const BASE_URL = "https://localhost:7168/api/payment";

export const createOrder = async (amount:any) => {
  const res = await fetch(`${BASE_URL}/create-order`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(amount)
  });

  return res.json();
};

export const verifyPayment = async (data:any) => {
  const res = await fetch(`${BASE_URL}/verify-payment`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(data)
  });

  if (!res.ok) throw new Error("Verification failed");

  return res.text();
};