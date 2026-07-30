// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.FBIKBendGoal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class FBIKBendGoal : MonoBehaviour
{
  public FullBodyBipedIK ik;
  public FullBodyBipedChain chain;
  public float weight;

  private void Start()
  {
    Debug.Log((object) "FBIKBendGoal is deprecated, you can now a bend goal from the custom inspector of the FullBodyBipedIK component.");
  }

  private void Update()
  {
    if ((Object) this.ik == (Object) null)
      return;
    this.ik.solver.GetBendConstraint(this.chain).bendGoal = this.transform;
    this.ik.solver.GetBendConstraint(this.chain).weight = this.weight;
  }
}
