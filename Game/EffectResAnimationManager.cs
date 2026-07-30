// Decompiled with JetBrains decompiler
// Type: EffectResAnimationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
public class EffectResAnimationManager
{
  private static readonly Dictionary<int, List<Tuple<EffectAniType, IEffectAnim>>> effectAniDict = new Dictionary<int, List<Tuple<EffectAniType, IEffectAnim>>>();
  private static Dictionary<System.Type, List<IEffectAnim>> cacheEffectAni = new Dictionary<System.Type, List<IEffectAnim>>();
  private static int uid = 0;

  public static void PlayScaleAnimation(
    EffectObject effect,
    EffectAniType aniType,
    EffectScaleAnimation scaleAnim,
    Action callBack = null,
    bool completeRevert = false)
  {
    if ((UnityEngine.Object) effect == (UnityEngine.Object) null)
      return;
    if (EffectResAnimationManager.CheckIsExit(effect.Entity.Id, aniType))
    {
      LogManager.LogError($"Effect 实体={effect.name},aniType={aniType},已经播放，不可重复调用");
    }
    else
    {
      ScaleEffectAnimData t;
      if (!EffectResAnimationManager.GetEffectDataFromCache<ScaleEffectAnimData>(out t))
        t = new ScaleEffectAnimData()
        {
          uid = EffectResAnimationManager.GetUID()
        };
      t.ResetData(scaleAnim.easeType, scaleAnim.durationTime, scaleAnim.delayTime, scaleAnim.ctrlOriginScale, scaleAnim.originScale, scaleAnim.targetScale);
      EffectResAnimationManager.effectAniDict[effect.Entity.Id].Add(new Tuple<EffectAniType, IEffectAnim>(aniType, (IEffectAnim) t));
      t.Play(effect, completeRevert, callBack);
    }
  }

  public static void PlayUIFadeOutAnimation(
    EffectObject effect,
    EffectAniType aniType,
    EffectUIFadeOutAnimation fadeAnim,
    Action callBack = null,
    bool completeRevert = false)
  {
    if ((UnityEngine.Object) effect == (UnityEngine.Object) null)
      return;
    if (EffectResAnimationManager.CheckIsExit(effect.Entity.Id, aniType))
    {
      LogManager.LogError($"Effect 实体={effect.name},aniType={aniType},已经播放，不可重复调用");
    }
    else
    {
      EffectUIFadeOutAnimData t;
      if (!EffectResAnimationManager.GetEffectDataFromCache<EffectUIFadeOutAnimData>(out t))
        t = new EffectUIFadeOutAnimData()
        {
          uid = EffectResAnimationManager.GetUID()
        };
      t.ResetData(fadeAnim.easeType, fadeAnim.durationTime, fadeAnim.delayTime, fadeAnim.ctrlOriginFade, fadeAnim.originFade, fadeAnim.targetFade);
      EffectResAnimationManager.effectAniDict[effect.Entity.Id].Add(new Tuple<EffectAniType, IEffectAnim>(aniType, (IEffectAnim) t));
      t.Play(effect, completeRevert, callBack);
    }
  }

  public static void PlayParticalFadeOutAnimation(
    EffectObject effect,
    EffectAniType aniType,
    EffectParticleFadeOutAnimation fadeAnim,
    Action callBack = null,
    bool completeRevert = false)
  {
    if ((UnityEngine.Object) effect == (UnityEngine.Object) null)
      return;
    if (EffectResAnimationManager.CheckIsExit(effect.Entity.Id, aniType))
    {
      LogManager.LogError($"Effect 实体={effect.name},aniType={aniType},已经播放，不可重复调用");
    }
    else
    {
      EffectParticleFadeOutAniData t;
      if (!EffectResAnimationManager.GetEffectDataFromCache<EffectParticleFadeOutAniData>(out t))
        t = new EffectParticleFadeOutAniData()
        {
          uid = EffectResAnimationManager.GetUID()
        };
      t.ResetData(fadeAnim.easeType, fadeAnim.durationTime, fadeAnim.delayTime, fadeAnim.ctrlOriginFade, fadeAnim.originFade, fadeAnim.targetFade);
      EffectResAnimationManager.effectAniDict[effect.Entity.Id].Add(new Tuple<EffectAniType, IEffectAnim>(aniType, (IEffectAnim) t));
      t.Play(effect, completeRevert, callBack);
    }
  }

  private static int GetUID()
  {
    ++EffectResAnimationManager.uid;
    return EffectResAnimationManager.uid;
  }

  private static bool CheckIsExit(int uid, EffectAniType aniType)
  {
    List<Tuple<EffectAniType, IEffectAnim>> tupleList;
    if (EffectResAnimationManager.effectAniDict.TryGetValue(uid, out tupleList))
      return tupleList.Exists((Predicate<Tuple<EffectAniType, IEffectAnim>>) (x => x.Item1 == aniType));
    EffectResAnimationManager.effectAniDict[uid] = new List<Tuple<EffectAniType, IEffectAnim>>();
    return false;
  }

  public static void StopEffectAnimation(int effectID, EffectAniType aniType)
  {
    List<Tuple<EffectAniType, IEffectAnim>> tupleList;
    if (!EffectResAnimationManager.effectAniDict.TryGetValue(effectID, out tupleList))
      return;
    foreach (Tuple<EffectAniType, IEffectAnim> tuple in tupleList)
    {
      if (tuple != null && tuple.Item1 == aniType)
      {
        tuple.Item2?.Stop();
        tupleList.Remove(tuple);
        break;
      }
    }
  }

  public static void EffectAniComplete(IEffectAnim effectData)
  {
    if (effectData != null && effectData.uid <= 0)
      return;
    EffectResAnimationManager.PutEffectToCache(effectData);
  }

  private static void PutEffectToCache(IEffectAnim effectData)
  {
    if (effectData == null)
      return;
    System.Type type = effectData.GetType();
    List<IEffectAnim> effectAnimList;
    if (EffectResAnimationManager.cacheEffectAni.TryGetValue(type, out effectAnimList))
    {
      if (effectAnimList.Exists((Predicate<IEffectAnim>) (x => x.uid == effectData.uid)))
        return;
      effectAnimList.Add(effectData);
    }
    else
      EffectResAnimationManager.cacheEffectAni[type] = new List<IEffectAnim>()
      {
        effectData
      };
  }

  private static bool GetEffectDataFromCache<T>(out T t) where T : IEffectAnim
  {
    t = default (T);
    List<IEffectAnim> effectAnimList;
    if (!EffectResAnimationManager.cacheEffectAni.TryGetValue(typeof (T), out effectAnimList) || LinqExtensions.IsNullOrEmpty<IEffectAnim>((IList<IEffectAnim>) effectAnimList))
      return false;
    IEffectAnim effectAnim = effectAnimList[0];
    effectAnimList.RemoveAt(0);
    t = (T) effectAnim;
    return true;
  }

  public static void Clear()
  {
    EffectResAnimationManager.effectAniDict?.Clear();
    EffectResAnimationManager.cacheEffectAni?.Clear();
    EffectResAnimationManager.uid = 0;
  }
}
