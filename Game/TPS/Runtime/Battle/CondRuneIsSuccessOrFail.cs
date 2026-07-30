// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondRuneIsSuccessOrFail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondRuneIsSuccessOrFail : ConditionBase
{
  public RuneType runeType;
  public SharedPBool successOrFail;

  public override bool OnCondition()
  {
    if (!(bool) (UnityEngine.Object) this.entity || this.successOrFail == null)
      return false;
    if (this.successOrFail.Value)
    {
      EventParams.RuneTypeCacheData runeTypeCacheData;
      if (this.entity.beUnit.TryGetSubEventArg<EventParams.RuneTypeCacheData>(EntitySubTriggerEventType.OnRuneActivateSuccess, out runeTypeCacheData))
        return runeTypeCacheData.RuneType == this.runeType;
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) EntitySubTriggerEventType.OnRuneActivateSuccess}参数失败，请检查配置");
      return false;
    }
    EventParams.RuneTypeCacheData runeTypeCacheData1;
    if (this.entity.beUnit.TryGetSubEventArg<EventParams.RuneTypeCacheData>(EntitySubTriggerEventType.OnRuneActivateFail, out runeTypeCacheData1))
      return runeTypeCacheData1.RuneType == this.runeType;
    LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) EntitySubTriggerEventType.OnRuneActivateFail}参数失败，请检查配置");
    return false;
  }

  public override void OnAwake(int uid) => this.successOrFail?.SafeSetReferenceID(uid);

  public override IConditionComponent Copy()
  {
    CondRuneIsSuccessOrFail runeIsSuccessOrFail = ReferencePool.Acquire<CondRuneIsSuccessOrFail>();
    runeIsSuccessOrFail.successOrFail = this.successOrFail?.Copy();
    runeIsSuccessOrFail.runeType = this.runeType;
    return (IConditionComponent) runeIsSuccessOrFail;
  }

  public override void Clear()
  {
    SharedPBool successOrFail = this.successOrFail;
    if (successOrFail == null)
      return;
    ((IReference) successOrFail).Release();
  }
}
