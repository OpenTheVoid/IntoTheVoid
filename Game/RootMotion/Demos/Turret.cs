// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.Turret
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class Turret : MonoBehaviour
{
  public Transform targetTransform;
  public Vector3 targetPoint;
  public Turret.Part[] parts;

  private void Update()
  {
    foreach (Turret.Part part in this.parts)
      part.AimAt((bool) (UnityEngine.Object) this.targetTransform ? this.targetTransform.position : this.targetPoint);
  }

  [Serializable]
  public class Part
  {
    public Transform transform;
    private RotationLimit rotationLimit;

    public void AimAt(Vector3 targetPos)
    {
      this.transform.LookAt(targetPos, this.transform.up);
      if ((UnityEngine.Object) this.rotationLimit == (UnityEngine.Object) null)
      {
        this.rotationLimit = this.transform.GetComponent<RotationLimit>();
        this.rotationLimit.Disable();
      }
      this.rotationLimit.Apply();
    }
  }
}
