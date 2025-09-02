import { useEffect, useState } from "react";
import "../assets/styles/Home.css";
import MovieCard from "../components/MovieCard";
import { Link } from "react-router-dom";
import { getAllMovies } from "../api/movieService";
import {
  getAllDiscussionsWithUserState,
  searchDiscussions,
} from "../api/discussionService"; // ⬅ nova f-ja
import type { DiscussionDetailsWithUserStateDto } from "../types/DiscussionDetailsWithUserStateDto"; // ⬅ frontend DTO

interface Movie {
  id: string;
  title: string;
  year: number;
  genre: string;
  image: string;
  positive: number;
  negative: number;
}

export default function Home() {
  const [movies, setMovies] = useState<Movie[]>([]);
  const [discussionIds, setDiscussionIds] = useState<{
    [movieId: string]: string;
  }>({});
  const [currentPage, setCurrentPage] = useState(1);
  const moviesPerPage = 3;

  // glavni fetch (sve ili filtrirano)
  const fetchMoviesAndDiscussions = async (
    filteredDiscussions?: DiscussionDetailsWithUserStateDto[]
  ) => {
    try {
      const data = await getAllMovies();
      const mappedMovies: Movie[] = data.map((m: any) => ({
        id: m.RowKey,
        title: m.Title,
        year: parseInt(m.Year),
        genre: m.Genre,
        image: m.MovieImageUrl,
        positive: 0,
        negative: 0,
      }));

      const discussions: DiscussionDetailsWithUserStateDto[] =
        filteredDiscussions || (await getAllDiscussionsWithUserState());

      // link za klik na MovieCard -> vodi na neku diskusiju tog filma
      const ids: { [movieId: string]: string } = {};
      discussions.forEach((d) => {
        ids[d.MovieId] = d.Id;
      });
      setDiscussionIds(ids);

      // prikazi samo filtrirane filmove (ako ima filtera)
      const moviesToUse = filteredDiscussions
        ? mappedMovies.filter((movie) =>
            discussions.some((d) => d.MovieId === movie.id)
          )
        : mappedMovies;

      const updatedMovies = moviesToUse.map((movie) => {
        const discussion = discussions.find((d) => d.MovieId === movie.id);
        return {
          ...movie,
          positive: discussion?.PositiveVotesCount ?? 0,
          negative: discussion?.NegativeVotesCount ?? 0,
        };
      });

      setMovies(updatedMovies);
    } catch (err) {
      console.error("Greška pri dohvatanju filmova i diskusija:", err);
    }
  };

  // sortiranje
  const fetchSortedDiscussions = async (type: "positive" | "negative") => {
    try {
      const discussions: DiscussionDetailsWithUserStateDto[] =
        await getAllDiscussionsWithUserState();

      await fetchMoviesAndDiscussions(discussions);

      setMovies((prev) =>
        [...prev].sort((a, b) =>
          type === "positive"
            ? b.positive - a.positive || b.year - a.year
            : b.negative - a.negative || b.year - a.year
        )
      );
    } catch (err) {
      console.error("Greška pri sortiranju diskusija:", err);
    }
  };

  // event listener za sort

  useEffect(() => {
    const handleSortEvent = async (e: any) => {
      const type: "positive" | "negative" = e.detail;
      await fetchSortedDiscussions(type);
    };

    window.addEventListener("sortDiscussions", handleSortEvent);
    return () => window.removeEventListener("sortDiscussions", handleSortEvent);
  }, []);

  // event listener za search (title + genre)
  useEffect(() => {
    const handleSearchEvent = async (e: any) => {
      const { title, genre } = (e.detail || {}) as {
        title?: string;
        genre?: string;
      };

      const normalizedTitle = title?.trim() || undefined;
      const normalizedGenre =
        genre && genre !== "Svi žanrovi" && genre !== "svi" ? genre : undefined;

      // ako nema filtera -> vrati sve
      if (!normalizedTitle && !normalizedGenre) {
        await fetchMoviesAndDiscussions();
        return;
      }
      try {
        const raw: any[] = await searchDiscussions(
          normalizedTitle,
          normalizedGenre
        );

        if (!raw || raw.length === 0) {
          setMovies([]);
          setDiscussionIds({});
          return;
        }

        // dohvati extended sa tačnim brojem glasova
        const allExt = await getAllDiscussionsWithUserState();

        const rawIds = new Set(raw.map((d: any) => d.RowKey));
        const filteredExtended: DiscussionDetailsWithUserStateDto[] =
          allExt.filter((x) => rawIds.has(x.Id));

        await fetchMoviesAndDiscussions(filteredExtended);
      } catch (err) {
        console.error("Greška pri pretrazi:", err);
      }
    };
    window.addEventListener("searchMovies", handleSearchEvent);
    return () => window.removeEventListener("searchMovies", handleSearchEvent);
  }, []);

  // inicijalni prikaz (sve)
  useEffect(() => {
    fetchMoviesAndDiscussions();
  }, []);

  // Paginacija
  const indexOfLastMovie = currentPage * moviesPerPage;
  const indexOfFirstMovie = indexOfLastMovie - moviesPerPage;
  const currentMovies = movies.slice(indexOfFirstMovie, indexOfLastMovie);
  const totalPages = Math.ceil(movies.length / moviesPerPage);

  const goToNextPage = () => {
    if (currentPage < totalPages) setCurrentPage(currentPage + 1);
  };

  const goToPrevPage = () => {
    if (currentPage > 1) setCurrentPage(currentPage - 1);
  };

  return (
    <div>
      <div className="movie-grid">
        {currentMovies.map((m) => (
          <Link
            key={m.id}
            to={
              discussionIds[m.id] ? `/discussion/${discussionIds[m.id]}` : "#"
            }
            style={{ textDecoration: "none" }}
          >
            <MovieCard {...m} />
          </Link>
        ))}
      </div>

      <div className="pagination">
        <button onClick={goToPrevPage} disabled={currentPage === 1}>
          &lt; Prethodna
        </button>
        <span>
          Stranica {currentPage} od {totalPages}
        </span>
        <button onClick={goToNextPage} disabled={currentPage === totalPages}>
          Sledeća &gt;
        </button>
      </div>
    </div>
  );
}
