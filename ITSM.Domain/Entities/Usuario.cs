using System;
using System.Collections.Generic;
using System.Text;

namespace ITSM.Domain.Entities
{
    public class Usuario
    {
        public Guid IdUsuario { get; set; }

        public String NomeUsuario { get; set; }

        public String EmailUsuario { get; set; }

        public Boolean Ativo { get; set; }

        public Usuario(string nome, string email)
        {
            IdUsuario = Guid.NewGuid();
        }

        public void Desativar()
        {

        }
    }
}
