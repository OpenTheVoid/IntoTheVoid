// Decompiled with JetBrains decompiler
// Type: CommonChangeRimLightingComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class CommonChangeRimLightingComponent : CommonComponentBase
{
  public EffectLevel Level;
  public CommonChangeRimLightingComponent.IChangeMat[] IChangeMatList;
  public SharedPInt Delay;
  private CoroutineHandle _delayHandle;

  public override void OnAwake(int uid)
  {
    CommonChangeRimLightingComponent.IChangeMat[] ichangeMatList = this.IChangeMatList;
    if (ichangeMatList != null)
      ichangeMatList.SafeSetReferenceID(uid);
    this.Delay?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeRimLightingComponent lightingComponent = ReferencePool.Acquire<CommonChangeRimLightingComponent>();
    lightingComponent.Level = this.Level;
    CommonChangeRimLightingComponent.IChangeMat[] ichangeMatList = this.IChangeMatList;
    lightingComponent.IChangeMatList = ichangeMatList != null ? ichangeMatList.Copy() : (CommonChangeRimLightingComponent.IChangeMat[]) null;
    lightingComponent.Delay = this.Delay?.Copy();
    return (IComponent) lightingComponent;
  }

  public override void Clear()
  {
    CommonChangeRimLightingComponent.IChangeMat[] ichangeMatList = this.IChangeMatList;
    if (ichangeMatList != null)
      ichangeMatList.Release();
    SharedPInt delay = this.Delay;
    if (delay == null)
      return;
    ((IReference) delay).Release();
  }

  public override bool OnEnter()
  {
    if (QualityManager.EffectLevel < this.Level)
      return true;
    if (this.Delay != null && this.Delay.Value > 0)
    {
      this._delayHandle = Timing.CallDelayed((float) this.Delay.Value / 1000f, (Action) (() =>
      {
        foreach (CommonChangeRimLightingComponent.IChangeMat ichangeMat in this.IChangeMatList)
          ichangeMat?.Invoke(this.Self);
      }));
    }
    else
    {
      foreach (CommonChangeRimLightingComponent.IChangeMat ichangeMat in this.IChangeMatList)
        ichangeMat?.Invoke(this.Self);
    }
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._delayHandle);
    return true;
  }

  public interface IChangeMat : 
    IDynamicCopy<CommonChangeRimLightingComponent.IChangeMat>,
    IReference,
    IDynamicReference
  {
    void Invoke(BaseUnit selfUnit);
  }

  public class IChangeMatFloat : 
    CommonChangeRimLightingComponent.IChangeMat,
    IDynamicCopy<CommonChangeRimLightingComponent.IChangeMat>,
    IReference,
    IDynamicReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPString Name;
    public SharedPFloat Value;
    public SharedPFloat ResetValue;
    public SharedPFloat Duration;
    public Ease EaseType;
    public SharedPFloat Overshoot;
    public SharedPFloat Period;
    private SkillUnitBase _skillUnit;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.Name?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
      this.ResetValue?.SafeSetReferenceID(uid);
      this.Duration?.SafeSetReferenceID(uid);
      this.Overshoot?.SafeSetReferenceID(uid);
      this.Period?.SafeSetReferenceID(uid);
    }

    public CommonChangeRimLightingComponent.IChangeMat Copy()
    {
      CommonChangeRimLightingComponent.IChangeMatFloat ichangeMatFloat = ReferencePool.Acquire<CommonChangeRimLightingComponent.IChangeMatFloat>();
      ichangeMatFloat.BeUnit = this.BeUnit?.Copy();
      ichangeMatFloat.Name = this.Name?.Copy();
      ichangeMatFloat.Value = this.Value?.Copy();
      ichangeMatFloat.ResetValue = this.ResetValue?.Copy();
      ichangeMatFloat.Duration = this.Duration?.Copy();
      ichangeMatFloat.EaseType = this.EaseType;
      ichangeMatFloat.Overshoot = this.Overshoot?.Copy();
      ichangeMatFloat.Period = this.Period?.Copy();
      return (CommonChangeRimLightingComponent.IChangeMat) ichangeMatFloat;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPString name = this.Name;
      if (name != null)
        ((IReference) name).Release();
      SharedPFloat reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPFloat resetValue = this.ResetValue;
      if (resetValue != null)
        ((IReference) resetValue).Release();
      SharedPFloat duration = this.Duration;
      if (duration != null)
        ((IReference) duration).Release();
      SharedPFloat overshoot = this.Overshoot;
      if (overshoot != null)
        ((IReference) overshoot).Release();
      SharedPFloat period = this.Period;
      if (period == null)
        return;
      ((IReference) period).Release();
    }

    public void Invoke(BaseUnit selfUnit)
    {
      if (this.Name == null)
        LogManager.LogError($"{selfUnit?.ExcelID} [IChangeMatFloat] Name不能为空");
      else if (this.Value == null)
      {
        LogManager.LogError($"{selfUnit?.ExcelID} [IChangeMatFloat] Value不能为空");
      }
      else
      {
        BeUnit beUnit = this.BeUnit?.GetValue();
        if (beUnit == null)
        {
          LogManager.LogError($"{selfUnit?.ExcelID} [IChangeMatFloat] beUnit单位不能为空");
        }
        else
        {
          BeObject beObject = beUnit.beObject;
          if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
          {
            LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatFloat] 单位的object不能为空");
          }
          else
          {
            string propertyName = this.Name.Value;
            SharedPFloat duration1 = this.Duration;
            float duration2 = duration1 != null ? duration1.Value : 0.0f;
            float num = this.Value.Value;
            if (this.Overshoot != null && this.Period != null)
              beObject.ChangeCharaAllMatProperty(propertyName, num, duration2, this.EaseType, this.Overshoot.Value, this.Period.Value);
            else
              beObject.ChangeCharaAllMatProperty(propertyName, num, duration2, this.EaseType);
            if (!(selfUnit is SkillUnitBase skillUnitBase))
              return;
            this._skillUnit = skillUnitBase;
            Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
          }
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase || this.ResetValue == null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      string propertyName = this.Name.Value;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      float num = this.ResetValue.Value;
      beObject.ChangeCharaAllMatProperty(propertyName, num, duration2, this.EaseType);
    }
  }

  public class IChangeMatColor : 
    CommonChangeRimLightingComponent.IChangeMat,
    IDynamicCopy<CommonChangeRimLightingComponent.IChangeMat>,
    IReference,
    IDynamicReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPString Name;
    public SharedPColor Value;
    public SharedPColor ResetValue;
    public SharedPFloat Duration;
    public Ease EaseType;
    public SharedPFloat Overshoot;
    public SharedPFloat Period;
    private SkillUnitBase _skillUnit;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.Name?.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
      this.ResetValue?.SafeSetReferenceID(uid);
      this.Duration?.SafeSetReferenceID(uid);
      this.Overshoot?.SafeSetReferenceID(uid);
      this.Period?.SafeSetReferenceID(uid);
    }

    public CommonChangeRimLightingComponent.IChangeMat Copy()
    {
      CommonChangeRimLightingComponent.IChangeMatColor ichangeMatColor = ReferencePool.Acquire<CommonChangeRimLightingComponent.IChangeMatColor>();
      ichangeMatColor.BeUnit = this.BeUnit?.Copy();
      ichangeMatColor.Name = this.Name?.Copy();
      ichangeMatColor.Value = this.Value?.Copy();
      ichangeMatColor.ResetValue = this.ResetValue?.Copy();
      ichangeMatColor.Duration = this.Duration?.Copy();
      ichangeMatColor.EaseType = this.EaseType;
      ichangeMatColor.Overshoot = this.Overshoot?.Copy();
      ichangeMatColor.Period = this.Period?.Copy();
      return (CommonChangeRimLightingComponent.IChangeMat) ichangeMatColor;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPString name = this.Name;
      if (name != null)
        ((IReference) name).Release();
      SharedPColor reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPColor resetValue = this.ResetValue;
      if (resetValue != null)
        ((IReference) resetValue).Release();
      SharedPFloat duration = this.Duration;
      if (duration != null)
        ((IReference) duration).Release();
      SharedPFloat overshoot = this.Overshoot;
      if (overshoot != null)
        ((IReference) overshoot).Release();
      SharedPFloat period = this.Period;
      if (period == null)
        return;
      ((IReference) period).Release();
    }

    public void Invoke(BaseUnit selfUnit)
    {
      if (this.Name == null)
        LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatColor] Name不能为空");
      else if (this.Value == null)
      {
        LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatColor] Value不能为空");
      }
      else
      {
        BeUnit beUnit = this.BeUnit?.GetValue();
        if (beUnit == null)
        {
          LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatColor] 单位不能为空");
        }
        else
        {
          BeObject beObject = beUnit.beObject;
          if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
          {
            LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatColor] 单位的object不能为空");
          }
          else
          {
            string propertyName = this.Name.Value;
            Color color = this.Value.Value;
            SharedPFloat duration1 = this.Duration;
            float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
            if (this.Overshoot != null && this.Period != null)
              beObject.ChangeCharaAllMatProperty(propertyName, color, duration2, this.EaseType, this.Overshoot.Value, this.Period.Value);
            else
              beObject.ChangeCharaAllMatProperty(propertyName, color, duration2, this.EaseType);
            if (!(selfUnit is SkillUnitBase skillUnitBase))
              return;
            this._skillUnit = skillUnitBase;
            Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
          }
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase || this.ResetValue == null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      string propertyName = this.Name.Value;
      Color color = this.Value.Value;
      beObject.ChangeCharaAllMatProperty(propertyName, color, duration2, this.EaseType);
    }
  }

  public class IChangeMatHDRColor : 
    CommonChangeRimLightingComponent.IChangeMat,
    IDynamicCopy<CommonChangeRimLightingComponent.IChangeMat>,
    IReference,
    IDynamicReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPString Name;
    [ColorUsage(true, true)]
    public Color Value;
    [ColorUsage(true, true)]
    public Color ResetValue;
    public SharedPFloat Duration;
    public Ease EaseType;
    private SkillUnitBase _skillUnit;

    public void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.Name?.SafeSetReferenceID(uid);
      this.Duration?.SafeSetReferenceID(uid);
    }

    public CommonChangeRimLightingComponent.IChangeMat Copy()
    {
      CommonChangeRimLightingComponent.IChangeMatHDRColor ichangeMatHdrColor = ReferencePool.Acquire<CommonChangeRimLightingComponent.IChangeMatHDRColor>();
      ichangeMatHdrColor.BeUnit = this.BeUnit?.Copy();
      ichangeMatHdrColor.Name = this.Name?.Copy();
      ichangeMatHdrColor.Value = this.Value;
      ichangeMatHdrColor.ResetValue = this.ResetValue;
      ichangeMatHdrColor.Duration = this.Duration?.Copy();
      ichangeMatHdrColor.EaseType = this.EaseType;
      return (CommonChangeRimLightingComponent.IChangeMat) ichangeMatHdrColor;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPString name = this.Name;
      if (name != null)
        ((IReference) name).Release();
      SharedPFloat duration = this.Duration;
      if (duration == null)
        return;
      ((IReference) duration).Release();
    }

    public void Invoke(BaseUnit selfUnit)
    {
      if (this.Name == null)
      {
        LogManager.LogError($"{selfUnit.ExcelID} [IChangeMatColor] Name不能为空");
      }
      else
      {
        BeUnit beUnit = this.BeUnit?.GetValue();
        if (beUnit == null)
        {
          LogManager.LogError("[IChangeMatFloat] 单位不能为空");
        }
        else
        {
          BeObject beObject = beUnit.beObject;
          if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
          {
            LogManager.LogError("[IChangeMatFloat] 单位的object不能为空");
          }
          else
          {
            SharedPFloat duration1 = this.Duration;
            float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
            string propertyName = this.Name.Value;
            beObject.ChangeCharaAllMatProperty(propertyName, this.Value, duration2, this.EaseType);
            if (!(selfUnit is SkillUnitBase skillUnitBase))
              return;
            this._skillUnit = skillUnitBase;
            Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
          }
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      string propertyName = this.Name.Value;
      beObject.ChangeCharaAllMatProperty(propertyName, this.ResetValue, duration2, this.EaseType);
    }
  }
}
