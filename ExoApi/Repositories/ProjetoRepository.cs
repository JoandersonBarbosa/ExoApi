using ExoApi.Contexts;
using ExoApi.Domains;
using ExoApi.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExoApi.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly ExoContext _context;

        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        public List<Projeto> Listar()
        {
            return _context.Projetos.ToList();
        }

        public Projeto BuscarPorId(int id)
        {
            return _context.Projetos.Find(id);
        }

        public void Cadastrar(Projeto projeto)
        {
            if (string.IsNullOrEmpty(projeto.Titulo))
                throw new ArgumentException("O título do projeto é obrigatório");

            _context.Projetos.Add(projeto);
            _context.SaveChanges();
        }

        public void Atualizar(int id, Projeto projeto)
        {
            Projeto projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                throw new KeyNotFoundException("Projeto não encontrado");

            if (string.IsNullOrEmpty(projeto.Titulo))
                throw new ArgumentException("O título do projeto é obrigatório");

            projetoBuscado.Titulo = projeto.Titulo;
            projetoBuscado.StatusProjeto = projeto.StatusProjeto;
            projetoBuscado.DataInicio = projeto.DataInicio;
            projetoBuscado.Tecnologias = projeto.Tecnologias;
            projetoBuscado.Requisitos = projeto.Requisitos;
            projetoBuscado.Area = projeto.Area;

            _context.Projetos.Update(projetoBuscado);
            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            Projeto projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                throw new KeyNotFoundException("Projeto não encontrado");

            _context.Projetos.Remove(projetoBuscado);
            _context.SaveChanges();
        }
    }
}
