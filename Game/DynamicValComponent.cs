// Decompiled with JetBrains decompiler
// Type: DynamicValComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class DynamicValComponent : EntityComponentBase
{
  public SharedPFloat[] ValList;

  public override void OnAwake(int uid)
  {
    SharedPFloat[] valList = this.ValList;
    if (valList == null)
      return;
    valList.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DynamicValComponent dynamicValComponent = ReferencePool.Acquire<DynamicValComponent>();
    SharedPFloat[] valList = this.ValList;
    dynamicValComponent.ValList = valList != null ? valList.Copy() : (SharedPFloat[]) null;
    return (IComponent) dynamicValComponent;
  }

  public override void Clear()
  {
    SharedPFloat[] valList = this.ValList;
    if (valList == null)
      return;
    valList.Release();
  }

  public override bool OnEnter()
  {
    if (this.ValList == null)
      return false;
    for (int index = 0; index < this.ValList.Length; ++index)
    {
      if (this.ValList[index] != null)
      {
        try
        {
          this.ValList[index].SetParamsValue((object) this.m_Entity.Composer.GetVal(index));
        }
        catch (Exception ex)
        {
          LogManager.LogError($"ERROR [获取编排Val值] SelfID: {this.OwnerExcelID} Index: {index}, ValList.length:{this.ValList.Length} ");
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
