// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UILocalizationManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class UILocalizationManager : MonoBehaviour
{
  [Tooltip("The PlayerPrefs key to store the player's selected language code.")]
  [SerializeField]
  private string m_currentLanguagePlayerPrefsKey = "Language";
  [Tooltip("Overrides the global text table.")]
  [SerializeField]
  private TextTable m_textTable;
  private string m_currentLanguage = string.Empty;
  private static UILocalizationManager m_instance;

  public static UILocalizationManager instance
  {
    get
    {
      if ((Object) UILocalizationManager.m_instance == (Object) null)
      {
        UILocalizationManager.m_instance = Object.FindObjectOfType<UILocalizationManager>();
        if ((Object) UILocalizationManager.m_instance == (Object) null)
        {
          GlobalTextTable objectOfType = Object.FindObjectOfType<GlobalTextTable>();
          UILocalizationManager.m_instance = (Object) objectOfType != (Object) null ? objectOfType.gameObject.AddComponent<UILocalizationManager>() : new GameObject(nameof (UILocalizationManager)).AddComponent<UILocalizationManager>();
        }
      }
      return UILocalizationManager.m_instance;
    }
    set => UILocalizationManager.m_instance = value;
  }

  public TextTable textTable
  {
    get
    {
      return !((Object) UILocalizationManager.instance.m_textTable != (Object) null) ? GlobalTextTable.textTable : UILocalizationManager.instance.m_textTable;
    }
    set => UILocalizationManager.instance.m_textTable = value;
  }

  public string currentLanguage
  {
    get => UILocalizationManager.instance.m_currentLanguage;
    set
    {
      UILocalizationManager.instance.m_currentLanguage = value;
      UILocalizationManager.instance.UpdateUIs(value);
    }
  }

  public string currentLanguagePlayerPrefsKey
  {
    get => this.m_currentLanguagePlayerPrefsKey;
    set => this.m_currentLanguagePlayerPrefsKey = value;
  }

  private void Awake()
  {
    if ((Object) UILocalizationManager.m_instance == (Object) null)
      UILocalizationManager.m_instance = this;
    if (string.IsNullOrEmpty(this.currentLanguagePlayerPrefsKey) || !PlayerPrefs.HasKey(this.currentLanguagePlayerPrefsKey))
      return;
    this.m_currentLanguage = PlayerPrefs.GetString(this.currentLanguagePlayerPrefsKey);
  }

  private IEnumerator Start()
  {
    yield return (object) new WaitForEndOfFrame();
    this.UpdateUIs(this.currentLanguage);
  }

  public void UpdateUIs(string language)
  {
    this.m_currentLanguage = language;
    if (!string.IsNullOrEmpty(this.currentLanguagePlayerPrefsKey))
      PlayerPrefs.SetString(this.currentLanguagePlayerPrefsKey, language);
    foreach (LocalizeUI localizeUi in Object.FindObjectsOfType<LocalizeUI>())
      localizeUi.UpdateText();
  }
}
