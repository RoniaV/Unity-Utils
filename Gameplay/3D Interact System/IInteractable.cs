/// <summary>Implemented by anything an Interactor3D can look at and interact with.</summary>
public interface IInteractable
{
    void Interact(Interactor3D interactor);

    /// <summary>Called when an interactor starts focusing this object.</summary>
    void FocusEnter();

    /// <summary>Called when an interactor stops focusing this object.</summary>
    void FocusExit();
}
