// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Data.BehaviorData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Data;

public static class BehaviorData
{
  public static void SetDistance(
    BeUnit unit,
    DistanceType type,
    ref SharedFloat distance,
    int index = 0)
  {
    switch (type)
    {
      case DistanceType.Attr:
        distance.Value = unit.GetAttrValue(AttributeType.EnmSeek, AttributeStateType.Final, false);
        break;
      case DistanceType.IndexedSkill:
        distance.Value = unit.GetSkillRange(index);
        break;
    }
  }

  public static void SetSpeed(BeUnit unit, SpeedType type, ref SharedFloat speed, int index = 0)
  {
    switch (type)
    {
      case SpeedType.MoveSpd:
        speed.Value = unit.GetAttrValue(AttributeType.EnmMoveSpd, AttributeStateType.Final, false);
        break;
      case SpeedType.RunSpd:
        speed.Value = unit.GetRunSpd(index);
        break;
    }
  }

  public static bool SetTarget(
    TargetType type,
    ref Vector3 mTargetPosition,
    GameObject target = null,
    string areaName = "",
    Vector3 targetPos = default (Vector3))
  {
    switch (type)
    {
      case TargetType.根据目标:
        if ((Object) target == (Object) null)
          return false;
        mTargetPosition = target.transform.position;
        break;
      case TargetType.根据Area获取:
        mTargetPosition = Singleton<MapManager>.instance.activeRoom.areaCtrl.GetSpawnerGroupByName(areaName).GetTargetSpawner().GetLocation().SpawnPosition;
        break;
      case TargetType.根据位置:
        if (targetPos == new Vector3())
          return false;
        mTargetPosition = targetPos;
        break;
      case TargetType.相机方向:
        int impactLayers = ~(1 << LayerMask.NameToLayer("Character") | 1 << LayerMask.NameToLayer("cs") | 1 << LayerMask.NameToLayer("Default"));
        mTargetPosition = Utility.GetCrosshairTargetPoint((LayerMask) impactLayers);
        break;
      case TargetType.当前主角方向:
        SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
        if (character != null)
        {
          mTargetPosition = character.beObject.transform.position + character.beObject.transform.forward * 10f;
          Debug.DrawLine(character.beObject.transform.position, mTargetPosition, Color.cyan);
          break;
        }
        break;
    }
    return true;
  }
}
