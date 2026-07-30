// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFloatToScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFloatToScale : EditorControlTo<float>
{
  public Vector3 scale = Vector3.one;
  private Transform m_Child;

  public override void Init(Transform child)
  {
    if ((Object) child == (Object) null)
      return;
    this.m_Child = child;
  }

  public override void UnInit() => this.m_Child = (Transform) null;

  public override void Invoke(float value)
  {
    if ((Object) this.m_Child == (Object) null)
      return;
    this.m_Child.localScale = this.scale + value * Vector3.one;
  }
}
