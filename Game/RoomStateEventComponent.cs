// Decompiled with JetBrains decompiler
// Type: RoomStateEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
public class RoomStateEventComponent : EntityComponentBase
{
  public RoomStateEventComponent.IRoomStateEvent[] Func;
  private RoomBase roomBase;

  public override void OnAwake(int uid)
  {
    RoomStateEventComponent.IRoomStateEvent[] func = this.Func;
    if (func == null)
      return;
    func.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RoomStateEventComponent stateEventComponent = ReferencePool.Acquire<RoomStateEventComponent>();
    RoomStateEventComponent.IRoomStateEvent[] func = this.Func;
    stateEventComponent.Func = func != null ? func.Copy() : (RoomStateEventComponent.IRoomStateEvent[]) null;
    return (IComponent) stateEventComponent;
  }

  public override void Clear()
  {
    RoomStateEventComponent.IRoomStateEvent[] func = this.Func;
    if (func == null)
      return;
    func.Release();
  }

  public override bool OnEnter()
  {
    this.roomBase = this.m_Entity.RoomBase;
    if (this.roomBase != null)
      return true;
    LogManager.LogError($"roominfo RoomStateEventCompent 组件配置错误 没有对应的房间信息 uid={this.m_Entity.UID} name= m_Entity.beObject.name");
    return false;
  }

  private void RoomStateEvent(RoomBase room)
  {
  }

  public override bool OnExit() => true;

  public interface IRoomStateEvent : 
    IDynamicReference,
    IDynamicCopy<RoomStateEventComponent.IRoomStateEvent>,
    IReference
  {
    void Invoke(EntityUnit entity, RoomState curState);
  }

  public class RoomStateComp_DestroyEffect : 
    RoomStateEventComponent.IRoomStateEvent,
    IDynamicReference,
    IDynamicCopy<RoomStateEventComponent.IRoomStateEvent>,
    IReference
  {
    public SharedPInt destroyResID;
    public RoomState roomState;

    public void SafeSetReferenceID(int id) => this.destroyResID?.SafeSetReferenceID(id);

    public RoomStateEventComponent.IRoomStateEvent Copy()
    {
      return (RoomStateEventComponent.IRoomStateEvent) new RoomStateEventComponent.RoomStateComp_DestroyEffect()
      {
        destroyResID = this.destroyResID?.Copy(),
        roomState = this.roomState
      };
    }

    public void Invoke(EntityUnit entity, RoomState curState)
    {
      if ((this.roomState & curState) == RoomState.Null || entity == null || this.destroyResID.Value <= 0)
        return;
      entity.DestroyEffect(this.destroyResID.Value, int.MaxValue);
    }

    public void Clear()
    {
      SharedPInt destroyResId = this.destroyResID;
      if (destroyResId == null)
        return;
      ((IReference) destroyResId).Release();
    }
  }

  public class RoomStateComp_DoorState : 
    RoomStateEventComponent.IRoomStateEvent,
    IDynamicReference,
    IDynamicCopy<RoomStateEventComponent.IRoomStateEvent>,
    IReference
  {
    public ICompAnimation lockAnimationData;
    public ICompAnimation unLockAnimationData;
    public RoomState lockState;
    public RoomState unLockRoomState;

    public void SafeSetReferenceID(int id)
    {
      this.lockAnimationData?.SafeSetReferenceID(id);
      this.unLockAnimationData?.SafeSetReferenceID(id);
    }

    public RoomStateEventComponent.IRoomStateEvent Copy()
    {
      return (RoomStateEventComponent.IRoomStateEvent) new RoomStateEventComponent.RoomStateComp_DoorState()
      {
        lockAnimationData = this.lockAnimationData?.Copy(),
        unLockAnimationData = this.unLockAnimationData?.Copy(),
        lockState = this.lockState,
        unLockRoomState = this.unLockRoomState
      };
    }

    public void Invoke(EntityUnit entity, RoomState curState)
    {
      RoomBase roomBase = entity.RoomBase;
      ICompAnimation compAnimation = (this.lockState & curState) != RoomState.Null ? this.lockAnimationData : ((this.lockState & roomBase.curRoomState) != RoomState.Null ? this.unLockAnimationData : (ICompAnimation) null);
    }

    public void Clear()
    {
      ICompAnimation lockAnimationData1 = this.lockAnimationData;
      if (lockAnimationData1 != null)
        ((IReference) lockAnimationData1).Release();
      ICompAnimation lockAnimationData2 = this.unLockAnimationData;
      if (lockAnimationData2 == null)
        return;
      ((IReference) lockAnimationData2).Release();
    }
  }

  public class RoomStateComp_PlayAnimation : 
    RoomStateEventComponent.IRoomStateEvent,
    IDynamicReference,
    IDynamicCopy<RoomStateEventComponent.IRoomStateEvent>,
    IReference
  {
    public ICompAnimation animationData;
    public RoomState roomState;

    public void SafeSetReferenceID(int id) => this.animationData?.SafeSetReferenceID(id);

    public RoomStateEventComponent.IRoomStateEvent Copy()
    {
      return (RoomStateEventComponent.IRoomStateEvent) new RoomStateEventComponent.RoomStateComp_PlayAnimation()
      {
        animationData = this.animationData?.Copy(),
        roomState = this.roomState
      };
    }

    public void Invoke(EntityUnit entity, RoomState curState)
    {
      if ((this.roomState & curState) == RoomState.Null || entity == null || (Object) entity.beObject == (Object) null)
        return;
      if (this.animationData == null)
      {
        Debug.LogError((object) $"实体[{entity.ExcelID}] 缺少动画数据配置");
      }
      else
      {
        Animator component = entity.beObject.GetComponent<Animator>();
        if ((Object) component == (Object) null)
          Debug.LogError((object) $"实体[{entity.ExcelID}] 缺少组件 <Animator>");
        else
          this.animationData.PlayAnimator(entity, component);
      }
    }

    public void Clear()
    {
      ICompAnimation animationData = this.animationData;
      if (animationData == null)
        return;
      ((IReference) animationData).Release();
    }
  }
}
