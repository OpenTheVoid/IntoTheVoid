// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlBoolToAnimatorTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlBoolToAnimatorTrigger : EditorControlTo<bool>
{
  public string name;
  private Animator animator;
  private int hash;

  public override void Init(Transform child)
  {
    if ((Object) child == (Object) null)
      return;
    this.animator = child.gameObject.GetComponent<Animator>();
    this.hash = Animator.StringToHash(this.name);
  }

  public override void UnInit()
  {
    this.animator = (Animator) null;
    this.hash = 0;
  }

  public override void Invoke(bool value)
  {
    if ((Object) this.animator == (Object) null || !value)
      return;
    this.animator.SetTrigger(this.hash);
  }
}
