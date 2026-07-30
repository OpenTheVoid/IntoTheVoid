// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnAttrValueChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnAttrValueChange : ConditionBase
{
  public AttributeType AttrType;

  public override void OnAwake(int uid)
  {
  }

  public override void Clear()
  {
  }

  public override IConditionComponent Copy()
  {
    CondOnAttrValueChange onAttrValueChange = ReferencePool.Acquire<CondOnAttrValueChange>();
    onAttrValueChange.AttrType = this.AttrType;
    return (IConditionComponent) onAttrValueChange;
  }

  public override bool OnCondition()
  {
    if (this.beUnit is BuffUnit beUnit1)
    {
      EventParams.OnAttrValueChange onAttrValueChange;
      if (beUnit1.TryGetEventArg<EventParams.OnAttrValueChange>(BuffTriggerEventType.OnAttrValueChange, out onAttrValueChange))
        return (AttributeType) onAttrValueChange.AttrType == this.AttrType;
      LogManager.LogError("BuffUnit CondOnAttrValueChange 未获取到数据！！" + beUnit1.ExcelID.ToString());
    }
    if (this.beUnit is EntityUnit beUnit2)
    {
      EventParams.OnAttrValueChange onAttrValueChange;
      if (beUnit2.TryGetSubEventArg<EventParams.OnAttrValueChange>(EntitySubTriggerEventType.OnCreatorAttrValueChange, out onAttrValueChange))
        return (AttributeType) onAttrValueChange.AttrType == this.AttrType;
      LogManager.LogError("entityUnit CondOnAttrValueChange 未获取到数据！！" + beUnit2.ExcelID.ToString());
    }
    LogManager.LogError("CondOnAttrValueChange 只支持buff组件！！" + this.beUnit.ExcelID.ToString());
    return false;
  }
}
