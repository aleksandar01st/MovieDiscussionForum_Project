using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieDiscussionServiceRole.Auth
{
	public interface IAuthorChecker
	{
			Task<bool> IsAuthorAsync(string email);
	}
}
