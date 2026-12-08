namespace ITSM.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; private set; }

        public string Nome { get; private set; }

        public string Email { get; private set; }

        public bool Ativo { get; private set; }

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
            if (!email.Contains("@"))
            {
                throw new ArgumentException("E-mail inválido.");
            }

            Id = Guid.NewGuid();
            Nome = nome;
            Email = email;
            Ativo = true;
        }

        public void Desativar()
        {
            if (Ativo)
            {
                Ativo = false;
            } else
            {
                throw new InvalidOperationException("Usuário já está desativado.");
            }
        }
    }
}
