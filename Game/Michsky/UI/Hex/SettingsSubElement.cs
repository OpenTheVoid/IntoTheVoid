// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SettingsSubElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
[RequireComponent(typeof (CanvasGroup))]
public class SettingsSubElement : MonoBehaviour
{
  [Header("Settings")]
  [SerializeField]
  [Range(0.0f, 1f)]
  private float disabledOpacity = 0.5f;
  [SerializeField]
  [Range(1f, 10f)]
  private float animSpeed = 4f;
  public SettingsSubElement.DefaultState defaultState = SettingsSubElement.DefaultState.Active;
  [Header("Resources")]
  [SerializeField]
  private CanvasGroup targetCG;

  private void Awake()
  {
    if (!((Object) this.targetCG == (Object) null))
      return;
    this.targetCG = this.GetComponent<CanvasGroup>();
  }

  private void OnEnable()
  {
    if (this.defaultState == SettingsSubElement.DefaultState.Active)
    {
      this.SetState(true);
    }
    else
    {
      if (this.defaultState != SettingsSubElement.DefaultState.Disabled)
        return;
      this.SetState(false);
    }
  }

  public void SetState(bool value)
  {
    if (value)
    {
      this.StartCoroutine("GroupIn");
      this.defaultState = SettingsSubElement.DefaultState.Active;
    }
    else
    {
      this.StartCoroutine("GroupOut");
      this.defaultState = SettingsSubElement.DefaultState.Disabled;
    }
  }

  private IEnumerator GroupIn()
  {
    SettingsSubElement settingsSubElement = this;
    settingsSubElement.StopCoroutine("GroupOut");
    settingsSubElement.targetCG.interactable = true;
    settingsSubElement.targetCG.blocksRaycasts = true;
    while ((double) settingsSubElement.targetCG.alpha < 0.99)
    {
      settingsSubElement.targetCG.alpha += Time.unscaledDeltaTime * settingsSubElement.animSpeed;
      yield return (object) null;
    }
    settingsSubElement.targetCG.alpha = 1f;
  }

  private IEnumerator GroupOut()
  {
    SettingsSubElement settingsSubElement = this;
    settingsSubElement.StopCoroutine("GroupIn");
    settingsSubElement.targetCG.interactable = false;
    settingsSubElement.targetCG.blocksRaycasts = false;
    while ((double) settingsSubElement.targetCG.alpha > (double) settingsSubElement.disabledOpacity)
    {
      settingsSubElement.targetCG.alpha -= Time.unscaledDeltaTime * settingsSubElement.animSpeed;
      yield return (object) null;
    }
    settingsSubElement.targetCG.alpha = settingsSubElement.disabledOpacity;
  }

  public enum DefaultState
  {
    None,
    Active,
    Disabled,
  }
}
