// Decompiled with JetBrains decompiler
// Type: WarningRayComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class WarningRayComponent : SkillComponentBase
{
  public ChooseTarget StartPos;
  public TPSData.PointType StartPointType;
  public ChooseTarget Target;
  public TPSData.PointType TargetPointType;
  public SharedPFloat Speed;
  public SharedPInt LifeTime;
  public SharedPInt Prefab;
  public SharedPVector3 R_Direction;
  public SharedPVector3 R_EndPosition;
  public MyLayerMask impactLayers;
  private CoroutineHandle _coHandle;
  private BaseObject _go;

  public override void OnAwake(int uid)
  {
    this.Speed?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.Prefab?.SafeSetReferenceID(uid);
    this.R_Direction?.SafeSetReferenceID(uid);
    this.R_EndPosition?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    return (IComponent) new WarningRayComponent()
    {
      StartPos = this.StartPos,
      StartPointType = this.StartPointType,
      Target = this.Target,
      TargetPointType = this.TargetPointType,
      Speed = this.Speed?.Copy(),
      LifeTime = this.LifeTime?.Copy(),
      Prefab = this.Prefab?.Copy(),
      R_Direction = this.R_Direction?.Copy(),
      R_EndPosition = this.R_EndPosition?.Copy(),
      impactLayers = this.impactLayers
    };
  }

  public override void Clear()
  {
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPInt prefab = this.Prefab;
    if (prefab != null)
      ((IReference) prefab).Release();
    SharedPVector3 rDirection = this.R_Direction;
    if (rDirection != null)
      ((IReference) rDirection).Release();
    SharedPVector3 rEndPosition = this.R_EndPosition;
    if (rEndPosition == null)
      return;
    ((IReference) rEndPosition).Release();
  }

  public override bool OnEnter()
  {
    this.CreateWarningRay();
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._coHandle);
    if ((UnityEngine.Object) this._go != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this._go);
    return true;
  }

  private void CreateWarningRay()
  {
    if (this.Prefab == null)
      LogManager.SkillLogError((SkillComponentBase) this, "预警射线：没有配置的预制体");
    else
      EntityExtension.ShowCommonEntity(this.Prefab.Value, (TPSFramework.CreateBeObjectSuccessCallback) (prefabGO =>
      {
        LineRenderer lineRender = prefabGO.GetComponentInChildren<LineRenderer>();
        if ((UnityEngine.Object) lineRender == (UnityEngine.Object) null)
        {
          EntityExtension.HideCommonEntity((BaseObject) prefabGO);
          LogManager.SkillLogError((SkillComponentBase) this, "预警射线：prefab上没有`LineRenderer`");
        }
        else
        {
          this.R_Direction = this.R_Direction ?? new SharedPVector3();
          GameObject startGO = Utility.GetByChooseTarget((SkillComponentBase) this, this.StartPos, this.StartPointType);
          GameObject endGO = Utility.GetByChooseTarget((SkillComponentBase) this, this.Target, this.TargetPointType);
          if ((UnityEngine.Object) startGO == (UnityEngine.Object) null || (UnityEngine.Object) endGO == (UnityEngine.Object) null)
          {
            Debug.LogError((object) $"预警射线：找不到起点或者终点目标: {this.StartPos}, {this.Target}");
          }
          else
          {
            Vector3 dummyPosition = endGO.transform.position;
            int maxDistance = 9999;
            bool isSetActive = false;
            ONUpdate();
            // ISSUE: method pointer
            this._coHandle = Timing.CallContinuously((float) this.LifeTime.Value / 1000f, new Action(ONUpdate), new Action(() =>
            {
              if (((UnityEngine.Object) this._go == (UnityEngine.Object) null))
              return;
              EntityExtension.HideCommonEntity(this._go);
              this._go = (BaseObject) null;
            }));
            this._go = (BaseObject) prefabGO;

            void ONUpdate()
            {
              if (!isSetActive)
              {
                isSetActive = true;
                prefabGO.gameObject.CustomActive(true);
              }
              dummyPosition = Vector3.MoveTowards(dummyPosition, endGO.transform.position, this.Speed.Value * this.DeltaTime);
              Vector3 position = startGO.transform.position;
              Vector3 normalized = (dummyPosition - position).normalized;
              RaycastHit hitInfo;
              Vector3 vector3 = Utility.ColliderCast(position, normalized, (Collider) null, (int) this.impactLayers, (float) maxDistance, out hitInfo) ? hitInfo.point : dummyPosition + normalized * (float) maxDistance;
              lineRender.SetPositions(new Vector3[2]
              {
                position,
                vector3
              });
              this.R_Direction.Value = vector3 - position;
              this.R_EndPosition?.SetValue(vector3);
            }
          }
        }
      }));
  }
}
