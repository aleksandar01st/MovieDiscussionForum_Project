// src/api/commentService.ts
import apiClient from "./apiClient";
import type { CommentDto } from "../types/CommentDto";

// Dohvati sve komentare za diskusiju
export const getComments = async (
  discussionId: string
): Promise<CommentDto[]> => {
  const res = await apiClient.get(`/discussions/${discussionId}/comments`);
  return res.data; // niz CommentDto
};

export const addComment = async (
  discussionId: string,
  text: string
): Promise<CommentDto> => {
  const formData = new FormData();
  formData.append("text", text);
  const res = await apiClient.post(
    `/discussions/${discussionId}/comments`,
    formData
  );
  return res.data; // novi CommentDto
};
