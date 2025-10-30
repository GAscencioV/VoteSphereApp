using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;

namespace VoteSphereApp.Core.Application.Commons.Result
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public BaseError? Error { get; }

        protected Result(bool isSuccess, BaseError? error)
        {
            if (isSuccess && error != null) throw new InvalidOperationException();
            if (!isSuccess && error == null) throw new InvalidOperationException();

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new Result(true, null);
        public static Result Failure(BaseError error) => new Result(false, error);
    }
}
