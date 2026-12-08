namespace TetrisSquared.UI;

public sealed class Actions
{
    public event Action<bool>? Left;
    public event Action<bool>? Right;
    public event Action<bool>? Down;
    public event Action? RotateRight;
    public event Action? RotateLeft;
    public event Action? Drop;
    public event Action? PlaceHere;
    public event Action? Hold;
    public event Action? Pause;
    public event Action? Quit;
    public event Action? Save;

    public void TriggerLeft(bool fineMovement = false) => Left?.Invoke(fineMovement);
    public void TriggerRight(bool fineMovement = false) => Right?.Invoke(fineMovement);
    public void TriggerDown(bool fineMovement = false) => Down?.Invoke(fineMovement);
    public void TriggerRotateRight() => RotateRight?.Invoke();
    public void TriggerRotateLeft() => RotateLeft?.Invoke();
    public void TriggerDrop() => Drop?.Invoke();
    public void TriggerHold() => Hold?.Invoke();
    public void TriggerPause() => Pause?.Invoke();
    public void TriggerQuit() => Quit?.Invoke();
    public void TriggerSave() => Save?.Invoke();
    public void TriggerPlaceHere() => PlaceHere?.Invoke();
}
