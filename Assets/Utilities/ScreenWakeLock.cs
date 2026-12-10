using UnityEngine;

/// <summary>
/// Keeps the screen on (no dimming or auto-lock) while at least one owner holds the lock.
/// The GPS map and the AR scene hold it, since the player walks around looking at the phone.
/// The lock is counted, so it isn't dropped for a moment when switching between those scenes,
/// whatever order Unity enables the new scene's objects and disables the old ones.
/// </summary>
public static class ScreenWakeLock
{
    private static int holders;

    public static void Acquire()
    {
        holders++;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    public static void Release()
    {
        if (holders == 0)
            return;

        holders--;
        if (holders == 0)
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
    }

    // Makes every Play start unlocked, even with "Reload Domain" turned off.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        holders = 0;
    }
}
