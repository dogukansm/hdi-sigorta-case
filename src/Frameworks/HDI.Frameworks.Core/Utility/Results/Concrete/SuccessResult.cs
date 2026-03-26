using System;
namespace HDI.Frameworks.Core.Utility.Results.Concrete
{
    public class SuccessResult : Result
    {
        public SuccessResult(bool success, string message) : base(success: true, message)
        {

        }

        public SuccessResult(bool success) : base(success: true)
        {

        }
    }
}

