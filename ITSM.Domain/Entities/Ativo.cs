namespace ITSM.Domain.Entities
{
    internal class Ativo
    {
        public Guid Id { get; private set; }

        public string Patrimonio { get; private set; }

        public string Modelo { get; private set; }

        public Enum Status { get; set; }

        public Ativo(string patrimonio, string modelo)
        {
            if (string.IsNullOrWhiteSpace(patrimonio))
            {
                throw new ArgumentException("Patrimonio não pode ser vazio.");
            }
            if (string.IsNullOrWhiteSpace(modelo))
            {
                throw new ArgumentException("Modelo não pode ser vazio.");
            }

            Id = Guid.NewGuid();
            Patrimonio = patrimonio;
            Modelo = modelo;
            Status = Enum.Status.Ativo;
        }

        /*public void Desativar()
        {
            if (!Ativo)
            {
                throw new InvalidOperationException("Usuário já está desativado.");
            }

            Ativo = false;
        }*/
    }
}
