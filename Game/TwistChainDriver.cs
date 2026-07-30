// Decompiled with JetBrains decompiler
// Type: TwistChainDriver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
[AddComponentMenu("Niki/Twist Chain Driver")]
public class TwistChainDriver : MonoBehaviour
{
  [Header("Chain Bones")]
  public Transform parentBone;
  public Transform childBone;
  public Transform TwirtTargetBoneA;
  public Transform TwirtTargetBoneB;
  public Transform[] twistBones;
  [Header("Twist Settings")]
  [Tooltip("全局强度缩放（0~1）")]
  [Range(0.0f, 1f)]
  public float strength = 1f;
  [Range(-5f, 10f)]
  public float strengthA = 1f;
  [Range(-5f, 10f)]
  public float strengthB = 1f;
  [Tooltip("扭转长轴（父骨的局部轴）。自动推断开关为 ON 时会被覆盖。")]
  public Vector3 axisInParent = Vector3.right;
  [Tooltip("是否反向")]
  public bool _isReverse;
  [Tooltip("根据 twist 骨在骨段上的位置自动生成权重 (0~1) 并通过曲线映射")]
  public bool autoWeightsByPosition = true;
  [Tooltip("f(s) 权重曲线：输入 s∈[0,1] 为 twist 骨的归一化位置，输出为分配比例")]
  public AnimationCurve weightCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [Tooltip(">0 启用阻尼平滑（秒），避免急剧跳变。0 = 关闭")]
  [Min(0.0f)]
  public float smoothTime;
  [Header("Debug & Gizmos")]
  public bool debugGizmos = true;
  public Color gizmoAxisColor = new Color(0.2f, 0.8f, 1f, 0.9f);
  public float GizeSize;
  [Header("Gizmo Style")]
  [Range(1f, 16f)]
  public float gizmoThicknessPx = 8f;
  private Quaternion bindLocalParent;
  private Quaternion bindLocalChild;
  private Quaternion[] bindLocalTwist;
  private Vector3 parentBindPos;
  private Vector3 childBindPos;
  private float boneLen = 1f;
  private Vector3 aL;
  private Quaternion[] roll;
  private Quaternion lastTwist = Quaternion.identity;
  public Vector3 twistLocalAxis = Vector3.right;
  public bool inheritParentQuaternion = true;
  public bool enforceAxisLinePosition;
  private Vector3 aInParent_bind;
  private Quaternion[] bindRollOffset;
  private Vector3 aL_bind;
  private Vector3 uL_bind;
  private Vector3 vL_bind;
  private Quaternion qRel_ref;
  private float pih_read;

  private void OnValidate()
  {
    if ((bool) (UnityEngine.Object) this.parentBone && (bool) (UnityEngine.Object) this.childBone && (UnityEngine.Object) this.parentBone == (UnityEngine.Object) this.childBone)
      this.childBone = (Transform) null;
    if (this.twistBones == null)
      return;
    for (int index = 0; index < this.twistBones.Length; ++index)
    {
      int num = (UnityEngine.Object) this.twistBones[index] == (UnityEngine.Object) null ? 1 : 0;
    }
  }

  private void OnEnable()
  {
  }

  private void Start()
  {
    if (this.bindLocalTwist != null && this.bindLocalTwist.Length != 0)
      return;
    this.CacheBind();
  }

  private static Quaternion RotationNoScale(Matrix4x4 m)
  {
    Vector3 column = (Vector3) m.GetColumn(0);
    Vector3 normalized1 = column.normalized;
    column = (Vector3) m.GetColumn(1);
    Vector3 normalized2 = column.normalized;
    column = (Vector3) m.GetColumn(2);
    Vector3 vector3 = column.normalized;
    Vector3 rhs = normalized2;
    if ((double) Vector3.Dot(Vector3.Cross(normalized1, rhs), vector3) < 0.0)
      vector3 = -vector3;
    return Quaternion.LookRotation(vector3, normalized2);
  }

  private void CacheBind2()
  {
    if (!(bool) (UnityEngine.Object) this.parentBone || !(bool) (UnityEngine.Object) this.childBone || this.twistBones == null || this.twistBones.Length == 0)
      return;
    this.bindLocalParent = this.parentBone.localRotation;
    this.bindLocalChild = this.childBone.localRotation;
    this.parentBindPos = this.parentBone.position;
    this.childBindPos = this.childBone.position;
    this.boneLen = Mathf.Max(1E-06f, (this.childBindPos - this.parentBindPos).magnitude);
    Vector3 normalized = (this.childBindPos - this.parentBindPos).normalized;
    Vector3 vector3 = this.parentBone.InverseTransformDirection(normalized);
    this.axisInParent = (double) vector3.sqrMagnitude < 9.999999960041972E-13 ? Vector3.right : vector3.normalized;
    if ((double) Vector3.Dot(this.parentBone.TransformDirection(this.axisInParent), normalized) < 0.0)
      this.axisInParent = -this.axisInParent;
    this.lastTwist = Quaternion.identity;
  }

  private static void BuildBasisFromAxis(Vector3 a, out Vector3 u, out Vector3 v)
  {
    Vector3 lhs = (double) Mathf.Abs(a.x) > 0.5 ? Vector3.up : Vector3.right;
    u = Vector3.Normalize(Vector3.Cross(lhs, a));
    v = Vector3.Normalize(Vector3.Cross(a, u));
  }

  private void Calibrate(Transform parentBone, Transform childBone)
  {
    if (!(bool) (UnityEngine.Object) parentBone || !(bool) (UnityEngine.Object) childBone)
      return;
    Quaternion rotation = TwistChainDriver.RotationNoScale(parentBone.localToWorldMatrix);
    Quaternion quaternion = TwistChainDriver.RotationNoScale(childBone.localToWorldMatrix);
    this.qRel_ref = Quaternion.Inverse(rotation) * quaternion;
    Vector3 vector3 = childBone.position - parentBone.position;
    if ((double) vector3.sqrMagnitude < 9.999999960041972E-13)
      vector3 = parentBone.rotation * Vector3.right;
    vector3.Normalize();
    this.aL_bind = (Quaternion.Inverse(parentBone.rotation) * vector3).normalized;
    TwistChainDriver.BuildBasisFromAxis(this.aL_bind, out this.uL_bind, out this.vL_bind);
  }

  private void CacheBind()
  {
    this.aL_bind = this.parentBone.InverseTransformDirection((this.childBone.position - this.parentBone.position).normalized);
    this.aL_bind = (double) this.aL_bind.sqrMagnitude < 9.999999960041972E-13 ? Vector3.right : this.aL_bind.normalized;
    this.Calibrate(this.TwirtTargetBoneA, this.TwirtTargetBoneB);
    Vector3 lhs = ((IEnumerable<Vector3>) new Vector3[6]
    {
      Vector3.right,
      Vector3.up,
      Vector3.forward,
      -Vector3.right,
      -Vector3.up,
      -Vector3.forward
    }).OrderBy<Vector3, float>((Func<Vector3, float>) (s => Mathf.Abs(Vector3.Dot(s, this.aL_bind)))).First<Vector3>();
    this.uL_bind = lhs - Vector3.Dot(lhs, this.aL_bind) * this.aL_bind;
    this.uL_bind = (double) this.uL_bind.sqrMagnitude < 9.999999960041972E-13 ? Vector3.Cross(this.aL_bind, Vector3.up).normalized : this.uL_bind.normalized;
    this.vL_bind = Vector3.Cross(this.aL_bind, this.uL_bind).normalized;
    Quaternion quaternion = TwistChainDriver.RotationNoScale(this.parentBone.localToWorldMatrix);
    this.roll = new Quaternion[this.twistBones.Length];
    for (int index = 0; index < this.twistBones.Length; ++index)
    {
      Transform twistBone = this.twistBones[index];
      if (!(bool) (UnityEngine.Object) twistBone)
      {
        this.roll[index] = Quaternion.identity;
      }
      else
      {
        Quaternion rotation = Quaternion.Inverse((bool) (UnityEngine.Object) twistBone.parent ? TwistChainDriver.RotationNoScale(twistBone.parent.localToWorldMatrix) : Quaternion.identity) * quaternion;
        this.roll[index] = Quaternion.Inverse(rotation) * twistBone.localRotation;
      }
    }
  }

  private void LateUpdate()
  {
    if (!(bool) (UnityEngine.Object) this.parentBone || !(bool) (UnityEngine.Object) this.childBone || this.twistBones == null || this.twistBones.Length == 0)
      return;
    Quaternion quaternion1 = TwistChainDriver.RotationNoScale(this.parentBone.localToWorldMatrix);
    Quaternion rotation = TwistChainDriver.RotationNoScale(this.TwirtTargetBoneA.localToWorldMatrix);
    Quaternion quaternion2 = TwistChainDriver.RotationNoScale(this.TwirtTargetBoneB.localToWorldMatrix);
    Quaternion quaternion3 = Quaternion.Inverse(rotation) * quaternion2;
    Quaternion quaternion4 = Quaternion.Inverse(this.qRel_ref) * quaternion3;
    if ((double) Quaternion.Dot(quaternion4, Quaternion.identity) < 0.0)
      quaternion4 = new Quaternion(-quaternion4.x, -quaternion4.y, -quaternion4.z, -quaternion4.w);
    Vector3 axisL = (double) this.aL_bind.sqrMagnitude < 9.999999960041972E-13 ? Vector3.right : this.aL_bind.normalized;
    Quaternion qTwist;
    TwistChainDriver.DecomposeSwingTwist(quaternion4, axisL, out Quaternion _, out qTwist);
    float num = TwistChainDriver.TwistDeg(qTwist, axisL) * ((float) Math.PI / 180f);
    if ((double) Quaternion.Dot(qTwist, Quaternion.identity) < 0.0)
      qTwist = new Quaternion(-qTwist.x, -qTwist.y, -qTwist.z, -qTwist.w);
    this.pih_read = num;
    for (int index = 0; index < this.twistBones.Length; ++index)
    {
      Transform twistBone = this.twistBones[index];
      if ((bool) (UnityEngine.Object) twistBone)
      {
        float t = Mathf.Lerp(0.2f, 1f, Mathf.Clamp01(this.weightCurve.Evaluate(Mathf.Clamp01(this.autoWeightsByPosition ? this.NormalizedAlongParent(twistBone.position) : (this.twistBones.Length == 1 ? 1f : (float) index / (float) (this.twistBones.Length - 1)))))) * Mathf.Clamp01(this.strength);
        Quaternion quaternion5 = Quaternion.Inverse((bool) (UnityEngine.Object) twistBone.parent ? TwistChainDriver.RotationNoScale(twistBone.parent.localToWorldMatrix) : Quaternion.identity) * quaternion1;
        Quaternion quaternion6 = Quaternion.Slerp(Quaternion.identity, qTwist, t);
        if (this._isReverse)
          quaternion6 = Quaternion.Inverse(quaternion6);
        Quaternion quaternion7 = index < this.roll.Length ? this.roll[index] : Quaternion.identity;
        twistBone.localRotation = index != 0 ? QPow.Pow(quaternion6, this.strengthB) * quaternion7 : QPow.Pow(quaternion6, this.strengthA) * quaternion7;
      }
    }
  }

  private Quaternion SafeBindTwist(int idx)
  {
    return this.bindLocalTwist == null || idx < 0 || idx >= this.bindLocalTwist.Length ? Quaternion.identity : this.bindLocalTwist[idx];
  }

  private static void DecomposeSwingTwist(
    Quaternion qDelta,
    Vector3 axisL,
    out Quaternion qSwing,
    out Quaternion qTwist)
  {
    Vector3 lhs = new Vector3(qDelta.x, qDelta.y, qDelta.z);
    float w = qDelta.w;
    Vector3 rhs = axisL;
    Vector3 vector3 = Vector3.Dot(lhs, rhs) * axisL;
    qTwist = TwistChainDriver.NormalizeSafe(new Quaternion(vector3.x, vector3.y, vector3.z, w));
    qSwing = qDelta * Quaternion.Inverse(qTwist);
  }

  private static Quaternion NormalizeSafe(Quaternion q)
  {
    float f = (float) ((double) q.x * (double) q.x + (double) q.y * (double) q.y + (double) q.z * (double) q.z + (double) q.w * (double) q.w);
    if ((double) f < 1.0000000168623835E-16)
      return Quaternion.identity;
    float num = 1f / Mathf.Sqrt(f);
    return new Quaternion(q.x * num, q.y * num, q.z * num, q.w * num);
  }

  private static float TwistDeg(Quaternion qTwist, Vector3 axisL)
  {
    Vector3 lhs = new Vector3(qTwist.x, qTwist.y, qTwist.z);
    float x = (double) Mathf.Abs(qTwist.w) < 9.9999997171806854E-10 ? 1E-09f : qTwist.w;
    Vector3 rhs = axisL;
    float f = Vector3.Dot(lhs, rhs);
    float num = 2f * Mathf.Atan2(Mathf.Abs(f), x);
    return (float) ((double) Mathf.Sign(f) * (double) num * 57.295780181884766);
  }

  private static Quaternion AngleAroundAxisDeg(float deg, Vector3 axisL, bool isReverse)
  {
    double f = (isReverse ? -1.0 : 1.0) * (double) deg * (Math.PI / 180.0) * 0.5;
    float num = Mathf.Sin((float) f);
    float w = Mathf.Cos((float) f);
    Vector3 vector3 = (double) axisL.sqrMagnitude < 9.999999960041972E-13 ? Vector3.right : axisL.normalized;
    return new Quaternion(vector3.x * num, vector3.y * num, vector3.z * num, w);
  }

  private float NormalizedAlongParent(Vector3 worldPos)
  {
    if (!(bool) (UnityEngine.Object) this.parentBone || (double) this.boneLen < 9.9999999747524271E-07)
      return 0.0f;
    Vector3 rhs = this.parentBone.TransformDirection(this.axisInParent.normalized);
    return Mathf.Clamp01(Vector3.Dot(worldPos - this.parentBone.position, rhs) / this.boneLen);
  }
}
