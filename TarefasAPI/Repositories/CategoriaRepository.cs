using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TarefasAPI.Data;

namespace TarefasAPI.Repositories;

    public class CategoriaRepository
    {
        private readonly TarefasAPIContext _contexto;
        public CategoriaRepository(TarefasAPIContext contexto)
        {
            _contexto = contexto;   
        }

        public async Task<List<Categoria>> ListarAsync()
        {
            List<Categoria> retorno = await _contexto.Categorias.ToListAsync();
            return retorno;
        }

        public async Task<Categoria> IncluirAsync(Categoria categoria)
        {
             EntityEntry<Categoria> retorno =  await _contexto.Categorias.AddAsync(categoria);
             await _contexto.SaveChangesAsync();

             return retorno.Entity;
        }
    }
