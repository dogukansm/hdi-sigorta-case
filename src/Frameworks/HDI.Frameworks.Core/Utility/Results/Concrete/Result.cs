using System;
using HDI.Frameworks.Core.Utility.Results.Abstract;

namespace HDI.Frameworks.Core.Utility.Results.Concrete
{
	public class Result : IResult
	{
        public bool Success { get; }

        public string Message { get; }

        public Result(bool success, string message) : this(success)
		{
			Message = message;
		}

		public Result(bool success)
		{
			Success = success;
		}
	}
}

