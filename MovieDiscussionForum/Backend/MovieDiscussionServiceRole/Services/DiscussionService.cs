using MovieDiscussionServiceRole.AzureStorage;
using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Entities;
using MovieDiscussionServiceRole.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace MovieDiscussionServiceRole.Services
{
    public class DiscussionService
    {
        private readonly DiscussionRepository discussionRepository;
        private readonly MovieRepository movieRepository;
        private readonly MoviePictureBlobRepository blobRepository;
        private readonly VoteRepository voteRepository;
        private readonly FollowerRepository followerRepository;
        private readonly CommentRepository commentRepository;

        public DiscussionService(DiscussionRepository discussionRepo, MovieRepository movieRepo, MoviePictureBlobRepository blobRepo, VoteRepository voteRepo, FollowerRepository followerRepo, CommentRepository comentRepo)
        {
            discussionRepository = discussionRepo;
            movieRepository = movieRepo;
            blobRepository = blobRepo;
            voteRepository = voteRepo;
            followerRepository = followerRepo;
            commentRepository = comentRepo;
        }

        #region Creating Discussion for new Movie
        public async Task<ValidationResponseDTO> CreateDiscussionWithNewMovieAsync(CreateDiscussionWithMovieDTO dto, string authorId)
        {
            var errors = new List<FieldError>();

            if (string.IsNullOrWhiteSpace(dto.Title))
                errors.Add(new FieldError { Field = "title", Message = "Title is required." });

            if (!int.TryParse(dto.Year, out var y) || y < 1888 || y > DateTime.UtcNow.Year + 1)
                errors.Add(new FieldError { Field = "year", Message = "Year must be a valid 4-digit year." });

            if (string.IsNullOrWhiteSpace(dto.Genre))
                errors.Add(new FieldError { Field = "genre", Message = "Genre is required." });

            if (string.IsNullOrWhiteSpace(dto.IMDBGrade) ||
                !double.TryParse(dto.IMDBGrade.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var imdb) ||
                imdb <= 0 || imdb > 10)
                errors.Add(new FieldError { Field = "imdbGrade", Message = "IMDB grade must be a number > 0 and ≤ 10." });

            if (string.IsNullOrWhiteSpace(dto.Synopsis))
                errors.Add(new FieldError { Field = "synopsis", Message = "Synopsis is required." });

            if (string.IsNullOrWhiteSpace(dto.Duration))
                errors.Add(new FieldError { Field = "duration", Message = "Duration is required." });

            if (dto.MovieImageUrl == null)
                errors.Add(new FieldError { Field = "movieImage", Message = "Movie image is required." });

            if (errors.Any())
                return new ValidationResponseDTO { Success = false, Errors = errors };

            // 1) Upload postera
            var imageUrl = await blobRepository.UploadFileAsync(dto.MovieImageUrl);

            // 2) Kreiraj film
            var movie = new Movie
            {
                MovieId = Guid.NewGuid().ToString("N"),
                Title = dto.Title,
                Year = dto.Year,
                Genre = dto.Genre,
                IMDBGrade = dto.IMDBGrade,
                Synopsis = dto.Synopsis,
                Duration = dto.Duration,
                MovieImageUrl = imageUrl,
            };
            await movieRepository.CreateMovieAsync(movie);

            // 3) Kreiraj diskusiju za taj film
            var discussion = new Discussion
            {
                DiscussionId = Guid.NewGuid().ToString("N"),
                MovieId = movie.MovieId,
                AuthorId = authorId,          // iz tokena
                PositiveGrades = 0,
                NegativeGrades = 0,
                CreatedAt = DateTime.UtcNow,
                // (brojači Comments/Followers se u TableEntity ionako iniciraju na 0)
            };
            await discussionRepository.CreateDiscussionAsync(discussion);

            return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
        }
        #endregion


        #region Creating Discussion for existing Movie
        public async Task<ValidationResponseDTO> CreateDiscussionAsync(CreateDiscussionDTO dto, string authorId)
        {
            var errors = new List<FieldError>();

            if (string.IsNullOrWhiteSpace(dto.MovieId))
                errors.Add(new FieldError { Field = "movieId", Message = "MovieId is required." });

            if (errors.Any())
                return new ValidationResponseDTO { Success = false, Errors = errors };

            var movie = await movieRepository.GetMovieByIdAsync(dto.MovieId);
            if (movie == null)
            {
                errors.Add(new FieldError { Field = "movieId", Message = "Movie not found." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            var discussion = new Discussion
            {
                DiscussionId = Guid.NewGuid().ToString("N"),
                MovieId = dto.MovieId,
                AuthorId = authorId,          // iz tokena
                PositiveGrades = 0,
                NegativeGrades = 0,
                CreatedAt = DateTime.UtcNow,
                // DiscussionComments/Followers ostavi null ili prazne liste po želji
            };

            await discussionRepository.CreateDiscussionAsync(discussion);

            return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
        }

        #endregion


        #region Reactions to discussions
        public async Task<ValidationResponseDTO> ReactToDiscussionAsync(string discussionId, bool isPositive, string voterId)
        {
            var errors = new List<FieldError>();
            var newVote = isPositive ? 1 : -1;

            var d = await discussionRepository.GetByIdAsync(discussionId);
            if (d == null)
            {
                return new ValidationResponseDTO
                {
                    Success = false,
                    Errors = new List<FieldError> { new FieldError { Field = "discussionId", Message = "Discussion not found." } }
                };
            }

            if (!string.IsNullOrEmpty(d.AuthorId) &&
                string.Equals(d.AuthorId, voterId, StringComparison.OrdinalIgnoreCase))
            {
                return new ValidationResponseDTO
                {
                    Success = false,
                    Errors = new List<FieldError> { new FieldError { Field = "auth", Message = "Author cannot vote on their own discussion." } }
                };
            }

            var existing = await discussionRepository.GetVoteAsync(discussionId, voterId);
            var prev = existing?.Vote ?? 0;

            if (prev == newVote)
            {
                return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
            }

            int posDelta = (newVote == 1 ? 1 : 0) - (prev == 1 ? 1 : 0);
            int negDelta = (newVote == -1 ? 1 : 0) - (prev == -1 ? 1 : 0);

            for (int attempt = 0; attempt < 5; attempt++)
            {
                var fresh = await discussionRepository.GetByIdAsync(discussionId);
                if (fresh == null)
                {
                    return new ValidationResponseDTO
                    {
                        Success = false,
                        Errors = new List<FieldError> { new FieldError { Field = "discussionId", Message = "Discussion not found." } }
                    };
                }

                fresh.PositiveGrades += posDelta;
                fresh.NegativeGrades += negDelta;
                if (fresh.PositiveGrades < 0) fresh.PositiveGrades = 0;
                if (fresh.NegativeGrades < 0) fresh.NegativeGrades = 0;

                if (await discussionRepository.TryReplaceAsync(fresh))
                {
                    var record = existing ?? new DiscussionVoteTableEntity(discussionId, voterId);
                    await discussionRepository.UpsertVoteAsync(record, newVote);
                    return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
                }

                await Task.Delay(20 * (attempt + 1));
            }

            return new ValidationResponseDTO
            {
                Success = false,
                Errors = new List<FieldError> { new FieldError { Field = "concurrency", Message = "Please try again." } }
            };
        }
        #endregion


        #region Follow discussion by user who is not its author
        public async Task<ValidationResponseDTO> FollowDiscussionAsync(string discussionId, string userId, string userEmail)
        {
            var errors = new List<FieldError>();

            // 1) Diskusija mora postojati i korisnik ne smije biti autor
            var d = await discussionRepository.GetByIdAsync(discussionId);
            if (d == null)
            {
                errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }
            if (!string.IsNullOrEmpty(d.AuthorId) &&
                string.Equals(d.AuthorId, userId, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add(new FieldError { Field = "auth", Message = "Author cannot follow their own discussion." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            // 2) Pokušaj Insert followera (ako već postoji, idempotentno OK bez povećanja brojača)
            var follower = new DiscussionFollowerTableEntity(discussionId, userId)
            {
                UserEmail = userEmail,
                FollowedAt = DateTime.UtcNow
            };
            var inserted = await discussionRepository.InsertFollowerAsync(follower);
            if (!inserted)
            {
                // već prati -> OK, ništa ne mijenjamo
                return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
            }

            // 3) Sigurno povećaj FollowersCount (ETag retry)
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var fresh = await discussionRepository.GetByIdAsync(discussionId);
                if (fresh == null)
                {
                    errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
                    return new ValidationResponseDTO { Success = false, Errors = errors };
                }

                fresh.FollowersCount += 1;

                if (await discussionRepository.TryReplaceAsync(fresh))
                    return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };

                await Task.Delay(20 * (attempt + 1)); // backoff i retry
            }

            errors.Add(new FieldError { Field = "concurrency", Message = "Please try again." });
            return new ValidationResponseDTO { Success = false, Errors = errors };
        }
        #endregion


        #region Unfollow discussion by user who is not its author
        public async Task<ValidationResponseDTO> UnfollowDiscussionAsync(string discussionId, string userId)
        {
            var errors = new List<FieldError>();

            // 1) Diskusija mora postojati
            var d = await discussionRepository.GetByIdAsync(discussionId);
            if (d == null)
            {
                errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            // 2) Pokušaj delete followera (ako ne postoji, idempotentno OK bez smanjenja brojača)
            var deleted = await discussionRepository.DeleteFollowerAsync(discussionId, userId);
            if (!deleted)
                return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };

            // 3) Sigurno smanji FollowersCount (ETag retry)
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var fresh = await discussionRepository.GetByIdAsync(discussionId);
                if (fresh == null)
                {
                    errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
                    return new ValidationResponseDTO { Success = false, Errors = errors };
                }

                if (fresh.FollowersCount > 0) fresh.FollowersCount -= 1;

                if (await discussionRepository.TryReplaceAsync(fresh))
                    return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };

                await Task.Delay(20 * (attempt + 1));
            }

            errors.Add(new FieldError { Field = "concurrency", Message = "Please try again." });
            return new ValidationResponseDTO { Success = false, Errors = errors };
        }
        #endregion


        #region Search discussions by title and genre
        public async Task<List<DiscussionTableEntity>> SearchDiscussionsByMovieAsync(string title, string genre)
        {
            var movies = await movieRepository.SearchMoviesAsync(title, genre);
            var all = new List<DiscussionTableEntity>();

            foreach (var m in movies)
            {
                var movieId = m.RowKey; // <-- ID filma je RowKey
                if (string.IsNullOrEmpty(movieId)) continue;

                var discussions = await discussionRepository.GetByMovieIdAsync(movieId);
                if (discussions != null && discussions.Count > 0)
                    all.AddRange(discussions);
            }

            return all;
        }
        #endregion


        #region Get discussions by movie
        public async Task<List<DiscussionTableEntity>> GetDiscussionsForMovieAsync(string movieId)
        {
            return await discussionRepository.GetByMovieIdAsync(movieId);
        }
        #endregion

        #region Sort Discussions by Positive Votes
        public async Task<List<DiscussionTableEntity>> GetDiscussionsSortedByPositiveAsync(int? take = null)
        {
            var all = await discussionRepository.GetAllDiscussionsAsync();

            // sort: najviše pozitivnih → najnovije
            var ordered = all
                .OrderByDescending(d => d.PositiveGrades)
                .ThenByDescending(d => d.CreatedAt);

            return take.HasValue ? ordered.Take(take.Value).ToList() : ordered.ToList();
        }

        #endregion


        #region Sort Discussions by Negative Votes
        public async Task<List<DiscussionTableEntity>> GetDiscussionsSortedByNegativeAsync(int? take = null)
        {
            var all = await discussionRepository.GetAllDiscussionsAsync();

            var ordered = all
                .OrderByDescending(d => d.NegativeGrades)
                .ThenByDescending(d => d.CreatedAt);

            return take.HasValue ? ordered.Take(take.Value).ToList() : ordered.ToList();
        }
        #endregion


        #region GetDiscussionDetailsAsync
        public async Task<DiscussionDetailsDTO> GetDiscussionDetailsAsync(string discussionId)
        {
            // 1) Dohvati diskusiju
            var discussion = await discussionRepository.GetByIdAsync(discussionId);
            if (discussion == null) return null;

            // 2) Dohvati film povezan sa diskusijom
            var movie = await movieRepository.GetMovieByIdAsync(discussion.MovieId);
            if (movie == null) return null;

            // 3) Vrati DTO
            return new DiscussionDetailsDTO
            {
                Id = discussion.RowKey,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                MovieId = discussion.MovieId,
                IMDBGrade = double.TryParse(movie.IMDBGrade, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var grade) ? grade : 0,
                Synopsis = movie.Synopsis,
                Duration = movie.Duration,
                ImageUrl = movie.MovieImageUrl,
                AuthorId = discussion.AuthorId
            };
        }
        #endregion

        #region Function for getting all discussions that have movieId that is required
        public async Task<DiscussionDetailsDTO> GetByMovieIdAsync(string movieId)
        {
            // pronađi diskusije za dati film
            var discussions = await discussionRepository.GetByMovieIdAsync(movieId);
            if (discussions == null || discussions.Count == 0) return null;

            var discussion = discussions.First(); // ili neka logika za odabir diskusije

            // dohvatiti film
            var movie = await movieRepository.GetMovieByIdAsync(movieId);
            if (movie == null) return null;

            return new DiscussionDetailsDTO
            {
                Id = discussion.RowKey,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                IMDBGrade = double.TryParse(movie.IMDBGrade, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var grade) ? grade : 0,
                Synopsis = movie.Synopsis,
                Duration = movie.Duration,
                ImageUrl = movie.MovieImageUrl
            };
        }
        #endregion

        #region Delete Discussion
        public async Task<ValidationResponseDTO> DeleteDiscussionAsync(string discussionId, string currentUserEmail)
        {
            currentUserEmail = currentUserEmail?.Trim().ToLowerInvariant();

            // 1) Učitaj diskusiju
            var d = await discussionRepository.GetByIdAsync(discussionId);
            if (d == null)
                return Fail("discussionId", "Discussion not found.");

            // 2) Vlasništvo (email==AuthorId, pošto koristiš email kao identifikator)
            if (!string.Equals(d.AuthorId?.Trim(), currentUserEmail, StringComparison.OrdinalIgnoreCase))
                return Fail("auth", "You are not the author of this discussion.");

            // 3) Pobriši prateće entitete
            await discussionRepository.DeleteAllVotesForDiscussionAsync(discussionId);
            await discussionRepository.DeleteAllFollowersForDiscussionAsync(discussionId);
            await commentRepository.DeleteAllByDiscussionIdAsync(discussionId);   // << NOVO

            // 4) Obriši samu diskusiju
            var ok = await discussionRepository.DeleteDiscussionAsync(discussionId);
            if (!ok) return Fail("delete", "Failed to delete discussion. Please try again.");

            return Ok();
        }

        // helperi za kraći kod
        private ValidationResponseDTO Ok() => new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
        private ValidationResponseDTO Fail(string field, string msg) =>
            new ValidationResponseDTO { Success = false, Errors = new List<FieldError> { new FieldError { Field = field, Message = msg } } };

        #endregion

        #region Update Discussion
        private static string NormalizeEmail(string e) =>
            string.IsNullOrWhiteSpace(e) ? null : e.Trim().ToLowerInvariant();

        public async Task<ValidationResponseDTO> UpdateMovieViaDiscussionAsync(
            string discussionId, UpdateMovieDTO dto, string currentUserEmail)
        {
            var errors = new List<FieldError>();
            currentUserEmail = NormalizeEmail(currentUserEmail);

            // 1) Nađi diskusiju
            var discussion = await discussionRepository.GetByIdAsync(discussionId);
            if (discussion == null)
            {
                errors.Add(new FieldError { Field = "discussionId", Message = "Discussion not found." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            // 2) Provera vlasništva (autor = ulogovani)
            if (!string.Equals(discussion.AuthorId?.Trim(), currentUserEmail, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add(new FieldError { Field = "auth", Message = "You are not the author of this discussion." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            var movieEntity = await movieRepository.GetMovieByIdAsync(discussion.MovieId);
            if (movieEntity == null)
            {
                errors.Add(new FieldError { Field = "movieId", Message = "Associated movie not found." });
                return new ValidationResponseDTO { Success = false, Errors = errors };
            }

            // 4) Validacije samo za polja koja su poslata (isto kao u tvom UpdateMovieAsync)
            if (!string.IsNullOrWhiteSpace(dto.Year))
            {
                if (!int.TryParse(dto.Year, out var y) || y < 1888 || y > DateTime.UtcNow.Year + 1)
                    errors.Add(new FieldError { Field = "year", Message = "Year must be a valid 4-digit year." });
            }

            if (!string.IsNullOrWhiteSpace(dto.IMDBGrade))
            {
                if (!double.TryParse(dto.IMDBGrade.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var imdb)
                    || imdb <= 0 || imdb > 10)
                    errors.Add(new FieldError { Field = "imdbGrade", Message = "IMDB grade must be a number > 0 and ≤ 10." });
            }

            if (errors.Any())
                return new ValidationResponseDTO { Success = false, Errors = errors };

            // 5) Patch update (samo poslata polja)
            movieEntity.Title = dto.Title ?? movieEntity.Title;
            movieEntity.Year = dto.Year ?? movieEntity.Year;
            movieEntity.Genre = dto.Genre ?? movieEntity.Genre;
            movieEntity.IMDBGrade = dto.IMDBGrade ?? movieEntity.IMDBGrade;
            movieEntity.Synopsis = dto.Synopsis ?? movieEntity.Synopsis;
            movieEntity.Duration = dto.Duration ?? movieEntity.Duration;

            // 6) Slika (ako je poslata nova)
            if (dto.MovieImageUrl != null && dto.MovieImageUrl.ContentLength > 0)
            {
                if (!string.IsNullOrEmpty(movieEntity.MovieImageUrl))
                    await blobRepository.DeleteFileAsync(movieEntity.MovieImageUrl); // koristi tvoj MoviePictureBlobRepository instanciran kao blobRepository

                var url = await blobRepository.UploadFileAsync(dto.MovieImageUrl);
                movieEntity.MovieImageUrl = url;
            }

            // 7) Upis u tabelu
            await movieRepository.UpdateMovieAsync(movieEntity);

            return new ValidationResponseDTO { Success = true };
        }
		#endregion


        public async Task<DiscussionDetailsWithUserStateDto> GetDiscussionDetailsForUserAsync(string discussionId, string currentUserId)
        {
            var discussion = await discussionRepository.GetByIdAsync(discussionId);
            if (discussion == null) return null;

            // Preuzmi podatke o filmu
            var movie = await movieRepository.GetMovieByIdAsync(discussion.MovieId);
            if (movie == null) return null;

            // Preuzmi glasove
            var votes = await voteRepository.GetVotesForDiscussionAsync(discussion.RowKey);
            var positive = votes.Count(v => v.Vote == 1);
            var negative = votes.Count(v => v.Vote == -1);
            var userVote = votes.FirstOrDefault(v => v.UserEmail == currentUserId)?.Vote;

            // Proveri da li prati diskusiju
            var isFollowed = await followerRepository.IsUserFollowingAsync(discussionId, currentUserId);

            return new DiscussionDetailsWithUserStateDto
            {
                Id = discussion.RowKey,
                Title = movie.Title,
                Genre = movie.Genre,
                Year = movie.Year,
                Duration = movie.Duration,
                Synopsis = movie.Synopsis,
                ImageUrl = movie.MovieImageUrl,
                IMDBGrade = movie.IMDBGrade,
                PositiveVotesCount = positive,
                NegativeVotesCount = negative,
                UserVote = userVote.HasValue ? (userVote.Value == 1) : (bool?)null,
                IsFollowedByCurrentUser = isFollowed
            };
        }

        public async Task<DiscussionDetailsWithUserStateDto> VoteDiscussionAsync(string discussionId, string userEmail, bool isPositive)
        {
            // 1. Upisi ili promeni glas
            int voteValue = isPositive ? 1 : -1;
            await voteRepository.SetVoteAsync(discussionId, userEmail, voteValue);

            // 2. Dohvati diskusiju i film
            var discussion = await discussionRepository.GetByIdAsync(discussionId);
            if (discussion == null) return null;

            var movie = await movieRepository.GetMovieByIdAsync(discussion.MovieId);
            if (movie == null) return null;

            // 3. Dohvati sve glasove za diskusiju
            var votes = await voteRepository.GetVotesForDiscussionAsync(discussion.RowKey);
            var positive = votes.Count(v => v.Vote == 1);
            var negative = votes.Count(v => v.Vote == -1);
            var userVote = votes.FirstOrDefault(v => v.UserEmail == userEmail)?.Vote;

            // 4. Proveri da li korisnik prati diskusiju
            var isFollowed = await followerRepository.IsUserFollowingAsync(discussionId, userEmail);

            // 5. Vrati DTO sa ažuriranim podacima
            return new DiscussionDetailsWithUserStateDto
            {
                Id = discussion.RowKey,
                Title = movie.Title,
                Genre = movie.Genre,
                Year = movie.Year,
                Duration = movie.Duration,
                Synopsis = movie.Synopsis,
                ImageUrl = movie.MovieImageUrl,
                IMDBGrade = movie.IMDBGrade,
                PositiveVotesCount = positive,
                NegativeVotesCount = negative,
                UserVote = userVote.HasValue ? (userVote.Value == 1) : (bool?)null,
                IsFollowedByCurrentUser = isFollowed
            };
        }

        public async Task<List<DiscussionDetailsWithUserStateDto>> GetAllDiscussionsWithUserStateAsync(string currentUserId)
        {
            // Dohvati sve diskusije i filmove
            var discussions = await discussionRepository.GetAllDiscussionsAsync();
            var movies = await movieRepository.GetAllMoviesAsync();

            // Dohvati sve glasove i pratitelje
            var votes = await voteRepository.GetAllVotesAsync();
            var followers = await followerRepository.GetAllFollowersAsync();

            // Grupisanje glasova po diskusiji (PartitionKey = discussionId)
            var votesByDiscussion = votes
                .GroupBy(v => v.PartitionKey)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Grupisanje pratitelja po diskusiji
            var followersByDiscussion = followers
                .GroupBy(f => f.PartitionKey)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<DiscussionDetailsWithUserStateDto>();

            foreach (var discussion in discussions)
            {
                var movie = movies.FirstOrDefault(m => m.RowKey == discussion.MovieId);
                if (movie == null) continue;

                // Uzmi glasove za ovu diskusiju
                votesByDiscussion.TryGetValue(discussion.RowKey, out var discussionVotes);
                if (discussionVotes == null)
                {
                    discussionVotes = new List<VoteTableEntity>();
                }

                var positive = discussionVotes.Count(v => v.Vote == 1);
                var negative = discussionVotes.Count(v => v.Vote == -1);

                bool? userVote = null;
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    var uv = discussionVotes.FirstOrDefault(v => v.RowKey == currentUserId);
                    if (uv != null)
                        userVote = uv.Vote == 1;
                }

                // Uzmi pratitelje
                followersByDiscussion.TryGetValue(discussion.RowKey, out var discussionFollowers);
                if (discussionFollowers == null)
                {
                    discussionFollowers = new List<DiscussionFollowerTableEntity>();
                }

                bool isFollowed = !string.IsNullOrEmpty(currentUserId) &&
                                   discussionFollowers.Any(f => f.RowKey == currentUserId);

                result.Add(new DiscussionDetailsWithUserStateDto
                {
                    Id = discussion.RowKey,
                    MovieId = discussion.MovieId,
                    Title = movie.Title,
                    Genre = movie.Genre,
                    Year = movie.Year,
                    Duration = movie.Duration,
                    Synopsis = movie.Synopsis,
                    ImageUrl = movie.MovieImageUrl,
                    IMDBGrade = movie.IMDBGrade,
                    PositiveVotesCount = positive,
                    NegativeVotesCount = negative,
                    UserVote = userVote,
                    IsFollowedByCurrentUser = isFollowed
                });
            }

            return result;
        }



    }



    /*
    public async Task<List<DiscussionDTO>> GetAllAsync()
    {
        var discussions = await discussionRepository.GetAllDiscussionsAsync();
        return discussions.Select(MapToDTO).ToList();
    }
    private DiscussionDTO MapToDTO(DiscussionTableEntity discussion)
    {
        return new DiscussionDTO
        {
            DiscussionId = discussion.RowKey,
            MovieId = discussion.MovieId,
            AuthorId = discussion.AuthorId,
            PositiveGrades = discussion.PositiveGrades,
            NegativeGrades = discussion.NegativeGrades,
            CreatedAt = discussion.CreatedAt
        };
    }

    public async Task<ValidationResponseDTO> UpdateDiscussionAsync(string discussionId, UpdateDiscussionDTO dto, string userId)
    {
        // Pronalazenje diskusije
        var discussions = await discussionRepository.GetAllDiscussionsAsync();
        var discussionEntity = discussions.FirstOrDefault(d => d.RowKey == discussionId);

        if (discussionEntity == null)
        {
            return new ValidationResponseDTO
            {
                Success = false,
                Errors = new List<FieldError> { new FieldError { Field = "DiscussionId", Message = "Discussion not found." } }
            };
        }

        // Da li je prosledjeni user autor diskusije
        if (discussionEntity.AuthorId != userId)
        {
            return new ValidationResponseDTO
            {
                Success = false,
                Errors = new List<FieldError> { new FieldError { Field = "Authorization", Message = "User is not the author." } }
            };
        }

        //Validiranje DTO polja
        var errors = new List<FieldError>();
        if (string.IsNullOrWhiteSpace(dto.Title))
            errors.Add(new FieldError { Field = "Title", Message = "Movie title is required." });

         if (string.IsNullOrWhiteSpace(dto.Year))
            errors.Add(new FieldError { Field = "Year", Message = "Release year is required." });

        if (string.IsNullOrWhiteSpace(dto.Genre))
            errors.Add(new FieldError { Field = "Genre", Message = "Movie genre is required." });

        if (string.IsNullOrWhiteSpace(dto.IMDBGrade.ToString()))
            errors.Add(new FieldError { Field = "IMDBGrade", Message = "IMDB grade is required." });

        if (string.IsNullOrWhiteSpace(dto.Synopsis))
           errors.Add(new FieldError { Field = "Synopsis", Message = "Synopsis is required." });

        if (string.IsNullOrWhiteSpace(dto.Duration))
           errors.Add(new FieldError { Field = "Duration", Message = "Duration is required." });



        if (errors.Any())
        {
            return new ValidationResponseDTO { Success = false, Errors = errors };
        }


        await discussionRepository.UpdateDiscussionAsync(discussionEntity);

        // Ucitavanje filma i apdejt njegovih polja
        var movie = await movieRepository.GetMovieByIdAsync(discussionEntity.MovieId);
        if (movie == null)
            return new ValidationResponseDTO { Success = false, Errors = new List<FieldError> { new FieldError { Field = "MovieId", Message = "Associated movie not found." } } };

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Genre = dto.Genre;
        movie.IMDBGrade = dto.IMDBGrade;
        movie.Synopsis = dto.Synopsis;
        movie.Duration = dto.Duration;
        movie.MovieImageUrl = dto.MovieImageUrl;

        await movieRepository.UpdateMovieAsync(movie);

        return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
    }

    public async Task<bool> DeleteDiscussionAsync(string discussionId, string userId)
    {
        var discussions = await discussionRepository.GetAllDiscussionsAsync();
        var discussion = discussions.FirstOrDefault(d => d.RowKey == discussionId);

        if (discussion == null)
            throw new Exception("Discussion not found.");

        if (discussion.AuthorId != userId)
            throw new Exception("User is not the author.");

        var deletedDiscussion = await discussionRepository.DeleteDiscussionAsync(discussion);
        var deletedComments = await discussionRepository.DeleteCommentsForDiscussionAsync(discussionId);

        return deletedDiscussion && deletedComments;
    }

    public IQueryable<DiscussionDTO> GetDiscussionsSortedByGrades(bool ascending = false)
    {
        var sortedDiscussions = discussionRepository.GetDiscussionsSortedByGrades(ascending);
        return sortedDiscussions.Select(MapToDTO).AsQueryable();
    }

    public async Task ReactToDiscussionAsync(string discussionId, bool isPositive)
    {
        // Proveravamo da li diskusija postoji
        var discussion = (await discussionRepository.GetAllDiscussionsAsync())
                            .FirstOrDefault(d => d.RowKey == discussionId);

        if (discussion == null)
            throw new Exception("Discussion not found.");

       await discussionRepository.ReactToDiscussion(discussionId, isPositive);

    }*/

}