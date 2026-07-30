// Decompiled with JetBrains decompiler
// Type: CommonDynamicParamsContextComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class CommonDynamicParamsContextComponent : CommonComponentBase
{
  public SharedParams[] DestParamsList;
  public SharedPBeUnit TargetParams;

  public override void EditorInit()
  {
    this.DestParamsList = new SharedParams[1];
    this.DestParamsList[0] = (SharedParams) new SharedPFloat();
  }

  public override void OnAwake(int uid)
  {
    SharedParams[] destParamsList = this.DestParamsList;
    if (destParamsList != null)
      destParamsList.SafeSetReferenceID(uid);
    this.TargetParams?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDynamicParamsContextComponent contextComponent = ReferencePool.Acquire<CommonDynamicParamsContextComponent>();
    SharedParams[] destParamsList = this.DestParamsList;
    contextComponent.DestParamsList = destParamsList != null ? destParamsList.Copy() : (SharedParams[]) null;
    contextComponent.TargetParams = this.TargetParams?.Copy();
    return (IComponent) contextComponent;
  }

  public override void Clear()
  {
    SharedParams[] destParamsList = this.DestParamsList;
    if (destParamsList != null)
      destParamsList.Release();
    SharedPBeUnit targetParams = this.TargetParams;
    if (targetParams == null)
      return;
    ((IReference) targetParams).Release();
  }

  public override bool OnEnter()
  {
    if (this.DestParamsList == null)
      return false;
    if (this.Type == ComponentType.Entity && this.Self is EntityUnit self1)
      this.TargetParams?.SetValue(self1.TargetParmas);
    if (this.Self is IPassOnDynamicParams self2)
    {
      if (self2.SharedDestParamsArray == null)
      {
        LogManager.LogError($"{this.Self.ExcelID} [动态参数接收]   动参未配置 SharedDestParamsArray = null");
        return false;
      }
      SharedParams[] destParamsArray = self2.SharedDestParamsArray.DestParamsArray;
      if (destParamsArray == null)
      {
        LogManager.LogError($"{this.Self.ExcelID} [动态参数接收]   动参未配置 sourceParamsList = null");
        return false;
      }
      for (int index = 0; index < destParamsArray.Length; ++index)
      {
        if (destParamsArray[index] != null && index < this.DestParamsList.Length)
        {
          if (this.DestParamsList[index] != null)
          {
            try
            {
              this.DestParamsList[index].SetParamsValue(destParamsArray[index].GetParamsValue());
            }
            catch (Exception ex)
            {
              LogManager.LogError($"ERROR [动态参数接收] SelfID: {this.Self.ExcelID} Index: {index}, LaseID:{destParamsArray[index].ID} params:{destParamsArray[index].GetParamsValue()} error: 【{ex}】");
            }
          }
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
