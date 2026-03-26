using System;
namespace HDI.Frameworks.Core.Utility.Results.Concrete
{
	public class ErrorResult : Result
    {
        public ErrorResult(string message) : base(success: false, message)
        {

        }
        public ErrorResult() : base(success: false)
        {

        }
    }
}

