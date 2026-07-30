// Decompiled with JetBrains decompiler
// Type: CommonRaycastComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonRaycastComponent : CommonComponentBase, ICommonRaycastDir
{
  public IStartPoint StartPoint;
  public IDirection Direction;
  public SharedPFloat m_IgnoreDistance;
  public CommonInterface.IOffset PosOffset;
  public CommonInterface.IOffset DirOffset;
  public SharedPFloat Distance;
  public SharedPFloat radius;
  public MyLayerMask ImpactLayers;
  public SharedPBool m_ProjectionOnGround;
  public SharedPVector3 HitPosition;
  public SharedPVector3 Normal;
  public SharedPGameObject Collider;
  public SharedPBeUnit BeUnit;
  public SharedPBool IsHit;

  public override void EditorInit()
  {
    this.Distance = SharedPFloat.Acquire();
    this.HitPosition = SharedPVector3.Acquire();
    this.Normal = SharedPVector3.Acquire();
    this.Collider = SharedPGameObject.Acquire();
    this.BeUnit = SharedPBeUnit.Acquire();
    this.IsHit = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.StartPoint?.SafeSetReferenceID(uid);
    this.Direction?.SafeSetReferenceID(uid);
    this.PosOffset?.SafeSetReferenceID(uid);
    this.DirOffset?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
    this.radius?.SafeSetReferenceID(uid);
    this.HitPosition?.SafeSetReferenceID(uid);
    this.Normal?.SafeSetReferenceID(uid);
    this.Collider?.SafeSetReferenceID(uid);
    this.BeUnit?.SafeSetReferenceID(uid);
    this.IsHit?.SafeSetReferenceID(uid);
    this.m_IgnoreDistance?.SafeSetReferenceID(uid);
    this.m_ProjectionOnGround?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRaycastComponent raycastComponent = ReferencePool.Acquire<CommonRaycastComponent>();
    raycastComponent.StartPoint = this.StartPoint?.Copy();
    raycastComponent.Direction = this.Direction?.Copy();
    raycastComponent.PosOffset = this.PosOffset?.Copy();
    raycastComponent.DirOffset = this.DirOffset?.Copy();
    raycastComponent.Distance = this.Distance?.Copy();
    raycastComponent.ImpactLayers = this.ImpactLayers;
    raycastComponent.radius = this.radius?.Copy();
    raycastComponent.HitPosition = this.HitPosition?.Copy();
    raycastComponent.Normal = this.Normal?.Copy();
    raycastComponent.Collider = this.Collider?.Copy();
    raycastComponent.BeUnit = this.BeUnit?.Copy();
    raycastComponent.IsHit = this.IsHit?.Copy();
    raycastComponent.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
    raycastComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    return (IComponent) raycastComponent;
  }

  public override void Clear()
  {
    IStartPoint startPoint = this.StartPoint;
    if (startPoint != null)
      ((IReference) startPoint).Release();
    IDirection direction = this.Direction;
    if (direction != null)
      ((IReference) direction).Release();
    CommonInterface.IOffset posOffset = this.PosOffset;
    if (posOffset != null)
      ((IReference) posOffset).Release();
    CommonInterface.IOffset dirOffset = this.DirOffset;
    if (dirOffset != null)
      ((IReference) dirOffset).Release();
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPFloat radius = this.radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPVector3 hitPosition = this.HitPosition;
    if (hitPosition != null)
      ((IReference) hitPosition).Release();
    SharedPVector3 normal = this.Normal;
    if (normal != null)
      ((IReference) normal).Release();
    SharedPGameObject collider = this.Collider;
    if (collider != null)
      ((IReference) collider).Release();
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBool isHit = this.IsHit;
    if (isHit != null)
      ((IReference) isHit).Release();
    SharedPFloat ignoreDistance = this.m_IgnoreDistance;
    if (ignoreDistance != null)
      ((IReference) ignoreDistance).Release();
    SharedPBool projectionOnGround = this.m_ProjectionOnGround;
    if (projectionOnGround == null)
      return;
    ((IReference) projectionOnGround).Release();
  }

  public IStartPoint GetIStartPoint() => this.StartPoint;

  public override bool OnEnter()
  {
    Vector3? nullable1 = this.StartPoint?.GetValue<CommonRaycastComponent>(this);
    Vector3? nullable2 = this.Direction?.GetValue<CommonRaycastComponent>(this);
    float? nullable3 = this.Distance?.GetValue();
    if (!nullable1.HasValue || !nullable2.HasValue || !nullable3.HasValue)
    {
      this.HitPosition?.SetValue(Vector3.zero);
      this.Normal?.SetValue(Vector3.zero);
      this.Collider?.SetValue((GameObject) null);
      this.BeUnit?.SetValue((TPS.RunTime.BeUnit) null);
      this.IsHit?.SetValue(false);
      return false;
    }
    SharedPFloat ignoreDistance = this.m_IgnoreDistance;
    float num = ignoreDistance != null ? ignoreDistance.GetValue() : 0.0f;
    Vector3 vector3_1 = nullable1.Value;
    Vector3 normalized = nullable2.Value;
    float maxDistance = nullable3.Value;
    normalized = normalized.normalized;
    Vector3 vector3_2 = vector3_1;
    CommonInterface.IOffset posOffset = this.PosOffset;
    Vector3 vector3_3 = posOffset != null ? posOffset.GetValue<CommonRaycastComponent>(this) : Vector3.zero;
    Vector3 vector3_4 = vector3_2 + vector3_3;
    Vector3 vector3_5 = normalized;
    CommonInterface.IOffset dirOffset = this.DirOffset;
    Vector3 vector3_6 = dirOffset != null ? dirOffset.GetValue<CommonRaycastComponent>(this) : Vector3.zero;
    Vector3 direction = vector3_5 + vector3_6;
    Vector3 vector3_7 = vector3_4 + num * direction;
    if (this.radius != null)
      direction = Quaternion.FromToRotation(Utility.CrossDirection(), Utility.CrossDirection(this.radius.GetValue())) * direction;
    RaycastHit hitInfo;
    bool flag = Physics.Raycast(vector3_7, direction, out hitInfo, maxDistance, (int) this.ImpactLayers);
    Vector3 pos = flag ? hitInfo.point : vector3_7 + direction * (maxDistance - ((double) num < (double) maxDistance ? num : 0.0f));
    Debug.DrawLine(vector3_7, pos, Color.green, 1f);
    if (!pos.IsNaN())
    {
      bool? nullable4 = this.m_ProjectionOnGround?.Value;
      if (1 == (nullable4 ?? default ? 1 : 0) & nullable4.HasValue)
        Utility.ProjectionOnGround(ref pos);
      this.HitPosition?.SetValue(pos);
    }
    this.Normal?.SetValue(hitInfo.normal);
    if (flag)
    {
      this.Collider?.SetValue(hitInfo.collider.gameObject);
      this.BeUnit?.SetValue(hitInfo.collider.gameObject.TryGetBeUnit());
    }
    else
    {
      this.Collider?.SetValue((GameObject) null);
      this.BeUnit?.SetValue((TPS.RunTime.BeUnit) null);
    }
    this.IsHit?.SetValue(flag);
    return true;
  }

  public override bool OnExit() => true;
}
