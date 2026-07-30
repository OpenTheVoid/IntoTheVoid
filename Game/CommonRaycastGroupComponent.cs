// Decompiled with JetBrains decompiler
// Type: CommonRaycastGroupComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonRaycastGroupComponent : CommonComponentBase, ICommonRaycastDir
{
  public IStartPoint StartPoint;
  public IDirection Direction;
  public SharedPFloat m_IgnoreDistance;
  public CommonInterface.IOffset PosOffset;
  public CommonInterface.IOffset DirOffset;
  public SharedPFloat Distance;
  public SharedPFloat radius;
  public MyLayerMask ImpactLayers;
  public MyLayerMask StopImpactLayers;
  public SharedPGameObjectList Colliders;
  public SharedPBeUnitList BeUnits;
  public SharedPBool IsHit;
  private RaycastHit[] blockRaycast;
  private List<BeUnit> beUnits;
  private List<GameObject> beObjects;

  public override void EditorInit()
  {
    this.Distance = SharedPFloat.Acquire();
    this.Colliders = SharedPGameObjectList.Acquire();
    this.BeUnits = SharedPBeUnitList.Acquire();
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
    this.Colliders?.SafeSetReferenceID(uid);
    this.BeUnits?.SafeSetReferenceID(uid);
    this.IsHit?.SafeSetReferenceID(uid);
    this.m_IgnoreDistance?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRaycastGroupComponent raycastGroupComponent = ReferencePool.Acquire<CommonRaycastGroupComponent>();
    raycastGroupComponent.StartPoint = this.StartPoint?.Copy();
    raycastGroupComponent.Direction = this.Direction?.Copy();
    raycastGroupComponent.PosOffset = this.PosOffset?.Copy();
    raycastGroupComponent.DirOffset = this.DirOffset?.Copy();
    raycastGroupComponent.Distance = this.Distance?.Copy();
    raycastGroupComponent.ImpactLayers = this.ImpactLayers;
    raycastGroupComponent.StopImpactLayers = this.StopImpactLayers;
    raycastGroupComponent.radius = this.radius?.Copy();
    raycastGroupComponent.Colliders = this.Colliders?.Copy();
    raycastGroupComponent.BeUnits = this.BeUnits?.Copy();
    raycastGroupComponent.IsHit = this.IsHit?.Copy();
    raycastGroupComponent.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
    return (IComponent) raycastGroupComponent;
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
    SharedPGameObjectList colliders = this.Colliders;
    if (colliders != null)
      ((IReference) colliders).Release();
    SharedPBeUnitList beUnits = this.BeUnits;
    if (beUnits != null)
      ((IReference) beUnits).Release();
    SharedPBool isHit = this.IsHit;
    if (isHit != null)
      ((IReference) isHit).Release();
    SharedPFloat ignoreDistance = this.m_IgnoreDistance;
    if (ignoreDistance == null)
      return;
    ((IReference) ignoreDistance).Release();
  }

  public IStartPoint GetIStartPoint() => this.StartPoint;

  public override bool OnEnter()
  {
    IStartPoint startPoint = this.StartPoint;
    int num1;
    if (startPoint == null)
    {
      num1 = 1;
    }
    else
    {
      startPoint.GetValue<CommonRaycastGroupComponent>(this);
      num1 = 0;
    }
    if (num1 == 0)
    {
      IDirection direction1 = this.Direction;
      int num2;
      if (direction1 == null)
      {
        num2 = 1;
      }
      else
      {
        direction1.GetValue<CommonRaycastGroupComponent>(this);
        num2 = 0;
      }
      if (num2 == 0)
      {
        SharedPFloat distance1 = this.Distance;
        int num3;
        if (distance1 == null)
        {
          num3 = 1;
        }
        else
        {
          double num4 = (double) distance1.GetValue();
          num3 = 0;
        }
        if (num3 == 0)
        {
          if (this.blockRaycast == null)
            this.blockRaycast = new RaycastHit[10];
          SharedPFloat ignoreDistance = this.m_IgnoreDistance;
          float num5 = ignoreDistance != null ? ignoreDistance.GetValue() : 0.0f;
          Vector3 vector3_1 = this.StartPoint.GetValue<CommonRaycastGroupComponent>(this);
          Vector3 vector3_2 = this.Direction.GetValue<CommonRaycastGroupComponent>(this);
          float distance2 = this.Distance.GetValue();
          Vector3 normalized = vector3_2.normalized;
          CommonInterface.IOffset posOffset = this.PosOffset;
          Vector3 vector3_3 = posOffset != null ? posOffset.GetValue<CommonRaycastGroupComponent>(this) : Vector3.zero;
          Vector3 vector3_4 = vector3_1 + vector3_3;
          Vector3 vector3_5 = normalized;
          CommonInterface.IOffset dirOffset = this.DirOffset;
          Vector3 vector3_6 = dirOffset != null ? dirOffset.GetValue<CommonRaycastGroupComponent>(this) : Vector3.zero;
          Vector3 direction2 = vector3_5 + vector3_6;
          Vector3 vector3_7 = num5 * direction2;
          Vector3 origin = vector3_4 + vector3_7;
          if (this.radius != null)
            direction2 = Quaternion.FromToRotation(Utility.CrossDirection(), Utility.CrossDirection(this.radius.GetValue())) * direction2;
          RaycastHit hitInfo;
          if (Physics.Raycast(origin, direction2, out hitInfo, distance2, (int) this.StopImpactLayers))
            distance2 = hitInfo.distance;
          int capacity = Physics.RaycastNonAlloc(origin, direction2, this.blockRaycast, distance2, (int) this.ImpactLayers);
          if (capacity > 0)
          {
            if (this.beUnits == null)
              this.beUnits = new List<BeUnit>(capacity);
            if (this.beObjects == null)
              this.beObjects = new List<GameObject>(capacity);
            this.beUnits.Clear();
            this.beObjects.Clear();
            for (int index = 0; index < capacity; ++index)
            {
              Collider collider = this.blockRaycast[index].collider;
              this.beObjects.Add(collider.gameObject);
              BeUnit beUnit = collider.gameObject.TryGetBeUnit();
              if ((bool) (Object) beUnit?.beObject)
                this.beUnits.Add(beUnit);
            }
            this.Colliders?.SetValue(this.beObjects);
            this.BeUnits?.SetValue(this.beUnits);
          }
          else
          {
            this.Colliders?.SetValue((List<GameObject>) null);
            this.BeUnits?.SetValue((List<BeUnit>) null);
          }
          SharedPBool isHit = this.IsHit;
          if (isHit != null)
          {
            List<BeUnit> beUnits = this.beUnits;
            // ISSUE: explicit non-virtual call
            isHit.SetValue(beUnits != null && (beUnits.Count) > 0);
          }
          return true;
        }
      }
    }
    this.Colliders?.SetValue((List<GameObject>) null);
    this.BeUnits?.SetValue((List<BeUnit>) null);
    this.IsHit?.SetValue(false);
    return false;
  }

  public override bool OnExit()
  {
    this.blockRaycast = (RaycastHit[]) null;
    this.beUnits?.Clear();
    this.beUnits = (List<BeUnit>) null;
    this.beObjects?.Clear();
    this.beObjects = (List<GameObject>) null;
    return true;
  }
}
