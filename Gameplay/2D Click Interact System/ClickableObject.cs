using UnityEngine;
using UnityEngine.Events;

/// <summary>Object that raises a UnityEvent when clicked. Override Click to add custom behaviour.</summary>
public class ClickableObject : MonoBehaviour, IClickable
{
    [SerializeField] UnityEvent onClick;


    public virtual void Click()
    {
        onClick.Invoke();
    }
}
