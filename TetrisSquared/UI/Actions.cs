
namespace TetrisSquared.UI;

public class Actions
{
    private readonly Lock mutex = new();
    public  event Action<bool>? Left;
    public  event Action<bool>? Right;
    public  event Action<bool>? Down;
    public  event Action? RotateRight;
    public  event Action? RotateLeft;
    public  event Action? Drop;
    public  event Action? PlaceHere;
    public  event Action? Hold;
    public  event Action? Pause;
    public  event Action? Quit;
    public  event Action? Save;
    public event Action? Load;
        public void TriggerLeft(bool fineMovement = false)
    {
        lock (mutex){
            Left?.Invoke(fineMovement);
        }
    }
    public void TriggerRight(bool fineMovement = false)
    {
        lock (mutex){
            Right?.Invoke(fineMovement);
        }
    }
    public void TriggerDown(bool fineMovement = false)
    {
        lock (mutex){
            Down?.Invoke(fineMovement);
        }
    }
    public void TriggerRotateRight()
    {
        lock (mutex){
            RotateRight?.Invoke();
        }
    }
    public void TriggerRotateLeft()
    {
        lock (mutex){
            RotateLeft?.Invoke();
        }
    }
    public void TriggerDrop()
    {
        lock (mutex){
            Drop?.Invoke();
        }
    }
    public void TriggerHold()
    {
        lock (mutex){
            Hold?.Invoke();
        }
    }
    public void TriggerPause()
    {
        lock (mutex){
            Pause?.Invoke();
        }
    }
    public void TriggerQuit()
    {
        lock (mutex){
            Quit?.Invoke();
        }
    }
    public void TriggerSave()
    {
        lock (mutex){
            Save?.Invoke();
        }
    }
    public void TriggerLoad()
    {
        lock (mutex){
            Load?.Invoke();
        }
    }
    public void TriggerPlaceHere()
    {
        lock (mutex){
            PlaceHere?.Invoke();
        }
    }
}
