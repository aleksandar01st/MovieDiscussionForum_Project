import "../assets/styles/Auth.css";
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import type { RegisterForm } from "../types/RegisterForm";
import { register as registerUser } from "../api/authService";

export default function Register() {
  const navigate = useNavigate();
  const [form, setForm] = useState<RegisterForm>({
    name: "",
    lastName: "",
    gender: "",
    country: "",
    city: "",
    address: "",
    email: "",
    password: "",
    image: null,
  });

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>
  ) => {
    const { name, value, files } = e.target as HTMLInputElement;

    if (files && files.length > 0) {
      setForm((prev) => ({ ...prev, [name]: files[0] }));
    } else {
      setForm((prev) => ({ ...prev, [name]: value }));
    }
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      setForm((prev) => ({ ...prev, image: e.target.files![0] }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (form.password.length < 8) {
      alert("Lozinka mora imati najmanje 8 karaktera");
      return;
    }

    const formData = new FormData();
    formData.append("name", form.name);
    formData.append("lastName", form.lastName);
    formData.append("gender", form.gender);
    formData.append("country", form.country);
    formData.append("city", form.city);
    formData.append("address", form.address);
    formData.append("email", form.email);
    formData.append("password", form.password);

    if (form.image) {
      formData.append("profileImage", form.image);
    }
    try {
      const data = await registerUser(formData);

      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify(data.user));

      alert(data.message || "Korisnik registrovan!");
      navigate("/login");
    } catch (error: any) {
      console.error("Greška pri registraciji:", error);

      // backend vraća errors: [{Field, Message}, ...]
      if (error.response?.data?.errors) {
        const messages = error.response.data.errors
          .map((e: any) => `${e.Field}: ${e.Message}`)
          .join("\n");
        alert(messages);
      } else if (error.response?.data?.message) {
        // fallback za običnu poruku
        alert(error.response.data.message);
      } else {
        alert("Došlo je do greške!");
      }
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-container">
        <h2>Registracija</h2>
        <form className="auth-form" onSubmit={handleSubmit}>
          <input
            type="text"
            name="name"
            placeholder="Ime"
            value={form.name}
            onChange={handleChange}
            required
          />
          <input
            type="text"
            name="lastName"
            placeholder="Prezime"
            value={form.lastName}
            onChange={handleChange}
            required
          />
          <select
            name="gender"
            value={form.gender}
            onChange={handleChange}
            required
          >
            <option value="">Pol</option>
            <option value="M">Muški</option>
            <option value="Ž">Ženski</option>
          </select>
          <input
            type="text"
            name="country"
            placeholder="Država"
            value={form.country}
            onChange={handleChange}
            required
          />
          <input
            type="text"
            name="city"
            placeholder="Grad"
            value={form.city}
            onChange={handleChange}
            required
          />
          <input
            type="text"
            name="address"
            placeholder="Adresa"
            value={form.address}
            onChange={handleChange}
            required
          />
          <input
            type="email"
            name="email"
            placeholder="Email"
            value={form.email}
            onChange={handleChange}
            required
          />
          <input
            type="password"
            name="password"
            placeholder="Lozinka"
            value={form.password}
            onChange={handleChange}
            required
          />
          <input
            type="file"
            name="profileImage"
            accept="image/*"
            onChange={handleFileChange}
          />
          <button type="submit">Registruj se</button>
        </form>
        <div className="auth-footer">
          Već imate nalog? <Link to="/login">Prijavite se</Link>
        </div>
      </div>
    </div>
  );
}
