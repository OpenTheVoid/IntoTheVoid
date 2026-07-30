// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.TouchControlAnimatorBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[ExecuteInEditMode]
public abstract class TouchControlAnimatorBase : ComponentBase
{
  public bool autoConnectToSource;
  public TouchControl sourceControl;
  protected System.Type sourceType;

  public TouchControlAnimatorBase(System.Type sourceType) => this.sourceType = sourceType;

  protected abstract void OnUpdateAnimator(bool skipAnim);

  public void UpdateAnimator(bool skipAnim)
  {
    if ((UnityEngine.Object) this.sourceControl == (UnityEngine.Object) null)
      return;
    this.OnUpdateAnimator(skipAnim);
  }

  public void SetSourceControl(TouchControl c)
  {
    if ((UnityEngine.Object) this.sourceControl != (UnityEngine.Object) null)
      this.sourceControl.RemoveAnimator(this);
    if ((UnityEngine.Object) c != (UnityEngine.Object) null && !c.CanBeUsed(false))
      c = (TouchControl) null;
    this.sourceControl = c;
    if (!((UnityEngine.Object) this.sourceControl != (UnityEngine.Object) null))
      return;
    this.sourceControl.AddAnimator(this);
  }

  public System.Type GetSourceControlType() => this.sourceType;

  public TouchControl FindAutoSource() => (TouchControl) this.GetComponentInParent(this.sourceType);

  public void AutoConnectToSource()
  {
    TouchControl autoSource = this.FindAutoSource();
    if (!((UnityEngine.Object) autoSource != (UnityEngine.Object) null))
      return;
    this.SetSourceControl(autoSource);
  }

  public bool IsIllegallyAttachedToSource()
  {
    return (UnityEngine.Object) this.sourceControl != (UnityEngine.Object) null && (UnityEngine.Object) this.sourceControl.gameObject == (UnityEngine.Object) this.gameObject;
  }

  public void InvalidateHierarchy()
  {
    if (!this.autoConnectToSource || !((UnityEngine.Object) this.sourceControl == (UnityEngine.Object) null))
      return;
    this.SetSourceControl(this.FindAutoSource());
  }

  protected override void OnInitComponent()
  {
    if (!this.autoConnectToSource && !((UnityEngine.Object) this.sourceControl == (UnityEngine.Object) null))
      return;
    this.SetSourceControl(this.FindAutoSource());
  }

  protected override void OnDestroyComponent()
  {
  }

  protected override void OnEnableComponent()
  {
  }

  protected override void OnDisableComponent()
  {
  }
}
