using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TarefasApp.Domain.Dtos;

namespace TarefasApp.Domain.Services
{
    public interface ITarefaService
    {
        TarefaResponse AddTarefa(TarefaRequest request);
        TarefaResponse UpdateTarefa(Guid id, TarefaRequest request);
        TarefaResponse DeleteTarefa(Guid id);
        List<TarefaResponse> GetAllTarefas();
        
    }
}
