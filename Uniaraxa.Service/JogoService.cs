using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Exceptions;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service;

public class JogoService(IJogoRepository repository) : IJogoService
{
    public Task<IEnumerable<Jogo>> ListarAsync() => repository.ListarAsync();

    public Task<Jogo?> ObterPorIdAsync(int id) => repository.ObterPorIdAsync(id);

    public async Task<Jogo> CadastrarAsync(Jogo jogo)
    {
        // RN01 - não permitir títulos duplicados
        var existente = await repository.ObterPorTituloAsync(jogo.Titulo);
        if (existente is not null)
            throw new RegraNegocioException($"Já existe um jogo cadastrado com o título '{jogo.Titulo}'.");

        jogo.Id = await repository.InserirAsync(jogo);
        return jogo;
    }

    public async Task<bool> AtualizarAsync(int id, Jogo jogo)
    {
        var atual = await repository.ObterPorIdAsync(id);
        if (atual is null)
            return false;

        // RN01 - na atualização, desconsidera o próprio registro
        var duplicado = await repository.ObterPorTituloAsync(jogo.Titulo);
        if (duplicado is not null && duplicado.Id != id)
            throw new RegraNegocioException($"Já existe outro jogo cadastrado com o título '{jogo.Titulo}'.");

        jogo.Id = id;
        return await repository.AtualizarAsync(jogo);
    }

    public Task<bool> ExcluirAsync(int id) => repository.ExcluirAsync(id);

    public Task<IEnumerable<Jogo>> ListarPorGeneroAsync(string genero) => repository.ListarPorGeneroAsync(genero);

    public Task<IEnumerable<Jogo>> ListarAtivosAsync() => repository.ListarAtivosAsync();
}