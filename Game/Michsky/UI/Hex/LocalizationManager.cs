// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LocalizationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class LocalizationManager : MonoBehaviour
{
  public static LocalizationManager instance;
  public HorizontalSelector languageSelector;
  public bool setLanguageOnAwake = true;
  public bool updateItemsOnSet = true;
  public bool saveLanguageChanges = true;
  public static bool enableLogs = true;
  public string currentLanguage;
  public LocalizationLanguage currentLanguageAsset;
  public List<LocalizedObject> localizedItems = new List<LocalizedObject>();

  public UIManager UIManagerAsset => MonoSingleton<HexUIManager>.Instance.customUIManager;

  private void Awake()
  {
    LocalizationManager.instance = this;
    if ((Object) this.UIManagerAsset == (Object) null || !this.UIManagerAsset.enableLocalization)
      return;
    if (this.setLanguageOnAwake)
      this.InitializeLanguage();
    if (!((Object) this.languageSelector != (Object) null))
      return;
    this.languageSelector.items.Clear();
    for (int index = 0; index < this.UIManagerAsset.localizationSettings.languages.Count; ++index)
    {
      this.languageSelector.CreateNewItem(this.UIManagerAsset.localizationSettings.languages[index].localizedName);
      string tempID = this.UIManagerAsset.localizationSettings.languages[index].languageID;
      this.languageSelector.items[index].onItemSelect.AddListener((UnityAction) (() => this.SetLanguage(tempID)));
      if ((Object) this.UIManagerAsset.localizationSettings.languages[index].localizationLanguage == (Object) this.currentLanguageAsset)
      {
        this.languageSelector.index = index;
        this.languageSelector.defaultIndex = index;
      }
    }
    this.languageSelector.UpdateUI();
  }

  public void InitializeLanguage()
  {
    this.currentLanguage = !PlayerPrefs.HasKey(UIManager.localizationSaveKey) ? this.UIManagerAsset.localizationSettings.defaultLanguageID : PlayerPrefs.GetString(UIManager.localizationSaveKey);
    this.SetLanguage(this.currentLanguage);
  }

  public void SetLanguageByIndex(int index)
  {
    this.SetLanguage(this.UIManagerAsset.localizationSettings.languages[index].languageID);
  }

  public void SetLanguage(string langID)
  {
    if ((Object) this.UIManagerAsset == (Object) null || !this.UIManagerAsset.enableLocalization)
    {
      UIManager.isLocalizationEnabled = false;
    }
    else
    {
      this.currentLanguageAsset = (LocalizationLanguage) null;
      for (int index = 0; index < this.UIManagerAsset.localizationSettings.languages.Count; ++index)
      {
        if (this.UIManagerAsset.localizationSettings.languages[index].languageID == langID)
        {
          this.currentLanguageAsset = this.UIManagerAsset.localizationSettings.languages[index].localizationLanguage;
          break;
        }
        if ($"{this.UIManagerAsset.localizationSettings.languages[index].languageName} ({this.UIManagerAsset.localizationSettings.languages[index].languageID})" == langID)
        {
          this.currentLanguageAsset = this.UIManagerAsset.localizationSettings.languages[index].localizationLanguage;
          break;
        }
        if (this.UIManagerAsset.localizationSettings.languages[index].languageName == langID + ")")
        {
          this.currentLanguageAsset = this.UIManagerAsset.localizationSettings.languages[index].localizationLanguage;
          break;
        }
      }
      if ((Object) this.currentLanguageAsset == (Object) null)
      {
        Debug.Log((object) $"<b>[Localization Manager]</b> No language named <b>{langID}</b> found.", (Object) this);
      }
      else
      {
        this.currentLanguage = $"{this.currentLanguageAsset.languageName} ({this.currentLanguageAsset.languageID})";
        if (this.updateItemsOnSet)
        {
          for (int index = 0; index < this.localizedItems.Count; ++index)
          {
            if ((Object) this.localizedItems[index] == (Object) null)
              this.localizedItems.RemoveAt(index);
            else if (this.localizedItems[index].gameObject.activeInHierarchy && this.localizedItems[index].updateMode != LocalizedObject.UpdateMode.OnDemand)
              this.localizedItems[index].UpdateItem();
          }
        }
        if (this.saveLanguageChanges)
          PlayerPrefs.SetString(UIManager.localizationSaveKey, this.currentLanguageAsset.languageID);
        this.UIManagerAsset.currentLanguage = this.currentLanguageAsset;
        UIManager.isLocalizationEnabled = true;
      }
    }
  }

  public static void SetLanguageWithoutNotify(string langID)
  {
    PlayerPrefs.SetString(UIManager.localizationSaveKey, langID);
  }
}
