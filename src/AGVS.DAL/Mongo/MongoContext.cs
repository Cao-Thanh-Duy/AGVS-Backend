using Microsoft.Extensions.Options;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace AGVS.DAL.Mongo;

public sealed class MongoOptions
{
    public const string Section = "Mongo";
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string Database { get; set; } = "agvs";
}

/// <summary>
/// CSDL MongoDB cho dữ liệu dày theo thời gian của một lượt tập (Attempt bên Postgres, nối bằng AttemptId).
/// Postgres giữ kết quả để chấm/thống kê; Mongo giữ chi tiết để phát lại và vẽ biểu đồ.
/// </summary>
public sealed class MongoContext
{
    public MongoContext(IMongoClient client, IOptions<MongoOptions> options)
    {
        Database = client.GetDatabase(options.Value.Database);
        TelemetryBatches = Database.GetCollection<TelemetryBatchDocument>("attempt_telemetry");
        Events = Database.GetCollection<AttemptEventDocument>("attempt_events");
    }

    public IMongoDatabase Database { get; }
    public IMongoCollection<TelemetryBatchDocument> TelemetryBatches { get; }
    public IMongoCollection<AttemptEventDocument> Events { get; }

    /// <summary>Tạo index một lần lúc khởi động (gọi được nhiều lần, Mongo bỏ qua index đã có).</summary>
    public async Task EnsureIndexesAsync(CancellationToken ct = default)
    {
        await TelemetryBatches.Indexes.CreateOneAsync(
            new CreateIndexModel<TelemetryBatchDocument>(
                Builders<TelemetryBatchDocument>.IndexKeys.Ascending(x => x.AttemptId).Ascending(x => x.Sequence),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: ct);
        await Events.Indexes.CreateOneAsync(
            new CreateIndexModel<AttemptEventDocument>(
                Builders<AttemptEventDocument>.IndexKeys.Ascending(x => x.AttemptId).Ascending(x => x.T)),
            cancellationToken: ct);
    }
}

/// <summary>
/// Một lô mẫu telemetry Unity gửi lên (~1–2 giây/lô). Sequence tăng dần trong một lượt tập; unique
/// (AttemptId, Sequence) để gửi lại cùng lô không bị nhân đôi.
/// </summary>
public sealed class TelemetryBatchDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid AttemptId { get; set; }

    public int Sequence { get; set; }
    public List<TelemetrySample> Samples { get; set; } = [];
}

/// <summary>Một mẫu: thời điểm (giây từ lúc bắt đầu), toạ độ sân đỗ (m), hướng (độ), tốc độ (km/h).</summary>
public sealed record TelemetrySample(double T, double X, double Z, double Heading, double SpeedKmh);

/// <summary>Sự kiện trong lượt tập: vi phạm, cảnh báo, hoàn thành bước…</summary>
public sealed class AttemptEventDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid AttemptId { get; set; }

    public double T { get; set; }

    /// <summary>vd. violation.overspeed, step.completed, warning.near_stop_bar</summary>
    public required string Type { get; set; }

    public BsonDocument? Data { get; set; }
}
