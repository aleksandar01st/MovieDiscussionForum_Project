import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import "../assets/styles/Discussion.css";
import {
  voteDiscussion,
  followDiscussion,
  unfollowDiscussion,
  getDiscussionDetails,
  getDiscussionVotesById, // novi API poziv
  deleteDiscussion,
} from "../api/discussionService";
import { getComments, addComment } from "../api/commentService";
import type { CommentDto } from "../types/CommentDto";

type VoteData = {
  positive: number;
  negative: number;
  userVote: boolean | null;
};

export default function Discussion() {
  const { discussionId } = useParams<{ discussionId: string }>();
  const [details, setDetails] = useState<{
    title: string;
    year: number;
    genre: string;
    synopsis: string;
    duration: number;
    imageUrl: string;
    imdbGrade: string;
    authorId: string;
  } | null>(null);

  const navigate = useNavigate();
  const [comments, setComments] = useState<CommentDto[]>([]);
  const [newComment, setNewComment] = useState("");
  const [errorMessages, setErrorMessages] = useState<string[]>([]);
  const [isFollowing, setIsFollowing] = useState(false);
  const [currentUser, setCurrentUser] = useState<{
    IsAuthor?: boolean;
    Email: string;
  } | null>(null);
  const [votes, setVotes] = useState<VoteData>({
    positive: 0,
    negative: 0,
    userVote: null,
  });

  useEffect(() => {
    const storedUser = localStorage.getItem("user");
    if (storedUser) {
      setCurrentUser(JSON.parse(storedUser));
    }
  }, []);

  // Dohvat detalja diskusije i komentara
  useEffect(() => {
    if (!discussionId) return;

    const fetchData = async () => {
      try {
        const discussionData = await getDiscussionDetails(discussionId);
        setDetails({
          title: discussionData.Title,
          year: discussionData.Year,
          genre: discussionData.Genre,
          synopsis: discussionData.Synopsis,
          duration: discussionData.Duration,
          imageUrl: discussionData.ImageUrl,
          imdbGrade: discussionData.IMDBGrade,
          authorId: discussionData.AuthorId,
        });

        const commentData = await getComments(discussionId);
        setComments(commentData);
        setIsFollowing(discussionData.IsFollowedByCurrentUser);
      } catch (err) {
        console.error("Greška pri dohvatanju podataka:", err);
      }
    };

    fetchData();
  }, [discussionId]);

  // Dohvat glasova
  const fetchVotes = async () => {
    if (!discussionId) return;

    try {
      const data = await getDiscussionVotesById(discussionId);
      setVotes({
        positive: data.PositiveVotesCount,
        negative: data.NegativeVotesCount,
        userVote: data.UserVote,
      });
    } catch (err) {
      console.error("Greška pri dohvatanju glasova:", err);
    }
  };

  useEffect(() => {
    fetchVotes();
  }, [discussionId]);

  const handleAddComment = async () => {
    if (!newComment.trim() || !discussionId) return;

    try {
      const newCommentDto: CommentDto = await addComment(
        discussionId,
        newComment
      );
      setComments((prev) => [...prev, newCommentDto]);
      setNewComment("");
      setErrorMessages([]);
    } catch (err: any) {
      if (err.response?.data?.Errors) {
        setErrorMessages(err.response.data.Errors.map((e: any) => e.Message));
      } else if (err.response?.data?.Message) {
        setErrorMessages([err.response.data.Message]);
      } else {
        setErrorMessages(["Došlo je do greške."]);
      }
    }
  };

  const handleVote = async (isPositive: boolean) => {
    if (!discussionId) return;
    try {
      const data = await voteDiscussion(discussionId, isPositive);

      setVotes({
        positive: data.PositiveVotesCount,
        negative: data.NegativeVotesCount,
        userVote: data.UserVote,
      });
    } catch (err: any) {
      console.error(err);
    }
  };

  const handleFollow = async () => {
    if (!discussionId) return;
    try {
      if (isFollowing) {
        await unfollowDiscussion(discussionId);
        setIsFollowing(false);
      } else {
        await followDiscussion(discussionId);
        setIsFollowing(true);
      }
      setErrorMessages([]);
    } catch (err: any) {
      if (err.response?.data?.Message)
        setErrorMessages([err.response.data.Message]);
      else setErrorMessages(["Došlo je do greške."]);
    }
  };

  const handleDeleteDiscussion = async () => {
    if (!discussionId) return;

    if (
      !window.confirm("Da li ste sigurni da želite da obrišete ovu diskusiju?")
    )
      return;

    try {
      await deleteDiscussion(discussionId);
      alert("Diskusija je obrisana.");
      // Prebaci korisnika na početnu stranicu
      window.location.href = "/";
    } catch (err: any) {
      console.error(err);
      if (err.response?.data?.Message) {
        alert(err.response.data.Message);
      } else {
        alert("Došlo je do greške pri brisanju diskusije.");
      }
    }
  };

  return (
    <div className="discussion-container">
      <div className="discussion-left">
        {details && <img src={details.imageUrl} alt={details.title} />}
      </div>

      <div className="discussion-right">
        {details && (
          <>
            <h2>
              {details.title} ({details.year})
            </h2>
            <div className="discussion-meta">
              Žanr: {details.genre} | Trajanje: {details.duration} | IMDB:{" "}
              {details.imdbGrade}
            </div>
            <p>Sinopsis: {details.synopsis}</p>
          </>
        )}

        <div className="reactions">
          <button
            className={votes.userVote === true ? "active" : ""}
            onClick={() => handleVote(true)}
            disabled={details?.authorId === currentUser?.Email}
          >
            👍 Pozitivno ({votes.positive})
          </button>
          <button
            className={votes.userVote === false ? "active" : ""}
            onClick={() => handleVote(false)}
            disabled={details?.authorId === currentUser?.Email}
          >
            👎 Negativno ({votes.negative})
          </button>
          <button
            className={isFollowing ? "following" : ""}
            onClick={handleFollow}
            disabled={details?.authorId === currentUser?.Email}
          >
            {isFollowing ? "− Otprati diskusiju" : "+ Prati diskusiju"}
          </button>
          {details?.authorId === currentUser?.Email && (
            <>
              <button
                className="delete-discussion"
                onClick={handleDeleteDiscussion}
              >
                🗑 Obriši diskusiju
              </button>
              <button
                className="update-discussion"
                onClick={() => navigate(`/edit-discussion/${discussionId}`)}
              >
                ✏ Izmeni diskusiju
              </button>
            </>
          )}
        </div>

        {errorMessages.length > 0 && (
          <div className="error-messages">
            {errorMessages.map((msg, i) => (
              <div key={i} className="error">
                {msg}
              </div>
            ))}
          </div>
        )}

        <div className="comments-section">
          <h3>Komentari ({comments.length})</h3>
          {comments.map((c) => (
            <div className="comment" key={c.CommentId}>
              <strong>{c.UserName}:</strong> {c.Text}
            </div>
          ))}
          <div className="add-comment">
            <textarea
              placeholder="Ostavite komentar..."
              value={newComment}
              onChange={(e) => setNewComment(e.target.value)}
            ></textarea>
            <button onClick={handleAddComment}>Objavi</button>
          </div>
        </div>
      </div>
    </div>
  );
}
