using UnityEngine;

public static class InputBlocker
{
    public static bool IsBlocking {get; private set; }

    public static void SetBlocking(bool blocking)
    {
        IsBlocking = blocking;
        Debug.Log("Input blocker is " + (blocking ? "active" : "inactive"));
    } 
}