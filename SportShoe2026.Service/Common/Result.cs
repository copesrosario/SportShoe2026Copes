using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Common
{
    //este result class es una clase común que se utiliza para representar el resultado de una operación,
    //indicando si fue exitosa o no, y proporcionando una lista de errores en caso de que la operación haya fallado.
    //Esto es útil para estandarizar la forma en que se manejan los resultados en toda la aplicación.
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public List<string> Errors {  get; }= new();
        private Result(bool success, List<string> errors)
        {
            IsSuccess = success;
            Errors = errors;
        }

        public static Result Success()
        {
            return new Result(true, new List<string>());
        }

        public static Result Failure(List<string> errors)
        {
            return new Result(false, errors);
        }
        public static Result Failure(string errors)
        {
            return new Result(false, new List<string> { errors });
        }
    }
}
