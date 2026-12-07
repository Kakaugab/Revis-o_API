using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    Task<IEnumerable<Jogo>> ListarAsync();
    Task<Jogo?> ObterPorIdAsync(int id);
    Task<Jogo?> ObterPorTituloAsync(string titulo);
    Task<int> InserirAsync(Jogo jogo);
    Task<bool> AtualizarAsync(Jogo jogo);
    Task<bool> ExcluirAsync(int id);
    Task<IEnumerable<Jogo>> ListarPorGeneroAsync(string genero);
    Task<IEnumerable<Jogo>> ListarAtivosAsync();
}