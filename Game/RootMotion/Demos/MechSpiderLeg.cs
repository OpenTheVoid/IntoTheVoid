// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MechSpiderLeg
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MechSpiderLeg : MonoBehaviour
{
  public MechSpider mechSpider;
  public MechSpiderLeg unSync;
  public Vector3 offset;
  public float minDelay = 0.2f;
  public float maxOffset = 1f;
  public float stepSpeed = 5f;
  public float footHeight = 0.15f;
  public float velocityPrediction = 0.2f;
  public float raycastFocus = 0.1f;
  public AnimationCurve yOffset;
  public Transform foot;
  public Vector3 footUpAxis;
  public float footRotationSpeed = 10f;
  public ParticleSystem sand;
  private IK ik;
  private float stepProgress = 1f;
  private float lastStepTime;
  private Vector3 defaultPosition;
  private RaycastHit hit;
  private Quaternion lastFootLocalRotation;
  private Vector3 smoothHitNormal = Vector3.up;
  private Vector3 lastStepPosition;

  public bool isStepping => (double) this.stepProgress < 1.0;

  public Vector3 position
  {
    get => this.ik.GetIKSolver().GetIKPosition();
    set => this.ik.GetIKSolver().SetIKPosition(value);
  }

  private void Awake()
  {
    this.ik = this.GetComponent<IK>();
    if (!((Object) this.foot != (Object) null))
      return;
    if (this.footUpAxis == Vector3.zero)
      this.footUpAxis = Quaternion.Inverse(this.foot.rotation) * Vector3.up;
    this.lastFootLocalRotation = this.foot.localRotation;
    this.ik.GetIKSolver().OnPostUpdate += new IKSolver.UpdateDelegate(this.AfterIK);
  }

  private void AfterIK()
  {
    if ((Object) this.foot == (Object) null)
      return;
    this.foot.localRotation = this.lastFootLocalRotation;
    this.smoothHitNormal = Vector3.Slerp(this.smoothHitNormal, this.hit.normal, Time.deltaTime * this.footRotationSpeed);
    this.foot.rotation = Quaternion.FromToRotation(this.foot.rotation * this.footUpAxis, this.smoothHitNormal) * this.foot.rotation;
  }

  private void Start()
  {
    this.stepProgress = 1f;
    this.hit = new RaycastHit();
    IKSolver.Point[] points = this.ik.GetIKSolver().GetPoints();
    this.position = points[points.Length - 1].transform.position;
    this.lastStepPosition = this.position;
    this.hit.point = this.position;
    this.defaultPosition = this.mechSpider.transform.InverseTransformPoint(this.position + this.offset * this.mechSpider.scale);
    this.StartCoroutine(this.Step(this.position, this.position));
  }

  private Vector3 GetStepTarget(out bool stepFound, float focus, float distance)
  {
    stepFound = false;
    Vector3 vector3_1 = this.mechSpider.transform.TransformPoint(this.defaultPosition) + (this.hit.point - this.position) * this.velocityPrediction;
    Vector3 up = this.mechSpider.transform.up;
    Vector3 rhs = this.mechSpider.body.position - this.position;
    Vector3 axis = Vector3.Cross(up, rhs);
    Vector3 vector3_2 = Quaternion.AngleAxis(focus, axis) * up;
    Vector3 vector3_3 = vector3_2 * this.mechSpider.raycastHeight * this.mechSpider.scale;
    if (Physics.Raycast(vector3_1 + vector3_3, -vector3_2, out this.hit, this.mechSpider.raycastHeight * this.mechSpider.scale + distance, (int) this.mechSpider.raycastLayers))
      stepFound = true;
    return this.hit.point + this.hit.normal * this.footHeight * this.mechSpider.scale;
  }

  private void UpdatePosition(float distance)
  {
    Vector3 up = this.mechSpider.transform.up;
    if (!Physics.Raycast(this.lastStepPosition + up * this.mechSpider.raycastHeight * this.mechSpider.scale, -up, out this.hit, this.mechSpider.raycastHeight * this.mechSpider.scale + distance, (int) this.mechSpider.raycastLayers))
      return;
    this.position = this.hit.point + this.hit.normal * this.footHeight * this.mechSpider.scale;
  }

  private void Update()
  {
    this.UpdatePosition(this.mechSpider.raycastDistance * this.mechSpider.scale);
    if (this.isStepping || (double) Time.time < (double) this.lastStepTime + (double) this.minDelay || (Object) this.unSync != (Object) null && this.unSync.isStepping)
      return;
    bool stepFound = false;
    Vector3 stepTarget = this.GetStepTarget(out stepFound, this.raycastFocus, this.mechSpider.raycastDistance * this.mechSpider.scale);
    if (!stepFound)
      stepTarget = this.GetStepTarget(out stepFound, -this.raycastFocus, this.mechSpider.raycastDistance * 3f * this.mechSpider.scale);
    if (!stepFound || (double) Vector3.Distance(this.position, stepTarget) < (double) this.maxOffset * (double) this.mechSpider.scale * (double) Random.Range(0.9f, 1.2f))
      return;
    this.StopAllCoroutines();
    this.StartCoroutine(this.Step(this.position, stepTarget));
  }

  private IEnumerator Step(Vector3 stepStartPosition, Vector3 targetPosition)
  {
    this.stepProgress = 0.0f;
    while ((double) this.stepProgress < 1.0)
    {
      this.stepProgress += Time.deltaTime * this.stepSpeed;
      this.position = Vector3.Lerp(stepStartPosition, targetPosition, this.stepProgress);
      this.position += this.mechSpider.transform.up * this.yOffset.Evaluate(this.stepProgress) * this.mechSpider.scale;
      this.lastStepPosition = this.position;
      yield return (object) null;
    }
    this.position = targetPosition;
    this.lastStepPosition = this.position;
    if ((Object) this.sand != (Object) null)
    {
      ((Component) this.sand).transform.position = this.position - this.mechSpider.transform.up * this.footHeight * this.mechSpider.scale;
      this.sand.Emit(20);
    }
    this.lastStepTime = Time.time;
  }
}
