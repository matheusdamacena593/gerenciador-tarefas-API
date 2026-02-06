using To_Do_List.Communication.Enums;
using To_Do_List.Communication.Requests;
using To_Do_List.Application.Exceptions;

namespace To_Do_List.Application.Validations
{
    public class TaskRequestValidator
    {
        public static void ThrowIfInvalid(RequestTaskJson request)
        {
            var errors = Validate(request);

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }

        public static List<string> Validate(RequestTaskJson request)
        {
            var errors = new List<string>();

            if (request is null)
            {
                errors.Add("Requisição inválida.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(request.Name))
                errors.Add("Nome é obrigatório.");
            else if (request.Name.Trim().Length > 100)
                errors.Add("Nome deve ter no máximo 100 caracteres.");

            if (string.IsNullOrWhiteSpace(request.Description))
                errors.Add("Descrição é obrigatória.");

            if (request.DueDate == default)
                errors.Add("Data limite é obrigatória.");
            else if (request.DueDate.Date < DateTime.Today)
                errors.Add("Data limite não pode ser no passado.");

            if (!Enum.IsDefined(typeof(PriorityType), request.Priority))
                errors.Add("Prioridade inválida.");

            if (!Enum.IsDefined(typeof(StatusType), request.Status))
                errors.Add("Status inválido.");

            return errors;
        }
    }
}
