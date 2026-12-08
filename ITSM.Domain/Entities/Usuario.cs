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
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("Nome do usuário não pode ser vazio.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("E-mail não pode ser vazio.");
            }
            
            IdUsuario = Guid.NewGuid();
            NomeUsuario = nome;
            EmailUsuario = email;
            Ativo = true;

            if (!email.Contains("@"))
            {
                throw new ArgumentException("E-mail inválido.");
            }
        }

        public void Desativar()
        {
            if (Ativo)
            {
                Ativo = false;
            } else
            {
                throw new Exception("Usuário já está desativado.");
            }
        }
    }
}
