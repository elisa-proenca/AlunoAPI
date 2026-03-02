using AlunoApi.Domain.Entities;
using AlunoApi.Application.DTOs;

namespace AlunoApi.Application.Interfaces
{
    public interface IAlunoService
    {
        void Matricular(CreateAlunoDTO newAluno);
        List<Aluno> GetAllAlunos();
        Aluno GetAlunoByEmail(string email);
        void AtualizarAluno(string emailAtual, UpdateAlunoDTO updatedAluno);
    }
}