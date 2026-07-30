// Decompiled with JetBrains decompiler
// Type: CommonDynamicParamsDebugComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonDynamicParamsDebugComponent : CommonComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<CommonDynamicParamsDebugComponent>();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (!Application.isEditor || context == null)
      return;
    DynamicParamsPool.LogParams(context.ExcelID, context.UID);
  }

  public override bool OnEnter()
  {
    if (!Application.isEditor)
      return false;
    this.GetUnitDynamicParams();
    return true;
  }

  public override bool OnExit() => true;

  private string GetUnitDynamicParams()
  {
    return this.Self == null ? $"BaseUnitUid {this.UID} Self is null" : DynamicParamsPool.LogParams(this.Self.ExcelID, this.UID);
  }
}
