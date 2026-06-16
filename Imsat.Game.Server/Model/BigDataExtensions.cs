using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text;

namespace Imsat.Game.Server.Model
{
    public static class BigDataExtensions
    {
        public static uint CreateBigData(this DbContext context, byte[] data)
        {
            var connection = context.Database.GetDbConnection() as NpgsqlConnection;
            if (connection == null) throw new ArgumentException("must be NpgsqlConnection");

            using var t = context.Database.BeginTransaction();
            var manager = new NpgsqlLargeObjectManager(connection);
            var id = manager.Create();
            using (var writeStream = manager.OpenReadWrite(id))
            using (var ms = new MemoryStream(data))
                ms.CopyTo(writeStream);
            context.SaveChanges();
            t.Commit();
            return id;
        }
        public static async Task<uint> CreateBigDataAsync(this DbContext context, byte[] data, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection() as NpgsqlConnection;
            if (connection == null) throw new ArgumentException("must be NpgsqlConnection");

            await using var t = await context.Database.BeginTransactionAsync(ct);
            var manager = new NpgsqlLargeObjectManager(connection);
            var id = await manager.CreateAsync(0, ct);
            await using (var writeStream = await manager.OpenReadWriteAsync(id, ct))
            using (var ms = new MemoryStream(data))
                await ms.CopyToAsync(writeStream, ct);
            await context.SaveChangesAsync(ct);
            await t.CommitAsync(ct);
            return id;
        }

        public static Stream GetBigDataAsStream(this DbContext context, uint id)
        {
            throw new NotImplementedException();
        }

        public static byte[] GetBigDataAsByte(this DbContext context, uint id)
        {
            var connection = context.Database.GetDbConnection() as NpgsqlConnection;
            if (connection == null) throw new ArgumentException("must be NpgsqlConnection");

            using var t = context.Database.BeginTransaction();
            var manager = new NpgsqlLargeObjectManager(connection);
            using (var readStream = manager.OpenRead(id))
            using (var ms = new MemoryStream())
            {
                readStream.CopyTo(ms);
                return ms.ToArray();
            }
        }
        public static async Task<byte[]> GetBigDataAsByteAsync(this DbContext context, uint id, CancellationToken ct = default)
        {
            var connection = context.Database.GetDbConnection() as NpgsqlConnection;
            if (connection == null) throw new ArgumentException("must be NpgsqlConnection");

            await using var t = await context.Database.BeginTransactionAsync(ct);
            var manager = new NpgsqlLargeObjectManager(connection);
            await using var readStream = await manager.OpenReadAsync(id, ct);
            using var ms = new MemoryStream();
            await readStream.CopyToAsync(ms, ct);
            return ms.ToArray();
        }
    }
}
