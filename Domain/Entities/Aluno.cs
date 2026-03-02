namespace AlunoApi.Domain.Entities
{
    public class Aluno
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public Aluno()
        {
            this.Id = Guid.NewGuid();
        }
    }
}