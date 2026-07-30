// Decompiled with JetBrains decompiler
// Type: CommonModifyBeUnitMaterialPropertiesComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonModifyBeUnitMaterialPropertiesComponent : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  [Tooltip("指定要修改的子物体名称，为空则修改所有子物体")]
  public SharedPString ChildObjectName;
  [Tooltip("指定要修改的材质索引，默认为0")]
  public SharedPInt MaterialIndex;
  public SharedPString PropertyName;
  public bool ApplyColor = true;
  public Color Color;
  [Tooltip("自发光强度，以2的幂次方计算")]
  public SharedPFloat Intensity;
  public SharedPBool VfxSwitchValue;

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.ChildObjectName?.SafeSetReferenceID(uid);
    this.MaterialIndex?.SafeSetReferenceID(uid);
    this.PropertyName?.SafeSetReferenceID(uid);
    this.Intensity?.SafeSetReferenceID(uid);
    this.VfxSwitchValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonModifyBeUnitMaterialPropertiesComponent propertiesComponent = ReferencePool.Acquire<CommonModifyBeUnitMaterialPropertiesComponent>();
    propertiesComponent.TargetUnit = this.TargetUnit?.Copy();
    propertiesComponent.ChildObjectName = this.ChildObjectName?.Copy();
    propertiesComponent.MaterialIndex = this.MaterialIndex?.Copy();
    propertiesComponent.PropertyName = this.PropertyName?.Copy();
    propertiesComponent.ApplyColor = this.ApplyColor;
    propertiesComponent.Color = this.Color;
    propertiesComponent.Intensity = this.Intensity?.Copy();
    propertiesComponent.VfxSwitchValue = this.VfxSwitchValue?.Copy();
    return (IComponent) propertiesComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPString childObjectName = this.ChildObjectName;
    if (childObjectName != null)
      ((IReference) childObjectName).Release();
    SharedPInt materialIndex = this.MaterialIndex;
    if (materialIndex != null)
      ((IReference) materialIndex).Release();
    SharedPString propertyName = this.PropertyName;
    if (propertyName != null)
      ((IReference) propertyName).Release();
    SharedPFloat intensity = this.Intensity;
    if (intensity != null)
      ((IReference) intensity).Release();
    SharedPBool vfxSwitchValue = this.VfxSwitchValue;
    if (vfxSwitchValue == null)
      return;
    ((IReference) vfxSwitchValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.PropertyName == null)
      return false;
    BeUnit beUnit = (BeUnit) null;
    if (this.TargetUnit != null)
      beUnit = this.TargetUnit.GetValue();
    if (beUnit == null)
      return false;
    SharedPInt materialIndex1 = this.MaterialIndex;
    int materialIndex2 = materialIndex1 != null ? materialIndex1.GetValue() : 0;
    string propertyName1 = this.PropertyName.Value;
    if (string.IsNullOrEmpty(propertyName1))
      return false;
    string childName = this.ChildObjectName?.Value;
    SharedPFloat intensity1 = this.Intensity;
    float intensity2 = intensity1 != null ? intensity1.Value : 0.0f;
    if (this.VfxSwitchValue != null)
    {
      bool flag = this.VfxSwitchValue.GetValue();
      int num = flag ? 1 : 0;
      string propertyName2 = "_VFXToggle";
      string keyword = "_VFX_ON";
      SkinRendererGroup skinRenderGroup = beUnit.beObject?.skinRenderGroup;
      if (skinRenderGroup != null)
      {
        foreach (SkinRender iterateSkinRender in CommonModifyBeUnitMaterialPropertiesComponent.IterateSkinRenders(skinRenderGroup, childName, true, true))
        {
          iterateSkinRender.SetMaterialProperty(propertyName2, (object) num, materialIndex2);
          if (flag)
            iterateSkinRender.EnableKeyword(keyword);
          else
            iterateSkinRender.DisableKeyword(keyword);
        }
      }
    }
    SkinRendererGroup.SetMaterialColorForBeUnit(beUnit, childName, propertyName1, this.Color, intensity2, materialIndex2, this.ApplyColor);
    return true;
  }

  public override bool OnExit() => true;

  private static IEnumerable<SkinRender> IterateSkinRenders(
    SkinRendererGroup group,
    string childName,
    bool includeWeapon,
    bool includeAccessory)
  {
    List<SkinRender> skinRenderList = new List<SkinRender>();
    if (group == null)
      return (IEnumerable<SkinRender>) skinRenderList;
    CharacterSkinRendererGroup skinRendererGroup = group as CharacterSkinRendererGroup;
    if (string.IsNullOrEmpty(childName))
    {
      if (group.SkinRenderDic != null)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in group.SkinRenderDic)
        {
          List<SkinRender> collection = keyValuePair.Value;
          if (collection != null)
            skinRenderList.AddRange((IEnumerable<SkinRender>) collection);
        }
      }
      if (skinRendererGroup != null & includeWeapon && skinRendererGroup.WeaponSkinRenderDic != null)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRendererGroup.WeaponSkinRenderDic)
        {
          List<SkinRender> collection = keyValuePair.Value;
          if (collection != null)
            skinRenderList.AddRange((IEnumerable<SkinRender>) collection);
        }
      }
      if (skinRendererGroup != null & includeAccessory && skinRendererGroup.AccessorySkinRenderDic != null)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRendererGroup.AccessorySkinRenderDic)
        {
          List<SkinRender> collection = keyValuePair.Value;
          if (collection != null)
            skinRenderList.AddRange((IEnumerable<SkinRender>) collection);
        }
      }
    }
    else
    {
      foreach (string key in childName.Split('|', StringSplitOptions.None))
      {
        if (((!(key == "Weapon") ? 0 : (skinRendererGroup != null ? 1 : 0)) & (includeWeapon ? 1 : 0)) != 0 && skinRendererGroup.WeaponSkinRenderDic != null)
        {
          foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRendererGroup.WeaponSkinRenderDic)
          {
            List<SkinRender> collection = keyValuePair.Value;
            if (collection != null)
              skinRenderList.AddRange((IEnumerable<SkinRender>) collection);
          }
        }
        else
        {
          List<SkinRender> collection;
          if (group.SkinRenderDic != null && group.SkinRenderDic.TryGetValue(key, out collection) && collection != null)
            skinRenderList.AddRange((IEnumerable<SkinRender>) collection);
        }
      }
    }
    return (IEnumerable<SkinRender>) skinRenderList;
  }
}
