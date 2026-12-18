using System;
using HarmonyLib;

namespace CategorySorter
{
    /// <summary>
    /// V3.5: Kisten-Locks laufen ueber den LockManager. Schliesst ein Spieler eine Kiste,
    /// ruft der Server <c>OnUnlockedServer(entityId, channel)</c> auf dem Storage-Feature der
    /// Kiste auf. Der erste Parameter ist die Entity-ID des Spielers, der die Kiste freigibt.
    /// </summary>
    [HarmonyPatch(typeof(TEFeatureStorage), nameof(TEFeatureStorage.OnUnlockedServer))]
    public static class TEFeatureStorage_OnUnlockedServer_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(TEFeatureStorage __instance, int _unlockingPlayerId)
        {
            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer) return;

            try
            {
                var chest = __instance.Parent;
                if (chest == null) return;
                if (!GameManager.Instance.World.Players.dict.TryGetValue(_unlockingPlayerId, out var player)) return;

                Sorter.DoSortingOut(chest, chest.ToWorldPos(), player);
            }
            catch (Exception e)
            {
                Log.Error("[" + ModApi.ModName + "] " + e);
            }
        }
    }
}
