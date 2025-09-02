export interface DiscussionDetailsWithUserStateDto {
  Id: string;
  MovieId: string;
  Title: string;
  Genre: string;
  Year: string;
  Duration: string;
  Synopsis: string;
  ImageUrl: string;
  IMDBGrade: string;
  PositiveVotesCount: number;
  NegativeVotesCount: number;
  UserVote: boolean | null;
  IsFollowedByCurrentUser: boolean;
}
