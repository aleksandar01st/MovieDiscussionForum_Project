import "../assets/styles/Navbar.css";
import { NavLink, useLocation, useNavigate } from "react-router-dom";
import { useState, useEffect } from "react";
import type { NavbarProps } from "../types/NavbarProps";

export default function Navbar({ user, setUser }: NavbarProps) {
  const location = useLocation();
  const navigate = useNavigate();
  const [dropdownOpen, setDropdownOpen] = useState(false);
  const [userData, setUserData] = useState<{
    Name: string;
    ProfilePictureUrl?: string;
    IsAuthor: boolean;
  } | null>(null);
  const [searchTitle, setSearchTitle] = useState("");
  const [selectedGenre, setSelectedGenre] = useState("Svi žanrovi");
  const genres = ["Svi žanrovi", "Akcija", "Komedija", "Drama", "Triler"];
  const isAuthPage =
    location.pathname === "/login" || location.pathname === "/register";

  useEffect(() => {
    const storedUser = localStorage.getItem("user");
    if (storedUser) {
      const parsedUser = JSON.parse(storedUser);
      setUserData({
        Name: parsedUser.Name,
        ProfilePictureUrl: parsedUser.ProfilePictureUrl,
        IsAuthor: parsedUser.IsAuthor,
      });
    }
  }, []);

  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    setUser(null);
    navigate("/login");
  };

  // Kada se promeni search input ili dropdown, šaljemo globalni event
  useEffect(() => {
    const delayDebounce = setTimeout(() => {
      window.dispatchEvent(
        new CustomEvent("searchMovies", {
          detail: {
            title: searchTitle,
            genre: selectedGenre === "Svi žanrovi" ? undefined : selectedGenre,
          },
        })
      );
    }, 300);
    return () => clearTimeout(delayDebounce);
  }, [searchTitle, selectedGenre]);

  return (
    <nav className={`navbar ${isAuthPage ? "auth-navbar" : ""}`}>
      <h1>
        <img
          src="/CineTalksIcon.png"
          alt="CineTalks Logo"
          style={{
            width: "48px",
            height: "48px",
            verticalAlign: "middle",
            marginRight: "4px",
          }}
        />
        CineTalks
      </h1>

      {!isAuthPage && (
        <>
          <ul>
            <li className="search-sort-wrapper">
              <input
                type="text"
                placeholder="Pretraži filmove..."
                value={searchTitle}
                onChange={(e) => setSearchTitle(e.target.value)}
                className="search-input"
              />
              <select
                value={selectedGenre}
                onChange={(e) => setSelectedGenre(e.target.value)}
                className="genre-select"
              >
                {genres.map((g) => (
                  <option key={g} value={g}>
                    {g}
                  </option>
                ))}
              </select>
              <button
                className="sort-button"
                onClick={() =>
                  window.dispatchEvent(
                    new CustomEvent("sortDiscussions", { detail: "positive" })
                  )
                }
              >
                Najpozitivnije
              </button>
              <button
                className="sort-button"
                onClick={() =>
                  window.dispatchEvent(
                    new CustomEvent("sortDiscussions", { detail: "negative" })
                  )
                }
              >
                Najnegativnije
              </button>
            </li>
            <li>
              <NavLink
                to="/"
                end
                className={({ isActive }) => (isActive ? "active" : "")}
              >
                Početna
              </NavLink>
            </li>
            {user && user.IsAuthor && (
              <li>
                <NavLink
                  to="/new-discussion"
                  className={({ isActive }) => (isActive ? "active" : "")}
                >
                  Nova diskusija
                </NavLink>
              </li>
            )}
            <li>
              <NavLink
                to="/health-status"
                className={({ isActive }) => (isActive ? "active" : "")}
              >
                Health status
              </NavLink>
            </li>
          </ul>

          <div className="user-menu">
            <div
              className="user-info"
              onClick={() => setDropdownOpen(!dropdownOpen)}
            >
              {user?.ProfilePictureUrl ? (
                <img
                  src={user.ProfilePictureUrl}
                  alt="User"
                  className="user-icon"
                />
              ) : (
                <div className="user-initials">{user?.Name?.[0]}</div>
              )}
              {user && <span className="user-name">{user.Name}</span>}
            </div>
            {dropdownOpen && (
              <div className="dropdown">
                <button onClick={() => navigate("/update-account")}>
                  Izmeni nalog
                </button>
                <button onClick={handleLogout}>Odjava</button>
              </div>
            )}
          </div>
        </>
      )}
    </nav>
  );
}
