import "../assets/styles/Home.css";

interface MovieCardProps {
  title: string;
  year: number;
  genre: string;
  image: string;
  positive: number;
  negative: number;
}

export default function MovieCard({
  title,
  year,
  genre,
  image,
}: // positive,
// negative,
MovieCardProps) {
  return (
    <div className="movie-card">
      <img src={image} alt={title} />
      <div className="movie-card-content">
        <h3>
          {title} ({year})
        </h3>
        <p>{genre}</p>
      </div>
      {/* <div className="movie-card-footer">
        <span>👍 {positive}</span>
        <span>👎 {negative}</span>
      </div> */}
    </div>
  );
}
