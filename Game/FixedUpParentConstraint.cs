// Decompiled with JetBrains decompiler
// Type: FixedUpParentConstraint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class FixedUpParentConstraint : MonoBehaviour
{
  public Transform source;
  public Vector3 positionOffset;
  public Vector3 rotationOffset;

  public void SetSource(Transform source) => this.source = source;

  public void SetSources(List<ConstraintSource> sources) => this.source = this.source;

  public void SetTranslationOffset(int index, Vector3 offset) => this.positionOffset = offset;

  public void SetRotationOffset(int index, Vector3 offset) => this.rotationOffset = offset;

  public void FixedUpdate()
  {
    if ((Object) this.source == (Object) null)
      return;
    this.transform.position = this.source.position + this.positionOffset;
    this.transform.rotation = this.source.rotation * Quaternion.Euler(this.rotationOffset);
  }
}
