// Decompiled with JetBrains decompiler
// Type: SkillCreate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
public class SkillCreate : ICreateFollowEffectType, IReference
{
  private List<EffectData> _lastFollowDataList;

  public EffectData CreateFollowEffect(
    BaseUnit self,
    int effectCompID,
    EffectCompose compose,
    BuffEffectRefreshBehaviour buffRefreshBehaviour)
  {
    if (this._lastFollowDataList == null)
      this._lastFollowDataList = IPool<EffectData>.Get();
    if (this._lastFollowDataList.Count > 0 && buffRefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_将旧的特效重新播放)
    {
      EffectData followEffect = (EffectData) null;
      bool flag = false;
      for (int index = this._lastFollowDataList.Count - 1; index >= 0; --index)
      {
        EffectData lastFollowData = this._lastFollowDataList[index];
        if ((Object) lastFollowData?.BeObject == (Object) null || lastFollowData.BeObject.Invalid)
        {
          this._lastFollowDataList.RemoveAt(index);
          lastFollowData?.Recycle();
        }
        else
        {
          lastFollowData.BeObject.transform.SetScale(compose.Scale);
          lastFollowData.BeObject.Replay();
          flag = true;
          followEffect = lastFollowData;
          if ((double) compose.DurationTime > 0.0)
            lastFollowData.BeObject.ResetDelayTime(compose.DurationTime);
        }
      }
      if (flag && followEffect != null)
        return followEffect;
    }
    EffectData effectByIdAsync = Singleton<EffectManager>.instance.CreateEffectByIDAsync(compose);
    if (effectByIdAsync != null)
    {
      if (!compose.independentLife)
      {
        Singleton<EffectManager>.instance.AddUnIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectCompID, effectByIdAsync, ComponentType.SKill);
        Singleton<EffectManager>.instance.AddFollowEffects(effectByIdAsync);
        this._lastFollowDataList.Add(effectByIdAsync);
      }
      else
        Singleton<EffectManager>.instance.AddUnIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectCompID, effectByIdAsync, ComponentType.SKill);
    }
    return effectByIdAsync;
  }

  public void Clear()
  {
    if (this._lastFollowDataList == null)
      return;
    foreach (EffectData lastFollowData in this._lastFollowDataList)
      lastFollowData.Recycle();
    IPool<EffectData>.Release(this._lastFollowDataList);
    this._lastFollowDataList = (List<EffectData>) null;
  }
}
