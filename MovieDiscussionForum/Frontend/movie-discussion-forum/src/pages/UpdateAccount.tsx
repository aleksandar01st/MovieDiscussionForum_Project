import { useState, useEffect } from "react";
import "../assets/styles/UpdateAccount.css";
import type { UpdateAccountFormData } from "../types/User";

export default function UpdateAccount() {
  const [formData, setFormData] = useState<UpdateAccountFormData>({
    name: "",
    lastName: "",
    gender: "",
    country: "",
    city: "",
    address: "",
    password: "",
    profilePicture: null,
  });
  const [previewImage, setPreviewImage] = useState<string | null>(null);

  useEffect(() => {
    const storedUser = localStorage.getItem("user");
    if (storedUser) {
      const parsedUser = JSON.parse(storedUser);
      setFormData((prev) => ({
        ...prev,
        name: parsedUser.Name || "",
        lastName: parsedUser.LastName || "",
        gender: parsedUser.Gender || "",
        country: parsedUser.Country || "",
        city: parsedUser.City || "",
        address: parsedUser.Address || "",
        // password ostaje prazan
      }));
      if (parsedUser.ProfilePictureUrl) {
        setPreviewImage(parsedUser.ProfilePictureUrl);
      }
    }
  }, []);

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>
  ) => {
    const { name, value, files } = e.target as HTMLInputElement;
    if (name === "profilePicture") {
      const file = files && files[0];
      setFormData((prev) => ({
        ...prev,
        profilePicture: file || null,
      }));
      if (file) {
        setPreviewImage(URL.createObjectURL(file));
      }
    } else {
      setFormData((prev) => ({
        ...prev,
        [name as keyof UpdateAccountFormData]: value,
      }));
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    const token = localStorage.getItem("token");
    if (!token) {
      alert("Niste ulogovani.");
      return;
    }

    const data = new FormData();
    Object.keys(formData).forEach((key) => {
      if (formData[key as keyof UpdateAccountFormData]) {
        data.append(key, formData[key as keyof UpdateAccountFormData] as any);
      }
    });

    try {
      const res = await fetch("http://localhost:8080/api/users/update", {
        method: "PUT",
        headers: {
          Authorization: `Bearer ${token}`,
        },
        body: data,
      });

      const result = await res.json();
      if (res.ok) {
        alert("Nalog uspešno ažuriran.");
        // Opcionalno: osveži localStorage sa novim podacima
        localStorage.setItem(
          "user",
          JSON.stringify({
            ...JSON.parse(localStorage.getItem("user")!),
            ...formData,
          })
        );
      } else {
        alert(result.message || "Greška pri ažuriranju naloga.");
      }
    } catch (error) {
      console.error(error);
      alert("Došlo je do greške.");
    }
  };

  return (
    <div className="update-account-container">
      <h2>Izmeni nalog</h2>
      <form className="update-account-form" onSubmit={handleSubmit}>
        <input
          name="name"
          placeholder="Ime"
          value={formData.name}
          onChange={handleChange}
        />
        <input
          name="lastName"
          placeholder="Prezime"
          value={formData.lastName}
          onChange={handleChange}
        />
        <select name="gender" value={formData.gender} onChange={handleChange}>
          <option value="">Pol</option>
          <option value="Male">Muški</option>
          <option value="Female">Ženski</option>
        </select>
        <input
          name="country"
          placeholder="Država"
          value={formData.country}
          onChange={handleChange}
        />
        <input
          name="city"
          placeholder="Grad"
          value={formData.city}
          onChange={handleChange}
        />
        <input
          name="address"
          placeholder="Adresa"
          value={formData.address}
          onChange={handleChange}
        />
        <input
          type="password"
          name="password"
          placeholder="Nova lozinka"
          onChange={handleChange}
        />
        <input type="file" name="profilePicture" onChange={handleChange} />

        {previewImage && (
          <div className="update-account-preview">
            <img src={previewImage} alt="Preview" />
          </div>
        )}

        <button type="submit">Sačuvaj izmene</button>
      </form>
    </div>
  );
}
