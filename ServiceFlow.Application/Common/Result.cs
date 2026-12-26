using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Common
{

    public enum enErrorType {conflict,validation,notfound,unauthorized,forbidden,internalServerError}
    public  class Result
    {
        public  bool isSuccsess { get; }
        public  enErrorType? errorType { get; }
        public  string? errorMessage { get;}

        protected Result(bool result,enErrorType? enError,string? errormessage)
        {
            isSuccsess = result;
            errorType = enError;
            errorMessage = errormessage;
        }
        public static Result Success()
        {
            return new Result(true, null, null);

        }

        public static Result Failure(enErrorType enError,string errorMessage)
        {
            return new Result(false, enError, errorMessage);
        }
    }

    public class Result<T> : Result
    {

        public T? value { get; }

        private Result(bool result, enErrorType? enError, string? errormessage, T? value) : base(result, enError, errormessage)
        {
            this.value = value;
        }

        public  static Result<T> Success(T value)
        {
            return new Result<T>(true, null, null, value);
        }

        public static new Result<T> Failure(enErrorType enError, string errorMessage)
        {
            return new Result<T>(false, enError, errorMessage, default);
        }

    }
}
