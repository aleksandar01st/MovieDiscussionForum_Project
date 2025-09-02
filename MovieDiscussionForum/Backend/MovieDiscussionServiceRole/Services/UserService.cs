using Microsoft.IdentityModel.Tokens;
using MovieDiscussionServiceRole.AzureStorage;
using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Entities;
using MovieDiscussionServiceRole.Repositories;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace MovieDiscussionServiceRole.Services
{
	public class UserService
	{
		private readonly UserRepository userRepository;
		private readonly ProfilePictureBlobRepository profilePictureBlobRepository;

		public UserService(UserRepository userRepo, ProfilePictureBlobRepository profilePictureBlobRepo)
		{
			userRepository = userRepo;
			profilePictureBlobRepository = profilePictureBlobRepo;
		}

		#region Register User
		public async Task<ValidationResponseDTO> RegisterUserAsync(RegisterUserDTO dto)
		{
			var errors = new List<FieldError>();

			if (string.IsNullOrWhiteSpace(dto.Name))
				errors.Add(new FieldError { Field = "name", Message = "Name is required." });
			if (string.IsNullOrWhiteSpace(dto.LastName))
				errors.Add(new FieldError { Field = "lastName", Message = "Last Name is required." });
			if (string.IsNullOrWhiteSpace(dto.Email))
				errors.Add(new FieldError { Field = "email", Message = "Email is required." });
			else if (!dto.Email.Contains("@"))
				errors.Add(new FieldError { Field = "email", Message = "Invalid email format." });
			if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
				errors.Add(new FieldError { Field = "password", Message = "Password must be at least 8 characters." });
			if(dto.ProfilePictureUrl == null)
				errors.Add(new FieldError { Field = "profileImage", Message = "Profile image is required." });

			//if there are any validation errors
			if (errors.Any())
			{
				return new ValidationResponseDTO
				{
					Success = false,
					Errors = errors
				};
			}

			//check if there is already user with that email
			if(await userRepository.EmailExistsAsync(dto.Email))
			{
				errors.Add(new FieldError { Field = "email", Message = "Email already exists." });
				return new ValidationResponseDTO
				{
					Success = false,
					Errors = errors
				};
			}

			var profileUrl = await profilePictureBlobRepository.UploadFileAsync(dto.ProfilePictureUrl);

			var user = new User
			{
				UserId = Guid.NewGuid().ToString(),
				Name = dto.Name,
				LastName = dto.LastName,
				Gender = dto.Gender,
				Country = dto.Country,
				City = dto.City,
				Address = dto.Address,
				Email = dto.Email,
				Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsAuthor = false,
                ProfilePictureUrl = profileUrl
			};

			await userRepository.SaveUserAsync(user);

			return new ValidationResponseDTO
			{
				Success = true,
				Errors = new List<FieldError>()
			};

		}
		#endregion

		public async Task<UserTableEntity> GetUserBuEmailAsync(string email)
		{
			return await userRepository.GetByEmailAsync(email);
		}


		#region Function for Generating Token
		public async Task<string> GenerateJwtToken(UserTableEntity user)
		{
			var handler = new JwtSecurityTokenHandler();
			var key = Encoding.UTF8.GetBytes("070342f4-b749-4e1c-ab79-e73cfc2348a2");

			var claims = new[]
			{
				new Claim(ClaimTypes.NameIdentifier, user.RowKey),
				new Claim(ClaimTypes.Email, user.Email)
			};

			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.UtcNow.AddDays(7),
				Issuer = "http://localhost:5050/",
				Audience = "http://localhost:3000/",
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
			};

			var token = handler.CreateToken(tokenDescriptor);
			return handler.WriteToken(token);
		}
		#endregion


		#region Update User Account
		public async Task<ValidationResponseDTO> UpdateUserAsync(string email, UpdateUserDTO dto)
		{
			var errors = new List<FieldError>();

			var userEntity = await userRepository.GetByEmailAsync(email);
			if (userEntity == null)
			{
				errors.Add(new FieldError { Field = "email", Message = "User not found." });
				return new ValidationResponseDTO { Success = false, Errors = errors };
			}

			if (!string.IsNullOrWhiteSpace(dto.Password))
			{
				if (dto.Password.Length < 8)
				{
					errors.Add(new FieldError { Field = "password", Message = "Password must be at least 8 characters." });
					return new ValidationResponseDTO { Success = false, Errors = errors };
				}
				userEntity.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
			}

			userEntity.Name = dto.Name ?? userEntity.Name;
			userEntity.LastName = dto.LastName ?? userEntity.LastName;
			userEntity.Gender = dto.Gender ?? userEntity.Gender;
			userEntity.Country = dto.Country ?? userEntity.Country;
			userEntity.City = dto.City ?? userEntity.City;
			userEntity.Address = dto.Address ?? userEntity.Address;

			if (dto.ProfilePictureUrl != null)
			{
				if (!string.IsNullOrEmpty(userEntity.ProfilePictureUrl))
				{
					await profilePictureBlobRepository.DeleteFileAsync(userEntity.ProfilePictureUrl);
				}

				var url = await profilePictureBlobRepository.UploadFileAsync(dto.ProfilePictureUrl);
				userEntity.ProfilePictureUrl = url;
			}


			await userRepository.UpdateUserAsync(userEntity);
			return new ValidationResponseDTO { Success = true };
		}
		#endregion
	}
}