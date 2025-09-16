using System;

namespace Core.Exceptions
{
    /// <summary>
    /// Exceção usada quando um recurso não é encontrado.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException()
            : base("O recurso solicitado não foi encontrado.") { }

        public NotFoundException(string message)
            : base(message) { }

        public NotFoundException(string name, object key)
            : base($"Entidade \"{name}\" com identificador \"{key}\" não foi encontrada.") { }
    }
}
