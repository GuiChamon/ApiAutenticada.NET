using DotNetApiSwaggerAuth.Models;
using DotNetApiSwaggerAuth.Data;
using System.Collections.Generic;
using System.Linq;

namespace DotNetApiSwaggerAuth.Services
{
    public class ProdutoService
    {
        private readonly AppDbContext _context;

        public ProdutoService(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> GetAll()
        {
            return _context.Produtos.ToList();
        }

        public Produto? GetById(int id)
        {
            return _context.Produtos.FirstOrDefault(p => p.Id == id);
        }

        public Produto Add(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return produto;
        }

            public bool Update(int id, Produto produto)
        {
            var existing = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;

            existing.Nome = produto.Nome;
            existing.Descricao = produto.Descricao;
            existing.Preco = produto.Preco;

            _context.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return false;

            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return true;
        }
    }
}
