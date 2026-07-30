// Decompiled with JetBrains decompiler
// Type: CommonAFXSkinRandomLight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonAFXSkinRandomLight : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPString SkinRenderName;
  public SharedPInt LineCount;
  public CommonCreateFollowEffectComponent effect;
  private AFX_SkinRandomLight com;

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.SkinRenderName?.SafeSetReferenceID(uid);
    this.LineCount?.SafeSetReferenceID(uid);
    if (this.effect == null)
      return;
    this.effect.Type = this.Type;
    this.effect.UID = uid;
    this.effect.OwnerExcelID = this.OwnerExcelID;
    this.effect.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    CommonAFXSkinRandomLight afxSkinRandomLight = ReferencePool.Acquire<CommonAFXSkinRandomLight>();
    afxSkinRandomLight.TargetUnit = this.TargetUnit?.Copy();
    afxSkinRandomLight.SkinRenderName = this.SkinRenderName?.Copy();
    afxSkinRandomLight.LineCount = this.LineCount?.Copy();
    afxSkinRandomLight.effect = (CommonCreateFollowEffectComponent) this.effect?.Copy();
    return (IComponent) afxSkinRandomLight;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPString skinRenderName = this.SkinRenderName;
    if (skinRenderName != null)
      ((IReference) skinRenderName).Release();
    SharedPInt lineCount = this.LineCount;
    if (lineCount != null)
      ((IReference) lineCount).Release();
    this.effect?.Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetUnit == null || this.TargetUnit.Value == null)
      return false;
    this.effect?.OnEnter();
    if (this.effect != null)
    {
      foreach (EffectData effectData in this.effect.EffectDatas)
      {
        if ((UnityEngine.Object) effectData.BeObject != (UnityEngine.Object) null)
          this.SetSkin(effectData.BeObject);
        else
          effectData.NextFrameCallBack += (LoadSuccessesNextFrameCallBack) (beObject => this.SetSkin(beObject));
      }
    }
    return true;
  }

  private void SetSkin(EffectObject beObject)
  {
    this.com = beObject.gameObject.SafeAddComponent<AFX_SkinRandomLight>();
    string str = this.SkinRenderName?.Value ?? "";
    List<SkinnedMeshRenderer> skinnedMeshRendererList = new List<SkinnedMeshRenderer>();
    Dictionary<string, List<SkinRender>> skinRenderDic = this.TargetUnit.Value.beObject.skinRenderGroup.SkinRenderDic;
    if (!string.IsNullOrEmpty(str))
    {
      foreach (string key in str.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (skinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
          {
            if (skinRender.Skin is SkinnedMeshRenderer skin)
              skinnedMeshRendererList.Add(skin);
          }
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRenderDic)
      {
        foreach (SkinRender skinRender in keyValuePair.Value)
        {
          if (skinRender.Skin is SkinnedMeshRenderer skin)
            skinnedMeshRendererList.Add(skin);
        }
      }
    }
    this.com.skinneds = skinnedMeshRendererList.ToArray();
  }

  public override bool OnExit()
  {
    this.effect?.OnExit();
    return true;
  }
}
