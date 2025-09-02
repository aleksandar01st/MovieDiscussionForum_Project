import apiClient from "./apiClient";

// Dohvati sve filmove
export const getAllMovies = async () => {
  try {
    const response = await apiClient.get("/movies");
    return response.data; // niz filmova sa backenda
  } catch (error) {
    console.error("Greška pri dohvatanju filmova:", error);
    return [];
  }
};

// Kreiraj novi film
export const createMovie = async (formData: FormData) => {
  const response = await apiClient.post("/movies/create", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return response.data;
};

// Update postojećeg filma
export const updateMovie = async (id: string, formData: FormData) => {
  const response = await apiClient.put(`/movies/update/${id}`, formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return response.data;
};

// Delete filma
export const deleteMovie = async (id: string) => {
  const response = await apiClient.delete(`/movies/delete/${id}`);
  return response.data;
};
