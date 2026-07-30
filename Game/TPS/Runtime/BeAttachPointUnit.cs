// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeAttachPointUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Guirao.UltimateTextDamage;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Quest;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeAttachPointUnit : BaseUnit
{
  public HurtBox BeHitBox;
  private Material[] _materials;
  private float m_CurHp;
  public float MaxHp;
  public BeUnit _beUnit;
  private Transform _attackPoint;
  private CommonEntityObject _uiWeaknessObj;
  private IGameEvent _gameEvent;
  private Dictionary<ElementFlag, float> _elementRateDic;
  private float attachFix;

  public MaterialType MaterialType
  {
    get
    {
      AttachPointSht attachPointSht = this.attachPointSht;
      return attachPointSht == null ? MaterialType.Null : attachPointSht.MaterialType;
    }
  }

  public AttachPointSht attachPointSht { get; private set; }

  public bool IsWeakness
  {
    get
    {
      AttachPointSht attachPointSht = this.attachPointSht;
      return attachPointSht != null && (double) attachPointSht.AttachFix >= 1.5;
    }
  }

  public bool Invalid
  {
    get
    {
      if ((UnityEngine.Object) this.BeHitBox == (UnityEngine.Object) null)
        return true;
      AttachPointSht attachPointSht = this.attachPointSht;
      return (attachPointSht != null ? (attachPointSht.AttachPointType != AttachPointType.Normal ? 1 : 0) : 1) != 0 && (double) this.CurHp <= 0.0;
    }
  }

  public bool IsBroken { get; private set; }

  public bool IsSelfInvincible { get; set; }

  public bool IsFollowInvincible
  {
    get
    {
      if (this.attachPointSht.AttachPointType == AttachPointType.Independent)
        return false;
      return this._beUnit.HasState(StateFlag.Invincible) || !this._beUnit.CanBeHurt;
    }
  }

  public bool ShowDamageText
  {
    get
    {
      AttachPointSht attachPointSht = this.attachPointSht;
      return attachPointSht == null || attachPointSht.DmgShowBool;
    }
  }

  private bool UseCommonBreakSound
  {
    get
    {
      AttachPointSht attachPointSht = this.attachPointSht;
      return attachPointSht == null || attachPointSht.GenSoundBool;
    }
  }

  public DamageProcessInfo LastDamageInfo { get; private set; }

  public float CurHp
  {
    get => this.m_CurHp;
    private set
    {
      float num = Mathf.Clamp(value, 0.0f, this.MaxHp);
      if ((double) num - (double) this.m_CurHp == 0.0)
        return;
      this.m_CurHp = num;
    }
  }

  public void Init(BeUnit beUnit, int pointID)
  {
    this.ExcelID = pointID;
    this._beUnit = beUnit;
    this.attachPointSht = Singleton<ExcelDataLoader>.GetInstance().Get<AttachPointSht>(pointID);
    if (this.attachPointSht == null)
    {
      if (beUnit != null)
        LogManager.LogError($"@策划 单位{beUnit.ExcelID} 找不到挂点表{pointID}");
      else
        LogManager.LogError($"@策划 单位为空 + 找不到挂点表{pointID}");
    }
    else
    {
      if ((UnityEngine.Object) beUnit?.beObject == (UnityEngine.Object) null)
        return;
      this._attackPoint = beUnit.beObject.transform.Find("Colliders/" + this.attachPointSht.AttachPointName);
      if ((UnityEngine.Object) this._attackPoint == (UnityEngine.Object) null)
      {
        LogManager.LogError($"@策划 单位{beUnit.ExcelID} 找不到挂点{this.attachPointSht.AttachPointName}");
      }
      else
      {
        this._attackPoint.gameObject.CustomActive(true);
        this.BeHitBox = this._attackPoint.GetComponent<HurtBox>();
        if ((UnityEngine.Object) this.BeHitBox == (UnityEngine.Object) null)
        {
          LogManager.LogError($"@策划 单位{beUnit.ExcelID} 未挂载hurtBox");
        }
        else
        {
          this.BeHitBox.AttachPointUnit = this;
          this.BeHitBox.Init(this._beUnit.beObject);
          this.BeHitBox.InitAttachPoint(this.attachPointSht);
          this.attachFix = this.attachPointSht.AttachFix;
          switch (this.attachPointSht.AttachPointType)
          {
            case AttachPointType.Independent:
              if (this.attachPointSht.ShowUIBlood)
              {
                this._gameEvent = (IGameEvent) GameEventManager.AddGameEvent<GameEventAttachPointUnitHpSliderHUD>((BaseUnit) this);
                break;
              }
              break;
            case AttachPointType.Limb:
              if (this.attachPointSht.ShowUIBlood)
              {
                this._gameEvent = (IGameEvent) GameEventManager.AddGameEvent<GameEventAttachPointUnitHpSliderHUD>((BaseUnit) this);
                break;
              }
              break;
            case AttachPointType.TriesLimit:
              if (this.attachPointSht.ShowUIBlood)
              {
                this._gameEvent = (IGameEvent) GameEventManager.AddGameEvent<GameEventAttachPointUnitCountHpSliderHUD>((BaseUnit) this);
                break;
              }
              break;
          }
          this.m_CurHp = this.MaxHp = FormulaCalculate.GetBeAttachPointHp(this.attachPointSht.AttachPointType, this.attachPointSht.HPRatio, (float) (int) beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false));
          this.IsBroken = false;
          if ((UnityEngine.Object) this.BeHitBox != (UnityEngine.Object) null)
            this.BeHitBox.ShowOrHideOn(true);
          this._elementRateDic = IDictionaryPool<ElementFlag, float>.Get();
        }
      }
    }
  }

  public void Break()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      if (!RoomManagerDemo.IsAiOnThisMachine(this._beUnit) || this.IsBroken)
        return;
      float curHp = this.CurHp;
      this.CurHp = 0.0f;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", this, this.CurHp - curHp);
    }
    else
    {
      if (this.IsBroken)
        return;
      this.CurHp = 0.0f;
      this.OnBreak();
    }
  }

  private void OnBreak()
  {
    if (this.IsBroken)
      return;
    this.IsBroken = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit>((object) this._beUnit, "OnBreakAttachPoint", this);
    QuestEvent.BreakAttachPoint(this.ExcelID);
    if ((UnityEngine.Object) this.BeHitBox != (UnityEngine.Object) null)
      this.BeHitBox.ShowOrHideOn(false);
    this.PlayAudio();
  }

  public void Recover()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      if (!RoomManagerDemo.IsAiOnThisMachine(this._beUnit) || !this.IsBroken)
        return;
      float curHp = this.CurHp;
      this.CurHp = this.MaxHp;
      this.ShowOrHide(true);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", this, this.CurHp - curHp);
    }
    else
    {
      if (!this.IsBroken)
        return;
      this.CurHp = this.MaxHp;
      this.IsBroken = false;
      this.ShowOrHide(true);
    }
  }

  public void SetHp(float value)
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      if (!RoomManagerDemo.IsAiOnThisMachine(this._beUnit))
        return;
      float curHp = this.CurHp;
      this.CurHp = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", this, this.CurHp - curHp);
    }
    else
    {
      this.CurHp = value;
      this.IsBroken = (double) this.CurHp > 0.0;
    }
  }

  public void SetHpPer(float per) => this.SetHp(this.MaxHp * per);

  public void NetSetHp(float value)
  {
    this.CurHp = value;
    if ((double) this.CurHp <= 0.0)
      this.OnBreak();
    else
      this.IsBroken = false;
  }

  public void ShowOrHide(bool show, float autoHideTimer = 0.0f)
  {
    if (this.attachPointSht.AttachPointType != AttachPointType.Fragile && this.Invalid)
      return;
    if (this.attachPointSht.AttachPointType != AttachPointType.Normal)
      this.BeHitBox.ShowOrHideOn(show);
    if (show && (double) autoHideTimer > 0.0)
      Timing.CallDelayed(autoHideTimer / 1000f, (Action) (() => this.ShowOrHide(false)));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit, bool>((object) this._beUnit, "OnShowOrHideAttachPoint", this, show);
  }

  public void UnInit()
  {
    if ((UnityEngine.Object) this.BeHitBox != (UnityEngine.Object) null)
      this.BeHitBox.Clear();
    this.LastDamageInfo?.Recycle();
    this.LastDamageInfo = (DamageProcessInfo) null;
    if (this._gameEvent != null)
      GameEventManager.RemoveGameEvent((BaseUnit) this, this._gameEvent);
    IDictionaryPool<ElementFlag, float>.Release(this._elementRateDic);
    this._elementRateDic = (Dictionary<ElementFlag, float>) null;
  }

  public Vector3 GetPosition() => this.BeHitBox.GetPosition();

  public Vector3 GetHitPosition() => this.BeHitBox.GetHitPosition();

  public GameObject GetGameObject() => this.BeHitBox.gameObject;

  public Vector3 GetRotation() => this.BeHitBox.GetRotation();

  public float GetAttachFix() => this.attachFix;

  public void AddAttachFix(float value) => this.attachFix += value;

  public float GetAOEDmgPriority()
  {
    AttachPointSht attachPointSht = this.attachPointSht;
    return attachPointSht != null ? (float) attachPointSht.AOEDmgPriority : 1f;
  }

  public void DamageProcess(DamageProcessInfo damageProcessInfo)
  {
    this.CalculateDamage(damageProcessInfo);
    this.BeHit(damageProcessInfo);
    if (!this.CanTakeDamage(damageProcessInfo))
      return;
    this.LastDamageInfo?.Recycle();
    damageProcessInfo.Use();
    this.LastDamageInfo = damageProcessInfo;
    this.TakeDamageBefore(damageProcessInfo);
    this.TakeDamage(damageProcessInfo);
    this.TakeDamageAfter();
  }

  public void DamagePerformanceProcess(DamageProcessInfo damageProcessInfo)
  {
    this.PerformanceTakeDamage(damageProcessInfo);
  }

  private void CalculateDamage(DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo.costHitPrice *= this.attachPointSht.FalterFloat;
    if (this.attachPointSht.AttachPointType != AttachPointType.TriesLimit)
      return;
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (OneElement element in (IEnumerable<OneElement>) damageProcessInfo.elementInfo.Elements)
    {
      double num3 = (double) num1;
      ElementRateInfo rate = element.Rate;
      double baseRate = (double) rate.BaseRate;
      rate = element.Rate;
      double extraRate = (double) rate.ExtraRate;
      double num4 = (baseRate + extraRate) * (double) element.Damage.OriginDamage;
      num1 = (float) (num3 + num4);
      num2 += element.Damage.OriginDamage;
    }
    float num5 = num1 / num2;
    float fixedDamage = (double) num5 >= 1.5 ? Utility.Round(num5) : 1f;
    damageProcessInfo.ReCalculateByFixedDamage(fixedDamage);
    damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
  }

  private void BeHit(DamageProcessInfo damageProcessInfo)
  {
    if (!this.IsWeakness)
      return;
    damageProcessInfo.AddFlag(DamagePerformanceFlag.WeaknessEffect);
  }

  private bool CanTakeDamage(DamageProcessInfo damageProcessInfo)
  {
    if ((double) this.CurHp <= 0.0 || this.attachPointSht.AttachPointType == AttachPointType.Normal || this.attachPointSht.AttachPointType == AttachPointType.Fragile || this.IsFollowInvincible)
      return false;
    if (!this.IsSelfInvincible)
      return true;
    damageProcessInfo.ReCalculateByFixedDamage(0.0f);
    return false;
  }

  private void TakeDamageBefore(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.DontTriggerOnHit))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit>((object) this._beUnit, "OnHitAttachPoint", this);
  }

  private void TakeDamage(DamageProcessInfo damageProcessInfo)
  {
    if ((double) this.CurHp <= 0.0)
      return;
    float finalDmg = 0.0f;
    float num = ElementInfo.UpdateFinalDmg(this.attachPointSht, damageProcessInfo, finalDmg);
    float damageValue = (float) DamageCalculator.LimitDmg(damageProcessInfo.damage + num);
    damageProcessInfo.damage = damageValue;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (damageProcessInfo.IsLocalDamage())
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", this, -damageValue);
    }
    else
    {
      this.CurHp -= damageValue;
      if ((double) this.CurHp <= 0.0)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAttachPointUnit>((object) damageProcessInfo.Attacker, "OnBreakOtherAttachPoint", this);
        this.OnBreak();
      }
    }
    if (this.attachPointSht.AttachPointType == AttachPointType.Limb)
      return;
    this.UIShowDamageText(damageValue, damageProcessInfo);
  }

  private void PerformanceTakeDamage(DamageProcessInfo damageProcessInfo)
  {
    if (!Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, this.BeHitBox.transform.position, 1.2f) || damageProcessInfo.HasFlag(DamageFlag.DontShowGloss))
      return;
    switch (this.attachPointSht.AttachPointType)
    {
      case AttachPointType.Independent:
      case AttachPointType.TriesLimit:
        this.BeHitBox.ShowGloss(damageProcessInfo);
        break;
    }
  }

  private void TakeDamageAfter()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>((object) this, "OnHitAfter", this.LastDamageInfo);
  }

  private void PlayAudio()
  {
    Singleton<AudioManager>.instance.PlayEnemyBeHitVoice(61250004, this._beUnit.ExcelID, this.BeHitBox.gameObject);
    if (Singleton<AudioManager>.instance.disEnableWeakVoice)
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(this.UseCommonBreakSound ? 61250126 : 61250225, this._beUnit.ExcelID, this.BeHitBox.gameObject);
  }

  private void UIShowDamageText(float damageValue, DamageProcessInfo damageProcessInfo)
  {
    if (!this.ShowDamageText)
      return;
    Vector3 hitPosition = this.GetHitPosition();
    string damageTextKey = this.GetDamageTextKey(damageProcessInfo);
    double damageValue1 = (double) damageValue;
    string key = damageTextKey;
    DamageProcessInfo damageProcessInfo1 = damageProcessInfo;
    UltimateTextDamageManager.TakeDamage(hitPosition, (float) damageValue1, key, damageProcessInfo1);
  }

  private string GetDamageTextKey(DamageProcessInfo damageProcessInfo)
  {
    return UITextDamageCanvasBase.GetDamageTextKey(damageProcessInfo);
  }

  public float GetElementDmgFix(DamageProcessInfo damageProcessInfo, ElementFlag elementFlag)
  {
    return 0.0f;
  }

  public float GetElementRate(ElementFlag elementType)
  {
    if (this._elementRateDic == null)
      this._elementRateDic = IDictionaryPool<ElementFlag, float>.Get();
    float elementRate1;
    if (this._elementRateDic.TryGetValue(elementType, out elementRate1))
      return elementRate1;
    float[] numArray;
    if (!DamageCalculator.MatToRate.TryGetValue(this.MaterialType, out numArray))
      return 1f;
    int index = Util.EnumIntToIndex((int) elementType);
    if (index < 0 || index >= numArray.Length)
      return 1f;
    float elementRate2 = numArray[index];
    this._elementRateDic.Add(elementType, elementRate2);
    return elementRate2;
  }

  public float GetElementRateIncludeShield(int eleNum)
  {
    MaterialType materialType1 = this.GetMaterialType1();
    float[] numArray;
    return !DamageCalculator.MatToRate.TryGetValue(materialType1, out numArray) ? 1f : numArray[eleNum];
  }

  public MaterialType GetMaterialType1()
  {
    MaterialType materialType;
    return this._beUnit.TryGetShieldMaterialType(out materialType) ? materialType : this.MaterialType;
  }

  public float GetElementRateIncludeShield(int eleNum, MaterialType shieldMaterialType)
  {
    float[] numArray;
    return !DamageCalculator.MatToRate.TryGetValue(shieldMaterialType, out numArray) ? 1f : numArray[eleNum];
  }

  public float GetElementRateIncludeShield(ElementFlag elementType)
  {
    MaterialType key = this.MaterialType;
    MaterialType materialType;
    if (this._beUnit.TryGetShieldMaterialType(out materialType))
      key = materialType;
    float[] numArray;
    if (!DamageCalculator.MatToRate.TryGetValue(key, out numArray))
      return 1f;
    int index = Util.EnumIntToIndex((int) elementType);
    return index < 0 || index >= numArray.Length ? 1f : numArray[index];
  }

  public float GetElementExtraRate(int eleNum)
  {
    return this.attachPointSht?.ElementExtraRate == null || eleNum < 0 || eleNum >= this.attachPointSht.ElementExtraRate.Length ? 0.0f : this.attachPointSht.ElementExtraRate[eleNum];
  }

  public float GetElementExtraRate(ElementFlag elementType)
  {
    int index = Util.EnumIntToIndex((int) elementType);
    return this.attachPointSht?.ElementExtraRate == null || index < 0 || index >= this.attachPointSht.ElementExtraRate.Length ? 0.0f : this.attachPointSht.ElementExtraRate[index];
  }
}
