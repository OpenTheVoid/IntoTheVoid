// Decompiled with JetBrains decompiler
// Type: CommonGetBuffDynamicParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetBuffDynamicParams : CommonComponentBase
{
  public SharedPBeUnit SharedPBeUnit;
  public SharedPInt BuffID;
  public SharedParams[] SaveData;

  public override void EditorInit() => this.BuffID = SharedPInt.Acquire();

  public override void OnAwake(int uid)
  {
    this.SharedPBeUnit?.SafeSetReferenceID(uid);
    this.BuffID?.SafeSetReferenceID(uid);
    SharedParams[] saveData = this.SaveData;
    if (saveData == null)
      return;
    saveData.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBuffDynamicParams buffDynamicParams = ReferencePool.Acquire<CommonGetBuffDynamicParams>();
    buffDynamicParams.SharedPBeUnit = this.SharedPBeUnit?.Copy();
    buffDynamicParams.BuffID = this.BuffID?.Copy();
    SharedParams[] saveData = this.SaveData;
    buffDynamicParams.SaveData = saveData != null ? saveData.Copy() : (SharedParams[]) null;
    return (IComponent) buffDynamicParams;
  }

  public override void Clear()
  {
    SharedPBeUnit sharedPbeUnit = this.SharedPBeUnit;
    if (sharedPbeUnit != null)
      ((IReference) sharedPbeUnit).Release();
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedParams[] saveData = this.SaveData;
    if (saveData == null)
      return;
    saveData.Release();
  }

  public override bool OnEnter()
  {
    if (this.BuffID == null)
    {
      LogManager.LogError($"[动参传递_获取BUFF动态参数] 组件 {this.OwnerExcelID} 未配置BuffID");
      return false;
    }
    BeUnit target = this.SharedPBeUnit?.Value ?? this.Caster;
    if (target == null)
    {
      LogManager.LogError($"[动参传递_获取BUFF动态参数] 组件 {this.OwnerExcelID} 找不到目标单位");
      return false;
    }
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) target, this.BuffID.Value);
    if (buff == null)
    {
      LogManager.LogError($"[动参传递_获取BUFF动态参数] 组件 {this.OwnerExcelID} 上找不到BUFF {this.BuffID.Value}数据");
      return false;
    }
    if (buff.SaveData == null)
    {
      LogManager.LogError($"[动参传递_获取BUFF动态参数] 组件 {this.OwnerExcelID} 获取{buff.ExcelID}BUFF {this.BuffID.Value} 的SaveData为null");
      return true;
    }
    for (int index = 0; index < this.SaveData.Length; ++index)
    {
      if (index >= buff.SaveData.Length)
      {
        LogManager.LogError($"[动参传递_获取BUFF动态参数] 组件 {this.OwnerExcelID} 获取{buff.ExcelID} 索引[{index}]超出BUFF数据范围(0~{buff.SaveData.Length - 1})");
      }
      else
      {
        if (buff.SaveData[index] == null)
          return true;
        this.SaveData[index].SetParamsValue(buff.SaveData[index].RawValue);
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
