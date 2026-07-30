// Decompiled with JetBrains decompiler
// Type: GetEntityRealtimeValComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class GetEntityRealtimeValComponent : EntityComponentBase
{
  public SharedPFloat R_Val1;
  public SharedPFloat R_Val2;
  public SharedPFloat R_Val3;
  public SharedPFloat R_Val4;
  public SharedPFloat R_Val5;
  public SharedPFloat R_Val6;
  public SharedPFloat R_Val7;
  public SharedPFloat R_Val8;
  public SharedPFloat R_Val9;
  public SharedPFloat R_Val10;
  public SharedPFloat R_Val11;
  public SharedPFloat R_Val12;
  public SharedPFloat R_Val13;
  public SharedPFloat R_Val14;
  public SharedPFloat R_Val15;

  public override void EditorInit()
  {
    this.R_Val1 = SharedPFloat.Acquire();
    this.R_Val2 = SharedPFloat.Acquire();
    this.R_Val3 = SharedPFloat.Acquire();
    this.R_Val4 = SharedPFloat.Acquire();
    this.R_Val5 = SharedPFloat.Acquire();
    this.R_Val6 = SharedPFloat.Acquire();
    this.R_Val7 = SharedPFloat.Acquire();
    this.R_Val8 = SharedPFloat.Acquire();
    this.R_Val9 = SharedPFloat.Acquire();
    this.R_Val10 = SharedPFloat.Acquire();
    this.R_Val11 = SharedPFloat.Acquire();
    this.R_Val12 = SharedPFloat.Acquire();
    this.R_Val13 = SharedPFloat.Acquire();
    this.R_Val14 = SharedPFloat.Acquire();
    this.R_Val15 = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_Val1?.SafeSetReferenceID(uid);
    this.R_Val2?.SafeSetReferenceID(uid);
    this.R_Val3?.SafeSetReferenceID(uid);
    this.R_Val4?.SafeSetReferenceID(uid);
    this.R_Val5?.SafeSetReferenceID(uid);
    this.R_Val6?.SafeSetReferenceID(uid);
    this.R_Val7?.SafeSetReferenceID(uid);
    this.R_Val8?.SafeSetReferenceID(uid);
    this.R_Val9?.SafeSetReferenceID(uid);
    this.R_Val10?.SafeSetReferenceID(uid);
    this.R_Val11?.SafeSetReferenceID(uid);
    this.R_Val12?.SafeSetReferenceID(uid);
    this.R_Val13?.SafeSetReferenceID(uid);
    this.R_Val14?.SafeSetReferenceID(uid);
    this.R_Val15?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetEntityRealtimeValComponent realtimeValComponent = ReferencePool.Acquire<GetEntityRealtimeValComponent>();
    realtimeValComponent.R_Val1 = this.R_Val1?.Copy();
    realtimeValComponent.R_Val2 = this.R_Val2?.Copy();
    realtimeValComponent.R_Val3 = this.R_Val3?.Copy();
    realtimeValComponent.R_Val4 = this.R_Val4?.Copy();
    realtimeValComponent.R_Val5 = this.R_Val5?.Copy();
    realtimeValComponent.R_Val6 = this.R_Val6?.Copy();
    realtimeValComponent.R_Val7 = this.R_Val7?.Copy();
    realtimeValComponent.R_Val8 = this.R_Val8?.Copy();
    realtimeValComponent.R_Val9 = this.R_Val9?.Copy();
    realtimeValComponent.R_Val10 = this.R_Val10?.Copy();
    realtimeValComponent.R_Val11 = this.R_Val11?.Copy();
    realtimeValComponent.R_Val12 = this.R_Val12?.Copy();
    realtimeValComponent.R_Val13 = this.R_Val13?.Copy();
    realtimeValComponent.R_Val14 = this.R_Val14?.Copy();
    realtimeValComponent.R_Val15 = this.R_Val15?.Copy();
    return (IComponent) realtimeValComponent;
  }

  public override void Clear()
  {
    SharedPFloat rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPFloat rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPFloat rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPFloat rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPFloat rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPFloat rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPFloat rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPFloat rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPFloat rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPFloat rVal10 = this.R_Val10;
    if (rVal10 != null)
      ((IReference) rVal10).Release();
    SharedPFloat rVal11 = this.R_Val11;
    if (rVal11 != null)
      ((IReference) rVal11).Release();
    SharedPFloat rVal12 = this.R_Val12;
    if (rVal12 != null)
      ((IReference) rVal12).Release();
    SharedPFloat rVal13 = this.R_Val13;
    if (rVal13 != null)
      ((IReference) rVal13).Release();
    SharedPFloat rVal14 = this.R_Val14;
    if (rVal14 != null)
      ((IReference) rVal14).Release();
    SharedPFloat rVal15 = this.R_Val15;
    if (rVal15 == null)
      return;
    ((IReference) rVal15).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || (Object) this.m_Entity.beObject == (Object) null)
      return false;
    IGameEvent specifyGameEvents = Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.m_Entity, "GameEventAddModifyEntityVal");
    GameEventModifyEntityVal eventModifyEntityVal;
    if (specifyGameEvents == null)
    {
      eventModifyEntityVal = new GameEventModifyEntityVal();
      GameEventManager.AddGameEvent((BaseUnit) this.m_Entity, (IGameEvent) eventModifyEntityVal);
    }
    else
      eventModifyEntityVal = (GameEventModifyEntityVal) specifyGameEvents;
    this.R_Val1?.SetValue(eventModifyEntityVal.GetVal(1));
    this.R_Val2?.SetValue(eventModifyEntityVal.GetVal(2));
    this.R_Val3?.SetValue(eventModifyEntityVal.GetVal(3));
    this.R_Val4?.SetValue(eventModifyEntityVal.GetVal(4));
    this.R_Val5?.SetValue(eventModifyEntityVal.GetVal(5));
    this.R_Val6?.SetValue(eventModifyEntityVal.GetVal(6));
    this.R_Val7?.SetValue(eventModifyEntityVal.GetVal(7));
    this.R_Val8?.SetValue(eventModifyEntityVal.GetVal(8));
    this.R_Val9?.SetValue(eventModifyEntityVal.GetVal(9));
    this.R_Val10?.SetValue(eventModifyEntityVal.GetVal(10));
    this.R_Val11?.SetValue(eventModifyEntityVal.GetVal(11));
    this.R_Val12?.SetValue(eventModifyEntityVal.GetVal(12));
    this.R_Val13?.SetValue(eventModifyEntityVal.GetVal(13));
    this.R_Val14?.SetValue(eventModifyEntityVal.GetVal(14));
    this.R_Val15?.SetValue(eventModifyEntityVal.GetVal(15));
    return true;
  }

  public override bool OnExit() => true;
}
