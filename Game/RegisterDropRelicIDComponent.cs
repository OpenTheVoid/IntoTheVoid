// Decompiled with JetBrains decompiler
// Type: RegisterDropRelicIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
public class RegisterDropRelicIDComponent : EntityComponentBase
{
  public SharedPInt m_Index;
  public SharedPBool m_ChangeVal;
  public SharedPInt m_Val2;
  public SharedPInt m_Val3;
  public SharedPInt m_Val4;
  public SharedPInt m_Val5;
  public SharedPInt m_Val6;

  public override void OnAwake(int uid)
  {
    this.m_Index?.SafeSetReferenceID(uid);
    this.m_ChangeVal?.SafeSetReferenceID(uid);
    this.m_Val2?.SafeSetReferenceID(uid);
    this.m_Val3?.SafeSetReferenceID(uid);
    this.m_Val4?.SafeSetReferenceID(uid);
    this.m_Val5?.SafeSetReferenceID(uid);
    this.m_Val6?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RegisterDropRelicIDComponent relicIdComponent = ReferencePool.Acquire<RegisterDropRelicIDComponent>();
    relicIdComponent.m_Index = this.m_Index?.Copy();
    relicIdComponent.m_ChangeVal = this.m_ChangeVal?.Copy();
    relicIdComponent.m_Val2 = this.m_Val2?.Copy();
    relicIdComponent.m_Val3 = this.m_Val3?.Copy();
    relicIdComponent.m_Val4 = this.m_Val4?.Copy();
    relicIdComponent.m_Val5 = this.m_Val5?.Copy();
    relicIdComponent.m_Val6 = this.m_Val6?.Copy();
    return (IComponent) relicIdComponent;
  }

  public override void Clear()
  {
    SharedPInt index = this.m_Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool changeVal = this.m_ChangeVal;
    if (changeVal != null)
      ((IReference) changeVal).Release();
    SharedPInt val2 = this.m_Val2;
    if (val2 != null)
      ((IReference) val2).Release();
    SharedPInt val3 = this.m_Val3;
    if (val3 != null)
      ((IReference) val3).Release();
    SharedPInt val4 = this.m_Val4;
    if (val4 != null)
      ((IReference) val4).Release();
    SharedPInt val5 = this.m_Val5;
    if (val5 != null)
      ((IReference) val5).Release();
    SharedPInt val6 = this.m_Val6;
    if (val6 == null)
      return;
    ((IReference) val6).Release();
  }

  public override bool OnEnter() => this.RegisterRelicID();

  private bool RegisterRelicID()
  {
    if (this.m_Entity == null || !(bool) (Object) this.m_EntityObj)
    {
      LogManager.LogError("实体注册relic 数据出错");
      return false;
    }
    BattleModeData battleModeData = Singleton<MapManager>.instance.GetBattleModeData();
    if (!(battleModeData is RogueMode rogueMode))
    {
      LogManager.LogError($"Rogue Mode Is Null,LevelTypeMode={battleModeData?.GetType()}," + $"LevelType={Singleton<LevelManager>.instance.levelSht?.LevelType}");
      return false;
    }
    SharedPInt index1 = this.m_Index;
    int index2 = index1 != null ? index1.Value : -1;
    return index2 < 0 ? this.AddExceptRelicRogueItem(index2, rogueMode) : this.AddRelicRogueItem(index2, rogueMode);
  }

  private bool AddExceptRelicRogueItem(int index, RogueMode rogueMode)
  {
    RoguePoolType roguePoolType = rogueMode.poolData.Val2RoguePoolType(index);
    if (roguePoolType == RoguePoolType.Null)
      return false;
    List<BuildItemData> rogueRewardItems = rogueMode.poolData.GetRogueRewardItems(1, (int) roguePoolType);
    if (LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) rogueRewardItems) || rogueRewardItems[0].itemID <= 0)
      return false;
    rogueMode.poolData?.AddEntityRelicData(this.m_Entity.UID, roguePoolType, rogueRewardItems[0].fromPoolID, rogueRewardItems[0]);
    return true;
  }

  private bool AddRelicRogueItem(int index, RogueMode rogueMode)
  {
    int[] numArray = Singleton<LevelManager>.instance.levelSht?.RelicPool ?? (int[]) null;
    if (numArray == null || index < 0 || numArray.Length <= index)
    {
      LogManager.LogError($"@策划 实体掉落Relic组件出错 ，index={index} ,relicPoolCount={numArray?.Length}");
      return false;
    }
    int key = numArray[index];
    ItemPoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(key);
    if (poolSht == null)
    {
      LogManager.LogError($"@策划 没有找到ID={key},levelID={Singleton<LevelManager>.instance.levelSht.ID}的PoolSht");
      return false;
    }
    RoguePoolData poolData = rogueMode.poolData;
    SharedPBool changeVal = this.m_ChangeVal;
    BuildItemData itemData;
    if ((changeVal != null ? (changeVal.Value ? 1 : 0) : 0) != 0)
    {
      int val2;
      int val3;
      int val4;
      int val5;
      int val6;
      this.GetValNum(out val2, out val3, out val4, out val5, out val6);
      itemData = rogueMode.poolData.GetRelicWithChangeVal(poolSht, val2, val3, val4, val5, val6);
    }
    else
      itemData = rogueMode.poolData.GetRelicItem(poolSht);
    if (itemData.itemID <= 0)
      return false;
    poolData?.AddEntityRelicData(this.m_Entity.UID, RoguePoolType.Relic, poolSht.ID, itemData);
    return true;
  }

  private void GetValNum(out int val2, out int val3, out int val4, out int val5, out int val6)
  {
    val2 = 0;
    ref int local1 = ref val2;
    SharedPInt val2_1 = this.m_Val2;
    int num1 = val2_1 != null ? val2_1.Value : 0;
    local1 = num1;
    val3   = 0;
    ref int local2 = ref val3;
    SharedPInt val3_1 = this.m_Val3;
    int num2 = val3_1 != null ? val3_1.Value : 0;
    local2 = num2;
    val4   = 0;
    ref int local3 = ref val4;
    SharedPInt val4_1 = this.m_Val4;
    int num3 = val4_1 != null ? val4_1.Value : 0;
    local3 = num3;
    val5   = 0;
    ref int local4 = ref val5;
    SharedPInt val5_1 = this.m_Val5;
    int num4 = val5_1 != null ? val5_1.Value : 0;
    local4 = num4;
    val6   = 0;
    ref int local5 = ref val6;
    SharedPInt val6_1 = this.m_Val6;
    int num5 = val6_1 != null ? val6_1.Value : 0;
    local5 = num5;
  }
}
