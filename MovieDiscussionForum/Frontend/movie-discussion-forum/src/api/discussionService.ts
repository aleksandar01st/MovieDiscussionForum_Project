// src/api/discussionService.ts
import apiClient from "./apiClient";
import type { DiscussionDetailsWithUserStateDto } from "../types/DiscussionDetailsWithUserStateDto";
import type { DiscussionVoteDto } from "../types/DiscussionVoteDto";

// Kreiranje diskusije o postojećem filmu
export const createDiscussion = async (movieId: string) => {
  const formData = new FormData();
  formData.append("movieId", movieId);

  const response = await apiClient.post("/discussions/create", formData, {
    headers: {
      "Content-Type": "multipart/form-data",
    },
  });
  return response.data;
};

// Kreiranje diskusije sa novim filmom
export const createDiscussionWithMovie = async (formData: FormData) => {
  const response = await apiClient.post(
    "/discussions/create-with-movie",
    formData,
    {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    }
  );
  return response.data;
};

// Dohvati detalje diskusije
export const getDiscussionDetails = async (id: string) => {
  const response = await apiClient.get(`/discussions/${id}`);
  return response.data; // vraća objekat DiscussionDetailsDTO
};

export const getDiscussionByMovieId = async (movieId: string) => {
  const res = await apiClient.get(`/discussions/by-movie/${movieId}`);
  return res.data; // očekuje { id: string, title: string, ... }
};

export async function getAllDiscussionsWithUserState(): Promise<
  DiscussionDetailsWithUserStateDto[]
> {
  const response = await apiClient.get("/discussions/extended/with-user-state");
  return response.data;
}

// Pretraga po naslovu i žanru
export const searchDiscussions = async (title?: string, genre?: string) => {
  const params: Record<string, string> = {};
  if (title) params.title = title;
  if (genre) params.genre = genre;

  const response = await apiClient.get("/discussions/search", { params });
  return response.data;
};

// Glasanje
export const voteDiscussion = async (id: string, isPositive: boolean) => {
  const response = await apiClient.post(
    `/discussions/extended/${id}/vote?isPositive=${isPositive}`
  );
  return response.data;
};

// Praćenje diskusije
export const followDiscussion = async (id: string) => {
  const response = await apiClient.post(`/discussions/${id}/follow`);
  return response.data;
};

// Otprati diskusiju
export const unfollowDiscussion = async (id: string) => {
  const response = await apiClient.delete(`/discussions/${id}/unfollow`);
  return response.data;
};

// Najpozitivnije
export const getMostPositiveDiscussions = async (take?: number) => {
  const response = await apiClient.get("/discussions/most-positive", {
    params: { take },
  });
  return response.data;
};

// Najnegativnije
export const getMostNegativeDiscussions = async (take?: number) => {
  const response = await apiClient.get("/discussions/most-negative", {
    params: { take },
  });
  return response.data;
};

export const getDiscussionVotes = async (discussionId: string) => {
  const response = await apiClient.get<DiscussionVoteDto[]>(
    "discussions/extended/with-user-state"
  );

  // Filtriraj diskusiju po ID-ju
  const discussion = response.data.find((d) => d.Id === discussionId);
  return (
    discussion ?? {
      PositiveVotesCount: 0,
      NegativeVotesCount: 0,
      UserVote: null,
    }
  );
};

// Dohvati detalje glasova za jednu diskusiju po ID-ju
export const getDiscussionVotesById = async (discussionId: string) => {
  const response = await apiClient.get<DiscussionDetailsWithUserStateDto>(
    `/vote/${discussionId}`
  );
  return response.data; // vraća objekat sa PositiveVotesCount, NegativeVotesCount i UserVote
};

// Brisanje diskusije (samo autor ili admin)
export const deleteDiscussion = async (discussionId: string) => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Niste ulogovani.");

  const response = await apiClient.delete(`/discussions/${discussionId}`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  return response.data;
};

// Update diskusije sa novim podacima o filmu
export const updateDiscussionMovie = async (
  discussionId: string,
  formData: FormData
) => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Niste ulogovani.");

  const response = await apiClient.put(
    `/discussions/${discussionId}/update-movie`,
    formData,
    {
      headers: {
        "Content-Type": "multipart/form-data",
        Authorization: `Bearer ${token}`,
      },
    }
  );

  return response.data; // vraća { Success: true/false, Errors?: [...] }
};
