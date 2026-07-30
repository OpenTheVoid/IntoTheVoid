// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Flash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("闪现")]
[TaskCategory("Movement")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}PatrolIcon.png")]
[Serializable]
public class Flash : IAstarAIMovement
{
  [Header("目标点类型")]
  public Flash.TargetPosType targetPosType;
  [Header("固定目标点")]
  public SharedVector3 TargetPos;
  [Header("摄像机局部坐标")]
  public SharedVector3 LocalPosOffset;
  [Header("闪现安全距离")]
  public SharedFloat SafeDistance = (SharedFloat) 10f;
  [Header("闪现前特效ID")]
  public SharedInt FlashEffectIDStart;
  [Header("闪现前特效ID持续时长")]
  public SharedInt FlashEffectIDStartDutaion;
  [Header("闪现前特效ID缩放")]
  public SharedVector3 StartEffectScale;
  [Header("闪现后特效ID")]
  public SharedInt FlashEffectIDEnd;
  [Header("闪现后特效ID持续时长")]
  public SharedInt FlashEffectIDEndDutaion;
  [Header("闪现后特效ID缩放")]
  public SharedVector3 EndEffectScale;
  private BeAIObject _beAIObject;

  public override void OnAwake()
  {
    this._beAIObject = this.gameObject.GetComponent<BeAIObject>();
    base.OnAwake();
  }

  public override TaskStatus OnUpdate()
  {
    Vector3 vector3 = Vector3.zero;
    switch (this.targetPosType)
    {
      case Flash.TargetPosType.固定点:
        vector3 = this.TargetPos.Value;
        break;
      case Flash.TargetPosType.根据摄像机位置选点:
        vector3 = (Matrix4x4.TRS(Vector3.zero, (Camera.main.transform.rotation with
        {
          x = 0.0f,
          z = 0.0f
        }).normalized, Vector3.one).MultiplyPoint3x4(this.LocalPosOffset.Value) + Camera.main.transform.position).AstarPosFixed(false);
        break;
    }
    if ((double) (vector3 - this._beAIObject.transform.position).magnitude <= (double) this.SafeDistance.Value)
    {
      Debug.LogWarning((object) "行为树闪现组件，闪现距离过短！不会执行！");
      return TaskStatus.Failure;
    }
    if ((UnityEngine.Object) this._beAIObject != (UnityEngine.Object) null && this.FlashEffectIDStart != null && this.FlashEffectIDStart.Value != 0)
    {
      BeAIObject beAiObject = this._beAIObject;
      int effectID = this.FlashEffectIDStart.Value;
      SharedInt effectIdStartDutaion = this.FlashEffectIDStartDutaion;
      int duration = effectIdStartDutaion != null ? effectIdStartDutaion.Value : 2000;
      SharedVector3 startEffectScale = this.StartEffectScale;
      Vector3 multScale = startEffectScale != null ? startEffectScale.Value : Vector3.one;
      this.CreatEffect((BeObject) beAiObject, effectID, duration, multScale);
    }
    this.agent.Teleport(vector3, true);
    if ((UnityEngine.Object) this._beAIObject != (UnityEngine.Object) null && this.FlashEffectIDEnd != null && this.FlashEffectIDEnd.Value != 0)
    {
      BeAIObject beAiObject = this._beAIObject;
      int effectID = this.FlashEffectIDEnd.Value;
      SharedInt effectIdEndDutaion = this.FlashEffectIDEndDutaion;
      int duration = effectIdEndDutaion != null ? effectIdEndDutaion.Value : 2000;
      SharedVector3 endEffectScale = this.EndEffectScale;
      Vector3 multScale = endEffectScale != null ? endEffectScale.Value : Vector3.one;
      this.CreatEffect((BeObject) beAiObject, effectID, duration, multScale);
    }
    return TaskStatus.Success;
  }

  private void CreatEffect(BeObject beObject, int effectID, int duration, Vector3 multScale)
  {
    Vector3 vector3 = beObject.gameObject.transform.localScale.x * multScale;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = effectID,
      Position = beObject.GetPointPos(TPSData.PointType.chest),
      Rotation = beObject.transform.rotation,
      Scale = vector3,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = (float) duration / 1000f,
      OriginalCreator = beObject.beUnit
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public override void OnDrawGizmos()
  {
  }

  public override void OnReset()
  {
    base.OnReset();
    this._beAIObject = (BeAIObject) null;
  }

  public enum TargetPosType : byte
  {
    固定点,
    根据摄像机位置选点,
  }
}
