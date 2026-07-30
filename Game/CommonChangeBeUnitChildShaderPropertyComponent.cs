// Decompiled with JetBrains decompiler
// Type: CommonChangeBeUnitChildShaderPropertyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class CommonChangeBeUnitChildShaderPropertyComponent : CommonComponentBase
{
  public CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty[] IChangeShaderPropertyList;

  public override void OnAwake(int uid)
  {
    foreach (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty ichangeShaderProperty in this.IChangeShaderPropertyList)
      ichangeShaderProperty?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeBeUnitChildShaderPropertyComponent propertyComponent = ReferencePool.Acquire<CommonChangeBeUnitChildShaderPropertyComponent>();
    propertyComponent.IChangeShaderPropertyList = new CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty[this.IChangeShaderPropertyList.Length];
    for (int index = 0; index < this.IChangeShaderPropertyList.Length; ++index)
      propertyComponent.IChangeShaderPropertyList[index] = this.IChangeShaderPropertyList[index]?.Copy();
    return (IComponent) propertyComponent;
  }

  public override void Clear()
  {
    for (int index = 0; index < this.IChangeShaderPropertyList.Length; ++index)
    {
      CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty ichangeShaderProperty = this.IChangeShaderPropertyList[index];
      if (ichangeShaderProperty != null)
        ((IReference) ichangeShaderProperty).Release();
      this.IChangeShaderPropertyList[index] = (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty) null;
    }
    this.IChangeShaderPropertyList = (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty[]) null;
  }

  public override bool OnEnter()
  {
    if (LinqExtensions.IsNullOrEmpty<CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty>((IList<CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty>) this.IChangeShaderPropertyList))
      return false;
    foreach (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty ichangeShaderProperty in this.IChangeShaderPropertyList)
      ichangeShaderProperty?.Invoke(this.Self);
    return true;
  }

  public override bool OnExit() => true;

  public interface IChangeShaderProperty : 
    IDynamicCopy<CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty>,
    IReference,
    IDynamicReference
  {
    void Invoke(BaseUnit selfUnit);
  }

  public abstract class ChangeShaderPropertyBase : 
    CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty,
    IDynamicCopy<CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty>,
    IReference,
    IDynamicReference
  {
    public SharedPBeUnit BeUnit;
    public SharedPString GameObjectName;
    public SharedPString Name;
    public SharedPFloat Duration;
    public Ease EaseType;
    protected SkillUnitBase _skillUnit;

    public virtual void SafeSetReferenceID(int uid)
    {
      this.BeUnit?.SafeSetReferenceID(uid);
      this.GameObjectName?.SafeSetReferenceID(uid);
      this.Name?.SafeSetReferenceID(uid);
      this.Duration?.SafeSetReferenceID(uid);
    }

    public abstract CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty Copy();

    public virtual void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPString gameObjectName = this.GameObjectName;
      if (gameObjectName != null)
        ((IReference) gameObjectName).Release();
      SharedPString name = this.Name;
      if (name != null)
        ((IReference) name).Release();
      SharedPFloat duration = this.Duration;
      if (duration == null)
        return;
      ((IReference) duration).Release();
    }

    public abstract void Invoke(BaseUnit selfUnit);
  }

  public class ChangeFloat : CommonChangeBeUnitChildShaderPropertyComponent.ChangeShaderPropertyBase
  {
    public SharedPFloat Value;
    public SharedPFloat ResetValue;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
      this.ResetValue?.SafeSetReferenceID(uid);
    }

    public override CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty Copy()
    {
      CommonChangeBeUnitChildShaderPropertyComponent.ChangeFloat changeFloat = ReferencePool.Acquire<CommonChangeBeUnitChildShaderPropertyComponent.ChangeFloat>();
      changeFloat.BeUnit = this.BeUnit?.Copy();
      changeFloat.Name = this.Name?.Copy();
      changeFloat.GameObjectName = this.GameObjectName?.Copy();
      changeFloat.Value = this.Value?.Copy();
      changeFloat.ResetValue = this.ResetValue?.Copy();
      changeFloat.Duration = this.Duration?.Copy();
      changeFloat.EaseType = this.EaseType;
      return (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty) changeFloat;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPFloat reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPFloat resetValue = this.ResetValue;
      if (resetValue == null)
        return;
      ((IReference) resetValue).Release();
    }

    public override void Invoke(BaseUnit selfUnit)
    {
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
      {
        LogManager.LogError("[ChangeFloat] 单位不能为空");
      }
      else
      {
        BeObject beObject = beUnit.beObject;
        if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("[ChangeFloat] 单位的object不能为空");
        }
        else
        {
          string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
          if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null || this.Value == null)
            return;
          SharedPFloat duration1 = this.Duration;
          float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
          string propertyName = this.Name.GetValue();
          if ((double) duration2 > 0.0)
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue(), duration2, this.EaseType);
              else
                beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value.GetValue(), duration2, this.EaseType);
            }
          }
          else
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue());
              else
                beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value.GetValue());
            }
          }
          if (!(selfUnit is SkillUnitBase skillUnitBase))
            return;
          this._skillUnit = skillUnitBase;
          Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase)
        return;
      this.Reset();
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
    }

    private void Reset()
    {
      if (this.ResetValue == null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
      if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null)
        return;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      string propertyName = this.Name.GetValue();
      if ((double) duration2 > 0.0)
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue(), duration2, this.EaseType);
          else
            beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue.GetValue(), duration2, this.EaseType);
        }
      }
      else
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue());
          beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue.GetValue());
        }
      }
    }
  }

  public class ChangeColor : CommonChangeBeUnitChildShaderPropertyComponent.ChangeShaderPropertyBase
  {
    public SharedPColor Value;
    public SharedPColor ResetValue;

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.Value?.SafeSetReferenceID(uid);
      this.ResetValue?.SafeSetReferenceID(uid);
    }

    public override CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty Copy()
    {
      CommonChangeBeUnitChildShaderPropertyComponent.ChangeColor changeColor = ReferencePool.Acquire<CommonChangeBeUnitChildShaderPropertyComponent.ChangeColor>();
      changeColor.BeUnit = this.BeUnit?.Copy();
      changeColor.Name = this.Name?.Copy();
      changeColor.GameObjectName = this.GameObjectName?.Copy();
      changeColor.Value = this.Value?.Copy();
      changeColor.ResetValue = this.ResetValue?.Copy();
      changeColor.Duration = this.Duration?.Copy();
      changeColor.EaseType = this.EaseType;
      return (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty) changeColor;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPColor reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPColor resetValue = this.ResetValue;
      if (resetValue == null)
        return;
      ((IReference) resetValue).Release();
    }

    public override void Invoke(BaseUnit selfUnit)
    {
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
      {
        LogManager.LogError("[ChangeColor] 单位不能为空");
      }
      else
      {
        BeObject beObject = beUnit.beObject;
        if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("[ChangeColor] 单位的object不能为空");
        }
        else
        {
          string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
          if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null || this.Value == null)
            return;
          SharedPFloat duration1 = this.Duration;
          float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
          string propertyName = this.Name.GetValue();
          if ((double) duration2 > 0.0)
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue(), duration2, this.EaseType);
              else
                beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value.GetValue(), duration2, this.EaseType);
            }
          }
          else
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue());
              else
                beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value.GetValue());
            }
          }
          if (!(selfUnit is SkillUnitBase skillUnitBase))
            return;
          this._skillUnit = skillUnitBase;
          Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase)
        return;
      this.Reset();
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
    }

    private void Reset()
    {
      if (this.ResetValue == null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
      if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null)
        return;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      string propertyName = this.Name.GetValue();
      if ((double) duration2 > 0.0)
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue(), duration2, this.EaseType);
          beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue.GetValue(), duration2, this.EaseType);
        }
      }
      else
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value.GetValue());
          beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue.GetValue());
        }
      }
    }
  }

  public class ChangeHDRColor : 
    CommonChangeBeUnitChildShaderPropertyComponent.ChangeShaderPropertyBase
  {
    [ColorUsage(true, true)]
    public Color Value;
    [ColorUsage(true, true)]
    public Color ResetValue;

    public override CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty Copy()
    {
      CommonChangeBeUnitChildShaderPropertyComponent.ChangeHDRColor changeHdrColor = ReferencePool.Acquire<CommonChangeBeUnitChildShaderPropertyComponent.ChangeHDRColor>();
      changeHdrColor.BeUnit = this.BeUnit?.Copy();
      changeHdrColor.Name = this.Name?.Copy();
      changeHdrColor.GameObjectName = this.GameObjectName?.Copy();
      changeHdrColor.Value = this.Value;
      changeHdrColor.ResetValue = this.ResetValue;
      changeHdrColor.Duration = this.Duration?.Copy();
      changeHdrColor.EaseType = this.EaseType;
      return (CommonChangeBeUnitChildShaderPropertyComponent.IChangeShaderProperty) changeHdrColor;
    }

    public override void Invoke(BaseUnit selfUnit)
    {
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
      {
        LogManager.LogError("[ChangeHDRColor] 单位不能为空");
      }
      else
      {
        BeObject beObject = beUnit.beObject;
        if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        {
          LogManager.LogError("[ChangeHDRColor] 单位的object不能为空");
        }
        else
        {
          string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
          if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null)
            return;
          SharedPFloat duration1 = this.Duration;
          float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
          string propertyName = this.Name.GetValue();
          if ((double) duration2 > 0.0)
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value, duration2, this.EaseType);
              else
                beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value, duration2, this.EaseType);
            }
          }
          else
          {
            foreach (string childName in strArray)
            {
              if (childName == "Weapon")
                ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value);
              beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.Value);
            }
          }
          if (!(selfUnit is SkillUnitBase skillUnitBase))
            return;
          this._skillUnit = skillUnitBase;
          Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
        }
      }
    }

    private void OnSkillEnd(SkillUnitBase skillUnitBase)
    {
      if (this._skillUnit != skillUnitBase)
        return;
      this.Reset();
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) beUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.OnSkillEnd));
    }

    private void Reset()
    {
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return;
      BeObject beObject = beUnit.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      string[] strArray = (this.GameObjectName?.GetValue() ?? "").Split('|', StringSplitOptions.None);
      if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray) || this.Name == null)
        return;
      SharedPFloat duration1 = this.Duration;
      float duration2 = duration1 != null ? duration1.GetValue() : 0.0f;
      string propertyName = this.Name.GetValue();
      if ((double) duration2 > 0.0)
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.Value, duration2, this.EaseType);
          beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue, duration2, this.EaseType);
        }
      }
      else
      {
        foreach (string childName in strArray)
        {
          if (childName == "Weapon")
            ((CharacterSkinRendererGroup) beObject.skinRenderGroup).ChangeWeaponMatProperty(propertyName, this.ResetValue);
          else
            beObject.skinRenderGroup.ChangeChildMatProperty(childName, propertyName, this.ResetValue);
        }
      }
    }
  }
}
