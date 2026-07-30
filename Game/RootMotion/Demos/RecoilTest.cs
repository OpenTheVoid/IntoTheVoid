// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.RecoilTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Recoil))]
public class RecoilTest : MonoBehaviour
{
  public float magnitude = 1f;
  private Recoil recoil;

  private void Start() => this.recoil = this.GetComponent<Recoil>();

  private void Update()
  {
    if (!Input.GetKeyDown(KeyCode.R) && !Input.GetMouseButtonDown(0))
      return;
    this.recoil.Fire(this.magnitude);
  }

  private void OnGUI()
  {
    GUILayout.Label("Press R or LMB for procedural recoil.", Array.Empty<GUILayoutOption>());
  }
}
