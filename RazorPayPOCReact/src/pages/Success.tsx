import React from "react";
import { useNavigate } from "react-router-dom";

function Success() {
  const navigate = useNavigate();

  return (
    <div style={{ textAlign: "center", marginTop: "100px" }}>
      <h2>✅ Payment Successful</h2>
      <button onClick={() => navigate("/")}>
        Go Home
      </button>
    </div>
  );
}

export default Success;