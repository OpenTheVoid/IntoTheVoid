// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MechSpider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MechSpider : MonoBehaviour
{
  public LayerMask raycastLayers;
  public float scale = 1f;
  public Transform body;
  public MechSpiderLeg[] legs;
  public float legRotationWeight = 1f;
  public float rootPositionSpeed = 5f;
  public float rootRotationSpeed = 30f;
  public float breatheSpeed = 2f;
  public float breatheMagnitude = 0.2f;
  public float height = 3.5f;
  public float minHeight = 2f;
  public float raycastHeight = 10f;
  public float raycastDistance = 5f;
  private Vector3 lastPosition;
  private Vector3 defaultBodyLocalPosition;
  private float sine;
  private RaycastHit rootHit;

  private void Update()
  {
    this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.FromToRotation(this.transform.up, this.GetLegsPlaneNormal()) * this.transform.rotation, Time.deltaTime * this.rootRotationSpeed);
    this.transform.position += Vector3.Project(this.GetLegCentroid() + this.transform.up * this.height * this.scale - this.transform.position, this.transform.up) * Time.deltaTime * (this.rootPositionSpeed * this.scale);
    if (Physics.Raycast(this.transform.position + this.transform.up * this.raycastHeight * this.scale, -this.transform.up, out this.rootHit, (float) ((double) this.raycastHeight * (double) this.scale + (double) this.raycastDistance * (double) this.scale), (int) this.raycastLayers))
    {
      this.rootHit.distance -= (float) ((double) this.raycastHeight * (double) this.scale + (double) this.minHeight * (double) this.scale);
      if ((double) this.rootHit.distance < 0.0)
        this.transform.position = Vector3.Lerp(this.transform.position, this.transform.position - this.transform.up * this.rootHit.distance, Time.deltaTime * this.rootPositionSpeed * this.scale);
    }
    this.sine += Time.deltaTime * this.breatheSpeed;
    if ((double) this.sine >= 6.2831854820251465)
      this.sine -= 6.28318548f;
    this.body.transform.position = this.transform.position + this.transform.up * (Mathf.Sin(this.sine) * this.breatheMagnitude * this.scale);
  }

  private Vector3 GetLegCentroid()
  {
    Vector3 zero = Vector3.zero;
    float num = 1f / (float) this.legs.Length;
    for (int index = 0; index < this.legs.Length; ++index)
      zero += this.legs[index].position * num;
    return zero;
  }

  private Vector3 GetLegsPlaneNormal()
  {
    Vector3 legsPlaneNormal = this.transform.up;
    if ((double) this.legRotationWeight <= 0.0)
      return legsPlaneNormal;
    float t = 1f / Mathf.Lerp((float) this.legs.Length, 1f, this.legRotationWeight);
    for (int index = 0; index < this.legs.Length; ++index)
    {
      Vector3 toDirection = this.legs[index].position - (this.transform.position - this.transform.up * this.height * this.scale);
      Vector3 up = this.transform.up;
      Vector3 tangent = toDirection;
      Vector3.OrthoNormalize(ref up, ref tangent);
      legsPlaneNormal = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(tangent, toDirection), t) * legsPlaneNormal;
    }
    return legsPlaneNormal;
  }
}
