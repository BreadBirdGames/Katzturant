using System;
using Godot;

internal static class Debug {
    /// <summary>
    /// Assert that cond is true, otherwise crash and print msg
    /// </summary>
    internal static void Assert(bool cond, string msg) {
#if DEBUG
        if (cond) return;

        GD.PrintErr(msg);
        throw new ApplicationException($"Assert Failed: {msg}");
#endif
    }
}
