using AlunoApi.Domain.Entities;
using AlunoApi.Domain.Interfaces;
using AlunoApi.Infrastructure.Data.Context;

namespace AlunoApi.Infrastructure.Data.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly BaseContext _db;
        
        public AlunoRepository(BaseContext db)
        {
            _db = db;
        }
        public void Save(Aluno aluno)
        {
            _db.Alunos.Add(aluno);
            _db.SaveChanges();
        }

        public Aluno? FindByEmail(string email)
        {
            return _db.Alunos.FirstOrDefault(a => a.Email == email);
        }

        public void Update(Aluno aluno)
        {
            _db.Alunos.Update(aluno);
            _db.SaveChanges();
        }

        public List<Aluno> ListAll()
        {
            return _db.Alunos.ToList();
        }
    }
}