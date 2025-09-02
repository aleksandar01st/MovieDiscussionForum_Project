using MovieDiscussionServiceRole.DTO;
using MovieDiscussionServiceRole.Repositories;
using MovieDiscussionServiceRole.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MovieDiscussionServiceRole.Controllers
{
	[EnableCors(origins: "*", headers: "*", methods: "*")]
	public class UserController : ApiController
    {
        private readonly UserService userService;

        public UserController()
        {
            var userRepository = new UserRepository();
            var blobRepository = new ProfilePictureBlobRepository();
            userService = new UserService(userRepository, blobRepository);
        }

		#region Register User
		[HttpPost]
        [Route("api/users/register")]
        public async Task<IHttpActionResult> Register()
        {
            var dto = new RegisterUserDTO
            {
               Name = HttpContext.Current.Request.Form["name"],
               LastName = HttpContext.Current.Request.Form["lastName"],
			   Gender = HttpContext.Current.Request.Form["gender"],
			   Country = HttpContext.Current.Request.Form["country"],
			   City = HttpContext.Current.Request.Form["city"],
			   Address = HttpContext.Current.Request.Form["address"],
               Email = HttpContext.Current.Request.Form["email"],
               Password = HttpContext.Current.Request.Form["password"],
			   ProfilePictureUrl = HttpContext.Current.Request.Files["profileImage"]
			};

            var result = await userService.RegisterUserAsync(dto);

            if(result.Success)
				return Ok("User created successfully.");
			else
				return Content(HttpStatusCode.BadRequest, result);
		}
		#endregion


		#region Login
		[HttpPost]
        [Route("api/users/login")]
        public async Task<IHttpActionResult> Login(LoginDTO dto)
        {
            var user = await userService.GetUserBuEmailAsync(dto.Email);
            if(user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                return Content(HttpStatusCode.BadRequest, new { message = "Invalide credentials." });
            }

            var token = await userService.GenerateJwtToken(user);

            return Ok(
                new {token, user, message="ok" }
                );
        }
		#endregion


		#region Update User Account
		[Authorize]
		[HostAuthentication("Bearer")]
		[HttpPut]
		[Route("api/users/update")]
		public async Task<IHttpActionResult> Update()
		{
			var id = (ClaimsIdentity)User.Identity;

			var email =
				id.FindFirst(ClaimTypes.Email)?.Value
				?? id.FindFirst("email")?.Value
				?? id.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(email))
				return Unauthorized();

			var dto = new UpdateUserDTO
			{
				Name = HttpContext.Current.Request.Form["name"],
				LastName = HttpContext.Current.Request.Form["lastName"],
				Gender = HttpContext.Current.Request.Form["gender"],
				Country = HttpContext.Current.Request.Form["country"],
				City = HttpContext.Current.Request.Form["city"],
				Address = HttpContext.Current.Request.Form["address"],
				Password = HttpContext.Current.Request.Form["password"],
				ProfilePictureUrl = HttpContext.Current.Request.Files["profilePictureUrl"]
			};

			var result = await userService.UpdateUserAsync(email, dto);

			return result.Success
				? (IHttpActionResult)Ok("User updated.")
				: Content(HttpStatusCode.BadRequest, result);
		}
		#endregion

	}
}
