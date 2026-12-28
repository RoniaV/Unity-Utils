using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Fills a TMP_Dropdown with the available languages and changes the language when an option is chosen.</summary>
[RequireComponent(typeof(TMP_Dropdown))]
public class LanguageDropdown : MonoBehaviour
{
    private TMP_Dropdown dropdown;


    void Awake()
    {
        dropdown = GetComponent<TMP_Dropdown>();
    }

    void OnEnable()
    {
        LocalizationManager.LanguageChanged += Refresh;
        dropdown.onValueChanged.AddListener(OnValueChanged);

        Refresh();
    }

    void OnDisable()
    {
        LocalizationManager.LanguageChanged -= Refresh;
        dropdown.onValueChanged.RemoveListener(OnValueChanged);
    }

    private void Refresh()
    {
        if (LocalizationManager.I == null)
            return;

        dropdown.ClearOptions();
        dropdown.AddOptions(new List<string>(LocalizationManager.I.Languages));
        dropdown.SetValueWithoutNotify(LocalizationManager.I.CurrentLanguageIndex);
    }

    private void OnValueChanged(int languageIndex)
    {
        LocalizationManager.I.SetLanguage(languageIndex);
    }
}
