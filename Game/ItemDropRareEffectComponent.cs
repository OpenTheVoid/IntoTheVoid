// Decompiled with JetBrains decompiler
// Type: ItemDropRareEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class ItemDropRareEffectComponent : EntityComponentBase
{
  public SharedPInt m_Effect1Value;
  public SharedPInt m_Effect2Value;
  public SharedPInt m_Effect3Value;
  public SharedPInt m_Effect4Value;
  public SharedPInt m_Effect5Value;

  public override void OnAwake(int uid)
  {
    this.m_Effect1Value?.SafeSetReferenceID(uid);
    this.m_Effect2Value?.SafeSetReferenceID(uid);
    this.m_Effect3Value?.SafeSetReferenceID(uid);
    this.m_Effect4Value?.SafeSetReferenceID(uid);
    this.m_Effect5Value?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ItemDropRareEffectComponent rareEffectComponent = ReferencePool.Acquire<ItemDropRareEffectComponent>();
    rareEffectComponent.m_Effect1Value = this.m_Effect1Value?.Copy();
    rareEffectComponent.m_Effect2Value = this.m_Effect2Value?.Copy();
    rareEffectComponent.m_Effect3Value = this.m_Effect3Value?.Copy();
    rareEffectComponent.m_Effect4Value = this.m_Effect4Value?.Copy();
    rareEffectComponent.m_Effect5Value = this.m_Effect5Value?.Copy();
    return (IComponent) rareEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effect1Value = this.m_Effect1Value;
    if (effect1Value != null)
      ((IReference) effect1Value).Release();
    SharedPInt effect2Value = this.m_Effect2Value;
    if (effect2Value != null)
      ((IReference) effect2Value).Release();
    SharedPInt effect3Value = this.m_Effect3Value;
    if (effect3Value != null)
      ((IReference) effect3Value).Release();
    SharedPInt effect4Value = this.m_Effect4Value;
    if (effect4Value != null)
      ((IReference) effect4Value).Release();
    SharedPInt effect5Value = this.m_Effect5Value;
    if (effect5Value == null)
      return;
    ((IReference) effect5Value).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.Userdata is Tuple<int, int> userdata)
    {
      int key = userdata.Item1;
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(key);
      if (itemSht != null)
      {
        int[] dropRareEffect = itemSht.GetDropRareEffect();
        if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) dropRareEffect))
        {
          this.m_Effect1Value?.SetValue(dropRareEffect.Length != 0 ? dropRareEffect[0] : 0);
          this.m_Effect2Value?.SetValue(dropRareEffect.Length > 1 ? dropRareEffect[1] : 0);
          this.m_Effect3Value?.SetValue(dropRareEffect.Length > 2 ? dropRareEffect[2] : 0);
          this.m_Effect4Value?.SetValue(dropRareEffect.Length > 3 ? dropRareEffect[3] : 0);
          this.m_Effect5Value?.SetValue(dropRareEffect.Length > 4 ? dropRareEffect[4] : 0);
          return true;
        }
        switch (itemSht.Rare)
        {
          case 1:
            SharedPInt effect1Value1 = this.m_Effect1Value;
            if (effect1Value1 != null)
            {
              effect1Value1.SetValue(61232275);
              break;
            }
            break;
          case 2:
            SharedPInt effect1Value2 = this.m_Effect1Value;
            if (effect1Value2 != null)
            {
              effect1Value2.SetValue(61234908);
              break;
            }
            break;
          case 3:
            SharedPInt effect1Value3 = this.m_Effect1Value;
            if (effect1Value3 != null)
            {
              effect1Value3.SetValue(61234909);
              break;
            }
            break;
          case 4:
            SharedPInt effect1Value4 = this.m_Effect1Value;
            if (effect1Value4 != null)
            {
              effect1Value4.SetValue(61234910);
              break;
            }
            break;
          default:
            SharedPInt effect1Value5 = this.m_Effect1Value;
            if (effect1Value5 != null)
            {
              effect1Value5.SetValue(61234910);
              break;
            }
            break;
        }
        this.m_Effect2Value?.SetValue(61232296);
        this.m_Effect3Value?.SetValue(61232276);
        this.m_Effect4Value?.SetValue(61289022);
        this.m_Effect5Value?.SetValue(61289043);
        LogManager.LogError($"extension文件中没有该item的信息！itemID={key},itemType={itemSht.ItemType},itemCategory={itemSht.ItemCategory}");
        return true;
      }
    }
    LogManager.LogError($"实体{this.m_Entity.ExcelID}的UserData不是 Tuple<int,int>");
    return false;
  }

  public override bool OnExit() => true;
}
