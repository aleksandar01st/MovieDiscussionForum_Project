export type DiscussionVoteDto = {
  Id: string;
  Title: string;
  PositiveVotesCount: number;
  NegativeVotesCount: number;
  UserVote: boolean | null; // true = like, false = dislike, null = nema glasa
};
