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
    public class MovieService
    {
        private readonly MovieRepository movieRepository;
		private readonly MoviePictureBlobRepository moviePictureBlobRepository;


		public MovieService()
        {
            movieRepository = new MovieRepository();
			moviePictureBlobRepository = new MoviePictureBlobRepository();
        }

        public MovieService(MovieRepository repo, MoviePictureBlobRepository picture)
        {
            movieRepository = repo;
            moviePictureBlobRepository = picture;
        }


		#region Get all Movies
		public async Task<List<MovieTableEntity>> GetAllMoviesAsync()
		{
			return await movieRepository.GetAllMoviesAsync();
		}
		#endregion


		#region Search Movies 
		public List<MovieTableEntity> SearchMovies(string title, string genre)
        {
            var result = movieRepository.SearchMovies(title, genre);
            return result.ToList(); 
        }
		#endregion


		#region Create Movie
		public async Task<ValidationResponseDTO> CreateMovie(CreateMovieDTO dto)
		{
			var errors = new List<FieldError>();

			if (string.IsNullOrWhiteSpace(dto.Title))
				errors.Add(new FieldError { Field = "title", Message = "Title is required." });
			if (!int.TryParse(dto.Year, out var y) || y < 1888 || y > DateTime.UtcNow.Year + 1)
				errors.Add(new FieldError { Field = "year", Message = "Year must be a valid 4-digit year." });
			if (string.IsNullOrWhiteSpace(dto.Genre))
				errors.Add(new FieldError { Field = "genre", Message = "Genre is required." });
			double imdb;
			if (string.IsNullOrWhiteSpace(dto.IMDBGrade) ||
				!double.TryParse(dto.IMDBGrade.Replace(',', '.'),
					NumberStyles.Float, CultureInfo.InvariantCulture, out imdb) ||
				imdb <= 0 || imdb > 10)
			{
				errors.Add(new FieldError { Field = "imdbGrade", Message = "IMDB grade must be a number > 0 and ≤ 10." });
			}
			if (string.IsNullOrWhiteSpace(dto.Synopsis))
				errors.Add(new FieldError { Field = "synopsis", Message = "Synopsis is required." });
			if (string.IsNullOrWhiteSpace(dto.Duration))
				errors.Add(new FieldError { Field = "duration", Message = "Duration is required." });
			if (dto.MovieImageUrl == null)
				errors.Add(new FieldError { Field = "movieImage", Message = "Movie image is required." });

			//if there are any validation errors
			if (errors.Any())
			{
				return new ValidationResponseDTO
				{
					Success = false,
					Errors = errors
				};
			}

			var imageUrl = await moviePictureBlobRepository.UploadFileAsync(dto.MovieImageUrl);

			var movie = new Movie
			{
				MovieId = Guid.NewGuid().ToString(),
				Title = dto.Title,
				Year = dto.Year,
				Genre = dto.Genre,
				IMDBGrade = dto.IMDBGrade,
				Synopsis = dto.Synopsis,
				Duration = dto.Duration,
				MovieImageUrl = imageUrl,
			};

			await movieRepository.CreateMovieAsync(movie);

			return new ValidationResponseDTO
			{
				Success = true,
				Errors = new List<FieldError>()
			};
		}
		#endregion


		#region Update Movie
		public async Task<ValidationResponseDTO> UpdateMovieAsync(string id, UpdateMovieDTO dto)
		{
			var errors = new List<FieldError>();

			// 1) Nađi film po ID (RowKey)
			var movieEntity = await movieRepository.GetMovieByIdAsync(id);
			if (movieEntity == null)
			{
				errors.Add(new FieldError { Field = "id", Message = "Movie not found." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}

			// 2) (Opcione) validacije samo za polja koja su poslata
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

			// 3) Primijeni izmjene (samo ako su poslata polja)
			movieEntity.Title = dto.Title ?? movieEntity.Title;
			movieEntity.Year = dto.Year ?? movieEntity.Year;
			movieEntity.Genre = dto.Genre ?? movieEntity.Genre;
			movieEntity.IMDBGrade = dto.IMDBGrade ?? movieEntity.IMDBGrade;
			movieEntity.Synopsis = dto.Synopsis ?? movieEntity.Synopsis;
			movieEntity.Duration = dto.Duration ?? movieEntity.Duration;

			// 4) Slika (ako je nova poslata)
			if (dto.MovieImageUrl != null && dto.MovieImageUrl.ContentLength > 0)
			{
				if (!string.IsNullOrEmpty(movieEntity.MovieImageUrl))
					await moviePictureBlobRepository.DeleteFileAsync(movieEntity.MovieImageUrl);

				var url = await moviePictureBlobRepository.UploadFileAsync(dto.MovieImageUrl);
				movieEntity.MovieImageUrl = url;
			}

			// 5) Upis u tabelu (Replace sa ETag iz Retrieve-a)
			await movieRepository.UpdateMovieAsync(movieEntity);

			return new ValidationResponseDTO { Success = true };
		}

		#endregion


		#region Delete Movie (by id)
		public async Task<ValidationResponseDTO> DeleteMovieByIdAsync(string id)
		{
			var errors = new List<FieldError>();

			// 1) Nađi film po RowKey
			var movie = await movieRepository.GetMovieByIdAsync(id);
			if (movie == null)
			{
				errors.Add(new FieldError { Field = "id", Message = "Movie not found." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}

			// 2) Pokušaj obrisati sliku iz Blob-a (ne ruši operaciju ako zakaže)
			if (!string.IsNullOrEmpty(movie.MovieImageUrl))
			{
				try
				{
					await moviePictureBlobRepository.DeleteFileAsync(movie.MovieImageUrl);
				}
				catch
				{
					// opcionalno: log
				}
			}

			// 3) Obriši entitet iz Table Storage-a (koristi tvoj DeleteMovieAsync)
			await movieRepository.DeleteMovieAsync(movie);

			return new ValidationResponseDTO { Success = true, Errors = new List<FieldError>() };
		}

		#endregion

	}
}