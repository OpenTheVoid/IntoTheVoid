// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.HitReactionVRIKTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class HitReactionVRIKTrigger : MonoBehaviour
{
  public HitReactionVRIK hitReaction;
  public float hitForce = 1f;
  private string colliderName;

  private void Update()
  {
    if (!Input.GetMouseButtonDown(0))
      return;
    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    RaycastHit hitInfo = new RaycastHit();
    if (!Physics.Raycast(ray, out hitInfo, 100f))
      return;
    this.hitReaction.Hit(hitInfo.collider, ray.direction * this.hitForce, hitInfo.point);
    this.colliderName = hitInfo.collider.name;
  }

  private void OnGUI()
  {
    GUILayout.Label("LMB to shoot the Dummy, RMB to rotate the camera.", Array.Empty<GUILayoutOption>());
    if (!(this.colliderName != string.Empty))
      return;
    GUILayout.Label("Last Bone Hit: " + this.colliderName, Array.Empty<GUILayoutOption>());
  }
}
