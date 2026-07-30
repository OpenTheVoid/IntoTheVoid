// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamageInfoManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class DamageInfoManager : BattleSingletonBase<DamageInfoManager>
{
  private Queue<DamageProcessInfo> m_AllDamageInfo;
  private Dictionary<int, DamageProcessInfo> m_DamageInfoDic;
  private Dictionary<int, DamageProcessInfo> m_LastDamageInfoDic;
  private HashSet<BeUnit> m_Receivers;

  public override void Init()
  {
    base.Init();
    this.m_AllDamageInfo = new Queue<DamageProcessInfo>();
    this.m_DamageInfoDic = new Dictionary<int, DamageProcessInfo>();
    this.m_LastDamageInfoDic = new Dictionary<int, DamageProcessInfo>();
    this.m_Receivers = new HashSet<BeUnit>();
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
    if (this.m_AllDamageInfo != null)
    {
      while (this.m_AllDamageInfo.Count > 0)
        this.m_AllDamageInfo.Dequeue().Recycle();
      this.m_AllDamageInfo.Clear();
      this.m_AllDamageInfo = (Queue<DamageProcessInfo>) null;
    }
    this.m_DamageInfoDic?.Clear();
    this.m_DamageInfoDic = (Dictionary<int, DamageProcessInfo>) null;
    if (this.m_LastDamageInfoDic != null)
    {
      foreach (KeyValuePair<int, DamageProcessInfo> keyValuePair in this.m_LastDamageInfoDic)
      {
        int num;
        DamageProcessInfo damageProcessInfo;
        keyValuePair.Deconstruct(out num, out damageProcessInfo);
        damageProcessInfo.Recycle();
      }
      this.m_LastDamageInfoDic.Clear();
      this.m_LastDamageInfoDic = (Dictionary<int, DamageProcessInfo>) null;
    }
    this.m_Receivers?.Clear();
    this.m_Receivers = (HashSet<BeUnit>) null;
  }

  private void Clean()
  {
    if (this.m_AllDamageInfo != null)
    {
      while (this.m_AllDamageInfo.Count > 0)
        this.m_AllDamageInfo.Dequeue().Recycle();
      this.m_AllDamageInfo.Clear();
    }
    this.m_DamageInfoDic?.Clear();
    if (this.m_LastDamageInfoDic != null)
    {
      foreach (KeyValuePair<int, DamageProcessInfo> keyValuePair in this.m_LastDamageInfoDic)
      {
        int num;
        DamageProcessInfo damageProcessInfo;
        keyValuePair.Deconstruct(out num, out damageProcessInfo);
        damageProcessInfo.Recycle();
      }
      this.m_LastDamageInfoDic.Clear();
    }
    this.m_Receivers?.Clear();
  }

  private void Update(float timer)
  {
    this.m_Receivers.Clear();
    while (this.m_AllDamageInfo.Count > 0)
    {
      DamageProcessInfo damageProcessInfo = this.m_AllDamageInfo.Dequeue();
      if (damageProcessInfo != null)
      {
        try
        {
          BeUnit receiver = damageProcessInfo.Receiver;
          if (receiver != null)
          {
            this.m_Receivers.Add(receiver);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) receiver, "DamageProcess", damageProcessInfo.uid);
          }
        }
        catch (Exception ex)
        {
          LogManager.LogError($"[DamageInfoManager] Dequeue Error:{ex.Message} StackTrace:  {ex.StackTrace}");
        }
        finally
        {
          this.m_DamageInfoDic.Remove(damageProcessInfo.uid);
          damageProcessInfo.Recycle();
        }
      }
    }
    foreach (object receiver in this.m_Receivers)
      Opsive.Shared.Events.EventHandler.ExecuteEvent(receiver, "AfterDamageFrame");
  }

  public void Add(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo?.Receiver == null)
      return;
    int uid = GlobalConfig.GetUid();
    damageProcessInfo.uid = uid;
    damageProcessInfo.Use();
    this.m_DamageInfoDic[uid] = damageProcessInfo;
    this.m_AllDamageInfo.Enqueue(damageProcessInfo);
  }

  public DamageProcessInfo GetByUid(int uid) => this.m_DamageInfoDic?[uid];

  public void AddLastDamageInfo(BeUnit beUnit, DamageProcessInfo damageProcessInfo)
  {
    if (beUnit == null)
      return;
    int uid = beUnit.UID;
    damageProcessInfo.Use();
    DamageProcessInfo damageProcessInfo1;
    if (this.m_LastDamageInfoDic.TryGetValue(uid, out damageProcessInfo1))
    {
      damageProcessInfo1.Recycle();
      this.m_LastDamageInfoDic[uid] = damageProcessInfo;
    }
    else
      this.m_LastDamageInfoDic.Add(uid, damageProcessInfo);
  }

  public void RemoveLastDamageInfo(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    int uid = beUnit.UID;
    DamageProcessInfo damageProcessInfo;
    if (!this.m_LastDamageInfoDic.TryGetValue(uid, out damageProcessInfo))
      return;
    damageProcessInfo.Recycle();
    this.m_LastDamageInfoDic.Remove(uid);
  }

  public DamageProcessInfo GetLastDamageInfo(BeUnit beUnit)
  {
    if (beUnit == null)
      return (DamageProcessInfo) null;
    DamageProcessInfo damageProcessInfo;
    return !this.m_LastDamageInfoDic.TryGetValue(beUnit.UID, out damageProcessInfo) ? (DamageProcessInfo) null : damageProcessInfo;
  }

  public void GiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo == null)
      LogManager.LogError("DamageInfo == null!!");
    else if (damageProcessInfo.attackerSnapShot == null)
      LogManager.LogError("attackerSnapShot == null!!");
    else if (damageProcessInfo.Attacker == null)
      LogManager.LogError("Attacker == null!!");
    else if (damageProcessInfo.Receiver == null)
    {
      LogManager.LogError("Receiver == null!!");
    }
    else
    {
      this.CalculateDamageBeforeEvent(damageProcessInfo);
      DamageInfoManager.CalculateDamage(damageProcessInfo);
      this.CalculateDamageAfterEvent(damageProcessInfo);
      this.Add(damageProcessInfo);
    }
  }

  private void CalculateDamageBeforeEvent(DamageProcessInfo damageProcessInfo)
  {
    BeUnit attacker = damageProcessInfo.Attacker;
    BeUnit receiver = damageProcessInfo.Receiver;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) attacker, "CalculateGiveDamageBefore", damageProcessInfo);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) receiver, "CalculateBeGiveDamageBefore", damageProcessInfo);
    attacker.InvokeOnBeforeCalculateDamageModifier(damageProcessInfo);
    receiver.InvokeOnBeforeBeCalculateDamageModifier(damageProcessInfo);
  }

  private void CalculateDamageAfterEvent(DamageProcessInfo damageProcessInfo)
  {
    BeUnit attacker = damageProcessInfo.Attacker;
    BeUnit receiver = damageProcessInfo.Receiver;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) attacker, "CalculateGiveDamageAfter", damageProcessInfo);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) receiver, "CalculateBeGiveDamageAfter", damageProcessInfo);
    if (damageProcessInfo.sourceInfo is EntitySource sourceInfo && (UnityEngine.Object) sourceInfo.entityUnit?.beObject != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) sourceInfo.entityUnit.beObject.gameObject, "CalculateGiveDamageAfter", damageProcessInfo);
    attacker.InvokeOnAfterCalculateDamageModifier(damageProcessInfo);
    receiver.InvokeOnAfterBeCalculateDamageModifier(damageProcessInfo);
  }

  private static void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
    switch (damageProcessInfo.damageType)
    {
      case DamageType.DotBuffDamageFormula:
        DamageCalculator.WeaponDotGiveDamage(damageProcessInfo);
        break;
      case DamageType.FrameDotBuffDamageFormula:
        DamageCalculator.FrameDotGiveDamage(damageProcessInfo);
        break;
      case DamageType.SkillNDamageFormula:
        DamageCalculator.CalAPBaseAtkDmgIn(damageProcessInfo);
        break;
      case DamageType.ElementEnemyDotFormula:
        DamageCalculator.EnemyDotGiveDamage(damageProcessInfo);
        break;
      default:
        DamageInfoManager.CalculateDamageByCamp(damageProcessInfo);
        break;
    }
  }

  private static void CalculateDamageByCamp(DamageProcessInfo damageProcessInfo)
  {
    switch (damageProcessInfo.Attacker.Camp)
    {
      case CampType.Char:
        DamageCalculator.CharacterGiveDamage(damageProcessInfo);
        break;
      case CampType.Drone:
        DamageCalculator.DroneGiveDamage(damageProcessInfo);
        break;
      default:
        DamageCalculator.EnemyGiveDamage(damageProcessInfo);
        break;
    }
  }
}
