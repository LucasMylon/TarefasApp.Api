using Bogus;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TarefasApp.Domain.Dtos;

namespace TarefaApp.Teste
{
    public class TarefaTest
    {
        private readonly HttpClient _client;
        private readonly Faker _faker;

        public TarefaTest()
        {

            // Criar o client já com BaseAddress HTTPS para evitar redirecionamento HTTP->HTTPS
            _client = new WebApplicationFactory<Program>()
                .CreateClient(new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost")
                });

            _faker = new Faker("pt_BR");
        }
        [Fact]
        public async Task DeveCriarUmaTarefaComSucesso()
        {
            // Arrange
            var request = new TarefaRequest
            {
                Titulo = _faker.Lorem.Sentence(5),
                Descricao = _faker.Lorem.Paragraph(),
                Status = false
            };
            // Act
            var response = await _client.PostAsJsonAsync("/api/Tarefa/Criar", request);
            // Assert

            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
        [Fact]
        public void DeveAtualizarUmaTarefaComSucesso()
        {
            var requestCriar = new TarefaRequest
            {
                Titulo = _faker.Lorem.Sentence(5),
                Descricao = _faker.Lorem.Paragraph(),
                Status = false
            };

            var responseCriar = _client.PostAsJsonAsync("/api/Tarefa/Criar", requestCriar).Result;

            responseCriar.StatusCode.Should().Be(HttpStatusCode.Created);


            var requestAtualizar = new TarefaRequest
            {
                Titulo = _faker.Lorem.Sentence(7),
                Descricao = _faker.Lorem.Paragraph(),
                Status = true
            };

            var responseAtualizar = _client.PutAsJsonAsync("/api/Tarefa/" + responseCriar.Content.ReadFromJsonAsync<TarefaResponse>().Result.Id, requestAtualizar).Result;
            responseAtualizar.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public void DeveDeletarUmaTarefaComSucesso()
        {
            var requestCriar = new TarefaRequest
            {
                Titulo = _faker.Lorem.Sentence(5),
                Descricao = _faker.Lorem.Paragraph(),
                Status = false
            };
            var responseCriar = _client.PostAsJsonAsync("/api/Tarefa/Criar", requestCriar).Result;
            responseCriar.StatusCode.Should().Be(HttpStatusCode.Created);
            var idTarefa = responseCriar.Content.ReadFromJsonAsync<TarefaResponse>().Result.Id;
            var responseDeletar = _client.DeleteAsync("/api/Tarefa/" + idTarefa).Result;
            responseDeletar.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
        [Fact]
        public void DeveListarTodasAsTarefasComSucesso()
        {

            for (int i = 0; i < 3; i++)
            {
                var tarefasCriadas = new List<TarefaResponse>();
                var requestCriar = new TarefaRequest
                {
                    Titulo = _faker.Lorem.Sentence(5),
                    Descricao = _faker.Lorem.Paragraph(),
                    Status = false
                };
            }

            var response = _client.GetAsync("/api/Tarefa").Result;
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var listaTarefas = response.Content.ReadFromJsonAsync<List<TarefaResponse>>().Result;
            listaTarefas.Should().NotBeNull();
            listaTarefas.Count.Should().BeGreaterThanOrEqualTo(3);

        }
        [Fact]
        public void DeveObterUmaTarefaPorIdComSucesso()
        {
            var requestCriar = new TarefaRequest
            {
                Titulo = _faker.Lorem.Sentence(5),
                Descricao = _faker.Lorem.Paragraph(),
                Status = false
            };

            var responseCriar = _client.PostAsJsonAsync("/api/Tarefa/Criar", requestCriar).Result;
            responseCriar.StatusCode.Should().Be(HttpStatusCode.Created);

            var idTarefa = responseCriar.Content.ReadFromJsonAsync<TarefaResponse>().Result.Id;
            var responseObter = _client.GetAsync("/api/Tarefa/" + idTarefa).Result;

            responseObter.StatusCode.Should().Be(HttpStatusCode.OK);
        }

    }
}
