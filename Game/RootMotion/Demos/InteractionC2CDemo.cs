// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.InteractionC2CDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class InteractionC2CDemo : MonoBehaviour
{
  public InteractionSystem character1;
  public InteractionSystem character2;
  public InteractionObject handShake;

  private void OnGUI()
  {
    if (!GUILayout.Button("Shake Hands", Array.Empty<GUILayoutOption>()))
      return;
    this.character1.StartInteraction(FullBodyBipedEffector.RightHand, this.handShake, true);
    this.character2.StartInteraction(FullBodyBipedEffector.RightHand, this.handShake, true);
  }

  private void LateUpdate()
  {
    this.handShake.transform.position = Vector3.Lerp(this.character1.ik.solver.rightHandEffector.bone.position, this.character2.ik.solver.rightHandEffector.bone.position, 0.5f);
  }
}
