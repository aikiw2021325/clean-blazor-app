namespace Sales.Domain;

/// <summary>受注ステータス。ドラフト → 確定 → キャンセル と遷移する。</summary>
public enum OrderStatus
{
    /// <summary>ドラフト。明細の追加・編集・削除が可能。</summary>
    Draft = 0,

    /// <summary>確定。明細は変更不可。取消のみ可能。</summary>
    Confirmed = 1,

    /// <summary>キャンセル(論理取消)。終端状態。</summary>
    Cancelled = 2,
}
