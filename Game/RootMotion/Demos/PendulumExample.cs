// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.PendulumExample
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (FullBodyBipedIK))]
public class PendulumExample : MonoBehaviour
{
  [Tooltip("The master weight of this script.")]
  [Range(0.0f, 1f)]
  public float weight = 1f;
  [Tooltip("Multiplier for the distance of the root to the target.")]
  public float hangingDistanceMlp = 1.3f;
  [Tooltip("Where does the root of the character land when weight is blended out?")]
  [HideInInspector]
  public Vector3 rootTargetPosition;
  [Tooltip("How is the root of the character rotated when weight is blended out?")]
  [HideInInspector]
  public Quaternion rootTargetRotation;
  public Transform target;
  public Transform leftHandTarget;
  public Transform rightHandTarget;
  public Transform leftFootTarget;
  public Transform rightFootTarget;
  public Transform pelvisTarget;
  public Transform bodyTarget;
  public Transform headTarget;
  public Vector3 pelvisDownAxis = Vector3.right;
  private FullBodyBipedIK ik;
  private Quaternion rootRelativeToPelvis;
  private Vector3 pelvisToRoot;
  private float lastWeight;

  private void Start()
  {
    this.ik = this.GetComponent<FullBodyBipedIK>();
    Quaternion rotation = this.target.rotation;
    this.target.rotation = this.leftHandTarget.rotation;
    this.target.gameObject.AddComponent<FixedJoint>().connectedBody = this.leftHandTarget.GetComponent<Rigidbody>();
    this.target.GetComponent<Rigidbody>().MoveRotation(rotation);
    this.rootRelativeToPelvis = Quaternion.Inverse(this.pelvisTarget.rotation) * this.transform.rotation;
    this.pelvisToRoot = Quaternion.Inverse(this.ik.references.pelvis.rotation) * (this.transform.position - this.ik.references.pelvis.position);
    this.rootTargetPosition = this.transform.position;
    this.rootTargetRotation = this.transform.rotation;
    this.lastWeight = this.weight;
  }

  private void LateUpdate()
  {
    if ((double) this.weight > 0.0)
    {
      this.ik.solver.leftHandEffector.positionWeight = this.weight;
      this.ik.solver.leftHandEffector.rotationWeight = this.weight;
    }
    else
    {
      this.rootTargetPosition = this.transform.position;
      this.rootTargetRotation = this.transform.rotation;
      if ((double) this.lastWeight > 0.0)
      {
        this.ik.solver.leftHandEffector.positionWeight = 0.0f;
        this.ik.solver.leftHandEffector.rotationWeight = 0.0f;
      }
    }
    this.lastWeight = this.weight;
    if ((double) this.weight <= 0.0)
      return;
    this.transform.position = Vector3.Lerp(this.rootTargetPosition, this.pelvisTarget.position + this.pelvisTarget.rotation * this.pelvisToRoot * this.hangingDistanceMlp, this.weight);
    this.transform.rotation = Quaternion.Lerp(this.rootTargetRotation, this.pelvisTarget.rotation * this.rootRelativeToPelvis, this.weight);
    this.ik.solver.leftHandEffector.position = this.leftHandTarget.position;
    this.ik.solver.leftHandEffector.rotation = this.leftHandTarget.rotation;
    Vector3 fromDirection = this.ik.references.pelvis.rotation * this.pelvisDownAxis;
    this.ik.references.rightUpperArm.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(fromDirection, this.rightHandTarget.position - this.headTarget.position), this.weight) * this.ik.references.rightUpperArm.rotation;
    this.ik.references.leftThigh.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(fromDirection, this.leftFootTarget.position - this.bodyTarget.position), this.weight) * this.ik.references.leftThigh.rotation;
    this.ik.references.rightThigh.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(fromDirection, this.rightFootTarget.position - this.bodyTarget.position), this.weight) * this.ik.references.rightThigh.rotation;
  }
}
