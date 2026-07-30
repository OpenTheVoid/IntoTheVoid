// Decompiled with JetBrains decompiler
// Type: CommonExecuteQusetEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class CommonExecuteQusetEventComponent : CommonComponentBase
{
  public SharedPString EventName;
  public SharedPInt Va1;
  public SharedPInt Va2;
  public SharedPInt Va3;
  public SharedPInt Va4;
  public SharedPInt Va5;

  public override void OnAwake(int uid)
  {
    this.EventName?.SafeSetReferenceID(uid);
    this.Va1?.SafeSetReferenceID(uid);
    this.Va2?.SafeSetReferenceID(uid);
    this.Va3?.SafeSetReferenceID(uid);
    this.Va4?.SafeSetReferenceID(uid);
    this.Va5?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonExecuteQusetEventComponent qusetEventComponent = ReferencePool.Acquire<CommonExecuteQusetEventComponent>();
    qusetEventComponent.EventName = this.EventName?.Copy();
    qusetEventComponent.Va1 = this.Va1?.Copy();
    qusetEventComponent.Va2 = this.Va2?.Copy();
    qusetEventComponent.Va3 = this.Va3?.Copy();
    qusetEventComponent.Va4 = this.Va4?.Copy();
    qusetEventComponent.Va5 = this.Va5?.Copy();
    return (IComponent) qusetEventComponent;
  }

  public override void Clear()
  {
    SharedPString eventName = this.EventName;
    if (eventName != null)
      ((IReference) eventName).Release();
    SharedPInt va1 = this.Va1;
    if (va1 != null)
      ((IReference) va1).Release();
    SharedPInt va2 = this.Va2;
    if (va2 != null)
      ((IReference) va2).Release();
    SharedPInt va3 = this.Va3;
    if (va3 != null)
      ((IReference) va3).Release();
    SharedPInt va4 = this.Va4;
    if (va4 != null)
      ((IReference) va4).Release();
    SharedPInt va5 = this.Va5;
    if (va5 == null)
      return;
    ((IReference) va5).Release();
  }

  public override bool OnEnter()
  {
    if (this.EventName?.Value == null)
      return false;
    string str = this.EventName.Value;
    SharedPInt va1 = this.Va1;
    int num1 = va1 != null ? va1.Value : 0;
    SharedPInt va2 = this.Va2;
    int num2 = va2 != null ? va2.Value : 0;
    SharedPInt va3 = this.Va3;
    int num3 = va3 != null ? va3.Value : 0;
    SharedPInt va4 = this.Va4;
    int num4 = va4 != null ? va4.Value : 0;
    SharedPInt va5 = this.Va5;
    int num5 = va5 != null ? va5.Value : 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(str, num1, num2, num3, num4, num5);
    return true;
  }

  public override bool OnExit() => true;
}
