// Decompiled with JetBrains decompiler
// Type: EnvironmentUIComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class EnvironmentUIComponent : BuffComponentBase
{
  public SharedPInt ResID;
  public SharedPInt BuffID;
  public EnvironmentUIComponent.EnvironmentUIType Type;

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.BuffID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EnvironmentUIComponent environmentUiComponent = ReferencePool.Acquire<EnvironmentUIComponent>();
    environmentUiComponent.ResID = this.ResID?.Copy();
    environmentUiComponent.BuffID = this.BuffID?.Copy();
    environmentUiComponent.Type = this.Type;
    return (IComponent) environmentUiComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPInt buffId = this.BuffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt resId = this.ResID;
    int num1 = resId != null ? resId.GetValue() : 0;
    if (num1 <= 0)
    {
      LogManager.LogError($"EnvironmentUIComponent: UI资源ID {num1} 不合法");
      return false;
    }
    SharedPInt buffId = this.BuffID;
    int num2 = buffId != null ? buffId.GetValue() : 0;
    if (num2 <= 0)
    {
      LogManager.LogError($"EnvironmentUIComponent: 对应Buff ID {num2} 不合法");
      return false;
    }
    GlobalEvent.DispatchEvent("EnvironmentUI", (object) num1, (object) this.Type, (object) num2, (object) this.m_BuffTarget);
    return true;
  }

  public override bool OnExit() => true;

  public enum EnvironmentUIType : byte
  {
    Fill,
  }
}
