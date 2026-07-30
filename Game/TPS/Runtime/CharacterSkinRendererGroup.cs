// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterSkinRendererGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterSkinRendererGroup : SkinRendererGroup
{
  protected Dictionary<string, List<SkinRender>> m_WeaponSkinRenderDic;
  protected Dictionary<string, List<SkinRender>> m_AccessorySkinRenderDic;
  protected Dictionary<SkinRender.ShaderVfxType, Sequence> WeaponSequenceDic;
  protected Dictionary<SkinRender.ShaderVfxType, Sequence> AccessorySequenceDic;
  protected Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>> m_CommonAccSkinRenderDic;
  protected Dictionary<AccessoryType, Dictionary<SkinRender.ShaderVfxType, Sequence>> CommonAccSequenceDic;
  private List<AccessoryType> _accessoryTypes;

  public Dictionary<string, List<SkinRender>> WeaponSkinRenderDic => this.m_WeaponSkinRenderDic;

  public Dictionary<string, List<SkinRender>> AccessorySkinRenderDic
  {
    get => this.m_AccessorySkinRenderDic;
  }

  public override void SetInvisible(bool state)
  {
    base.SetInvisible(state);
    if (this.m_WeaponSkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
      {
        foreach (SkinRender skinRender in keyValuePair.Value)
          skinRender.Enabled(state);
      }
    }
    if (this.m_AccessorySkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
      {
        foreach (SkinRender skinRender in keyValuePair.Value)
          skinRender.Enabled(state);
      }
    }
    if (this.m_CommonAccSkinRenderDic == null)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair1 in this.m_CommonAccSkinRenderDic)
    {
      Dictionary<string, List<SkinRender>> dictionary = keyValuePair1.Value;
      // ISSUE: explicit non-virtual call
      if (dictionary != null && (dictionary.Count) > 0)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair2 in dictionary)
          keyValuePair2.Value?.ForEach((Action<SkinRender>) (x => x?.Enabled(state)));
      }
    }
  }

  private void ResetWeaponSkinRenders()
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          skinRender.ResetMatProperty();
          skinRender.OnDead();
        }
      }
    }
  }

  private void ResetAccessorySkinRenders()
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          skinRender.ResetMatProperty();
          skinRender.OnDead();
        }
      }
    }
  }

  private void ResetCommonAccSkinRenders()
  {
    if (this.m_CommonAccSkinRenderDic == null)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair1 in this.m_CommonAccSkinRenderDic)
    {
      Dictionary<string, List<SkinRender>> dictionary = keyValuePair1.Value;
      // ISSUE: explicit non-virtual call
      if (dictionary != null && (dictionary.Count) > 0)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair2 in dictionary)
          keyValuePair2.Value?.ForEach((Action<SkinRender>) (x =>
          {
            x?.ResetMatProperty();
            x?.OnDead();
          }));
      }
    }
  }

  public void InitWeaponSkinnedMeshRenderer(List<Transform> weapons)
  {
    if (this.m_WeaponSkinRenderDic == null)
      this.m_WeaponSkinRenderDic = new Dictionary<string, List<SkinRender>>();
    LinqExtensions.ForEach<KeyValuePair<string, List<SkinRender>>>((IEnumerable<KeyValuePair<string, List<SkinRender>>>) this.m_WeaponSkinRenderDic, (Action<KeyValuePair<string, List<SkinRender>>>) (kPair => kPair.Value?.ForEach((Action<SkinRender>) (x => x.OnObjectDestroy()))));
    LinqExtensions.ForEach<KeyValuePair<string, List<SkinRender>>>((IEnumerable<KeyValuePair<string, List<SkinRender>>>) this.m_WeaponSkinRenderDic, (Action<KeyValuePair<string, List<SkinRender>>>) (kPair => kPair.Value?.Clear()));
    this.m_WeaponSkinRenderDic.Clear();
    foreach (Component weapon in weapons)
    {
      Renderer[] componentsInChildren = weapon.GetComponentsInChildren<Renderer>();
      if (componentsInChildren != null)
      {
        foreach (Renderer skin in componentsInChildren)
        {
          string name = skin.name;
          if (name.StartsWith("Weapon"))
          {
            List<SkinRender> skinRenderList1;
            if (this.m_WeaponSkinRenderDic.TryGetValue(name, out skinRenderList1))
            {
              skinRenderList1.Add(new SkinRender(skin));
            }
            else
            {
              List<SkinRender> skinRenderList2 = new List<SkinRender>()
              {
                new SkinRender(skin)
              };
              this.m_WeaponSkinRenderDic.Add(name, skinRenderList2);
            }
          }
        }
      }
    }
  }

  public override void SetVfx(SkinRender.ShaderVfxType type, object userData = null)
  {
    base.SetVfx(type, userData);
    this.SetWeaponVFX(type, userData);
    this.SetAccessoryVFX(type, userData);
    this.SetCommonAccessoryVFX(type, userData);
  }

  public override void RimMccColor(Color color)
  {
    base.RimMccColor(color);
    string str;
    List<SkinRender> skinRenderList1;
    if (this.m_WeaponSkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
      {
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.ChangeRimMCColor(color);
        }
      }
    }
    if (this.m_AccessorySkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
      {
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList3 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList3))
        {
          foreach (SkinRender skinRender in skinRenderList3)
            skinRender.ChangeRimMCColor(color);
        }
      }
    }
    if (this.m_CommonAccSkinRenderDic == null)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair1 in this.m_CommonAccSkinRenderDic)
    {
      if (keyValuePair1.Value != null && keyValuePair1.Value.Count != 0)
      {
        foreach (KeyValuePair<string, List<SkinRender>> keyValuePair2 in keyValuePair1.Value)
        {
          keyValuePair2.Deconstruct(out str, out skinRenderList1);
          List<SkinRender> skinRenderList4 = skinRenderList1;
          if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList4))
          {
            foreach (SkinRender skinRender in skinRenderList4)
              skinRender.ChangeRimMCColor(color);
          }
        }
      }
    }
  }

  public virtual void StartWeaponDissolve(DissolveConfigBase config)
  {
    this.SetWeaponVFX(SkinRender.ShaderVfxType.Dissolve, (object) config);
  }

  public override void StopDissolve()
  {
    base.StopDissolve();
    this.SafeKillSequence(this.WeaponSequenceDic, SkinRender.ShaderVfxType.Dissolve);
    this.SafeKillSequence(this.WeaponSequenceDic, SkinRender.ShaderVfxType.InverseDissolve);
    this.SafeKillSequence(this.AccessorySequenceDic, SkinRender.ShaderVfxType.Dissolve);
    this.SafeKillSequence(this.AccessorySequenceDic, SkinRender.ShaderVfxType.InverseDissolve);
    Dictionary<AccessoryType, Dictionary<SkinRender.ShaderVfxType, Sequence>> commonAccSequenceDic = this.CommonAccSequenceDic;
    // ISSUE: explicit non-virtual call
    if ((commonAccSequenceDic != null ? ((commonAccSequenceDic.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<SkinRender.ShaderVfxType, Sequence>> keyValuePair in this.CommonAccSequenceDic)
    {
      this.SafeKillSequence(keyValuePair.Value, SkinRender.ShaderVfxType.Dissolve);
      this.SafeKillSequence(keyValuePair.Value, SkinRender.ShaderVfxType.InverseDissolve);
    }
  }

  public override void ResetDissolve()
  {
    base.ResetDissolve();
    this.ResetBaseDissolve(this.m_WeaponSkinRenderDic);
    this.ResetBaseDissolve(this.m_AccessorySkinRenderDic);
    Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>> accSkinRenderDic = this.m_CommonAccSkinRenderDic;
    // ISSUE: explicit non-virtual call
    if ((accSkinRenderDic != null ? ((accSkinRenderDic.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair in this.m_CommonAccSkinRenderDic)
      this.ResetBaseDissolve(keyValuePair.Value);
  }

  public override void DissolveComplete()
  {
    base.DissolveComplete();
    this.DissolveComplete(this.m_WeaponSkinRenderDic);
    this.DissolveComplete(this.m_AccessorySkinRenderDic);
    Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>> accSkinRenderDic = this.m_CommonAccSkinRenderDic;
    // ISSUE: explicit non-virtual call
    if ((accSkinRenderDic != null ? ((accSkinRenderDic.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair in this.m_CommonAccSkinRenderDic)
      this.DissolveComplete(keyValuePair.Value);
  }

  public void InitAccessorySkinnedMeshRenderer(List<Transform> accessories)
  {
    if (this.m_AccessorySkinRenderDic == null)
      this.m_AccessorySkinRenderDic = new Dictionary<string, List<SkinRender>>();
    LinqExtensions.ForEach<KeyValuePair<string, List<SkinRender>>>((IEnumerable<KeyValuePair<string, List<SkinRender>>>) this.m_AccessorySkinRenderDic, (Action<KeyValuePair<string, List<SkinRender>>>) (kPair => kPair.Value?.ForEach((Action<SkinRender>) (x => x.OnObjectDestroy()))));
    LinqExtensions.ForEach<KeyValuePair<string, List<SkinRender>>>((IEnumerable<KeyValuePair<string, List<SkinRender>>>) this.m_AccessorySkinRenderDic, (Action<KeyValuePair<string, List<SkinRender>>>) (kPair => kPair.Value?.Clear()));
    this.m_AccessorySkinRenderDic.Clear();
    foreach (Component accessory in accessories)
    {
      Renderer[] componentsInChildren = accessory.GetComponentsInChildren<Renderer>();
      if (componentsInChildren != null)
      {
        foreach (Renderer skin in componentsInChildren)
        {
          string name = skin.name;
          if (name.StartsWith("Accessory") || name.Contains("Item_"))
          {
            if (name.Contains("Hair1") || name.Contains("liuhai"))
              skin.renderingLayerMask = 2U;
            List<SkinRender> skinRenderList1;
            if (this.m_AccessorySkinRenderDic.TryGetValue(name, out skinRenderList1))
            {
              skinRenderList1.Add(new SkinRender(skin));
            }
            else
            {
              List<SkinRender> skinRenderList2 = new List<SkinRender>()
              {
                new SkinRender(skin)
              };
              this.m_AccessorySkinRenderDic.Add(name, skinRenderList2);
            }
          }
        }
      }
    }
  }

  public void InitCommonAccSkinnedMeshRender(AccessoryType accessoryType, Transform commonAccObj)
  {
    if (this.m_CommonAccSkinRenderDic == null)
      this.m_CommonAccSkinRenderDic = new Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>>();
    Renderer[] componentsInChildren = commonAccObj.GetComponentsInChildren<Renderer>();
    if (componentsInChildren == null)
      return;
    Dictionary<string, List<SkinRender>> dictionary1;
    if (this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dictionary1) && dictionary1 != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dictionary1)
      {
        keyValuePair.Value?.ForEach((Action<SkinRender>) (skinRender => skinRender?.OnObjectDestroy()));
        keyValuePair.Value?.Clear();
      }
      dictionary1.Clear();
    }
    foreach (Renderer skin in componentsInChildren)
    {
      string name = skin.name;
      Dictionary<string, List<SkinRender>> dictionary2;
      if (!this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dictionary2) || dictionary2 == null)
      {
        dictionary2 = new Dictionary<string, List<SkinRender>>();
        this.m_CommonAccSkinRenderDic[accessoryType] = dictionary2;
      }
      List<SkinRender> skinRenderList1;
      if (dictionary2.TryGetValue(name, out skinRenderList1))
      {
        skinRenderList1.Add(new SkinRender(skin));
      }
      else
      {
        List<SkinRender> skinRenderList2 = new List<SkinRender>()
        {
          new SkinRender(skin)
        };
        dictionary2.Add(name, skinRenderList2);
      }
    }
  }

  public override void InitSkinnedMeshRenderer(Transform parent)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
    {
      LogManager.LogError("SkinRendererGroup初始化异常，parent不能为空");
    }
    else
    {
      this.SequenceDic = new Dictionary<SkinRender.ShaderVfxType, Sequence>();
      for (int key = 0; key < 8; ++key)
        this.SequenceDic[(SkinRender.ShaderVfxType) key] = (Sequence) null;
      this.WeaponSequenceDic = new Dictionary<SkinRender.ShaderVfxType, Sequence>();
      for (int key = 0; key < 8; ++key)
        this.WeaponSequenceDic[(SkinRender.ShaderVfxType) key] = (Sequence) null;
      this.AccessorySequenceDic = new Dictionary<SkinRender.ShaderVfxType, Sequence>();
      for (int key = 0; key < 8; ++key)
        this.AccessorySequenceDic[(SkinRender.ShaderVfxType) key] = (Sequence) null;
      this.SetCommonAccVfx();
      Renderer[] componentsInChildren = parent.GetComponentsInChildren<Renderer>(true);
      if (componentsInChildren == null)
        return;
      if (this.m_SkinRenderDic == null)
        this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
      this.InitWithoutLOD(componentsInChildren);
    }
  }

  private void SetCommonAccVfx()
  {
    AccessoryType[] accessoryTypeArray = new AccessoryType[8]
    {
      AccessoryType.Tail,
      AccessoryType.Helmet,
      AccessoryType.Cloak,
      AccessoryType.Circlet,
      AccessoryType.Afterimage,
      AccessoryType.Suspension,
      AccessoryType.Wing,
      AccessoryType.Phantom
    };
    this.CommonAccSequenceDic = new Dictionary<AccessoryType, Dictionary<SkinRender.ShaderVfxType, Sequence>>();
    foreach (AccessoryType key1 in accessoryTypeArray)
    {
      Dictionary<SkinRender.ShaderVfxType, Sequence> dictionary = new Dictionary<SkinRender.ShaderVfxType, Sequence>();
      this.CommonAccSequenceDic[key1] = dictionary;
      for (int key2 = 0; key2 < 8; ++key2)
        dictionary[(SkinRender.ShaderVfxType) key2] = (Sequence) null;
    }
  }

  protected override void InitWithoutLOD(Renderer[] skins)
  {
    foreach (Renderer skin in skins)
    {
      string name = skin.name;
      if (!name.Contains("Weapon") && !(name == "Cloak"))
      {
        List<SkinRender> skinRenderList;
        if (this.m_SkinRenderDic.TryGetValue(name, out skinRenderList))
        {
          skinRenderList.Add(new SkinRender(skin));
        }
        else
        {
          SkinRender skinRender = new SkinRender(skin);
          skinRenderList = new List<SkinRender>()
          {
            skinRender
          };
          this.m_SkinRenderDic.Add(name, skinRenderList);
          skinRender.SetSharedMaterialsReference(skin.sharedMaterials);
        }
      }
    }
  }

  private void KillAllSequences(
    Dictionary<SkinRender.ShaderVfxType, Sequence> sequenceDic)
  {
    if (sequenceDic == null)
      return;
    foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair in sequenceDic)
    {
      if (keyValuePair.Value != null && TweenExtensions.IsActive((Tween) keyValuePair.Value))
        TweenExtensions.Kill((Tween) keyValuePair.Value);
    }
    sequenceDic.Clear();
  }

  public void OnRecycleClear()
  {
    this.DestroyWeaponSkinRenders();
    this.DestroyAccessorySkinRenders();
    this.DestroyCommonAccSkinRenders();
  }

  private void DestroyWeaponSkinRenders()
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.OnObjectDestroy();
        skinRenderList2.Clear();
      }
    }
    this.m_WeaponSkinRenderDic.Clear();
    this.m_WeaponSkinRenderDic = (Dictionary<string, List<SkinRender>>) null;
  }

  private void DestroyAccessorySkinRenders()
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.OnObjectDestroy();
        skinRenderList2.Clear();
      }
    }
    this.m_AccessorySkinRenderDic.Clear();
    this.m_AccessorySkinRenderDic = (Dictionary<string, List<SkinRender>>) null;
  }

  private void DestroyCommonAccSkinRenders()
  {
    Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>> accSkinRenderDic = this.m_CommonAccSkinRenderDic;
    // ISSUE: explicit non-virtual call
    if ((accSkinRenderDic != null ? ((accSkinRenderDic.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair1 in this.m_CommonAccSkinRenderDic)
      {
        Dictionary<string, List<SkinRender>> dictionary = keyValuePair1.Value;
        // ISSUE: explicit non-virtual call
        if ((dictionary != null ? ((dictionary.Count) > 0 ? 1 : 0) : 0) != 0)
        {
          foreach (KeyValuePair<string, List<SkinRender>> keyValuePair2 in keyValuePair1.Value)
          {
            string str;
            List<SkinRender> skinRenderList1;
            keyValuePair2.Deconstruct(out str, out skinRenderList1);
            List<SkinRender> skinRenderList2 = skinRenderList1;
            if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
            {
              foreach (SkinRender skinRender in skinRenderList2)
                skinRender.OnObjectDestroy();
              skinRenderList2.Clear();
            }
          }
        }
      }
    }
    this.m_CommonAccSkinRenderDic?.Clear();
    this.m_CommonAccSkinRenderDic = (Dictionary<AccessoryType, Dictionary<string, List<SkinRender>>>) null;
  }

  public override void ResetSkinRendersOnDead()
  {
    base.ResetSkinRendersOnDead();
    this.ResetWeaponSkinRenders();
    this.ResetAccessorySkinRenders();
    this.ResetCommonAccSkinRenders();
  }

  public override void DestroySkinRenders()
  {
    base.DestroySkinRenders();
    this.DestroyWeaponSkinRenders();
    this.DestroyAccessorySkinRenders();
    this.DestroyCommonAccSkinRenders();
    this.DestroyWeaponSequenceDic();
    this.DestroyAccessorySequenceDic();
    this.DestroyCommonAccSequenceDic();
  }

  private void DestroyWeaponSequenceDic()
  {
    if (this.WeaponSequenceDic == null)
      return;
    foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair in this.WeaponSequenceDic)
    {
      if (keyValuePair.Value != null && TweenExtensions.IsActive((Tween) keyValuePair.Value))
        TweenExtensions.Kill((Tween) keyValuePair.Value);
    }
    this.WeaponSequenceDic.Clear();
  }

  private void DestroyAccessorySequenceDic()
  {
    if (this.AccessorySequenceDic == null)
      return;
    foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair in this.AccessorySequenceDic)
    {
      if (keyValuePair.Value != null && TweenExtensions.IsActive((Tween) keyValuePair.Value))
        TweenExtensions.Kill((Tween) keyValuePair.Value);
    }
    this.AccessorySequenceDic.Clear();
  }

  private void DestroyCommonAccSequenceDic()
  {
    if (this.CommonAccSequenceDic == null)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<SkinRender.ShaderVfxType, Sequence>> keyValuePair1 in this.CommonAccSequenceDic)
    {
      Dictionary<SkinRender.ShaderVfxType, Sequence> dictionary = keyValuePair1.Value;
      if (dictionary != null && dictionary.Count > 0)
      {
        foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair2 in keyValuePair1.Value)
        {
          Sequence t = keyValuePair2.Value;
          if (t != null)
            TweenExtensions.Kill((Tween) t);
        }
        keyValuePair1.Value.Clear();
      }
    }
    this.CommonAccSequenceDic.Clear();
  }

  public void ResetWeaponMat()
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetTempMat();
      }
    }
  }

  public void ResetAccessoryMat()
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetTempMat();
      }
    }
  }

  public void DynamicAddCommonAccMat(AccessoryType accessoryType, Material mat)
  {
    Dictionary<string, List<SkinRender>> dictionary;
    if (this.m_CommonAccSkinRenderDic == null || this.m_CommonAccSkinRenderDic.Count == 0 || !this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dictionary) || dictionary == null || dictionary.Count <= 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dictionary)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          skinRender.AddMat(mat, 0.0f);
          skinRender.ResetTempMat();
        }
      }
    }
  }

  public void AddAccessoryMat(string skinRenderName, Material material, float resetTimer)
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_AccessorySkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
  }

  public void AddAccessoryRenderer(Transform root)
  {
    if (this.m_AccessorySkinRenderDic == null)
      this.m_AccessorySkinRenderDic = new Dictionary<string, List<SkinRender>>();
    Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>();
    if (componentsInChildren == null)
      return;
    foreach (Renderer skin in componentsInChildren)
    {
      string name = skin.name;
      if (name.StartsWith("Accessory") || name.Contains("Item_"))
      {
        if (name.Contains("Hair1") || name.Contains("liuhai"))
          skin.renderingLayerMask = 2U;
        List<SkinRender> skinRenderList1;
        if (this.m_AccessorySkinRenderDic.TryGetValue(name, out skinRenderList1))
        {
          skinRenderList1.Add(new SkinRender(skin));
        }
        else
        {
          List<SkinRender> skinRenderList2 = new List<SkinRender>()
          {
            new SkinRender(skin)
          };
          this.m_AccessorySkinRenderDic.Add(name, skinRenderList2);
        }
      }
    }
  }

  public void AddWeaponMat(string skinRenderName, Material material, float resetTimer)
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_WeaponSkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
  }

  public void ReplaceAccessoryMat(
    string skinRenderName,
    Material material,
    float resetTimer,
    int index = -1)
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_AccessorySkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
  }

  public void ReplaceWeaponMat(
    string skinRenderName,
    Material material,
    float resetTimer,
    int index = -1)
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_WeaponSkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
  }

  public void ResetAccessorySkin()
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetSkin();
      }
    }
  }

  public void ResetWeaponSkin()
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetSkin();
      }
    }
  }

  public void SetWeaponVFX(SkinRender.ShaderVfxType type, object userData = null)
  {
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return;
    this.RestartSequence(this.m_WeaponSkinRenderDic, this.WeaponSequenceDic, type, userData);
  }

  public void SetAccessoryVFX(SkinRender.ShaderVfxType type, object userData = null)
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    this.RestartSequence(this.m_AccessorySkinRenderDic, this.AccessorySequenceDic, type, userData);
  }

  public void SetCommonAccessoryVFX(SkinRender.ShaderVfxType type, object userData = null)
  {
    if (this.m_CommonAccSkinRenderDic == null || this.m_CommonAccSkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair in this.m_CommonAccSkinRenderDic)
    {
      Dictionary<string, List<SkinRender>> dictionary = keyValuePair.Value;
      // ISSUE: explicit non-virtual call
      if ((dictionary != null ? ((dictionary.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        Dictionary<SkinRender.ShaderVfxType, Sequence> seqDic;
        if (!this.CommonAccSequenceDic.TryGetValue(keyValuePair.Key, out seqDic))
          LogManager.LogError($"Cant Get From CommonAccSequenceDic key={keyValuePair.Key}");
        else
          this.RestartSequence(keyValuePair.Value, seqDic, type, userData);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string name,
    float value,
    string maskRenderName = "")
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (maskRenderName.StringIsNull() || !(bool) (UnityEngine.Object) skinRender.Skin || skinRender.Skin.name != maskRenderName)
            skinRender.ChangeMatProperty(name, value);
        }
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string name,
    int value,
    string maskRenderName = "")
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (maskRenderName.StringIsNull() || !(bool) (UnityEngine.Object) skinRender.Skin || skinRender.Skin.name != maskRenderName)
            skinRender.ChangeMatProperty(name, value);
        }
      }
    }
  }

  public virtual void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    float value,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(propertyName, value, duration, easeType, overShoot, period);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    Color startVale,
    Color endValue,
    float duration,
    Ease easeType)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string name,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(name, endValue, duration, easeType);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(propertyName, color, duration, easeType, overShoot, period);
      }
    }
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    Color color,
    string maskRenderName = "")
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (maskRenderName.StringIsNull() || !(bool) (UnityEngine.Object) skinRender.Skin || skinRender.Skin.name != maskRenderName)
            skinRender.ChangeMatProperty(propertyName, color);
        }
      }
    }
  }

  public void ChangeRenderQueue(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    int targetQueue)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeRenderQueue(targetQueue, propertyName);
      }
    }
  }

  public void ChangeChildRenderQueue(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    int targetQueue)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeRenderQueue(targetQueue, propertyName);
  }

  public void ChangeMatColorAlphaProperty(
    Dictionary<string, List<SkinRender>> dic,
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatAlphaProperty(propertyName, startVale, endValue, duration, easeType);
      }
    }
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    float value)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, value);
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, value, duration, easeType);
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, startValue, endValue, duration, easeType);
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    Color color)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, color);
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, color, duration, easeType);
  }

  public void ChangeChildMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    Color startColor,
    Color endColor,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, startColor, endColor, duration, easeType);
  }

  public void ChangeChildMatColorAlphaProperty(
    Dictionary<string, List<SkinRender>> dic,
    string childName,
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (dic == null || dic.Count == 0 || !dic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
  }

  public void ChangeMatProperty(
    Dictionary<string, List<SkinRender>> dic,
    string name,
    Color color,
    float duration,
    Ease easeType)
  {
    if (dic == null || dic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(name, color, duration, easeType);
      }
    }
  }

  public void ChangeAccessoryMatProperty(string name, Color color, float duration, Ease easeType)
  {
    if (this.m_AccessorySkinRenderDic == null || this.m_AccessorySkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ChangeMatProperty(name, color, duration, easeType);
      }
    }
  }

  public bool TryGetWeaponMatPropertyColor(string name, out Color color)
  {
    color = Color.black;
    if (this.m_WeaponSkinRenderDic == null || this.m_WeaponSkinRenderDic.Count == 0)
      return false;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (skinRender.TryGetMatPropertyColor(name, out color))
            return true;
        }
      }
    }
    return false;
  }

  private void ChangeCommonAccessoryMatProperty(
    Action<Dictionary<string, List<SkinRender>>> changeAction)
  {
    if (this.m_CommonAccSkinRenderDic == null || this.m_CommonAccSkinRenderDic.Count == 0)
      return;
    if (this._accessoryTypes == null)
      this._accessoryTypes = Enum.GetValues(typeof (AccessoryType)).Cast<AccessoryType>().Where<AccessoryType>((Func<AccessoryType, bool>) (t => t != AccessoryType.CommonAcc && t != AccessoryType.All && t != AccessoryType.All)).ToList<AccessoryType>();
    foreach (AccessoryType accessoryType in this._accessoryTypes)
    {
      Dictionary<string, List<SkinRender>> dictionary;
      if (this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dictionary))
        changeAction(dictionary);
    }
  }

  public override void ChangeMatProperty(string propertyName, float value)
  {
    base.ChangeMatProperty(propertyName, value);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, value);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, value);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, value)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    base.ChangeMatProperty(propertyName, value, duration, easeType, overShoot, period);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, value, duration, easeType, overShoot, period);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, value, duration, easeType, overShoot, period);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, value, duration, easeType, overShoot, period)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    base.ChangeMatProperty(propertyName, value, duration, easeType);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, value, duration, easeType);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, value, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, value, duration, easeType)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    base.ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, startVale, endValue, duration, easeType)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    base.ChangeMatProperty(propertyName, color, duration, easeType);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, color, duration, easeType);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, color, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, color, duration, easeType)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    Color startVale,
    Color endValue,
    float duration,
    Ease easeType)
  {
    base.ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, startVale, endValue, duration, easeType)));
  }

  public override void ChangeMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    base.ChangeMatProperty(propertyName, color, duration, easeType, overShoot, period);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, color, duration, easeType, overShoot, period);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, color, duration, easeType, overShoot, period);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, color, duration, easeType, overShoot, period)));
  }

  public override void ChangeMatProperty(string propertyName, Color color)
  {
    base.ChangeMatProperty(propertyName, color);
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, color);
    this.ChangeMatProperty(this.AccessorySkinRenderDic, propertyName, color);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatProperty(dict, propertyName, color)));
  }

  public override void ChangeRenderQueue(string propertyName, int targetQueue)
  {
    base.ChangeRenderQueue(propertyName, targetQueue);
    this.ChangeRenderQueue(this.WeaponSkinRenderDic, propertyName, targetQueue);
    this.ChangeRenderQueue(this.AccessorySkinRenderDic, propertyName, targetQueue);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeRenderQueue(dict, propertyName, targetQueue)));
  }

  public override void ChangeChildRenderQueue(
    string childName,
    string propertyName,
    int targetQueue)
  {
    base.ChangeChildRenderQueue(childName, propertyName, targetQueue);
    this.ChangeChildRenderQueue(this.WeaponSkinRenderDic, childName, propertyName, targetQueue);
    this.ChangeChildRenderQueue(this.AccessorySkinRenderDic, childName, propertyName, targetQueue);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildRenderQueue(dict, childName, propertyName, targetQueue)));
  }

  public void ChangeWeaponMatProperty(string propertyName, Color startVale)
  {
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, startVale);
  }

  public void ChangeWeaponMatProperty(string propertyName, float startVale)
  {
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, startVale);
  }

  public void ChangeWeaponMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, color, duration, easeType);
  }

  public void ChangeWeaponMatProperty(
    string propertyName,
    float color,
    float duration,
    Ease easeType)
  {
    this.ChangeMatProperty(this.WeaponSkinRenderDic, propertyName, color, duration, easeType);
  }

  public override void ChangeMatColorAlphaProperty(
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    base.ChangeMatColorAlphaProperty(propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatColorAlphaProperty(this.WeaponSkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeMatColorAlphaProperty(this.AccessorySkinRenderDic, propertyName, startVale, endValue, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeMatColorAlphaProperty(dict, propertyName, startVale, endValue, duration, easeType)));
  }

  public override void ChangeChildMatProperty(string childName, string propertyName, float value)
  {
    base.ChangeChildMatProperty(childName, propertyName, value);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, value);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, value);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, value)));
  }

  public override void ChangeChildMatProperty(
    string childName,
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    base.ChangeChildMatProperty(childName, propertyName, value, duration, easeType);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, value, duration, easeType);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, value, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, value, duration, easeType)));
  }

  public override void ChangeChildMatProperty(
    string childName,
    string propertyName,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    base.ChangeChildMatProperty(childName, propertyName, startValue, endValue, duration, easeType);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, startValue, endValue, duration, easeType);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, startValue, endValue, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, startValue, endValue, duration, easeType)));
  }

  public override void ChangeChildMatProperty(string childName, string propertyName, Color color)
  {
    base.ChangeChildMatProperty(childName, propertyName, color);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, color);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, color);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, color)));
  }

  public override void ChangeChildMatProperty(
    string childName,
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    base.ChangeChildMatProperty(childName, propertyName, color, duration, easeType);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, color, duration, easeType);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, color, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, color, duration, easeType)));
  }

  public override void ChangeChildMatProperty(
    string childName,
    string propertyName,
    Color startColor,
    Color endColor,
    float duration,
    Ease easeType)
  {
    base.ChangeChildMatProperty(childName, propertyName, startColor, endColor, duration, easeType);
    this.ChangeChildMatProperty(this.WeaponSkinRenderDic, childName, propertyName, startColor, endColor, duration, easeType);
    this.ChangeChildMatProperty(this.AccessorySkinRenderDic, childName, propertyName, startColor, endColor, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, startColor, endColor, duration, easeType)));
  }

  public override void ChangeChildMatColorAlphaProperty(
    string childName,
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    base.ChangeChildMatColorAlphaProperty(childName, propertyName, startVale, endValue, duration, easeType);
    this.ChangeChildMatColorAlphaProperty(this.WeaponSkinRenderDic, childName, propertyName, startVale, endValue, duration, easeType);
    this.ChangeChildMatColorAlphaProperty(this.AccessorySkinRenderDic, childName, propertyName, startVale, endValue, duration, easeType);
    this.ChangeCommonAccessoryMatProperty((Action<Dictionary<string, List<SkinRender>>>) (dict => this.ChangeChildMatProperty(dict, childName, propertyName, startVale, endValue, duration, easeType)));
  }

  public void ChangeCommonAccColor(AccessoryType accessoryType, string proName, Color color)
  {
    Dictionary<string, List<SkinRender>> dic;
    // ISSUE: explicit non-virtual call
    if (this.m_CommonAccSkinRenderDic == null || !this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dic) || dic == null || (dic.Count) <= 0)
      return;
    this.ChangeMatProperty(dic, proName, color);
  }

  public void ChangeCommonAccAdvanceColor(
    AccessoryType accessoryType,
    int areaID,
    ColorPartConfig config)
  {
    string channelName;
    string channelSubName;
    string colorNormalName;
    string colorOffsetName;
    string colorAName;
    string colorBName;
    string colorCName;
    string blendName;
    Dictionary<string, List<SkinRender>> dic;
    // ISSUE: explicit non-virtual call
    if (!CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName) || this.m_CommonAccSkinRenderDic == null || !this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dic) || dic == null || (dic.Count) <= 0)
      return;
    this.ChangeMatProperty(dic, channelName, config.channelIntensity);
    this.ChangeMatProperty(dic, channelSubName, config.channelSubIntensity);
    this.ChangeMatProperty(dic, blendName, config.channelBlend);
    this.ChangeMatProperty(dic, colorNormalName, config.colorNormal);
    this.ChangeMatProperty(dic, colorOffsetName, config.midColorOffset);
    this.ChangeMatProperty(dic, colorAName, config.colorA);
    this.ChangeMatProperty(dic, colorBName, config.colorB);
    this.ChangeMatProperty(dic, colorCName, config.colorC);
  }

  public void CloseCommonAccAdvanceColor(AccessoryType accessoryType, int areaID)
  {
    string channelNameByAreaId = CharacterFrameColorMgr.GetAdvanceChannelNameByAreaID(areaID);
    string channelSubNameByAreaId = CharacterFrameColorMgr.GetAdvanceChannelSubNameByAreaID(areaID);
    Dictionary<string, List<SkinRender>> dic;
    if (!this.m_CommonAccSkinRenderDic.TryGetValue(accessoryType, out dic) || dic == null)
      return;
    this.ChangeMatProperty(dic, channelNameByAreaId, 0);
    this.ChangeMatProperty(dic, channelSubNameByAreaId, 0);
  }

  public void ChangeFrameColor(string proName, Color color)
  {
    this.ChangeMatProperty(this.m_SkinRenderDic, proName, color, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, proName, color);
  }

  public void ChangeAdvanceFrameColor(int areaID, ColorPartConfig config)
  {
    string channelName;
    string channelSubName;
    string colorNormalName;
    string colorOffsetName;
    string colorAName;
    string colorBName;
    string colorCName;
    string blendName;
    if (!CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName))
      return;
    this.ChangeMatProperty(this.m_SkinRenderDic, channelName, config.channelIntensity, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, channelName, config.channelIntensity);
    this.ChangeMatProperty(this.m_SkinRenderDic, channelSubName, config.channelSubIntensity, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, channelSubName, config.channelSubIntensity);
    this.ChangeMatProperty(this.m_SkinRenderDic, colorNormalName, config.colorNormal, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, colorNormalName, config.colorNormal);
    this.ChangeMatProperty(this.m_SkinRenderDic, colorOffsetName, config.midColorOffset, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, colorOffsetName, config.midColorOffset);
    this.ChangeMatProperty(this.m_SkinRenderDic, colorAName, config.colorA, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, colorAName, config.colorA);
    this.ChangeMatProperty(this.m_SkinRenderDic, colorBName, config.colorB, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, colorBName, config.colorB);
    this.ChangeMatProperty(this.m_SkinRenderDic, colorCName, config.colorC, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, colorCName, config.colorC);
    this.ChangeMatProperty(this.m_SkinRenderDic, blendName, config.channelBlend, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, blendName, config.channelBlend, "Cloak");
  }

  public void CloseAdvanceFrameColor(int areaID)
  {
    string channelNameByAreaId = CharacterFrameColorMgr.GetAdvanceChannelNameByAreaID(areaID);
    string channelSubNameByAreaId = CharacterFrameColorMgr.GetAdvanceChannelSubNameByAreaID(areaID);
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, channelNameByAreaId, 0, "Cloak");
    this.ChangeMatProperty(this.m_AccessorySkinRenderDic, channelSubNameByAreaId, 0, "Cloak");
    this.ChangeMatProperty(this.m_SkinRenderDic, channelNameByAreaId, 0, "Cloak");
    this.ChangeMatProperty(this.m_SkinRenderDic, channelSubNameByAreaId, 0, "Cloak");
  }

  public void BatchBeHitRim()
  {
    int capacity = 0;
    if (this.m_SkinRenderDic != null)
      capacity += this.m_SkinRenderDic.Count;
    if (this.m_WeaponSkinRenderDic != null)
      capacity += this.m_WeaponSkinRenderDic.Count;
    if (this.m_AccessorySkinRenderDic != null)
      capacity += this.m_AccessorySkinRenderDic.Count;
    if (this.m_CommonAccSkinRenderDic != null)
    {
      foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair in this.m_CommonAccSkinRenderDic)
      {
        Dictionary<string, List<SkinRender>> dictionary = keyValuePair.Value;
        if (dictionary != null)
          capacity += dictionary.Count;
      }
    }
    Dictionary<string, List<SkinRender>> skinRenderDic = capacity > 0 ? new Dictionary<string, List<SkinRender>>(capacity) : new Dictionary<string, List<SkinRender>>();
    if (this.m_SkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
        skinRenderDic[keyValuePair.Key] = keyValuePair.Value;
    }
    if (this.m_WeaponSkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_WeaponSkinRenderDic)
        skinRenderDic[keyValuePair.Key] = keyValuePair.Value;
    }
    if (this.m_AccessorySkinRenderDic != null)
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_AccessorySkinRenderDic)
        skinRenderDic[keyValuePair.Key] = keyValuePair.Value;
    }
    if (this.m_CommonAccSkinRenderDic != null)
    {
      foreach (KeyValuePair<AccessoryType, Dictionary<string, List<SkinRender>>> keyValuePair1 in this.m_CommonAccSkinRenderDic)
      {
        Dictionary<string, List<SkinRender>> dictionary = keyValuePair1.Value;
        if (dictionary != null)
        {
          foreach (KeyValuePair<string, List<SkinRender>> keyValuePair2 in dictionary)
            skinRenderDic[keyValuePair2.Key] = keyValuePair2.Value;
        }
      }
    }
    this.BatchBeHitRim(skinRenderDic);
  }
}
