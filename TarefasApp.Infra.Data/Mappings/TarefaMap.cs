using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TarefasApp.Domain.Entities;

namespace TarefasApp.Infra.Data.Mappings
{
    public class TarefaMap : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Tarefa> builder)
        {
            builder.ToTable("Tarefas");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Titulo).IsRequired().HasMaxLength(100).HasColumnName("TITULO");
            builder.Property(t => t.Descricao).IsRequired().HasMaxLength(500).HasColumnName("DESCRICAO");
            builder.Property(t => t.Status).IsRequired().HasColumnName("STATUS");

            builder.HasIndex(t => t.Titulo).IsUnique();
        }
    }
}
