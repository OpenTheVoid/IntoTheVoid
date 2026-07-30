// Decompiled with JetBrains decompiler
// Type: ExecuteSendEntityUniversalEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using Protos;
using System;
using TPS.RunTime;
using TPS.Utility;

#nullable disable
public class ExecuteSendEntityUniversalEventComponent : CommonComponentBase
{
  public SharedPInt EventID;
  public SharedPInt Arg1;
  public SharedPInt Arg2;
  public SharedPInt Arg3;
  public SharedPInt Arg4;
  public SharedPInt Arg5;

  public override void OnAwake(int uid)
  {
    this.EventID?.SafeSetReferenceID(uid);
    this.Arg1?.SafeSetReferenceID(uid);
    this.Arg2?.SafeSetReferenceID(uid);
    this.Arg3?.SafeSetReferenceID(uid);
    this.Arg4?.SafeSetReferenceID(uid);
    this.Arg5?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ExecuteSendEntityUniversalEventComponent universalEventComponent = ReferencePool.Acquire<ExecuteSendEntityUniversalEventComponent>();
    universalEventComponent.EventID = this.EventID?.Copy();
    universalEventComponent.Arg1 = this.Arg1?.Copy();
    universalEventComponent.Arg2 = this.Arg2?.Copy();
    universalEventComponent.Arg3 = this.Arg3?.Copy();
    universalEventComponent.Arg4 = this.Arg4?.Copy();
    universalEventComponent.Arg5 = this.Arg5?.Copy();
    return (IComponent) universalEventComponent;
  }

  public override void Clear()
  {
    SharedPInt eventId = this.EventID;
    if (eventId != null)
      ((IReference) eventId).Release();
    SharedPInt reference1 = this.Arg1;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPInt reference2 = this.Arg2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPInt reference3 = this.Arg3;
    if (reference3 != null)
      ((IReference) reference3).Release();
    SharedPInt reference4 = this.Arg4;
    if (reference4 != null)
      ((IReference) reference4).Release();
    SharedPInt reference5 = this.Arg5;
    if (reference5 == null)
      return;
    ((IReference) reference5).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt eventId = this.EventID;
    int eventID = eventId != null ? eventId.GetValue() : 0;
    SharedPInt sharedPint1 = this.Arg1;
    int num1 = sharedPint1 != null ? sharedPint1.GetValue() : 0;
    SharedPInt sharedPint2 = this.Arg2;
    int num2 = sharedPint2 != null ? sharedPint2.GetValue() : 0;
    SharedPInt sharedPint3 = this.Arg3;
    int num3 = sharedPint3 != null ? sharedPint3.GetValue() : 0;
    SharedPInt sharedPint4 = this.Arg4;
    int num4 = sharedPint4 != null ? sharedPint4.GetValue() : 0;
    SharedPInt sharedPint5 = this.Arg5;
    int num5 = sharedPint5 != null ? sharedPint5.GetValue() : 0;
    switch (this.Type)
    {
      case ComponentType.Entity:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>((object) this.Owner, "SendEntityUniversalEvent", eventID, num1, num2, num3, num4, num5);
        this.SendRoomEntityInfo(eventID, num1, num2, num3, num4, num5);
        break;
      case ComponentType.SKill:
        LogManager.LogError("[复合交互物派发SendEntityUniversal事件] 暂未实现技能端!!");
        break;
      case ComponentType.Buff:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>((object) this.Owner, "BeUnitSendEntityUniversalEvent", eventID, num1, num2, num3, num4, num5);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  private void SendRoomEntityInfo(int eventID, int arg1, int arg2, int arg3, int arg4, int arg5)
  {
    if (!Singleton<RoomManagerDemo>.instance.IsInTown || (double) Singleton<RoomManagerDemo>.instance.PastTime < 2.0)
      return;
    int[] numArray = new int[5]
    {
      arg1,
      arg2,
      arg3,
      arg4,
      arg5
    };
    RoomInteractiveStatus status = new RoomInteractiveStatus();
    status.ExcelID = this.Owner.ExcelID;
    status.Time = DateUtility.ConvertDataTimeLong();
    status.Param.Add(eventID);
    int index = 0;
    for (int length = numArray.Length; index < length && numArray[index] != 0; ++index)
      status.Param.Add(numArray[index]);
    RoomManagerDemo.SendSceneInteractiveChangeRequest(status);
  }

  public override bool OnExit() => true;
}
