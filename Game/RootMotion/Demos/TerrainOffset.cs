// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.TerrainOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class TerrainOffset : MonoBehaviour
{
  public AimIK aimIK;
  public Vector3 raycastOffset = new Vector3(0.0f, 2f, 1.5f);
  public LayerMask raycastLayers;
  public float min = -2f;
  public float max = 2f;
  public float lerpSpeed = 10f;
  private RaycastHit hit;
  private Vector3 offset;

  private void LateUpdate()
  {
    Vector3 vector3 = this.transform.rotation * this.raycastOffset;
    this.offset = Vector3.Lerp(this.offset, this.GetGroundHeightOffset(this.transform.position + vector3), Time.deltaTime * this.lerpSpeed);
    Vector3 worldPosition = this.transform.position + new Vector3(vector3.x, 0.0f, vector3.z);
    this.aimIK.solver.transform.LookAt(worldPosition);
    this.aimIK.solver.IKPosition = worldPosition + this.offset;
  }

  private Vector3 GetGroundHeightOffset(Vector3 worldPosition)
  {
    Debug.DrawRay(worldPosition, Vector3.down * this.raycastOffset.y * 2f, Color.green);
    return Physics.Raycast(worldPosition, Vector3.down, out this.hit, this.raycastOffset.y * 2f) ? Mathf.Clamp(this.hit.point.y - this.transform.position.y, this.min, this.max) * Vector3.up : Vector3.zero;
  }
}
