// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.AddOrRemoveBuffCondBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class AddOrRemoveBuffCondBase : ConditionBase
{
  public SharedPInt m_BuffID;
  public BuffType m_BuffType;
  public BuffFlag m_BuffFlag;
  public SubBuffType m_SubBuffType;

  private static IEnumerable<ValueDropdownItem<BuffFlag>> GetBuffFlagOptions()
  {
    return BuffUtilities.GetBuffFlagOptions();
  }

  protected virtual BuffUnit m_BuffGetter { get; }

  public override void EditorInit() => this.m_BuffID = SharedPInt.Acquire();

  public override void OnAwake(int UID)
  {
    base.OnAwake(UID);
    this.m_BuffID?.SafeSetReferenceID(UID);
  }

  public override void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  protected abstract AddOrRemoveBuffCondBase ChildCopy();

  public override IConditionComponent Copy()
  {
    AddOrRemoveBuffCondBase removeBuffCondBase = this.ChildCopy();
    removeBuffCondBase.m_BuffID = this.m_BuffID?.Copy();
    removeBuffCondBase.m_BuffType = this.m_BuffType;
    removeBuffCondBase.m_BuffFlag = this.m_BuffFlag;
    removeBuffCondBase.m_SubBuffType = this.m_SubBuffType;
    return (IConditionComponent) removeBuffCondBase;
  }

  public override bool OnCondition()
  {
    BuffUnit mBuffGetter = this.m_BuffGetter;
    if (mBuffGetter == null)
    {
      LogManager.BCLogError("添加或移除Buff条件判断获取Buff失败");
      return false;
    }
    SharedPInt buffId = this.m_BuffID;
    int num1;
    if (buffId == null)
    {
      num1 = 0;
    }
    else
    {
      int num2 = buffId.Value;
      num1 = 1;
    }
    if (num1 != 0)
    {
      int? nullable = this.m_BuffID?.Value;
      int excelId = mBuffGetter.ExcelID;
      if (!((nullable ?? default) == excelId & nullable.HasValue))
        return false;
    }
    return (this.m_BuffType == BuffType.Null || this.m_BuffType == mBuffGetter.BuffType) && (this.m_SubBuffType == SubBuffType.Null || this.m_SubBuffType == mBuffGetter.BuffSht.SubBuffType) && (this.m_BuffFlag == BuffFlag.Null || !(((InfinityFlags<BuffFlag>) this.m_BuffFlag & mBuffGetter.BuffFlag) == 0));
  }
}
