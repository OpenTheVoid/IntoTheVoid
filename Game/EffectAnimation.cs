// Decompiled with JetBrains decompiler
// Type: EffectAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Serialization;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
public class EffectAnimation
{
  [OdinSerialize]
  private IEffectAnimtion[] allAnimations;

  public void PlayAnimation(
    EffectObject obj,
    EffectAniType aniType,
    bool completeRevert,
    Action callBack)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null || LinqExtensions.IsNullOrEmpty<IEffectAnimtion>((IList<IEffectAnimtion>) this.allAnimations))
    {
      Action action = callBack;
      if (action == null)
        return;
      action();
    }
    else
    {
      int completeCount = 0;
      int playCount = 0;
      foreach (IEffectAnimtion allAnimation in this.allAnimations)
      {
        if (callBack != null)
        {
          playCount++;
          allAnimation?.Play(obj, aniType, completeRevert, new Action(Complete));
        }
        else
          allAnimation?.Play(obj, aniType, completeRevert, (Action) null);
      }

      void Complete()
      {
        ++completeCount;
        if (completeCount < playCount)
          return;
        Action action = callBack;
        if (action == null)
          return;
        action();
      }
    }
  }
}
