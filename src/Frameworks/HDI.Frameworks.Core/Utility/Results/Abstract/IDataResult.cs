using System;
namespace HDI.Frameworks.Core.Utility.Results.Abstract
{
	public interface IDataResult<T> : IResult
	{
		T Data { get; }
	}
}

