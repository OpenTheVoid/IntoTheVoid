// Decompiled with JetBrains decompiler
// Type: TransferDoorEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

#nullable disable
public class TransferDoorEntityComponent : EntityComponentBase
{
  public SharedPVector3 offsetVec;
  public DoorType doorType;
  public TransferDoorType transferDoorType;
  public SharedPBool zFrowardDoor;
  private Collider m_collider;

  public override void OnAwake(int uid)
  {
    this.offsetVec?.SafeSetReferenceID(uid);
    this.zFrowardDoor?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    TransferDoorEntityComponent doorEntityComponent = ReferencePool.Acquire<TransferDoorEntityComponent>();
    doorEntityComponent.doorType = this.doorType;
    doorEntityComponent.transferDoorType = this.transferDoorType;
    doorEntityComponent.offsetVec = this.offsetVec?.Copy();
    doorEntityComponent.zFrowardDoor = this.zFrowardDoor?.Copy();
    return (IComponent) doorEntityComponent;
  }

  public override void Clear()
  {
    SharedPVector3 offsetVec = this.offsetVec;
    if (offsetVec != null)
      ((IReference) offsetVec).Release();
    SharedPBool zFrowardDoor = this.zFrowardDoor;
    if (zFrowardDoor == null)
      return;
    ((IReference) zFrowardDoor).Release();
  }

  public override bool OnEnter()
  {
    if ((UnityEngine.Object) this.m_collider != (UnityEngine.Object) null)
      return true;
    if ((UnityEngine.Object) this.m_EntityObj.gameObject == (UnityEngine.Object) null)
      return false;
    if (this.doorType <= DoorType.Null || this.doorType >= DoorType.MaxCount)
    {
      LogManager.LogError($"DoorType Is InValid Type={this.doorType}");
      return false;
    }
    TPS.RunTime.Singleton<MapManager>.instance.activeRoom?.RegisterTransferDoor(this.doorType, this.m_EntityObj.gameObject, this.transferDoorType);
    this.m_collider = (Collider) this.m_EntityObj.gameObject.SafeAddComponent<BoxCollider>();
    this.m_collider.enabled = true;
    this.m_collider.isTrigger = true;
    ObservableExtensions.Subscribe<Collider>(Observable.Where<Collider>(ObservableTriggerExtensions.OnTriggerEnterAsObservable((Component) this.m_collider), (Func<Collider, bool>) (other => (UnityEngine.Object) other != (UnityEngine.Object) null && LayerMaskExtensions.Contains((LayerMask) (1 << LayerManager.Character), other.gameObject.layer))), (Action<Collider>) (col => this.CharacterTransferDoor()));
    return true;
  }

  private void CharacterTransferDoor()
  {
    if ((TransferDoorType.StartType & this.transferDoorType) == (TransferDoorType) 0)
      return;
    RoomBase activeRoom = TPS.RunTime.Singleton<MapManager>.instance.activeRoom;
    if (activeRoom == null)
    {
      LogManager.LogError("没有找到当前角色所处的房间");
    }
    else
    {
      GameObject transferDoor = activeRoom.GetTransferDoor(this.doorType, this.m_EntityObj.gameObject);
      if ((UnityEngine.Object) transferDoor == (UnityEngine.Object) null)
      {
        LogManager.LogError($"@策划 没有找到 可传送的目标门 DoorType={this.doorType}");
      }
      else
      {
        Vector3 position = transferDoor.transform.position;
        if (this.offsetVec != null)
          position = transferDoor.transform.TransformPoint(this.offsetVec.Value);
        UltimateCharacterLocomotion characterLocomotion = TPS.RunTime.Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotion;
        if (!(bool) (UnityEngine.Object) characterLocomotion)
          return;
        SharedPBool zFrowardDoor = this.zFrowardDoor;
        if ((zFrowardDoor != null ? (zFrowardDoor.Value ? 1 : 0) : 0) != 0)
        {
          Quaternion rotation = Quaternion.LookRotation(transferDoor.transform.forward);
          characterLocomotion.SetPositionAndRotation(position, rotation, false, false);
        }
        else
          characterLocomotion.SetPosition(position);
        SpeedChange ability = characterLocomotion.GetAbility<SpeedChange>();
        characterLocomotion.TryStartAbility((Ability) ability);
        characterLocomotion.UpdateAbilityAnimatorParameters(true);
        if (!((UnityEngine.Object) this.m_EntityGO != (UnityEngine.Object) null))
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_EntityGO, "OnCharacterTrans");
      }
    }
  }

  public override bool OnExit()
  {
    if ((bool) (UnityEngine.Object) this.m_collider)
      this.m_collider.GetComponent<ObservableTriggerTrigger>()?.Dispose();
    this.m_collider = (Collider) null;
    return true;
  }
}
