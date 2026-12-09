using AGVS.BLL.Modules.Client;

namespace AGVS.BLL.Tests.Client;

/// <summary>Bộ phát thông báo đổi nội dung cho Unity (Duy 09/12, contract.46).</summary>
public class ContentChangeNotifierTests
{
    [Fact]
    public void Moi_nguoi_nghe_deu_nhan_tin_va_go_thi_khong_nhan_nua()
    {
        var notifier = new ContentChangeNotifier(TimeProvider.System);
        var a = notifier.Subscribe();
        using var b = notifier.Subscribe();
        Assert.Equal(2, notifier.SubscriberCount);

        notifier.Publish("catalog");
        Assert.True(a.Reader.TryRead(out var ca));
        Assert.True(b.Reader.TryRead(out var cb));
        Assert.Equal("catalog", ca!.Scope);
        Assert.Equal("catalog", cb!.Scope);

        a.Dispose();
        Assert.Equal(1, notifier.SubscriberCount);
        notifier.Publish("settings");
        Assert.True(a.Reader.Completion.IsCompleted);
        Assert.True(b.Reader.TryRead(out var next));
        Assert.Equal("settings", next!.Scope);
    }

    [Fact]
    public void Nguoi_nghe_cham_chi_giu_8_tin_moi_nhat()
    {
        var notifier = new ContentChangeNotifier(TimeProvider.System);
        using var slow = notifier.Subscribe();
        for (var i = 0; i < 20; i++) notifier.Publish("s" + i);
        var got = new List<string>();
        while (slow.Reader.TryRead(out var c)) got.Add(c.Scope);
        Assert.Equal(8, got.Count);
        Assert.Equal("s19", got[^1]);
    }
}
