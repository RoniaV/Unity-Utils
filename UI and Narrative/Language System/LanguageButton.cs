using UnityEngine;
using UnityEngine.UI;

/// <summary>Button that sets a language. It is not interactable while that language is the current one.</summary>
[RequireComponent(typeof(Button))]
public class LanguageButton : MonoBehaviour
{
    [Tooltip("Name of the language, as written in the header of the CSV.")]
    [SerializeField] string languageName;

    private Button button;


    void Awake()
    {
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        LocalizationManager.LanguageChanged += Refresh;
        button.onClick.AddListener(OnClick);

        Refresh();
    }

    void OnDisable()
    {
        LocalizationManager.LanguageChanged -= Refresh;
        button.onClick.RemoveListener(OnClick);
    }

    private void Refresh()
    {
        if (LocalizationManager.I == null)
            return;

        button.interactable = !string.Equals(LocalizationManager.I.CurrentLanguage, languageName, System.StringComparison.OrdinalIgnoreCase);
    }

    private void OnClick()
    {
        LocalizationManager.I.SetLanguage(languageName);
    }
}
