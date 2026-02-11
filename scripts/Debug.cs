using System;
using Godot;

internal static class Debug {
    /// <summary>
    /// Checks if cond is false, prints string and crashes application
    /// </summary>
    internal static void Assert(bool cond, string msg) {
#if DEBUG
        if (cond) return;

        GD.PrintErr(msg);
        throw new ApplicationException($"Assert Failed: {msg}");
#endif
    }
}
