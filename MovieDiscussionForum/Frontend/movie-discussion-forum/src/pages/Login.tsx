import "../assets/styles/Auth.css";
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { login } from "../api/authService";
import type { LoginProps } from "../types/LoginProps";

export default function Login({ setUser }: LoginProps) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const data = await login(email, password);
      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify(data.user));
      setUser(data.user); // odmah osvežava navbar
      // alert("Prijavljen korisnik!");
      navigate("/");
    } catch (error) {
      console.error("Greška prilikom prijave:", error);
      alert("Neuspešna prijava");
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-container">
        <h2>Prijava</h2>
        <form className="auth-form" onSubmit={handleSubmit}>
          <input
            type="email"
            placeholder="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
          <input
            type="password"
            placeholder="Lozinka"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
          <button type="submit">Prijavi se</button>
        </form>
        <div className="auth-footer">
          Nemate nalog? <Link to="/register">Registrujte se</Link>
        </div>
      </div>
    </div>
  );
}
