using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository(DbContext context) : IJogoRepository
{
    public async Task<IEnumerable<Jogo>> ListarAsync()
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<Jogo>("SELECT * FROM Jogo");
    }

    public async Task<Jogo?> ObterPorIdAsync(int id)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public async Task<Jogo?> ObterPorTituloAsync(string titulo)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Titulo = @Titulo COLLATE NOCASE", new { Titulo = titulo });
    }

    public async Task<int> InserirAsync(Jogo jogo)
    {
        using var conn = context.CreateConnection();
        const string sql = @"
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();";
        return await conn.ExecuteScalarAsync<int>(sql, jogo);
    }

    public async Task<bool> AtualizarAsync(Jogo jogo)
    {
        using var conn = context.CreateConnection();
        const string sql = @"
            UPDATE Jogo SET
                Titulo = @Titulo,
                Genero = @Genero,
                AnoLancamento = @AnoLancamento,
                Desenvolvedora = @Desenvolvedora,
                Preco = @Preco,
                Ativo = @Ativo
            WHERE Id = @Id";
        return await conn.ExecuteAsync(sql, jogo) > 0;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        using var conn = context.CreateConnection();
        return await conn.ExecuteAsync("DELETE FROM Jogo WHERE Id = @Id", new { Id = id }) > 0;
    }

    public async Task<IEnumerable<Jogo>> ListarPorGeneroAsync(string genero)
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<Jogo>(
            "SELECT * FROM Jogo WHERE Genero = @Genero COLLATE NOCASE", new { Genero = genero });
    }

    public async Task<IEnumerable<Jogo>> ListarAtivosAsync()
    {
        using var conn = context.CreateConnection();
        return await conn.QueryAsync<Jogo>("SELECT * FROM Jogo WHERE Ativo = 1");
    }
}