using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieDiscussionServiceRole.Auth
{
	public class AllowAllAuthorChecker : IAuthorChecker
	{
		public Task<bool> IsAuthorAsync(string email) => Task.FromResult(true);
	}
}
