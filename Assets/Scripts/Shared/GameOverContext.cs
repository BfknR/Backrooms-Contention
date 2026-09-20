public static class GameOverContext
{
    public static Patient OffendingPatient;

    /// <summary>Ends the game because of this patient (wrong platform or timeout). Ignored if the game is already over.</summary>
    public static void Trigger(Patient offender)
    {
        if (GameStateManager.Instance.CurrentState == GameState.GameOver) return;

        OffendingPatient = offender;
        GameStateManager.Instance.SetState(GameState.GameOver);
    }
}
