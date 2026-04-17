import React from "react";
import { useNavigate } from "react-router-dom";

function Failure() {
  const navigate = useNavigate();

  return (
    <div style={{ textAlign: "center", marginTop: "100px" }}>
      <h2>❌ Payment Failed or Cancelled</h2>
      <button onClick={() => navigate("/")}>
        Try Again
      </button>
    </div>
  );
}

export default Failure;