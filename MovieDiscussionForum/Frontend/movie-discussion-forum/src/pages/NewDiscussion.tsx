import "../assets/styles/NewDiscussion.css";
import { useState } from "react";
import { createDiscussionWithMovie } from "../api/discussionService";

export default function NewDiscussion() {
  const [form, setForm] = useState({
    title: "",
    year: "",
    genre: "",
    imdb: "",
    synopsis: "",
    duration: "",
    image: null as File | null,
  });

  const handleChange = (
    e: React.ChangeEvent<
      HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement
    >
  ) => {
    const { name, value, files } = e.target as HTMLInputElement;
    if (files && files.length > 0) {
      setForm({ ...form, [name]: files[0] });
    } else {
      setForm({ ...form, [name]: value });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    const formData = new FormData();
    formData.append("title", form.title);
    formData.append("year", form.year);
    formData.append("genre", form.genre);
    formData.append("imdbGrade", form.imdb);
    formData.append("synopsis", form.synopsis);
    formData.append("duration", form.duration);
    if (form.image) {
      formData.append("movieImageUrl", form.image);
    }

    try {
      await createDiscussionWithMovie(formData);
      alert("Diskusija uspešno kreirana!");
    } catch (error) {
      console.error("Greška pri kreiranju diskusije:", error);
      alert("Došlo je do greške!");
    }
  };

  return (
    <div className="new-discussion-container">
      <h2>Nova diskusija</h2>
      <form className="new-discussion-form" onSubmit={handleSubmit}>
        <input
          type="text"
          name="title"
          placeholder="Naziv filma"
          value={form.title}
          onChange={handleChange}
          required
        />
        <input
          type="number"
          name="year"
          placeholder="Godina izlaska"
          value={form.year}
          onChange={handleChange}
          required
        />
        <select
          name="genre"
          value={form.genre}
          onChange={handleChange}
          required
        >
          <option value="">Izaberi žanr</option>
          <option value="Drama">Drama</option>
          <option value="Akcija">Akcija</option>
          <option value="Komedija">Komedija</option>
          <option value="Triler">Triler</option>
        </select>
        <input
          type="number"
          step="0.1"
          name="imdb"
          placeholder="IMDB ocena"
          value={form.imdb}
          onChange={handleChange}
          required
        />
        <textarea
          name="synopsis"
          placeholder="Sinopsis"
          value={form.synopsis}
          onChange={handleChange}
          required
        ></textarea>
        <input
          type="number"
          name="duration"
          placeholder="Trajanje (u minutima)"
          value={form.duration}
          onChange={handleChange}
          required
        />
        <input
          type="file"
          name="image"
          accept="image/*"
          onChange={handleChange}
        />
        <button type="submit">Pokreni diskusiju</button>
      </form>
    </div>
  );
}
