using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LocalizationController : MonoBehaviour
{
    // to strigs that had armazinate in the code to dinamic texts like a SO tha armzen the dialogue's array
    // para strings que estão armazenadas no código para textos dinâmicos, como um ScriptableObject que armazena o array de diálogos
    [SerializeField] private LocalizedString _playerAnyObject;
    public void SelectLanguage(string languageCode)
    {
        var locate = LocalizationSettings.AvailableLocales.GetLocale(languageCode);
        LocalizationSettings.SelectedLocale = locate;
    }
}