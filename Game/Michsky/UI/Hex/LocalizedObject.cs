// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.LocalizedObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
[AddComponentMenu("Hex UI/Localization/Localized Object")]
public class LocalizedObject : MonoBehaviour
{
  public LocalizationSettings localizationSettings;
  public TextMeshProUGUI textObj;
  public AudioSource audioObj;
  public Image imageObj;
  public int tableIndex = -1;
  public string localizationKey;
  public LocalizedObject.ObjectType objectType;
  public LocalizedObject.UpdateMode updateMode;
  public bool rebuildLayoutOnUpdate;
  public LocalizedObject.LanguageChangedEvent onLanguageChanged = new LocalizedObject.LanguageChangedEvent();
  public bool isInitialized;

  private void Awake()
  {
    if ((UnityEngine.Object) LocalizationManager.instance != (UnityEngine.Object) null && !LocalizationManager.instance.UIManagerAsset.enableLocalization)
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
    else
      this.InitializeItem();
  }

  private void OnEnable()
  {
    if ((UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
    }
    else
    {
      if (!this.isInitialized || (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null || this.updateMode != LocalizedObject.UpdateMode.OnEnable)
        return;
      this.UpdateItem();
    }
  }

  public void InitializeItem()
  {
    if (this.isInitialized)
      return;
    if ((UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null)
    {
      UIManager uiManager = (UIManager) UnityEngine.Resources.FindObjectsOfTypeAll(typeof (UIManager))[0];
      if ((UnityEngine.Object) uiManager == (UnityEngine.Object) null || !uiManager.enableLocalization)
        return;
      new GameObject("Localization Manager [Auto Generated]").AddComponent<LocalizationManager>();
    }
    if ((UnityEngine.Object) LocalizationManager.instance != (UnityEngine.Object) null && !LocalizationManager.instance.UIManagerAsset.enableLocalization)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this);
    }
    else
    {
      if ((UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) LocalizationManager.instance.UIManagerAsset == (UnityEngine.Object) null || !LocalizationManager.instance.UIManagerAsset.enableLocalization)
        return;
      if (this.objectType == LocalizedObject.ObjectType.TextMeshPro && (UnityEngine.Object) this.textObj == (UnityEngine.Object) null)
        this.textObj = this.gameObject.GetComponent<TextMeshProUGUI>();
      else if (this.objectType == LocalizedObject.ObjectType.Audio && (UnityEngine.Object) this.audioObj == (UnityEngine.Object) null)
        this.audioObj = this.gameObject.GetComponent<AudioSource>();
      else if (this.objectType == LocalizedObject.ObjectType.Image && (UnityEngine.Object) this.imageObj == (UnityEngine.Object) null)
        this.imageObj = this.gameObject.GetComponent<Image>();
      LocalizationManager.instance.localizedItems.Add(this);
      this.isInitialized = true;
    }
  }

  public void ReInitializeItem()
  {
    this.isInitialized = false;
    this.InitializeItem();
  }

  public void UpdateItem()
  {
    if (!this.isInitialized || (UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null || LocalizationManager.instance.currentLanguageAsset.tableList.Count == 0)
      return;
    if (this.objectType == LocalizedObject.ObjectType.TextMeshPro && (UnityEngine.Object) this.textObj != (UnityEngine.Object) null)
    {
      for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
      {
        if (this.localizationKey == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
        {
          if (string.IsNullOrEmpty(LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value))
          {
            if (LocalizationManager.enableLogs)
            {
              Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{this.localizationKey}' could not be found or the output value is empty for {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
              break;
            }
            break;
          }
          this.textObj.text = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value;
          this.onLanguageChanged.Invoke(LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value);
          break;
        }
      }
    }
    else if (this.objectType == LocalizedObject.ObjectType.Audio && (UnityEngine.Object) this.audioObj != (UnityEngine.Object) null)
    {
      for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
      {
        if (this.localizationKey == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
        {
          if ((UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].audioValue == (UnityEngine.Object) null)
          {
            if (LocalizationManager.enableLogs)
            {
              Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{this.localizationKey}' could not be found or the output value is empty for {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
              break;
            }
            break;
          }
          this.audioObj.clip = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].audioValue;
          break;
        }
      }
    }
    else if (this.objectType == LocalizedObject.ObjectType.Image && (UnityEngine.Object) this.imageObj != (UnityEngine.Object) null)
    {
      for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
      {
        if (this.localizationKey == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
        {
          if ((UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].spriteValue == (UnityEngine.Object) null)
          {
            if (LocalizationManager.enableLogs)
            {
              Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{this.localizationKey}' could not be found or the output value is empty for {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
              break;
            }
            break;
          }
          this.imageObj.sprite = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].spriteValue;
          break;
        }
      }
    }
    else if (this.objectType == LocalizedObject.ObjectType.Custom || this.objectType == LocalizedObject.ObjectType.ComponentDriven)
    {
      for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
      {
        if (this.localizationKey == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
        {
          if (!string.IsNullOrEmpty(LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value))
          {
            this.onLanguageChanged.Invoke(LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value);
            break;
          }
          break;
        }
      }
    }
    if (!this.rebuildLayoutOnUpdate || !this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine("RebuildLayout");
  }

  public bool CheckLocalizationStatus()
  {
    if (!this.isInitialized)
      this.InitializeItem();
    return !((UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null) && !((UnityEngine.Object) LocalizationManager.instance.UIManagerAsset == (UnityEngine.Object) null) && LocalizationManager.instance.UIManagerAsset.enableLocalization;
  }

  public string GetKeyOutput(string key)
  {
    string keyOutput = (string) null;
    bool flag = false;
    if ((UnityEngine.Object) LocalizationManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null)
      LocalizationManager.instance.InitializeLanguage();
    if (!this.isInitialized || (UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null || LocalizationManager.instance.currentLanguageAsset.tableList.Count == 0)
      return LocalizationSettings.notInitializedText;
    for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
    {
      if (key == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
      {
        keyOutput = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].value;
        flag = true;
        break;
      }
    }
    if (flag && string.IsNullOrEmpty(keyOutput))
    {
      if (LocalizationManager.enableLogs)
        Debug.Log((object) $"<b>[Localized Object]</b> The output value for '{key}' is empty in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
      return $"EMPTY_KEY_IN_{LocalizationManager.instance.currentLanguageAsset.languageID}: {key}";
    }
    if (flag)
      return keyOutput;
    if (LocalizationManager.enableLogs)
      Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{key}' could not be found in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
    return $"MISSING_KEY_IN_{LocalizationManager.instance.currentLanguageAsset.languageID}: {key}";
  }

  public AudioClip GetKeyOutputAudio(string key)
  {
    AudioClip keyOutputAudio = (AudioClip) null;
    bool flag = false;
    if ((UnityEngine.Object) LocalizationManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null)
      LocalizationManager.instance.InitializeLanguage();
    if (!this.isInitialized || (UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null || LocalizationManager.instance.currentLanguageAsset.tableList.Count == 0)
      return (AudioClip) null;
    for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
    {
      if (key == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
      {
        keyOutputAudio = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].audioValue;
        flag = true;
        break;
      }
    }
    if (flag && (UnityEngine.Object) keyOutputAudio == (UnityEngine.Object) null)
    {
      if (LocalizationManager.enableLogs)
        Debug.Log((object) $"<b>[Localized Object]</b> The output value for '{key}' is empty in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
      return (AudioClip) null;
    }
    if (flag)
      return keyOutputAudio;
    if (LocalizationManager.enableLogs)
      Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{key}' could not be found in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
    return (AudioClip) null;
  }

  public Sprite GetKeyOutputSprite(string key)
  {
    Sprite keyOutputSprite = (Sprite) null;
    bool flag = false;
    if ((UnityEngine.Object) LocalizationManager.instance != (UnityEngine.Object) null && (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null)
      LocalizationManager.instance.InitializeLanguage();
    if (!this.isInitialized || (UnityEngine.Object) LocalizationManager.instance == (UnityEngine.Object) null || (UnityEngine.Object) LocalizationManager.instance.currentLanguageAsset == (UnityEngine.Object) null || LocalizationManager.instance.currentLanguageAsset.tableList.Count == 0)
      return (Sprite) null;
    for (int index = 0; index < LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent.Count; ++index)
    {
      if (key == LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].key)
      {
        keyOutputSprite = LocalizationManager.instance.currentLanguageAsset.tableList[this.tableIndex].tableContent[index].spriteValue;
        flag = true;
        break;
      }
    }
    if (flag && (UnityEngine.Object) keyOutputSprite == (UnityEngine.Object) null)
    {
      if (LocalizationManager.enableLogs)
        Debug.Log((object) $"<b>[Localized Object]</b> The output value for '{key}' is empty in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
      return (Sprite) null;
    }
    if (flag)
      return keyOutputSprite;
    if (LocalizationManager.enableLogs)
      Debug.Log((object) $"<b>[Localized Object]</b> The specified key '{key}' could not be found in {LocalizationManager.instance.currentLanguageAsset.languageName}.", (UnityEngine.Object) this);
    return (Sprite) null;
  }

  public static string GetKeyOutput(string tableID, string tableKey)
  {
    UIManager uiManager = (UIManager) UnityEngine.Resources.FindObjectsOfTypeAll(typeof (UIManager))[0];
    if ((UnityEngine.Object) uiManager == (UnityEngine.Object) null || !uiManager.enableLocalization)
      return (string) null;
    int index1 = -1;
    string keyOutput = (string) null;
    for (int index2 = 0; index2 < uiManager.currentLanguage.tableList.Count; ++index2)
    {
      if (uiManager.currentLanguage.tableList[index2].table.tableID == tableID)
      {
        index1 = index2;
        break;
      }
    }
    if (index1 == -1)
      return (string) null;
    for (int index3 = 0; index3 < uiManager.currentLanguage.tableList[index1].tableContent.Count; ++index3)
    {
      if (uiManager.currentLanguage.tableList[index1].tableContent[index3].key == tableKey)
      {
        keyOutput = uiManager.currentLanguage.tableList[index1].tableContent[index3].value;
        break;
      }
    }
    return keyOutput;
  }

  public static AudioClip GetKeyOutputAudio(string tableID, string tableKey)
  {
    UIManager uiManager = (UIManager) UnityEngine.Resources.FindObjectsOfTypeAll(typeof (UIManager))[0];
    if ((UnityEngine.Object) uiManager == (UnityEngine.Object) null || !uiManager.enableLocalization)
      return (AudioClip) null;
    int index1 = -1;
    AudioClip keyOutputAudio = (AudioClip) null;
    for (int index2 = 0; index2 < uiManager.currentLanguage.tableList.Count; ++index2)
    {
      if (uiManager.currentLanguage.tableList[index2].table.tableID == tableID)
      {
        index1 = index2;
        break;
      }
    }
    if (index1 == -1)
      return (AudioClip) null;
    for (int index3 = 0; index3 < uiManager.currentLanguage.tableList[index1].tableContent.Count; ++index3)
    {
      if (uiManager.currentLanguage.tableList[index1].tableContent[index3].key == tableKey)
      {
        keyOutputAudio = uiManager.currentLanguage.tableList[index1].tableContent[index3].audioValue;
        break;
      }
    }
    return keyOutputAudio;
  }

  public static Sprite GetKeyOutputSprite(string tableID, string tableKey)
  {
    UIManager uiManager = (UIManager) UnityEngine.Resources.FindObjectsOfTypeAll(typeof (UIManager))[0];
    if ((UnityEngine.Object) uiManager == (UnityEngine.Object) null || !uiManager.enableLocalization)
      return (Sprite) null;
    int index1 = -1;
    Sprite keyOutputSprite = (Sprite) null;
    for (int index2 = 0; index2 < uiManager.currentLanguage.tableList.Count; ++index2)
    {
      if (uiManager.currentLanguage.tableList[index2].table.tableID == tableID)
      {
        index1 = index2;
        break;
      }
    }
    if (index1 == -1)
      return (Sprite) null;
    for (int index3 = 0; index3 < uiManager.currentLanguage.tableList[index1].tableContent.Count; ++index3)
    {
      if (uiManager.currentLanguage.tableList[index1].tableContent[index3].key == tableKey)
      {
        keyOutputSprite = uiManager.currentLanguage.tableList[index1].tableContent[index3].spriteValue;
        break;
      }
    }
    return keyOutputSprite;
  }

  private IEnumerator RebuildLayout()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    LocalizedObject localizedObject = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      LayoutRebuilder.ForceRebuildLayoutImmediate(localizedObject.GetComponent<RectTransform>());
      LayoutRebuilder.ForceRebuildLayoutImmediate(localizedObject.transform.parent.GetComponent<RectTransform>());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSecondsRealtime(0.025f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  [Serializable]
  public class LanguageChangedEvent : UnityEvent<string>
  {
  }

  public enum UpdateMode
  {
    OnEnable,
    OnDemand,
  }

  public enum ObjectType
  {
    TextMeshPro,
    Custom,
    ComponentDriven,
    Audio,
    Image,
  }
}
