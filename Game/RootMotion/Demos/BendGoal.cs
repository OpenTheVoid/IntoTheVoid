// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.BendGoal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class BendGoal : MonoBehaviour
{
  public LimbIK limbIK;
  [Range(0.0f, 1f)]
  public float weight = 1f;

  private void Start()
  {
    Debug.Log((object) "BendGoal is deprecated, you can now a bend goal from the custom inspector of the LimbIK component.");
  }

  private void LateUpdate()
  {
    if ((Object) this.limbIK == (Object) null)
      return;
    this.limbIK.solver.SetBendGoalPosition(this.transform.position, this.weight);
  }
}
