import "../assets/styles/NewDiscussion.css";
import { useState, useEffect } from "react";
import {
  getDiscussionDetails,
  updateDiscussionMovie,
} from "../api/discussionService";
import { useParams, useNavigate } from "react-router-dom";

interface FormState {
  title: string;
  year: string;
  genre: string;
  imdb: string;
  synopsis: string;
  duration: string;
  image: File | null;
}

export default function EditDiscussion() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [form, setForm] = useState<FormState>({
    title: "",
    year: "",
    genre: "",
    imdb: "",
    synopsis: "",
    duration: "",
    image: null,
  });

  const [existingImage, setExistingImage] = useState<string>("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;

    const fetchData = async () => {
      try {
        const data = await getDiscussionDetails(id);

        setForm({
          title: data.Title || "",
          year: data.Year || "",
          genre: data.Genre || "",
          imdb: data.IMDBGrade?.toString() || "",
          synopsis: data.Synopsis || "",
          duration: data.Duration || "",
          image: null,
        });

        setExistingImage(data.ImageUrl || "");
      } catch (err) {
        console.error("Greška pri dohvatanju diskusije:", err);
        alert("Ne mogu da dohvatim podatke diskusije.");
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [id]);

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
    if (!id) return;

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
      await updateDiscussionMovie(id, formData);
      alert("Diskusija uspešno ažurirana!");
      navigate(`/discussion/${id}`);
    } catch (error) {
      console.error("Greška pri ažuriranju diskusije:", error);
      alert("Došlo je do greške!");
    }
  };

  if (loading) return <div>Učitavanje...</div>;

  return (
    <div className="new-discussion-container">
      <h2>Izmeni diskusiju</h2>
      <form className="new-discussion-form" onSubmit={handleSubmit}>
        <div className="form-group">
          <span className="form-label">Naziv filma</span>
          <input
            type="text"
            name="title"
            value={form.title}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <span className="form-label">Godina izlaska</span>
          <input
            type="number"
            name="year"
            value={form.year}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <span className="form-label">Žanr</span>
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
        </div>

        <div className="form-group">
          <span className="form-label">IMDB ocena</span>
          <input
            type="number"
            step="0.1"
            name="imdb"
            value={form.imdb}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <span className="form-label">Sinopsis</span>
          <textarea
            name="synopsis"
            value={form.synopsis}
            onChange={handleChange}
            required
          ></textarea>
        </div>

        <div className="form-group">
          <span className="form-label">Trajanje (u minutima)</span>
          <input
            type="number"
            name="duration"
            value={form.duration}
            onChange={handleChange}
            required
          />
        </div>

        {existingImage && (
          <div className="form-group">
            <span className="form-label">Trenutna slika:</span>
            <img
              src={existingImage}
              alt="Trenutna slika"
              style={{ maxWidth: "200px" }}
            />
          </div>
        )}

        <div className="form-group">
          <span className="form-label">Izmeni sliku</span>
          <input
            type="file"
            name="image"
            accept="image/*"
            onChange={handleChange}
          />
        </div>

        <button type="submit">Ažuriraj diskusiju</button>
      </form>
    </div>
  );
}
