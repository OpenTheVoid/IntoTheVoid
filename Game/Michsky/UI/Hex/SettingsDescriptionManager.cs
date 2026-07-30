// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SettingsDescriptionManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class SettingsDescriptionManager : MonoBehaviour
{
  [Header("Default Content")]
  [SerializeField]
  private Sprite cover;
  [SerializeField]
  private string title = "Settings";
  [SerializeField]
  [TextArea]
  private string description = "Description area.";
  [Header("Localization")]
  public string tableID = "UI";
  [SerializeField]
  private string titleKey;
  [SerializeField]
  private string descriptionKey;
  [Header("Resources")]
  [SerializeField]
  private Image coverImage;
  [SerializeField]
  private TextMeshProUGUI titleObject;
  [SerializeField]
  private TextMeshProUGUI descriptionObject;
  [Header("Settings")]
  public bool useLocalization = true;
  [HideInInspector]
  public LocalizedObject localizedObject;

  private void Awake()
  {
    if (!this.useLocalization || string.IsNullOrEmpty(this.titleKey) || string.IsNullOrEmpty(this.descriptionKey))
      return;
    this.CheckForLocalization();
  }

  private void OnEnable() => this.SetDefault();

  private void CheckForLocalization()
  {
    this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
    if ((Object) this.localizedObject == (Object) null)
    {
      this.localizedObject = this.gameObject.AddComponent<LocalizedObject>();
      this.localizedObject.objectType = LocalizedObject.ObjectType.ComponentDriven;
      this.localizedObject.updateMode = LocalizedObject.UpdateMode.OnDemand;
      this.localizedObject.InitializeItem();
      LocalizationSettings localizationSettings = LocalizationManager.instance.UIManagerAsset.localizationSettings;
      foreach (LocalizationSettings.Table table in localizationSettings.tables)
      {
        if (this.tableID == table.tableID)
        {
          this.localizedObject.tableIndex = localizationSettings.tables.IndexOf(table);
          break;
        }
      }
    }
    if (this.localizedObject.tableIndex != -1 && !((Object) LocalizationManager.instance == (Object) null) && LocalizationManager.instance.UIManagerAsset.enableLocalization)
      return;
    this.localizedObject = (LocalizedObject) null;
    this.useLocalization = false;
  }

  public void UpdateUI(string newTitle, string newDescription, Sprite newCover)
  {
    this.coverImage.sprite = !((Object) newCover != (Object) null) ? this.cover : newCover;
    this.titleObject.text = newTitle;
    this.descriptionObject.text = newDescription;
  }

  public void SetDefault()
  {
    if ((Object) this.localizedObject == (Object) null)
    {
      this.titleObject.text = this.title;
      this.descriptionObject.text = this.description;
    }
    else
    {
      this.titleObject.text = this.localizedObject.GetKeyOutput(this.titleKey);
      this.descriptionObject.text = this.localizedObject.GetKeyOutput(this.descriptionKey);
    }
    this.coverImage.sprite = this.cover;
  }
}
