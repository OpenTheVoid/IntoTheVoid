// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ShieldManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Shield;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ShieldManager : BattleSingletonBase<ShieldManager>
{
  private Dictionary<int, ShieldBase> m_SelfShiedDic;
  private Dictionary<int, List<BuffShield>> m_BuffShieldDic;
  private HashSet<int> m_DirtyUID;
  private Dictionary<int, bool> oldCountDic;
  private HashSet<BeUnit> m_ShieldEffect;
  private Dictionary<BeUnit, EffectData> m_ShieldEffectDataDic;
  private HashSet<BeUnit> m_ShieldBeHitEffect;

  public override void Init()
  {
    base.Init();
    this.m_BuffShieldDic = new Dictionary<int, List<BuffShield>>();
    this.m_SelfShiedDic = new Dictionary<int, ShieldBase>();
    this.m_DirtyUID = new HashSet<int>();
    this.oldCountDic = new Dictionary<int, bool>();
    this.m_ShieldEffectDataDic = new Dictionary<BeUnit, EffectData>();
    this.m_ShieldEffect = new HashSet<BeUnit>();
    this.m_ShieldBeHitEffect = new HashSet<BeUnit>();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.Clear();
  }

  public override void OnEnter()
  {
    this.RegisterEvent();
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    this.Clean();
  }

  protected override void OnExit()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    this.Clean();
    this.UnRegisterEvent();
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, float, float>("OnShieldAttrChange", new Action<int, int, float, float>(this.OnAttrValueChange));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, float, float>("OnShieldAttrChange", new Action<int, int, float, float>(this.OnAttrValueChange));
  }

  private void Clear()
  {
    if (this.m_BuffShieldDic != null)
    {
      foreach (KeyValuePair<int, List<BuffShield>> keyValuePair in this.m_BuffShieldDic)
      {
        List<BuffShield> buffShieldList = keyValuePair.Value;
        if (!LinqExtensions.IsNullOrEmpty<BuffShield>((IList<BuffShield>) buffShieldList))
        {
          int count = buffShieldList.Count;
          for (int index = 0; index < count; ++index)
            buffShieldList[index].UnInit();
        }
      }
      this.m_BuffShieldDic.Clear();
      this.m_BuffShieldDic = (Dictionary<int, List<BuffShield>>) null;
    }
    if (this.m_SelfShiedDic != null)
    {
      foreach (KeyValuePair<int, ShieldBase> keyValuePair in this.m_SelfShiedDic)
        keyValuePair.Value.UnInit();
      this.m_SelfShiedDic.Clear();
      this.m_SelfShiedDic = (Dictionary<int, ShieldBase>) null;
    }
    if (this.m_ShieldEffectDataDic != null)
    {
      foreach (KeyValuePair<BeUnit, EffectData> keyValuePair in this.m_ShieldEffectDataDic)
        this.RemoveEffect(keyValuePair.Key);
      this.m_ShieldEffectDataDic.Clear();
      this.m_ShieldEffectDataDic = (Dictionary<BeUnit, EffectData>) null;
    }
    this.m_DirtyUID?.Clear();
    this.m_DirtyUID = (HashSet<int>) null;
    this.oldCountDic?.Clear();
    this.oldCountDic = (Dictionary<int, bool>) null;
    this.m_ShieldBeHitEffect?.Clear();
    this.m_ShieldBeHitEffect = (HashSet<BeUnit>) null;
  }

  private void Clean()
  {
    if (this.m_BuffShieldDic != null)
    {
      foreach (KeyValuePair<int, List<BuffShield>> keyValuePair in this.m_BuffShieldDic)
      {
        List<BuffShield> buffShieldList = keyValuePair.Value;
        if (!LinqExtensions.IsNullOrEmpty<BuffShield>((IList<BuffShield>) buffShieldList))
        {
          int count = buffShieldList.Count;
          for (int index = 0; index < count; ++index)
            buffShieldList[index].UnInit();
        }
      }
      this.m_BuffShieldDic.Clear();
    }
    if (this.m_SelfShiedDic != null)
    {
      foreach (KeyValuePair<int, ShieldBase> keyValuePair in this.m_SelfShiedDic)
        keyValuePair.Value.UnInit();
      this.m_SelfShiedDic.Clear();
    }
    if (this.m_ShieldEffectDataDic != null)
    {
      foreach (KeyValuePair<BeUnit, EffectData> keyValuePair in this.m_ShieldEffectDataDic)
        this.RemoveEffect(keyValuePair.Key);
      this.m_ShieldEffectDataDic.Clear();
    }
    this.m_DirtyUID?.Clear();
    this.oldCountDic?.Clear();
    this.m_ShieldBeHitEffect?.Clear();
  }

  private void Update(float deltaTime)
  {
    if (this.m_SelfShiedDic == null || this.m_BuffShieldDic == null || this.m_DirtyUID == null)
      return;
    this.UpdateSelfShield(deltaTime);
    this.UpdateBuffShield(deltaTime);
    foreach (int key in this.m_DirtyUID)
    {
      ShieldBase selfShield;
      List<BuffShield> buffShieldList;
      if (this.m_SelfShiedDic.TryGetValue(key, out selfShield) | this.m_BuffShieldDic.TryGetValue(key, out buffShieldList))
      {
        BeUnit beUnit = (BeUnit) null;
        if (selfShield != null)
          beUnit = selfShield.owner;
        if (beUnit == null && buffShieldList != null)
        {
          int count = buffShieldList.Count;
          for (int index = 0; index < count; ++index)
          {
            BuffShield buffShield = buffShieldList[index];
            if (buffShield != null)
            {
              beUnit = buffShield.shield.owner;
              break;
            }
          }
        }
        if (beUnit != null)
        {
          this.UpdateShieldAttributes(beUnit, selfShield, buffShieldList);
          this.UpdateHpUI(beUnit, selfShield, buffShieldList);
        }
      }
    }
    this.m_DirtyUID.Clear();
    if (this.m_ShieldEffect != null)
    {
      foreach (BeUnit beUnit in this.m_ShieldEffect)
        this.CreateShieldEffect(beUnit);
      this.m_ShieldEffect.Clear();
    }
    if (this.m_ShieldBeHitEffect == null)
      return;
    foreach (BeUnit beUnit in this.m_ShieldBeHitEffect)
      this.CreateShieldBeHitEffect(beUnit);
    this.m_ShieldBeHitEffect.Clear();
  }

  private void UpdateSelfShield(float deltaTime)
  {
    foreach (KeyValuePair<int, ShieldBase> keyValuePair in this.m_SelfShiedDic)
    {
      int num;
      ShieldBase shieldBase1;
      keyValuePair.Deconstruct(out num, out shieldBase1);
      ShieldBase shieldBase2 = shieldBase1;
      if (shieldBase2 != null && shieldBase2.Update(deltaTime))
        this.m_DirtyUID.Add(shieldBase2.owner.UID);
    }
  }

  private void UpdateBuffShield(float deltaTime)
  {
    foreach (KeyValuePair<int, List<BuffShield>> keyValuePair in this.m_BuffShieldDic)
    {
      int num;
      List<BuffShield> buffShieldList1;
      keyValuePair.Deconstruct(out num, out buffShieldList1);
      List<BuffShield> buffShieldList2 = buffShieldList1;
      if (buffShieldList2 != null && buffShieldList2.Count != 0)
      {
        int count = buffShieldList2.Count;
        for (int index = 0; index < count; ++index)
        {
          BuffShield buffShield = buffShieldList2[index];
          if (buffShield != null && buffShield.Update(deltaTime))
            this.m_DirtyUID.Add(buffShield.shield.owner.UID);
        }
      }
    }
  }

  public void RemoveAllShield(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    List<BuffShield> buffShieldList;
    if (this.m_BuffShieldDic != null && this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList))
    {
      if (!LinqExtensions.IsNullOrEmpty<BuffShield>((IList<BuffShield>) buffShieldList))
      {
        for (int index = 0; index < buffShieldList.Count; ++index)
          buffShieldList[index].UnInit();
      }
      this.m_BuffShieldDic.Remove(beUnit.UID);
    }
    ShieldBase shieldBase;
    if (this.m_SelfShiedDic == null || !this.m_SelfShiedDic.TryGetValue(beUnit.UID, out shieldBase))
      return;
    shieldBase.UnInit();
    this.m_SelfShiedDic.Remove(beUnit.UID);
  }

  public void InitSelfShield(BeUnit beUnit)
  {
    switch (beUnit)
    {
      case null:
        break;
      case CharacterUnit characterUnit:
        this.AddCharacterSelfShield(characterUnit);
        break;
      case EnemyUnit enemyUnit:
        this.AddEnemySelfShield(enemyUnit);
        break;
      case InteractiveUnit interactiveUnit:
        this.AddInteractiveSelfShield(interactiveUnit);
        break;
      case AlliedUnit alliedUnit:
        this.AddAlliedUnitSelfShield(alliedUnit);
        break;
      default:
        LogManager.LogError($"单位{beUnit.ExcelID}所对应的单位类型不支持添加SelfShield");
        break;
    }
  }

  private void AddAlliedUnitSelfShield(AlliedUnit alliedUnit)
  {
    FormulaUtilities.ServantShield servantShield = FormulaCalculate.ServantShield;
    servantShield.BaseShield = (double) alliedUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
    servantShield.ServantLv = (double) alliedUnit.AlliedLevel;
    float maxShield = (float) servantShield.GetValue();
    if ((double) maxShield <= 0.0)
      return;
    float curShield = maxShield;
    float attrValue1 = alliedUnit.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
    float attrValue2 = alliedUnit.GetAttrValue(AttributeType.ShieldChargingDelay, AttributeStateType.Final, false);
    RegAction reg = this.CalculateReg((BeUnit) alliedUnit);
    float delayTime = this.CalculateDelayTime(curShield, maxShield, attrValue2);
    SafetyShield safetyShield1 = new SafetyShield();
    safetyShield1.owner = (BeUnit) alliedUnit;
    safetyShield1.materialType = MaterialType.Null;
    safetyShield1.curShield = curShield;
    safetyShield1.maxShield = maxShield;
    safetyShield1.reg = attrValue1;
    safetyShield1.regAction = reg;
    safetyShield1.delayTime = delayTime;
    SafetyShield safetyShield2 = safetyShield1;
    this.m_SelfShiedDic.Add(alliedUnit.UID, (ShieldBase) safetyShield2);
    this.m_DirtyUID.Add(alliedUnit.UID);
  }

  private void AddCharacterSelfShield(CharacterUnit characterUnit)
  {
    float attrValue1 = characterUnit.GetAttrValue(AttributeType.CurShd, AttributeStateType.Final, false);
    float attrValue2 = characterUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
    float attrValue3 = characterUnit.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
    float attrValue4 = characterUnit.GetAttrValue(AttributeType.ShieldChargingDelay, AttributeStateType.Final, false);
    RegAction reg = this.CalculateReg((BeUnit) characterUnit);
    float delayTime = this.CalculateDelayTime(attrValue1, attrValue2, attrValue4);
    SafetyShield safetyShield1 = new SafetyShield();
    safetyShield1.owner = (BeUnit) characterUnit;
    safetyShield1.materialType = MaterialType.Null;
    safetyShield1.curShield = attrValue1;
    safetyShield1.maxShield = attrValue2;
    safetyShield1.reg = attrValue3;
    safetyShield1.regAction = reg;
    safetyShield1.delayTime = delayTime;
    SafetyShield safetyShield2 = safetyShield1;
    this.m_SelfShiedDic.Add(characterUnit.UID, (ShieldBase) safetyShield2);
    this.m_DirtyUID.Add(characterUnit.UID);
  }

  private void AddEnemySelfShield(EnemyUnit enemyUnit)
  {
    EnemyLevelSht enemyLevelSht = enemyUnit.EnemyLevelSht;
    if (enemyLevelSht == null)
      return;
    ShieldBase shieldBase = (ShieldBase) null;
    switch (enemyLevelSht.ShdType)
    {
      case ShdType.Null:
      case ShdType.MaxCount:
        if (shieldBase == null)
          break;
        this.m_SelfShiedDic.Add(enemyUnit.UID, shieldBase);
        this.m_DirtyUID.Add(enemyUnit.UID);
        break;
      case ShdType.Normal:
        float monsterShield = FormulaCalculate.GetMonsterShield(enemyLevelSht.EnmType, enemyLevelSht.FactionType, (float) enemyLevelSht.BaseShield, enemyUnit.EmyLv, enemyLevelSht.BaseLevel);
        if ((double) monsterShield > 0.0)
        {
          NormalShield normalShield = new NormalShield();
          normalShield.owner = (BeUnit) enemyUnit;
          normalShield.materialType = enemyLevelSht.ShdMaterial == MaterialType.Null ? MaterialType.Flesh : enemyLevelSht.ShdMaterial;
          normalShield.curShield = monsterShield;
          normalShield.maxShield = monsterShield;
          normalShield.reg = enemyUnit.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
          normalShield.delayTime = enemyLevelSht.ShdReInterval;
          shieldBase = (ShieldBase) normalShield;
          goto case ShdType.Null;
        }
        goto case ShdType.Null;
      case ShdType.TriesLimit:
        if (enemyLevelSht.BaseShield > 0)
        {
          LimitShield limitShield = new LimitShield();
          limitShield.owner = (BeUnit) enemyUnit;
          limitShield.materialType = enemyLevelSht.ShdMaterial == MaterialType.Null ? MaterialType.Flesh : enemyLevelSht.ShdMaterial;
          limitShield.curShield = (float) enemyLevelSht.BaseShield;
          limitShield.maxShield = (float) enemyLevelSht.BaseShield;
          limitShield.reg = enemyUnit.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
          limitShield.delayTime = enemyLevelSht.ShdReInterval;
          shieldBase = (ShieldBase) limitShield;
          goto case ShdType.Null;
        }
        goto case ShdType.Null;
      default:
        LogManager.LogError($"@策划 未实现的初始护盾类型{enemyLevelSht.ShdType}");
        goto case ShdType.Null;
    }
  }

  private void AddInteractiveSelfShield(InteractiveUnit interactiveUnit)
  {
    InteractionLevelSht interactionLevelSht = interactiveUnit.InteractionLevelSht;
    if (interactionLevelSht == null)
      return;
    float attrValue1 = interactiveUnit.GetAttrValue(AttributeType.MaxShd, AttributeStateType.Final, false);
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    int num1 = 0;
    if (activeRoom is EndlessRoom endlessRoom)
      num1 = endlessRoom.GetCurrentWave();
    FormulaUtilities.InteractionShd interactionShd = FormulaCalculate.InteractionShd;
    interactionShd.InteractionShieldFix = interactiveUnit.InteractionLevelSht.HasLevelFixShd ? (double) Singleton<LevelManager>.instance.levelSht.InteractionShieldFix : 1.0;
    interactionShd.MaxShd = (double) attrValue1;
    interactionShd.EndlessRound = (double) num1;
    float num2 = (float) interactionShd.GetValue();
    if ((double) num2 <= 0.0)
      return;
    float attrValue2 = interactiveUnit.GetAttrValue(AttributeType.ShdReg, AttributeStateType.Final, false);
    RegAction reg = this.CalculateReg((BeUnit) interactiveUnit);
    NormalShield normalShield1 = new NormalShield();
    normalShield1.owner = (BeUnit) interactiveUnit;
    normalShield1.materialType = MaterialType.Energy;
    normalShield1.curShield = num2;
    normalShield1.maxShield = num2;
    normalShield1.reg = attrValue2;
    normalShield1.regAction = reg;
    normalShield1.delayTime = interactionLevelSht.ShdReInterval;
    NormalShield normalShield2 = normalShield1;
    ShieldBase shieldBase;
    if (this.m_SelfShiedDic.TryGetValue(interactiveUnit.UID, out shieldBase))
    {
      shieldBase.UnInit();
      this.m_SelfShiedDic[interactiveUnit.UID] = (ShieldBase) normalShield2;
    }
    else
      this.m_SelfShiedDic.Add(interactiveUnit.UID, (ShieldBase) normalShield2);
    this.m_DirtyUID.Add(interactiveUnit.UID);
  }

  public void AddBuffShield(BuffUnit buffUnit, ShieldBase shdData)
  {
    BeUnit owner = shdData?.owner;
    if (owner == null || buffUnit == null || this.m_BuffShieldDic == null)
      return;
    shdData = this.LimitTmpShield(shdData);
    List<BuffShield> buffShieldList;
    if (!this.m_BuffShieldDic.TryGetValue(owner.UID, out buffShieldList))
    {
      buffShieldList = new List<BuffShield>();
      this.m_BuffShieldDic.Add(owner.UID, buffShieldList);
    }
    if (shdData.canStack)
    {
      for (int index = buffShieldList.Count - 1; index >= 0; --index)
      {
        if (buffShieldList[index].buffUnit == buffUnit)
        {
          ShieldBase shield = buffShieldList[index].shield;
          if (shdData.notStackMax)
            shdData.maxShield = shield.maxShield;
          else
            shdData.maxShield += shield.maxShield;
          shdData.curShield = Mathf.Clamp(shdData.curShield + shield.curShield, 0.0f, shdData.maxShield);
          break;
        }
      }
    }
    this.RemoveBuffShield(buffUnit, false);
    int count = buffShieldList.Count;
    for (int index = 0; index < count; ++index)
      buffShieldList[index].shield.materialType = shdData.materialType;
    ShieldBase shieldBase;
    if (this.m_SelfShiedDic.TryGetValue(owner.UID, out shieldBase))
      shieldBase.materialType = shdData.materialType;
    if (owner is EnemyUnit enemyUnit)
      enemyUnit.ShdMaterial = shdData.materialType;
    BuffShield buffShield = new BuffShield()
    {
      buffUnit = buffUnit,
      shield = shdData
    };
    buffShieldList.Add(buffShield);
    this.m_DirtyUID.Add(shdData.owner.UID);
  }

  public void RemoveBuffShield(BuffUnit buffUnit, bool sendRmvEvent = true)
  {
    List<BuffShield> buffShieldList;
    if (buffUnit == null || this.m_BuffShieldDic == null || !(buffUnit.Target is BeUnit target) || !this.m_BuffShieldDic.TryGetValue(target.UID, out buffShieldList))
      return;
    for (int index = buffShieldList.Count - 1; index >= 0; --index)
    {
      if (buffShieldList[index].buffUnit == buffUnit)
      {
        buffShieldList.RemoveAt(index);
        if (sendRmvEvent)
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffUnit, "OnShieldBeRmv");
        this.m_DirtyUID.Add(target.UID);
        break;
      }
    }
  }

  public float ShieldBeHit(BeUnit beUnit, float damage, List<float> changedShield = null)
  {
    ShieldBase selfShield;
    this.m_SelfShiedDic.TryGetValue(beUnit.UID, out selfShield);
    List<BuffShield> buffShieldList;
    this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList);
    if (!this.HasShield(selfShield, buffShieldList))
    {
      selfShield?.ResetDelayTimer();
      return damage;
    }
    if (buffShieldList != null)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        BuffShield buffShield = buffShieldList[index];
        if ((double) damage > 0.0)
        {
          float changedShield1;
          damage = buffShield.shield.ShieldBeHit(damage, out changedShield1);
          if ((double) changedShield1 > 0.0 && changedShield != null)
          {
            // ISSUE: explicit non-virtual call
            changedShield.Add(changedShield1);
          }
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.buffUnit, "OnShieldBeHit");
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.shield.owner, "OnAllShieldBeHit");
        }
        else
          break;
      }
    }
    if (selfShield != null && (double) damage > 0.0)
    {
      float changedShield2;
      damage = selfShield.ShieldBeHit(damage, out changedShield2);
      this.UpdateSelfShieldDelayTime(beUnit, selfShield);
      if ((double) changedShield2 > 0.0 && changedShield != null)
      {
        // ISSUE: explicit non-virtual call
        changedShield.Add(changedShield2);
      }
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, "OnAllShieldBeHit");
      this.CheckSelfShieldBeCrush(selfShield);
    }
    this.RemoveZeroShield(buffShieldList);
    this.m_DirtyUID.Add(beUnit.UID);
    if (beUnit.IsLocalPlayer())
    {
      this.AddShieldEffect(beUnit);
      this.AddShieldBeHitEffect(beUnit);
    }
    return damage;
  }

  public void CostShield(BeUnit beUnit, float damage)
  {
    List<BuffShield> buffShieldList;
    if (this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList) && buffShieldList != null)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        BuffShield buffShield = buffShieldList[index];
        float num = Mathf.Min(damage, buffShield.shield.curShield);
        buffShield.shield.curShield -= num;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.buffUnit, "OnShieldBeHit");
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.shield.owner, "OnAllShieldBeHit");
      }
      this.RemoveZeroShield(buffShieldList);
      this.m_DirtyUID.Add(beUnit.UID);
    }
    ShieldBase selfShield;
    if (!this.m_SelfShiedDic.TryGetValue(beUnit.UID, out selfShield) || selfShield == null)
      return;
    float num1 = Mathf.Min(damage, selfShield.curShield);
    selfShield.curShield -= num1;
    this.m_DirtyUID.Add(beUnit.UID);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, "OnAllShieldBeHit");
    this.CheckSelfShieldBeCrush(selfShield);
  }

  public void CostMaxShield(BeUnit beUnit, float damage)
  {
    List<BuffShield> buffShieldList;
    if (this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList) && buffShieldList != null)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        BuffShield buffShield = buffShieldList[index];
        buffShield.shield.maxShield -= damage;
        buffShield.shield.curShield = Mathf.Min(buffShield.shield.curShield, buffShield.shield.maxShield);
      }
      this.RemoveZeroShield(buffShieldList);
      this.m_DirtyUID.Add(beUnit.UID);
    }
    ShieldBase selfShield;
    if (!this.m_SelfShiedDic.TryGetValue(beUnit.UID, out selfShield) || selfShield == null)
      return;
    selfShield.maxShield -= damage;
    selfShield.curShield = Mathf.Min(selfShield.curShield, selfShield.maxShield);
    this.UpdateSelfShieldDelayTime(beUnit, selfShield);
    this.CheckSelfShieldBeCrush(selfShield);
    this.m_DirtyUID.Add(beUnit.UID);
  }

  public void CostShield(BeUnit beUnit, float damage, BuffUnit buffUnit)
  {
    List<BuffShield> buffShieldList;
    if (buffUnit == null || !this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList))
      return;
    int count = buffShieldList.Count;
    for (int index = 0; index < count; ++index)
    {
      BuffShield buffShield = buffShieldList[index];
      if (buffShield.buffUnit == buffUnit)
      {
        float num = Mathf.Min(damage, buffShield.shield.curShield);
        buffShield.shield.curShield -= num;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.buffUnit, "OnShieldBeHit");
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.shield.owner, "OnAllShieldBeHit");
        break;
      }
    }
    this.RemoveZeroShield(buffShieldList);
    this.m_DirtyUID.Add(beUnit.UID);
  }

  public void CostMaxShield(BeUnit beUnit, float damage, BuffUnit buffUnit)
  {
    List<BuffShield> buffShieldList;
    if (buffUnit == null || !this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList))
      return;
    int count = buffShieldList.Count;
    for (int index = 0; index < count; ++index)
    {
      BuffShield buffShield = buffShieldList[index];
      if (buffShield.buffUnit == buffUnit)
      {
        float num = Mathf.Min(damage, buffShield.shield.curShield);
        buffShield.shield.curShield -= num;
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.buffUnit, "OnShieldBeHit");
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.shield.owner, "OnAllShieldBeHit");
        break;
      }
    }
    this.RemoveZeroShield(buffShieldList);
    this.m_DirtyUID.Add(beUnit.UID);
  }

  private bool HasShield(ShieldBase selfShield, List<BuffShield> buffShieldList)
  {
    if (!LinqExtensions.IsNullOrEmpty<BuffShield>((IList<BuffShield>) buffShieldList))
      return true;
    return selfShield != null && (double) selfShield.curShield > 0.0;
  }

  private void CheckSelfShieldBeCrush(ShieldBase selfShield)
  {
    if (selfShield == null || (double) selfShield.curShield > 0.0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) selfShield.owner, "OnSelfShieldBeCrush");
  }

  private void RemoveZeroShield(List<BuffShield> buffShieldList)
  {
    if (buffShieldList == null)
      return;
    for (int index = buffShieldList.Count - 1; index >= 0; --index)
    {
      BuffShield buffShield = buffShieldList[index];
      if ((double) buffShield.shield.curShield <= 0.0)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) buffShield.buffUnit, "OnShieldBeCrush");
        buffShieldList.Remove(buffShield);
      }
    }
  }

  public MaterialType GetMaterialType(BeUnit beUnit)
  {
    if (beUnit == null || this.m_SelfShiedDic == null)
      return MaterialType.Null;
    ShieldBase shieldBase;
    if (this.m_SelfShiedDic.TryGetValue(beUnit.UID, out shieldBase))
      return shieldBase.materialType;
    List<BuffShield> buffShieldList;
    if (this.m_BuffShieldDic.TryGetValue(beUnit.UID, out buffShieldList))
    {
      for (int index = 0; index < buffShieldList.Count; ++index)
      {
        if (buffShieldList[index] != null)
          return buffShieldList[index].shield.materialType;
      }
    }
    return MaterialType.Null;
  }

  private void UpdateShieldAttributes(
    BeUnit beUnit,
    ShieldBase selfShield,
    List<BuffShield> buffShieldList)
  {
    if (selfShield == null && LinqExtensions.IsNullOrEmpty<BuffShield>((IList<BuffShield>) buffShieldList))
      return;
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    if (selfShield != null)
    {
      float num5 = beUnit.GetAttrValue(AttributeType.SelfMaxShdFix, AttributeStateType.Final, false) + 1f;
      num1 += selfShield.maxShield * num5;
      num2 += selfShield.curShield * num5;
    }
    if (buffShieldList != null)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        BuffShield buffShield = buffShieldList[index];
        num1 += buffShield.shield.maxShield;
        num2 += buffShield.shield.curShield;
        num3 += buffShield.shield.maxShield;
        num4 += buffShield.shield.curShield;
      }
    }
    if (this.CheckValid(num3) && this.CheckValid(num4))
    {
      beUnit.SetAttrValue(AttributeType.MaxTmpShd, num3);
      beUnit.SetAttrValue(AttributeType.CurTmpShd, num4);
    }
    if (this.CheckValid(num1) && this.CheckValid(num2))
    {
      beUnit.SetAttrValue(AttributeType.MaxShd, num1);
      beUnit.SetAttrValue(AttributeType.CurShd, num2);
    }
    else
    {
      if (buffShieldList != null)
      {
        int count = buffShieldList.Count;
        for (int index = 0; index < count; ++index)
        {
          BuffShield buffShield = buffShieldList[index];
          if (!this.CheckValid(buffShield.shield.maxShield) || !this.CheckValid(buffShield.shield.curShield))
            LogManager.LogError($"[UpdateShieldAttributes] 护盾数据异常,可能为玩家作弊: ShieldBuffID{buffShield.buffUnit.ExcelID} + max{buffShield.shield.maxShield} + cur{buffShield.shield.curShield}");
        }
      }
      if (selfShield == null || this.CheckValid(selfShield.maxShield) && this.CheckValid(selfShield.curShield))
        return;
      LogManager.LogError($"[UpdateShieldAttributes] 护盾数据异常,可能为玩家作弊: SelfShield + max{selfShield.maxShield} + cur{selfShield.curShield}");
    }
  }

  private bool CheckValid(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

  private void OnAttrValueChange(int uid, int attr, float finalValue, float changedValue)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.ShdReg:
        this.UpdateSelfShieldReg(uid, finalValue);
        break;
      case AttributeType.ShieldChargingDelay:
        this.UpdateSelfShieldDelayTime(uid, finalValue);
        break;
      case AttributeType.SelfMaxShdFix:
        this.UpdateSelfShieldFix(uid);
        break;
    }
  }

  private void UpdateSelfShieldReg(int uid, float shdReg)
  {
    ShieldBase shieldBase;
    if (!this.m_SelfShiedDic.TryGetValue(uid, out shieldBase))
      return;
    shieldBase.reg = shdReg;
  }

  private void UpdateSelfShieldDelayTime(int uid, float shieldChargingDelay)
  {
    ShieldBase shieldBase;
    if (!this.m_SelfShiedDic.TryGetValue(uid, out shieldBase))
      return;
    float curShield = shieldBase.curShield;
    float maxShield = shieldBase.maxShield;
    shieldBase.delayTime = this.CalculateDelayTime(curShield, maxShield, shieldChargingDelay);
  }

  private void UpdateSelfShieldDelayTime(BeUnit beUnit, ShieldBase selfShield)
  {
    if (!(beUnit is CharacterUnit))
      return;
    float curShield = selfShield.curShield;
    float maxShield = selfShield.maxShield;
    float attrValue = beUnit.GetAttrValue(AttributeType.ShieldChargingDelay, AttributeStateType.Final, false);
    selfShield.delayTime = this.CalculateDelayTime(curShield, maxShield, attrValue);
  }

  private void UpdateSelfShieldFix(int uid) => this.m_DirtyUID.Add(uid);

  private RegAction CalculateReg(BeUnit beUnit)
  {
    switch (beUnit)
    {
      case EnemyUnit _:
        return (RegAction) (shieldData => (float) ((double) shieldData.reg * (double) shieldData.maxShield / 100.0));
      case AlliedUnit _:
      case CharacterUnit _:
        return (RegAction) (shieldData =>
        {
          FormulaUtilities.ShdRegValue shdRegValue = FormulaCalculate.ShdRegValue;
          shdRegValue.MaxShd = (double) shieldData.maxShield;
          shdRegValue.ShdReg = (double) shieldData.reg;
          return (float) shdRegValue.GetValue();
        });
      default:
        InteractiveUnit interactiveUnit = beUnit as InteractiveUnit;
        return interactiveUnit != null ? (RegAction) (shieldData =>
        {
          FormulaUtilities.InteractionShdRegValue interactionShdRegValue = FormulaCalculate.InteractionShdRegValue;
          interactionShdRegValue.InteractionShieldFix = interactiveUnit.InteractionLevelSht.HasLevelFixShd ? (double) Singleton<LevelManager>.instance.levelSht.InteractionShieldFix : 1.0;
          interactionShdRegValue.ShdReg = (double) shieldData.reg;
          interactionShdRegValue.MaxShd = (double) shieldData.maxShield;
          return (float) interactionShdRegValue.GetValue();
        }) : (RegAction) null;
    }
  }

  private float CalculateDelayTime(float curShield, float maxShield, float shieldChargingDelay)
  {
    FormulaUtilities.ShieldDelayTime shieldDelayTime = FormulaCalculate.ShieldDelayTime;
    shieldDelayTime.CurShd = (double) curShield;
    shieldDelayTime.MaxShd = (double) maxShield;
    shieldDelayTime.ShieldChargingDelay = (double) shieldChargingDelay;
    return (float) shieldDelayTime.GetValue() * 1000f;
  }

  private void UpdateHpUI(BeUnit beUnit, ShieldBase selfShield, List<BuffShield> buffShieldList)
  {
    if (!(beUnit is EnemyUnit enemyUnit) || this.oldCountDic == null)
      return;
    bool flag1;
    if (!this.oldCountDic.TryGetValue(beUnit.UID, out flag1))
    {
      flag1 = false;
      this.oldCountDic.Add(beUnit.UID, false);
    }
    bool flag2 = this.IsCount(selfShield, buffShieldList);
    if (flag1 == flag2)
      return;
    this.oldCountDic[beUnit.UID] = flag2;
    if (flag2)
    {
      Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) enemyUnit, "GameEventHpSliderHUD");
      GameEventManager.RemoveGameEvent<GameEventEnemyUnitFalterSliderHUD>((BaseUnit) enemyUnit);
      GameEventManager.AddGameEvent<GameEventEnemyUnitCountHpSliderHUD>((BaseUnit) enemyUnit);
    }
    else
    {
      Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) enemyUnit, "GameEventHpSliderHUD");
      GameEventManager.AddGameEvent<GameEventEnemyUnitFalterSliderHUD>((BaseUnit) enemyUnit);
      GameEventManager.AddGameEvent<GameEventEnemyUnitHpSliderHUD>((BaseUnit) enemyUnit);
    }
  }

  private bool IsCount(ShieldBase selfShield, List<BuffShield> buffShieldList)
  {
    if (selfShield is LimitShield && (double) selfShield.curShield > 0.0)
      return true;
    if (buffShieldList != null)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        if (buffShieldList[index].shield is LimitShield)
          return true;
      }
    }
    return false;
  }

  private void AddShieldEffect(BeUnit beUnit)
  {
    if (beUnit == null || this.m_ShieldEffect == null)
      return;
    this.m_ShieldEffect.Add(beUnit);
  }

  private void CreateShieldEffect(BeUnit beUnit)
  {
    if (beUnit == null || (bool) (UnityEngine.Object) beUnit.beObject)
      return;
    GameObject pointGameObject = beUnit.beObject.GetPointGameObject(TPSData.PointType.chest);
    FollowEffectData followEffectData = new FollowEffectData()
    {
      effectCompID = beUnit.ExcelID,
      Self = (BaseUnit) beUnit,
      Caster = beUnit,
      OwnerExcelID = beUnit.ExcelID,
      effectID = 61234420,
      position = Vector3.zero,
      rotation = Quaternion.identity,
      scale = Vector3.one,
      forceFollowObject = pointGameObject,
      followUnit = beUnit,
      effectTime = 1500f,
      delayDestroyIsFollow = true
    };
    EffectData effectData;
    if (this.m_ShieldEffectDataDic.TryGetValue(beUnit, out effectData))
    {
      if (effectData.IsDestroy)
        this.RemoveEffect(beUnit);
      if ((double) followEffectData.effectTime <= 0.0 || !((UnityEngine.Object) effectData.BeObject != (UnityEngine.Object) null))
        return;
      effectData.BeObject.ResetDelayTime(followEffectData.effectTime / 1000f);
    }
    else
    {
      EffectData followEffectByStruct = Singleton<EffectManager>.instance.CreateFollowEffectByStruct(followEffectData);
      Singleton<EffectManager>.instance.AddUnIndependentEffects(followEffectData, followEffectByStruct);
      Singleton<EffectManager>.instance.AddFollowEffects(followEffectByStruct);
      this.m_ShieldEffectDataDic.Add(beUnit, followEffectByStruct);
    }
  }

  private void RemoveEffect(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    Singleton<EffectManager>.instance.RemoveUnIndependentCompIDEffects(beUnit.ExcelID, (BaseUnit) beUnit, ComponentType.Entity);
  }

  private void AddShieldBeHitEffect(BeUnit beUnit)
  {
    if (beUnit == null || this.m_ShieldBeHitEffect == null)
      return;
    this.m_ShieldBeHitEffect.Add(beUnit);
  }

  private void CreateShieldBeHitEffect(BeUnit beUnit)
  {
    BeUnitSnapShot attackerSnapShot = beUnit.LastDamageInfo?.attackerSnapShot;
    GameObject pointGameObject = beUnit.beObject.GetPointGameObject(TPSData.PointType.chest);
    if (beUnit.Invalid() || attackerSnapShot == null || (UnityEngine.Object) pointGameObject == (UnityEngine.Object) null || attackerSnapShot.attackerPosition == Vector3.positiveInfinity)
      return;
    Vector3 forward = attackerSnapShot.attackerPosition - pointGameObject.transform.position;
    FollowEffectData data = new FollowEffectData()
    {
      effectCompID = beUnit.ExcelID,
      Self = (BaseUnit) beUnit,
      Caster = beUnit,
      OwnerExcelID = beUnit.ExcelID,
      effectID = 61234421,
      position = Vector3.zero,
      rotation = Quaternion.LookRotation(forward),
      scale = Vector3.one,
      forceFollowObject = pointGameObject,
      followUnit = beUnit,
      effectTime = 1000f,
      independentLife = true
    };
    EffectData followEffectByStruct = Singleton<EffectManager>.instance.CreateFollowEffectByStruct(data);
    Singleton<EffectManager>.instance.AddIndependentEffects(data.Self, data.Caster, data.effectID, followEffectByStruct, data.Type);
  }

  private ShieldBase LimitTmpShield(ShieldBase shdData)
  {
    if (!(shdData.owner is CharacterUnit owner))
      return shdData;
    List<BuffShield> buffShieldList;
    int num1 = this.m_BuffShieldDic.TryGetValue(owner.UID, out buffShieldList) ? 1 : 0;
    float num2 = 0.0f;
    if (num1 != 0)
    {
      int count = buffShieldList.Count;
      for (int index = 0; index < count; ++index)
      {
        BuffShield buffShield = buffShieldList[index];
        num2 += buffShield.shield.maxShield;
      }
    }
    float num3 = 1200f;
    if ((double) num2 + (double) shdData.maxShield > (double) num3)
    {
      float num4 = Mathf.Max(0.0f, num3 - num2);
      shdData.maxShield = num4;
      shdData.curShield = num4;
    }
    return shdData;
  }
}
