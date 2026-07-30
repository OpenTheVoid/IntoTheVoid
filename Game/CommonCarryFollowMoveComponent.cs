// Decompiled with JetBrains decompiler
// Type: CommonCarryFollowMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class CommonCarryFollowMoveComponent : CommonComponentBase
{
  public CommonCarryFollowMoveComponent.ActionType actionType;
  public SharedPBeUnit TargetBeUnit;
  public SharedPBeUnit CarryBeUnit;
  public SharedPBeUnitList CarryBeUnitGroup;
  public SharedPBool FollowRot;
  private BeUnit target;
  private List<BeUnit> CarryTargetGroup;

  public override void EditorInit()
  {
    this.actionType = CommonCarryFollowMoveComponent.ActionType.注册携带移动事件;
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.CarryBeUnit = SharedPBeUnit.Acquire();
    this.CarryBeUnitGroup = SharedPBeUnitList.Acquire();
    this.FollowRot = SharedPBool.Acquire();
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.CarryBeUnit?.SafeSetReferenceID(uid);
    this.CarryBeUnitGroup?.SafeSetReferenceID(uid);
    this.FollowRot?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCarryFollowMoveComponent followMoveComponent = ReferencePool.Acquire<CommonCarryFollowMoveComponent>();
    followMoveComponent.actionType = this.actionType;
    followMoveComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    followMoveComponent.CarryBeUnit = this.CarryBeUnit?.Copy();
    followMoveComponent.CarryBeUnitGroup = this.CarryBeUnitGroup?.Copy();
    followMoveComponent.FollowRot = this.FollowRot?.Copy();
    return (IComponent) followMoveComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPBeUnit carryBeUnit = this.CarryBeUnit;
    if (carryBeUnit != null)
      ((IReference) carryBeUnit).Release();
    SharedPBeUnitList carryBeUnitGroup = this.CarryBeUnitGroup;
    if (carryBeUnitGroup != null)
      ((IReference) carryBeUnitGroup).Release();
    SharedPBool followRot = this.FollowRot;
    if (followRot == null)
      return;
    ((IReference) followRot).Release();
  }

  public override bool OnEnter()
  {
    this.target = this.TargetBeUnit.Value;
    if (this.CarryBeUnitGroup.Value == null)
    {
      if (this.CarryBeUnit.Value == null)
      {
        Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用主体携带移动组件,被携带客体配置为空！"));
        return false;
      }
      this.CarryTargetGroup = new List<BeUnit>(1);
      this.CarryTargetGroup.Add(this.CarryBeUnit.Value);
    }
    else
    {
      this.CarryTargetGroup = this.CarryBeUnitGroup.Value;
      this.CarryTargetGroup.Add(this.CarryBeUnit.Value);
    }
    if (this.target == null)
    {
      Debug.LogError((object) (this.OwnerExcelID.ToString() + "通用主体携带移动组件,主体配置为空！"));
      return false;
    }
    switch (this.actionType)
    {
      case CommonCarryFollowMoveComponent.ActionType.注册携带移动事件:
        GameEventManager.AddGameEvent<GameEventCarryMove>((BaseUnit) this.target);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<List<BeUnit>, bool, bool>((object) this.target, "GameEventCarryMove", this.CarryTargetGroup, this.FollowRot.Value, true);
        return true;
      case CommonCarryFollowMoveComponent.ActionType.注销携带移动事件:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<List<BeUnit>, bool, bool>((object) this.target, "GameEventCarryMove", this.CarryTargetGroup, this.FollowRot.Value, false);
        return true;
      default:
        return true;
    }
  }

  public enum ActionType : byte
  {
    注册携带移动事件,
    注销携带移动事件,
  }
}
