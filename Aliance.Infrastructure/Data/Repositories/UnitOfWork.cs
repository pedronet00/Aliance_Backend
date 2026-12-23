using Aliance.Application.Common;
using Aliance.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MySqlConnector;

namespace Aliance.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    public async Task<int> CommitAsync(CancellationToken ct)
    {
        try
        {
            return await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
        {
            // Índice único violado (ex.: CPF repetido, número de recibo concorrente).
            throw new ConflitoException("Já existe um registro com estes dados. Atualize a página e tente novamente.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.RowIsReferenced2 or MySqlErrorCode.RowIsReferenced })
        {
            throw new ConflitoException("O registro está em uso por outros cadastros e não pode ser excluído.");
        }
    }

    public async Task BeginTransactionAsync(CancellationToken ct) =>
        _transaction = await context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct)
    {
        if (_transaction is null)
            return;

        try { await _transaction.CommitAsync(ct); }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct)
    {
        if (_transaction is null)
            return;

        try { await _transaction.RollbackAsync(ct); }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
