// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CreditsSectionItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class CreditsSectionItem : MonoBehaviour
{
  [Header("Resources")]
  public HorizontalLayoutGroup headerLayout;
  public VerticalLayoutGroup listLayout;
  [SerializeField]
  private TextMeshProUGUI headerText;
  public GameObject namePreset;
  [HideInInspector]
  public CreditsPreset preset;
  [HideInInspector]
  public LocalizedObject localizedObject;

  private void OnEnable()
  {
    if (!((Object) this.localizedObject != (Object) null) || string.IsNullOrEmpty(this.localizedObject.localizationKey))
      return;
    this.SetHeader(this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey));
  }

  public void UpdateLayout()
  {
    this.headerLayout.spacing = (float) this.preset.headerSpacing;
    this.listLayout.spacing = (float) this.preset.nameListSpacing;
  }

  public void AddNameToList(string name)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.namePreset, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
    gameObject.transform.SetParent(this.listLayout.transform, false);
    gameObject.name = name;
    gameObject.GetComponent<TextMeshProUGUI>().text = name;
  }

  public void SetHeader(string text) => this.headerText.text = text;

  public void CheckForLocalization(string key)
  {
    this.localizedObject = this.headerText.GetComponent<LocalizedObject>();
    if ((Object) this.localizedObject == (Object) null || !this.localizedObject.CheckLocalizationStatus())
    {
      this.localizedObject = (LocalizedObject) null;
    }
    else
    {
      if (string.IsNullOrEmpty(key))
        return;
      this.localizedObject.localizationKey = key;
      this.SetHeader(this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey));
    }
  }
}
