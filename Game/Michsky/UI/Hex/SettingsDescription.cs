// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SettingsDescription
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (SettingsElement))]
public class SettingsDescription : MonoBehaviour
{
  [Header("Resources")]
  public SettingsDescriptionManager manager;
  public SettingsElement element;
  [Header("Content")]
  [SerializeField]
  private Sprite cover;
  [SerializeField]
  private string title = "Title";
  [SerializeField]
  [TextArea]
  private string description = "Description area.";
  [Header("Localization")]
  [SerializeField]
  private string titleKey;
  [SerializeField]
  private string descriptionKey;

  private void Start()
  {
    if ((Object) this.manager == (Object) null && Object.FindObjectsOfType(typeof (SettingsDescriptionManager)).Length != 0)
      this.manager = (SettingsDescriptionManager) Object.FindObjectsOfType(typeof (SettingsDescriptionManager))[0];
    else if ((Object) this.manager == (Object) null)
      Object.Destroy((Object) this);
    if ((Object) this.element == (Object) null)
      this.element = this.gameObject.GetComponent<SettingsElement>();
    this.element.onHover.AddListener((UnityAction) (() => this.UpdateManager()));
    this.element.onLeave.AddListener((UnityAction) (() => this.SetManagerToDefault()));
  }

  public void UpdateManager()
  {
    if ((Object) this.manager == (Object) null)
      return;
    if ((Object) this.manager.localizedObject != (Object) null && this.manager.useLocalization && !string.IsNullOrEmpty(this.titleKey) && !string.IsNullOrEmpty(this.descriptionKey))
      this.manager.UpdateUI(this.manager.localizedObject.GetKeyOutput(this.titleKey), this.manager.localizedObject.GetKeyOutput(this.descriptionKey), this.cover);
    else
      this.manager.UpdateUI(this.title, this.description, this.cover);
  }

  public void SetManagerToDefault()
  {
    if ((Object) this.manager == (Object) null)
      return;
    this.manager.SetDefault();
  }
}
