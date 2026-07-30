// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DotManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DotManager : BattleSingletonBase<DotManager>
{
  private List<DotInfo> m_AllDotInfo;
  private Dictionary<BuffUnit, DotGroupInfo> m_DotGroupInfoDic;
  private Dictionary<int, List<DotInfo>> m_PreDotInfo;
  private List<int> m_DestroyList;
  private Dictionary<int, List<DamageProcessInfo>> m_DamageInfoCache;
  private float checkPreTimer;
  private List<DotInfo> needDestroy;

  public override void Init()
  {
    base.Init();
    this.m_AllDotInfo = new List<DotInfo>();
    this.m_DotGroupInfoDic = new Dictionary<BuffUnit, DotGroupInfo>();
    this.m_PreDotInfo = new Dictionary<int, List<DotInfo>>();
    this.m_DestroyList = new List<int>();
    this.m_DamageInfoCache = new Dictionary<int, List<DamageProcessInfo>>();
    this.needDestroy = new List<DotInfo>();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.Clear();
  }

  public override void OnEnter()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    this.Clean();
  }

  protected override void OnExit()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    this.Clean();
  }

  private void Clear()
  {
    if (this.m_AllDotInfo != null)
    {
      foreach (DotInfo reference in this.m_AllDotInfo)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      this.m_AllDotInfo.Clear();
      this.m_AllDotInfo = (List<DotInfo>) null;
    }
    if (this.m_DotGroupInfoDic != null)
    {
      foreach (KeyValuePair<BuffUnit, DotGroupInfo> keyValuePair in this.m_DotGroupInfoDic)
      {
        BuffUnit buffUnit;
        DotGroupInfo dotGroupInfo1;
        keyValuePair.Deconstruct(out buffUnit, out dotGroupInfo1);
        DotGroupInfo dotGroupInfo2 = dotGroupInfo1;
        if (dotGroupInfo2 != null)
        {
          dotGroupInfo2.dotInfoList?.Clear();
          dotGroupInfo2.dotInfoList = (List<DotInfo>) null;
        }
      }
      this.m_DotGroupInfoDic.Clear();
      this.m_DotGroupInfoDic = (Dictionary<BuffUnit, DotGroupInfo>) null;
    }
    if (this.m_PreDotInfo != null)
    {
      foreach (KeyValuePair<int, List<DotInfo>> keyValuePair in this.m_PreDotInfo)
      {
        if (keyValuePair.Value != null)
        {
          foreach (DotInfo reference in keyValuePair.Value)
          {
            if (reference != null)
              ((IReference) reference).Release();
          }
          keyValuePair.Value.Clear();
        }
      }
      this.m_PreDotInfo.Clear();
      this.m_PreDotInfo = (Dictionary<int, List<DotInfo>>) null;
    }
    this.m_DestroyList?.Clear();
    this.m_DestroyList = (List<int>) null;
    if (this.m_DamageInfoCache != null)
    {
      foreach (KeyValuePair<int, List<DamageProcessInfo>> keyValuePair in this.m_DamageInfoCache)
      {
        int num;
        List<DamageProcessInfo> damageProcessInfoList1;
        keyValuePair.Deconstruct(out num, out damageProcessInfoList1);
        List<DamageProcessInfo> damageProcessInfoList2 = damageProcessInfoList1;
        for (int index = 0; index < damageProcessInfoList2.Count; ++index)
          ((IReference) damageProcessInfoList2[index]).Release();
      }
      this.m_DamageInfoCache.Clear();
      this.m_DamageInfoCache = (Dictionary<int, List<DamageProcessInfo>>) null;
    }
    this.needDestroy?.Clear();
    this.needDestroy = (List<DotInfo>) null;
  }

  private void Clean()
  {
    if (this.m_AllDotInfo != null)
    {
      foreach (DotInfo reference in this.m_AllDotInfo)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      this.m_AllDotInfo.Clear();
    }
    this.m_DotGroupInfoDic?.Clear();
    if (this.m_PreDotInfo != null)
    {
      foreach (KeyValuePair<int, List<DotInfo>> keyValuePair in this.m_PreDotInfo)
      {
        if (keyValuePair.Value != null)
        {
          foreach (DotInfo reference in keyValuePair.Value)
          {
            if (reference != null)
              ((IReference) reference).Release();
          }
          keyValuePair.Value.Clear();
        }
      }
      this.m_PreDotInfo.Clear();
    }
    this.m_DestroyList?.Clear();
    if (this.m_DamageInfoCache != null)
    {
      foreach (KeyValuePair<int, List<DamageProcessInfo>> keyValuePair in this.m_DamageInfoCache)
      {
        int num;
        List<DamageProcessInfo> damageProcessInfoList1;
        keyValuePair.Deconstruct(out num, out damageProcessInfoList1);
        List<DamageProcessInfo> damageProcessInfoList2 = damageProcessInfoList1;
        for (int index = 0; index < damageProcessInfoList2.Count; ++index)
          ((IReference) damageProcessInfoList2[index]).Release();
      }
      this.m_DamageInfoCache.Clear();
    }
    this.needDestroy?.Clear();
  }

  private void Update(float deltaTime)
  {
    if (this.m_AllDotInfo == null)
      return;
    this.m_DestroyList.Clear();
    this.UpdateDotInfo(deltaTime);
    this.UpdateCacheDamageInfo();
    this.UpdateDestroyList();
    this.TryClearPreDot(deltaTime);
  }

  private void UpdateDotInfo(float deltaTime)
  {
    for (int index = 0; index < this.m_AllDotInfo.Count; ++index)
    {
      DotInfo dotInfo = this.m_AllDotInfo[index];
      if (dotInfo == null || ( (dotInfo.ReceiverSnapShot?.owner?.IsDead ?? true) ? 1 : 0) != 0)
        this.m_DestroyList.Add(index);
      else if (dotInfo.isDestroyed || dotInfo.SourceBuff.isDestroyed)
        this.m_DestroyList.Add(index);
      else if (!(dotInfo.ReceiverSnapShot.owner is SelfUnit owner) || owner == Singleton<CharacterManager>.instance.Character)
        dotInfo.Update(deltaTime);
    }
  }

  private void UpdateCacheDamageInfo()
  {
    foreach (KeyValuePair<int, List<DamageProcessInfo>> keyValuePair in this.m_DamageInfoCache)
    {
      int num;
      List<DamageProcessInfo> damageProcessInfoList1;
      keyValuePair.Deconstruct(out num, out damageProcessInfoList1);
      List<DamageProcessInfo> damageProcessInfoList2 = damageProcessInfoList1;
      for (int index = 0; index < damageProcessInfoList2.Count; ++index)
      {
        DamageProcessInfo damageProcessInfo = damageProcessInfoList2[index];
        Singleton<DamageInfoManager>.instance.GiveDamage(damageProcessInfo);
        damageProcessInfo.Recycle();
      }
    }
    this.m_DamageInfoCache.Clear();
  }

  private void UpdateDestroyList()
  {
    for (int index = this.m_DestroyList.Count - 1; index >= 0; --index)
      this.Remove(this.m_AllDotInfo[this.m_DestroyList[index]]);
  }

  private void TryClearPreDot(float deltaTime)
  {
    this.checkPreTimer += deltaTime;
    if ((double) this.checkPreTimer <= 120.0)
      return;
    this.checkPreTimer = 0.0f;
    foreach (KeyValuePair<int, List<DotInfo>> keyValuePair in this.m_PreDotInfo)
    {
      int num;
      List<DotInfo> dotInfoList1;
      keyValuePair.Deconstruct(out num, out dotInfoList1);
      List<DotInfo> dotInfoList2 = dotInfoList1;
      for (int index = dotInfoList2.Count - 1; index >= 0; --index)
      {
        DotInfo reference = dotInfoList2[index];
        if (((reference?.ReceiverSnapShot?.owner?.IsDead ?? true) ? 1 : 0) != 0)
        {
          dotInfoList2.RemoveAt(index);
          ((IReference) reference).Release();
        }
      }
    }
  }

  private bool IsSameDot(DotInfo a, DotInfo b)
  {
    return (double) Math.Abs(a.TimeStamp - b.TimeStamp) < 0.30000001192092896 && a.AttackerSnapShot.OwnerUID == b.AttackerSnapShot.OwnerUID && a.ReceiverSnapShot.OwnerUID == b.ReceiverSnapShot.OwnerUID && a.SourceBuff == b.SourceBuff && a.ElementType == b.ElementType;
  }

  private bool TryMergeSameDot(DotGroupInfo dotGroupInfo, DotInfo dotInfo)
  {
    for (int index = dotGroupInfo.dotInfoList.Count - 1; index >= 0; --index)
    {
      DotInfo dotInfo1 = dotGroupInfo.dotInfoList[index];
      if (dotInfo1 != null && this.IsSameDot(dotInfo1, dotInfo))
      {
        dotInfo1.Damage += dotInfo.Damage;
        dotInfo1.CostHitPrice += dotInfo.CostHitPrice;
        dotInfo1.Stack += dotInfo.Stack;
        dotGroupInfo.buffLayer += dotInfo.Stack;
        ((IReference) dotInfo).Release();
        return true;
      }
    }
    return false;
  }

  public void Add(DotInfo dotInfo)
  {
    if (dotInfo == null)
      return;
    if (dotInfo.SourceBuff == null)
    {
      ((IReference) dotInfo).Release();
    }
    else
    {
      int stack = dotInfo.Stack;
      if (stack == 0)
      {
        ((IReference) dotInfo).Release();
        LogManager.LogError($"DotManager.Add()数据异常: Stack为0, buff来源{dotInfo.SourceBuff.ExcelID}");
      }
      else
      {
        dotInfo.TimeStamp = Time.time;
        dotInfo.ResetTimers();
        DotGroupInfo dotGroupInfo1;
        if (this.m_DotGroupInfoDic.TryGetValue(dotInfo.SourceBuff, out dotGroupInfo1))
        {
          List<DotInfo> dotInfoList = dotGroupInfo1.dotInfoList;
          int num = dotInfo.SourceBuff.MaxStack - dotGroupInfo1.buffLayer;
          int replaceCount = stack - num;
          if (replaceCount > 0)
          {
            dotInfoList.QuickSortByRemainTime(0, dotInfoList.Count - 1);
            this.Replace(dotGroupInfo1, dotInfo, replaceCount);
            if (dotInfo.Stack > 0)
            {
              if (this.TryMergeSameDot(dotGroupInfo1, dotInfo))
                return;
              this.m_AllDotInfo.Add(dotInfo);
              dotInfoList.Add(dotInfo);
              dotGroupInfo1.buffLayer += dotInfo.Stack;
            }
            else
              ((IReference) dotInfo).Release();
          }
          else
          {
            if (this.TryMergeSameDot(dotGroupInfo1, dotInfo))
              return;
            dotInfoList.Add(dotInfo);
            this.m_AllDotInfo.Add(dotInfo);
            dotGroupInfo1.buffLayer += dotInfo.Stack;
          }
        }
        else
        {
          DotGroupInfo dotGroupInfo2 = new DotGroupInfo()
          {
            buffLayer = 1,
            dotInfoList = new List<DotInfo>() { dotInfo }
          };
          this.m_DotGroupInfoDic.Add(dotInfo.SourceBuff, dotGroupInfo2);
          this.m_AllDotInfo.Add(dotInfo);
        }
      }
    }
  }

  private void Replace(DotGroupInfo dotGroupInfo, DotInfo dotInfo, int replaceCount)
  {
    List<DotInfo> dotInfoList = dotGroupInfo.dotInfoList;
    int num1 = replaceCount;
    for (int index = 0; index < dotInfoList.Count; ++index)
    {
      DotInfo dotInfo1 = dotInfoList[index];
      if ((double) dotInfo1.removeTimer < (double) dotInfo.Duration && num1 > 0)
      {
        if (dotInfo1.Stack > num1)
        {
          int stack = dotInfo1.Stack;
          int num2 = dotInfo1.Stack - num1;
          float num3 = (float) num2 / (float) stack;
          dotInfo1.Damage *= num3;
          dotInfo1.CostHitPrice *= num3;
          dotInfo1.Stack = num2;
          dotGroupInfo.buffLayer -= num1;
          num1 = 0;
          break;
        }
        num1 -= dotInfo1.Stack;
        this.needDestroy.Add(dotInfo1);
      }
      else
        break;
    }
    for (int index = 0; index < this.needDestroy.Count; ++index)
      this.Remove(this.needDestroy[index], false);
    this.needDestroy.Clear();
    dotInfo.Stack -= num1;
  }

  private void Remove(DotInfo dotInfo, bool removeEvent = true)
  {
    if (dotInfo == null)
      return;
    this.m_AllDotInfo.Remove(dotInfo);
    DotGroupInfo dotGroupInfo;
    if (this.m_DotGroupInfoDic.TryGetValue(dotInfo.SourceBuff, out dotGroupInfo))
    {
      List<DotInfo> dotInfoList = dotGroupInfo.dotInfoList;
      if (!LinqExtensions.IsNullOrEmpty<DotInfo>((IList<DotInfo>) dotInfoList))
      {
        dotInfoList.Remove(dotInfo);
        dotGroupInfo.buffLayer -= dotInfo.Stack;
        if (removeEvent)
          Singleton<BuffManager>.instance.BuffBeRemoved((IBuffTarget) dotInfo.ReceiverSnapShot.owner, dotInfo.SourceBuff.ExcelID, dotInfo.Stack);
      }
    }
    ((IReference) dotInfo).Release();
  }

  public void RemoveLayer(BuffUnit buff, int layer)
  {
    DotGroupInfo dotGroupInfo;
    if (buff == null || !this.m_DotGroupInfoDic.TryGetValue(buff, out dotGroupInfo))
      return;
    List<DotInfo> dotInfoList = dotGroupInfo.dotInfoList;
    dotInfoList.QuickSortByRemainTime(0, dotInfoList.Count - 1);
    if (layer < 0 || dotGroupInfo.buffLayer <= layer)
    {
      int count = dotInfoList.Count;
      for (int index = 0; index < count; ++index)
        this.Remove(dotInfoList[0]);
    }
    else
    {
      int num1 = layer;
      for (int index = 0; index < layer; ++index)
      {
        DotInfo dotInfo = dotInfoList[0];
        if (dotInfo.Stack <= num1)
        {
          num1 -= dotInfo.Stack;
          this.Remove(dotInfo);
          if (num1 <= 0)
            break;
        }
        else
        {
          int stack = dotInfo.Stack;
          int num2 = dotInfo.Stack - num1;
          float num3 = (float) num2 / (float) stack;
          dotInfo.Damage *= num3;
          dotInfo.CostHitPrice *= num3;
          dotInfo.Stack = num2;
          dotGroupInfo.buffLayer -= num1;
          break;
        }
      }
    }
  }

  public void AddPre(int buffID, DotInfo dotInfo)
  {
    if (dotInfo == null)
      return;
    List<DotInfo> dotInfoList;
    if (this.m_PreDotInfo.TryGetValue(buffID, out dotInfoList))
      dotInfoList.Add(dotInfo);
    else
      this.m_PreDotInfo.Add(buffID, new List<DotInfo>()
      {
        dotInfo
      });
  }

  public bool TryGetPre(int buffID, BeUnit buffTarget, out DotInfo dotInfo)
  {
    dotInfo = (DotInfo) null;
    List<DotInfo> dotInfoList;
    if (!this.m_PreDotInfo.TryGetValue(buffID, out dotInfoList))
      return false;
    foreach (DotInfo dotInfo1 in dotInfoList)
    {
      if (dotInfo1.ReceiverSnapShot?.owner == buffTarget)
      {
        dotInfo = dotInfo1;
        dotInfoList.Remove(dotInfo1);
        return true;
      }
    }
    return false;
  }

  public void CacheDamage(DamageProcessInfo damageInfo)
  {
    BeUnitSnapShot receiverSnapShot = damageInfo?.receiverSnapShot;
    if (receiverSnapShot == null)
      return;
    int ownerUid = receiverSnapShot.OwnerUID;
    if (ownerUid <= 0)
      return;
    damageInfo.Use();
    List<DamageProcessInfo> damageInfoList;
    if (this.m_DamageInfoCache.TryGetValue(ownerUid, out damageInfoList))
    {
      if (this.TryMergeDotDamageInfo(damageInfoList, damageInfo))
        return;
      damageInfoList.Add(damageInfo);
    }
    else
      this.m_DamageInfoCache.Add(ownerUid, new List<DamageProcessInfo>()
      {
        damageInfo
      });
  }

  private bool TryMergeDotDamageInfo(
    List<DamageProcessInfo> damageInfoList,
    DamageProcessInfo damageInfo)
  {
    for (int index = 0; index < damageInfoList.Count; ++index)
    {
      DamageProcessInfo damageInfo1 = damageInfoList[index];
      if (damageInfo1 != null && this.IsSameDotDamageInfo(damageInfo1, damageInfo))
      {
        damageInfo1.elementInfo.Elements[0].AddOriginDamage(damageInfo.elementInfo.Elements[0].Damage.OriginDamage);
        damageInfo.Recycle();
        return true;
      }
    }
    return false;
  }

  private bool IsSameDotDamageInfo(DamageProcessInfo a, DamageProcessInfo b)
  {
    OneElement element = a.elementInfo.Elements[0];
    int elementFlag1 = (int) element.ElementFlag;
    element = b.elementInfo.Elements[0];
    int elementFlag2 = (int) element.ElementFlag;
    return elementFlag1 == elementFlag2 && a.attackerSnapShot.OwnerUID == b.attackerSnapShot.OwnerUID && a.directUnitID == b.directUnitID && (UnityEngine.Object) a.hurtBox == (UnityEngine.Object) b.hurtBox && a.damageType == b.damageType && (double) Math.Abs(a.criticalInfo.critMult - b.criticalInfo.critMult) < 0.10000000149011612;
  }
}
