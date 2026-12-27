namespace BongoCatMod.Modules
{
    public enum ModuleState
    {
        Ok,
        Error
    }

    public sealed class ModuleHealth
    {
        public ModuleState State = ModuleState.Ok;
        public string ErrorMessage = string.Empty;

        public void SetOk()
        {
            State = ModuleState.Ok;
            ErrorMessage = string.Empty;
        }

        public void SetError(string message)
        {
            State = ModuleState.Error;
            ErrorMessage = message ?? "Unknown error";
        }
    }

    public static class SessionStats
    {
        public static long Clicks;
        public static int Chests;
        public static int Emotes;
        public static int Crafts;
        public static float CurrentCpm;

        public static ModuleHealth WindowHook = new ModuleHealth();
        public static ModuleHealth AutoClick = new ModuleHealth();
        public static ModuleHealth AutoChest = new ModuleHealth();
        public static ModuleHealth AutoEmoji = new ModuleHealth();
        public static ModuleHealth AutoCraft = new ModuleHealth();
    }
}

