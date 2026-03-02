using AlunoApi.Domain.Entities;

namespace AlunoApi.Domain.Interfaces
{
    public interface IAlunoRepository
    {
        void Save(Aluno aluno);
        Aluno? FindByEmail(string email);
        List<Aluno> ListAll();
        void Update(Aluno aluno);
    }
}