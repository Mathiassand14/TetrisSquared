namespace TetrisSquared.UI;

public sealed class Actions
{
    public bool FineMovement { get; set; }

    public event Action? Left;
    public event Action? Right;
    public event Action? Down;
    public event Action? RotateRight;
    public event Action? RotateLeft;
    public event Action? Drop;
    public event Action? PlaceHere;
    public event Action? Hold;
    public event Action? Pause;
    public event Action? Quit;
    public event Action? Save;
    
    public void TriggerLeft() => Left?.Invoke();
    public void TriggerRight() => Right?.Invoke();
    public void TriggerDown() => Down?.Invoke();
    public void TriggerRotateRight() => RotateRight?.Invoke();
    public void TriggerRotateLeft() => RotateLeft?.Invoke();
    public void TriggerDrop() => Drop?.Invoke();
    public void TriggerHold() => Hold?.Invoke();
    public void TriggerPause() => Pause?.Invoke();
    public void TriggerQuit() => Quit?.Invoke();
    public void TriggerSave() => Save?.Invoke();
    public void TriggerPlaceHere() => PlaceHere?.Invoke();
}
