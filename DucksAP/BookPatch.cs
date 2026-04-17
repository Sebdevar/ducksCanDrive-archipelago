using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace DucksAP;

/// <summary>
/// Postfix on <c>Book.OnTriggerEnter</c> that routes a book pickup to an AP
/// location check. The stock method guards on <c>CompareTag("Player")</c> and
/// <c>PhotonView.IsMine</c> before doing the real work (UI + PlayerPrefs +
/// deactivate) — we repeat those guards here because a Harmony postfix runs
/// regardless of early returns in the original. Re-entering a previously
/// picked-up book is idempotent on the server side (already-checked IDs are
/// silently ack'd) and anyway the book GameObject is deactivated after its
/// first trigger, so the natural flow re-fires at most once per city session.
/// </summary>
[HarmonyPatch(typeof(Book), "OnTriggerEnter")]
internal static class BookPatch
{
    private static void Postfix(Book __instance, Collider other)
    {
        if (other == null || !other.CompareTag("Player")) return;
        var pv = other.GetComponent<PhotonView>();
        if (pv == null || !pv.IsMine) return;

        var name = __instance.gameObject.name;
        if (!TryParseBookNumber(name, out var bookNumber)) return;

        LocationRouter.OnBookFound(bookNumber);
    }

    private static bool TryParseBookNumber(string goName, out int bookNumber)
    {
        bookNumber = 0;
        const string prefix = "Book";
        if (goName is null || !goName.StartsWith(prefix)) return false;
        return int.TryParse(goName.Substring(prefix.Length), out bookNumber)
            && bookNumber >= 1
            && bookNumber <= BookLocationIds.BookCount;
    }
}
