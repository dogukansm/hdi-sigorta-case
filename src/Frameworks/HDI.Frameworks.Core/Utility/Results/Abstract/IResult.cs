using System;
namespace HDI.Frameworks.Core.Utility.Results.Abstract
{
	public interface IResult
	{
		bool Success { get; }
		string Message { get; }
	}
}

