// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.FPSCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (FPSAiming))]
[RequireComponent(typeof (Animator))]
public class FPSCharacter : MonoBehaviour
{
  [Range(0.0f, 1f)]
  public float walkSpeed = 0.5f;
  private float sVel;
  private Animator animator;
  private FPSAiming FPSAiming;

  private void Start()
  {
    this.animator = this.GetComponent<Animator>();
    this.FPSAiming = this.GetComponent<FPSAiming>();
  }

  private void Update()
  {
    this.FPSAiming.sightWeight = Mathf.SmoothDamp(this.FPSAiming.sightWeight, Input.GetMouseButton(1) ? 1f : 0.0f, ref this.sVel, 0.1f);
    if ((double) this.FPSAiming.sightWeight < 1.0 / 1000.0)
      this.FPSAiming.sightWeight = 0.0f;
    if ((double) this.FPSAiming.sightWeight > 0.99900001287460327)
      this.FPSAiming.sightWeight = 1f;
    this.animator.SetFloat("Speed", this.walkSpeed);
  }

  private void OnGUI()
  {
    GUI.Label(new Rect((float) (Screen.width - 210), 10f, 200f, 25f), "Hold RMB to aim down the sight");
  }
}
