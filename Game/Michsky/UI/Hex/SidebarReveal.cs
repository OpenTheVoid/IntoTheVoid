// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SidebarReveal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Animator))]
[RequireComponent(typeof (CanvasGroup))]
public class SidebarReveal : MonoBehaviour
{
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private SidebarReveal.UpdateMode updateMode;
  [SerializeField]
  private SidebarReveal.BarDirection barDirection;
  private float cachedStateLength = 0.4f;

  private void Awake()
  {
    if ((Object) this.animator == (Object) null)
      this.GetComponent<Animator>();
    if ((Object) this.canvasGroup == (Object) null)
      this.GetComponent<CanvasGroup>();
    this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.animator, "Sidebar_TopShow") + 0.02f;
  }

  private void OnEnable() => this.Show();

  public void Show()
  {
    this.animator.enabled = true;
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
    if (this.barDirection == SidebarReveal.BarDirection.Top)
      this.animator.Play("Top Show");
    else if (this.barDirection == SidebarReveal.BarDirection.Bottom)
      this.animator.Play("Bottom Show");
    else if (this.barDirection == SidebarReveal.BarDirection.Left)
    {
      this.animator.Play("Left Show");
    }
    else
    {
      if (this.barDirection != SidebarReveal.BarDirection.Right)
        return;
      this.animator.Play("Right Show");
    }
  }

  public void Hide()
  {
    this.animator.enabled = true;
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
    if (this.barDirection == SidebarReveal.BarDirection.Top)
      this.animator.Play("Top Hide");
    else if (this.barDirection == SidebarReveal.BarDirection.Bottom)
      this.animator.Play("Bottom Hide");
    else if (this.barDirection == SidebarReveal.BarDirection.Left)
    {
      this.animator.Play("Left Hide");
    }
    else
    {
      if (this.barDirection != SidebarReveal.BarDirection.Right)
        return;
      this.animator.Play("Right Hide");
    }
  }

  private IEnumerator DisableAnimator()
  {
    if (this.updateMode == SidebarReveal.UpdateMode.DeltaTime)
      yield return (object) new WaitForSeconds(this.cachedStateLength);
    else
      yield return (object) new WaitForSecondsRealtime(this.cachedStateLength);
    this.animator.enabled = false;
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }

  public enum BarDirection
  {
    Top,
    Bottom,
    Left,
    Right,
  }
}
