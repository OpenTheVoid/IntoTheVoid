// Decompiled with JetBrains decompiler
// Type: KeepColorWithTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class KeepColorWithTarget : 
  IChangeEffectAfterCreate,
  IDynamicReference,
  IDynamicCopy<IChangeEffectAfterCreate>,
  IReference
{
  public void SafeSetReferenceID(int uid)
  {
  }

  public IChangeEffectAfterCreate Copy()
  {
    return (IChangeEffectAfterCreate) ReferencePool.Acquire<KeepColorWithTarget>();
  }

  public void Clear()
  {
  }

  public void Invoke(EffectObject effect, CommonComponentBase component, BeUnit caster)
  {
    if (caster == null)
    {
      LogManager.LogError("【KeepColorWithTarget】 没有获取到特效的创建者");
    }
    else
    {
      if (caster.Invalid())
        return;
      SkinRendererGroup skinRenderGroup = caster.beObject.skinRenderGroup;
      if (skinRenderGroup == null)
      {
        LogManager.LogError("【KeepColorWithTarget】 dont find SkinRenderGroup obj=" + caster.beObject.name);
      }
      else
      {
        Dictionary<string, Color> renderGroupAreaColor = Singleton<CharacterFrameColorMgr>.instance.GetSkinRenderGroupAreaColor(skinRenderGroup);
        if (renderGroupAreaColor != null && renderGroupAreaColor.Count > 0)
        {
          foreach (KeyValuePair<string, Color> keyValuePair in renderGroupAreaColor)
            effect.SetMatColorWithModelSlotRenders(keyValuePair.Key, keyValuePair.Value);
        }
        for (int areaID = 1; areaID <= 7; ++areaID)
        {
          string colorAName;
          string colorBName;
          string colorCName;
          Color colorA;
          Color colorB;
          Color colorC;
          string channelName;
          int channelVal;
          string channelSubName;
          int channelSubVal;
          string channelBlendName;
          int channelBlendVal;
          string colorNormalName;
          float normalVal;
          string colorOffsetName;
          float offsetVal;
          if (!CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out channelBlendName) || !skinRenderGroup.TryGetMatAdvPropertyColor(areaID, out channelVal, out channelSubVal, out channelBlendVal, out normalVal, out offsetVal, out colorA, out colorB, out colorC))
            break;
          effect.SetMatColorWithModelSlotRenders(colorAName, colorA);
          effect.SetMatColorWithModelSlotRenders(colorBName, colorB);
          effect.SetMatColorWithModelSlotRenders(colorCName, colorC);
          effect.ForeachAllMats((Action<Material>) (mat =>
          {
            mat.SetIntCached(channelName, channelVal);
            mat.SetIntCached(channelSubName, channelSubVal);
            mat.SetIntCached(channelBlendName, channelBlendVal);
            mat.SetFloatCached(colorNormalName, normalVal);
            mat.SetFloatCached(colorOffsetName, offsetVal);
          }));
        }
      }
    }
  }
}
