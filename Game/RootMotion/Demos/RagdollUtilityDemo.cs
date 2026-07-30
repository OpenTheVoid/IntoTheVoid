// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.RagdollUtilityDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class RagdollUtilityDemo : MonoBehaviour
{
  public RagdollUtility ragdollUtility;
  public Transform root;
  public Rigidbody pelvis;

  private void OnGUI()
  {
    GUILayout.Label(" Press R to switch to ragdoll. \n Weigh in one of the FBBIK effectors to make kinematic changes to the ragdoll pose.\n A to blend back to animation", Array.Empty<GUILayoutOption>());
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.R))
      this.ragdollUtility.EnableRagdoll();
    if (!Input.GetKeyDown(KeyCode.A))
      return;
    Vector3 vector3 = this.pelvis.position - this.root.position;
    this.root.position += vector3;
    this.pelvis.transform.position -= vector3;
    this.ragdollUtility.DisableRagdoll();
  }
}
