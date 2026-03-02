using AlunoApi.Domain.Entities;
using AlunoApi.Domain.Interfaces;
using AlunoApi.Application.Interfaces;
using AlunoApi.Application.DTOs;

namespace AlunoApi.Application.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repository;

        public AlunoService(IAlunoRepository repository)
        {
            _repository = repository;
        }

        public void Matricular(CreateAlunoDTO newAluno)
        {
            if (string.IsNullOrWhiteSpace(newAluno.FirstName))
                throw new Exception("O nome do aluno é obrigatório.");

            if (newAluno.FirstName.Trim().Length < 3)
                throw new Exception("O nome do aluno deve conter no mínimo 3 caracteres.");

            if (newAluno.FirstName.Length > 50)
                throw new Exception("O nome do aluno deve conter no máximo 50 caracteres.");
            
            if (!newAluno.Email.EndsWith("@faculdade.edu"))
                throw new Exception("O email deve terminar com @faculdade.edu.");

            var alunoExiste = _repository.FindByEmail(newAluno.Email);
            if (alunoExiste != null)
                throw new Exception("Já existe um aluno matriculado com este email.");
            
            var alunoEntity = new Aluno
            {
                FirstName = newAluno.FirstName,
                Email = newAluno.Email
            };
            
            _repository.Save(alunoEntity);
        }

        public void AtualizarAluno(string emailAtual, UpdateAlunoDTO updatedAluno)
        {
            var aluno = _repository.FindByEmail(emailAtual);
            if (aluno == null)
                throw new Exception("Aluno não encontrado.");

            if (string.IsNullOrWhiteSpace(updatedAluno.NewFirstName))
                throw new Exception("O nome do aluno é obrigatório.");

            if (updatedAluno.NewFirstName.Trim().Length < 3||updatedAluno.NewFirstName.Length > 50)
                throw new Exception("O nome do aluno deve conter no mínimo 3 caracteres e no máximo 50 caracteres.");
            
            aluno.FirstName = updatedAluno.NewFirstName;
            
            if (!string.IsNullOrWhiteSpace(updatedAluno.NewEmail))
            {
                if (!updatedAluno.NewEmail.EndsWith("@faculdade.edu"))
                    throw new Exception("O email deve terminar com @faculdade.edu.");

                    var existeEmail = _repository.FindByEmail(updatedAluno.NewEmail);
                    if (existeEmail != null && existeEmail.Id != aluno.Id)
                        throw new Exception("Já existe um aluno matriculado com este email.");

                aluno.Email = updatedAluno.NewEmail;
            }

            _repository.Update(aluno);
        }

        public List<Aluno> GetAllAlunos()
        {
            return _repository.ListAll();
        }

        public Aluno GetAlunoByEmail(string email)
        {
            var aluno = _repository.FindByEmail(email);
            if (aluno == null)
                throw new Exception("Aluno não encontrado.");

            return aluno;
        }
    }
}