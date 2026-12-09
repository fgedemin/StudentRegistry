using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Models
{
    public interface IResult
    {
        bool IsSuccess { get; }
        object Value { get; }
    }

    class OkResult : IResult
    {
        public bool IsSuccess => true;
        public object Value { get; }

        public OkResult(object value)
        {
            Value = value;
        }
    }

    class ErrorResult : IResult
    {
        public bool IsSuccess => false;

        public object Value { get; }

        public ErrorResult(string message)
        {
            Value = message;
        }
    }
}
