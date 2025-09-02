// src/api/authService.ts
import apiClient from "./apiClient";

export const login = async (email: string, password: string) => {
  const formData = new URLSearchParams();
  formData.append("email", email);
  formData.append("password", password);

  const { data } = await apiClient.post("users/login", formData, {
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
  });

  return data;
};

export const register = async (formData: FormData) => {
  const response = await apiClient.post("/users/register", formData, {
    headers: {
      "Content-Type": "multipart/form-data",
    },
  });
  return response.data;
};
