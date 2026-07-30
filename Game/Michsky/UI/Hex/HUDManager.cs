// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HUDManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

public class HUDManager : MonoBehaviour
{
  public GameObject HUDPanel;
  private CanvasGroup cg;
  [Range(1f, 20f)]
  public float fadeSpeed = 8f;
  public HUDManager.DefaultBehaviour defaultBehaviour;
  public UnityEvent onSetVisible;
  public UnityEvent onSetInvisible;
  private bool isOn;

  private void Awake()
  {
    if ((Object) this.HUDPanel == (Object) null)
      return;
    this.cg = this.HUDPanel.AddComponent<CanvasGroup>();
    if (this.defaultBehaviour == HUDManager.DefaultBehaviour.Visible)
    {
      this.cg.alpha = 1f;
      this.isOn = true;
      this.onSetVisible.Invoke();
    }
    else
    {
      if (this.defaultBehaviour != HUDManager.DefaultBehaviour.Invisible)
        return;
      this.cg.alpha = 0.0f;
      this.isOn = false;
      this.onSetInvisible.Invoke();
    }
  }

  public void SetVisible()
  {
    if (this.isOn)
      this.SetVisible(false);
    else
      this.SetVisible(true);
  }

  public void SetVisible(bool value)
  {
    if ((Object) this.HUDPanel == (Object) null)
      return;
    if (value)
    {
      this.isOn = true;
      this.onSetVisible.Invoke();
      this.StopCoroutine("DoFadeIn");
      this.StopCoroutine("DoFadeOut");
      this.StartCoroutine("DoFadeIn");
    }
    else
    {
      this.isOn = false;
      this.onSetInvisible.Invoke();
      this.StopCoroutine("DoFadeIn");
      this.StopCoroutine("DoFadeOut");
      this.StartCoroutine("DoFadeOut");
    }
  }

  private IEnumerator DoFadeIn()
  {
    while ((double) this.cg.alpha < 0.99000000953674316)
    {
      this.cg.alpha += Time.unscaledDeltaTime * this.fadeSpeed;
      yield return (object) null;
    }
    this.cg.alpha = 1f;
  }

  private IEnumerator DoFadeOut()
  {
    while ((double) this.cg.alpha > 0.0099999997764825821)
    {
      this.cg.alpha -= Time.unscaledDeltaTime * this.fadeSpeed;
      yield return (object) null;
    }
    this.cg.alpha = 0.0f;
  }

  public enum DefaultBehaviour
  {
    Visible,
    Invisible,
  }
}
