using System.Reflection;
using EFT;
using SPT.Reflection.Patching;

namespace ZombieHorde.Client.Patches
{
    public class RaidStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GameWorld).GetMethod("OnGameStarted", BindingFlags.Public | BindingFlags.Instance);
        }

        [PatchPrefix]
        public static void PatchPrefix()
        {
            ZombieSpawnDetector.Init();
        }
    }
}
