using TMPro;
using UnityEngine;

/// <summary>Shows the text of a localization key in a TextMeshPro text and updates it when the language changes.</summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;

    private TMP_Text text;


    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        LocalizationManager.LanguageChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        LocalizationManager.LanguageChanged -= Refresh;
    }

    public void SetKey(string newKey)
    {
        key = newKey;
        Refresh();
    }

    private void Refresh()
    {
        // The manager raises LanguageChanged when it loads, so this runs again if it was not ready yet
        if (LocalizationManager.I == null)
            return;

        text.text = LocalizationManager.I.GetText(key);
    }
}
