using System.Collections.Concurrent;
using System.Threading.Channels;

namespace AGVS.BLL.Modules.Client;

/// <summary>Một lần đổi dữ liệu Unity đọc qua <c>/client/content</c>; <c>Scope</c> = nhóm dữ liệu (vehicles, scenarios, settings).</summary>
public sealed record ContentChange(string Scope, DateTimeOffset At);

/// <summary>Đăng ký nghe thay đổi; Dispose để gỡ khi kết nối SSE đóng.</summary>
public sealed class ContentSubscription(ChannelReader<ContentChange> reader, Action dispose) : IDisposable
{
    public ChannelReader<ContentChange> Reader => reader;
    public void Dispose() => dispose();
}

/// <summary>
/// Máy chủ đẩy thông báo đổi nội dung cho Unity đang mở (Duy 09/12, contract.46: dữ liệu ít khi đổi nhưng đổi là Unity phải cập nhật liền).
/// Service gọi <see cref="Publish"/> SAU khi lưu CSDL thành công; endpoint SSE <c>GET /client/events</c> gửi xuống từng kết nối.
/// Một tiến trình API (VPS chạy một bản) nên giữ người nghe trong bộ nhớ là đủ.
/// </summary>
public interface IContentChangeNotifier
{
    void Publish(string scope);
    ContentSubscription Subscribe();
    int SubscriberCount { get; }
}

public sealed class ContentChangeNotifier(TimeProvider clock) : IContentChangeNotifier
{
    private readonly ConcurrentDictionary<Guid, Channel<ContentChange>> _subscribers = new();

    public int SubscriberCount => _subscribers.Count;

    public void Publish(string scope)
    {
        var change = new ContentChange(scope, clock.GetUtcNow());
        foreach (var channel in _subscribers.Values) channel.Writer.TryWrite(change);
    }

    public ContentSubscription Subscribe()
    {
        // Kết nối chậm không giữ được máy chủ: hàng đợi nhỏ, đầy thì bỏ tin cũ (Unity chỉ cần biết "có đổi" rồi tự tải lại)
        var channel = Channel.CreateBounded<ContentChange>(new BoundedChannelOptions(8) { FullMode = BoundedChannelFullMode.DropOldest });
        var id = Guid.NewGuid();
        _subscribers[id] = channel;
        return new ContentSubscription(channel.Reader, () =>
        {
            if (_subscribers.TryRemove(id, out var removed)) removed.Writer.TryComplete();
        });
    }
}
