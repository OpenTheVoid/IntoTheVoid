// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CreditsMentionItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class CreditsMentionItem : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Image iconImage;
  [SerializeField]
  private TextMeshProUGUI descriptionText;
  public VerticalLayoutGroup listLayout;
  [HideInInspector]
  public CreditsPreset preset;
  [HideInInspector]
  public LocalizedObject localizedObject;

  private void OnEnable()
  {
    if (!((Object) this.localizedObject != (Object) null) || string.IsNullOrEmpty(this.localizedObject.localizationKey))
      return;
    this.SetDescription(this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey));
  }

  public void UpdateLayout(int paddingValue, int spacingValue)
  {
    this.listLayout.padding.top = paddingValue / 2;
    this.listLayout.padding.bottom = paddingValue / 2;
    this.listLayout.spacing = (float) spacingValue;
  }

  public void SetIcon(Sprite icon)
  {
    if ((Object) icon == (Object) null)
      this.iconImage.gameObject.SetActive(false);
    else
      this.iconImage.sprite = icon;
  }

  public void SetDescription(string text)
  {
    if (string.IsNullOrEmpty(text))
      this.descriptionText.gameObject.SetActive(false);
    else
      this.descriptionText.text = text;
  }

  public void CheckForLocalization(string key)
  {
    this.localizedObject = this.descriptionText.GetComponent<LocalizedObject>();
    if ((Object) this.localizedObject == (Object) null || (Object) LocalizationManager.instance != (Object) null && !LocalizationManager.instance.UIManagerAsset.enableLocalization)
    {
      this.localizedObject = (LocalizedObject) null;
    }
    else
    {
      if (string.IsNullOrEmpty(key))
        return;
      this.localizedObject.localizationKey = key;
      this.SetDescription(this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey));
    }
  }
}
