namespace DucksAP;

/// <summary>
/// Pure dedup logic for the server's <c>ReceivedItems</c> packet. The packet
/// carries an <c>index</c> field — the absolute position of the first item
/// in its <c>items</c> array within the player's delivery history. On the
/// initial connect and on any reconnect the server may resend the full
/// history from index 0; without this dedup the client would double-count
/// every re-delivered item into its <see cref="Inventory"/>.
/// </summary>
internal static class ReceivedItemsDedup
{
    public static bool IsNew(int alreadyReceived, int batchStartIndex, int positionInBatch)
        => batchStartIndex + positionInBatch >= alreadyReceived;
}
