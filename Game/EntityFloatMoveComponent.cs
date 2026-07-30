// Decompiled with JetBrains decompiler
// Type: EntityFloatMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EntityFloatMoveComponent : EntityComponentBase
{
  public SharedPFloat HorizontalVelocity;
  public SharedPFloat MaxVerticalVelocity;
  public SharedPFloat VertAccelerate;
  public SharedPFloat Radius;
  public SharedPFloat Height;
  public SharedPFloat CushionHeight;
  public MyLayerMask Layer;
  private CoroutineHandle timer;
  private float curVertV;
  private DrawSystemMesh sphere;

  public override void EditorInit()
  {
    this.HorizontalVelocity = SharedPFloat.Acquire();
    this.MaxVerticalVelocity = SharedPFloat.Acquire();
    this.VertAccelerate = SharedPFloat.Acquire();
    this.Radius = SharedPFloat.Acquire();
    this.Height = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.HorizontalVelocity?.SafeSetReferenceID(uid);
    this.MaxVerticalVelocity?.SafeSetReferenceID(uid);
    this.VertAccelerate?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.Height?.SafeSetReferenceID(uid);
    this.CushionHeight?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityFloatMoveComponent floatMoveComponent = ReferencePool.Acquire<EntityFloatMoveComponent>();
    floatMoveComponent.HorizontalVelocity = this.HorizontalVelocity?.Copy();
    floatMoveComponent.MaxVerticalVelocity = this.MaxVerticalVelocity?.Copy();
    floatMoveComponent.VertAccelerate = this.VertAccelerate?.Copy();
    floatMoveComponent.Radius = this.Radius?.Copy();
    floatMoveComponent.Height = this.Height?.Copy();
    floatMoveComponent.CushionHeight = this.CushionHeight?.Copy();
    floatMoveComponent.Layer = this.Layer;
    return (IComponent) floatMoveComponent;
  }

  public override void Clear()
  {
    SharedPFloat horizontalVelocity = this.HorizontalVelocity;
    if (horizontalVelocity != null)
      ((IReference) horizontalVelocity).Release();
    SharedPFloat verticalVelocity = this.MaxVerticalVelocity;
    if (verticalVelocity != null)
      ((IReference) verticalVelocity).Release();
    SharedPFloat vertAccelerate = this.VertAccelerate;
    if (vertAccelerate != null)
      ((IReference) vertAccelerate).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPFloat height = this.Height;
    if (height != null)
      ((IReference) height).Release();
    SharedPFloat cushionHeight = this.CushionHeight;
    if (cushionHeight == null)
      return;
    ((IReference) cushionHeight).Release();
  }

  public override bool OnEnter()
  {
    if (this.HorizontalVelocity == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 实体贴地移动组件的水平速度为空");
      return false;
    }
    if (this.MaxVerticalVelocity == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 实体贴地移动组件的下落最大速度为空");
      return false;
    }
    if (this.VertAccelerate == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 实体贴地移动组件的下落加速度为空");
      return false;
    }
    if (this.Radius == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 实体贴地移动组件的球体半径为空");
      return false;
    }
    if (this.Height == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 实体贴地移动组件的悬浮高度为空");
      return false;
    }
    float horiV = this.HorizontalVelocity.GetValue();
    float maxVertV = Mathf.Abs(this.MaxVerticalVelocity.GetValue());
    float vertAccelerate = Mathf.Abs(this.VertAccelerate.GetValue());
    float radius = this.Radius.GetValue();
    float height = this.Height.GetValue();
    SharedPFloat cushionHeight1 = this.CushionHeight;
    float cushionHeight = (float) (cushionHeight1 != null ? (double) cushionHeight1.GetValue() : 0.0);
    Transform transform = (UnityEngine.Object) this.m_EntityGO != (UnityEngine.Object) null ? this.m_EntityGO.transform : (Transform) null;
    this.curVertV = 0.0f;
    this.timer = Timing.CallContinuously(float.MaxValue, (Action) (() =>
    {
      if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
        return;
      Vector3 position = transform.position;
      Vector3 direction = transform.forward * horiV;
      RaycastHit hitInfo1;
      if (Physics.SphereCast(position, radius, Vector3.down, out hitInfo1, height + cushionHeight, 1 << LayerManager.MovingPlatform, QueryTriggerInteraction.Ignore))
      {
        float b = hitInfo1.point.y + height;
        direction.y = (Mathf.Lerp(position.y, b, maxVertV * Time.deltaTime) - position.y) / Time.deltaTime;
        this.curVertV = 0.0f;
      }
      else
      {
        this.curVertV += vertAccelerate * Time.deltaTime;
        this.curVertV = Mathf.Min(this.curVertV, maxVertV);
        direction.y = -this.curVertV;
      }
      RaycastHit hitInfo2;
      if (Physics.SphereCast(position, radius, direction, out hitInfo2, Vector3.Magnitude(direction * Time.deltaTime), (int) this.Layer, QueryTriggerInteraction.Ignore))
      {
        transform.position += direction.normalized * hitInfo2.distance;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) transform.gameObject, "OnEntityCollision", hitInfo2.collider, hitInfo2.point, direction);
      }
      else
        transform.position += direction * Time.deltaTime;
      if (GlobalConfig.instance.drawGizmos)
      {
        if (this.sphere == null)
          this.sphere = DrawInGame.DrawSphere(transform.position, radius, DrawType.Outline);
        this.sphere.obj.transform.position = transform.position;
      }
      else
      {
        Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Sphere, this.sphere);
        this.sphere = (DrawSystemMesh) null;
      }
    }));
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this.timer);
    Singleton<DrawSystemPool>.instance.HideDrawMesh(MeshType.Sphere, this.sphere);
    this.sphere = (DrawSystemMesh) null;
    return true;
  }
}
