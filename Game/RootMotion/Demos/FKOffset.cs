// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.FKOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class FKOffset : MonoBehaviour
{
  public FKOffset.Offset[] offsets;
  private Animator animator;

  private void Start() => this.animator = this.GetComponent<Animator>();

  private void LateUpdate()
  {
    foreach (FKOffset.Offset offset in this.offsets)
      offset.Apply(this.animator);
  }

  private void OnDrawGizmosSelected()
  {
    foreach (FKOffset.Offset offset in this.offsets)
      offset.name = offset.bone.ToString();
  }

  [Serializable]
  public class Offset
  {
    [HideInInspector]
    [SerializeField]
    public string name;
    public HumanBodyBones bone;
    public Vector3 rotationOffset;
    private Transform t;

    public void Apply(Animator animator)
    {
      if ((UnityEngine.Object) this.t == (UnityEngine.Object) null)
        this.t = animator.GetBoneTransform(this.bone);
      if ((UnityEngine.Object) this.t == (UnityEngine.Object) null)
        return;
      this.t.localRotation *= Quaternion.Euler(this.rotationOffset);
    }
  }
}
