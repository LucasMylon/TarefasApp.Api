using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TarefasApp.Domain.Dtos;
using TarefasApp.Domain.Entities;
using TarefasApp.Domain.Interfaces.Repositories;

namespace TarefasApp.Domain.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _tarefaRepository;

        public TarefaService(ITarefaRepository tarefaRepository)
        {
            _tarefaRepository = tarefaRepository;
        }

        public TarefaResponse AddTarefa(TarefaRequest request)
        {
            var tarefa = new Tarefa
            {
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                Status = request.Status
            };
           _tarefaRepository.Add(tarefa);
            return new TarefaResponse
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Status = tarefa.Status
            };
        }

        public TarefaResponse UpdateTarefa(Guid id, TarefaRequest request)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("ID inválido.");
            var tarefa = new Tarefa
            {
                Id = id,
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                Status = request.Status
            };
            _tarefaRepository.Update(tarefa);
            return new TarefaResponse
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Status = tarefa.Status
            };

        }

        public TarefaResponse DeleteTarefa(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("ID inválido.");
            _tarefaRepository.Delete(id);
            return new TarefaResponse
            {
                Id = id
            };
        }

        public List<TarefaResponse> GetAllTarefas()
        {
            var tarefas = _tarefaRepository.GetAll();
            return tarefas.Select(tarefa => new TarefaResponse
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Status = tarefa.Status
            }).ToList();
        }
    }
}
