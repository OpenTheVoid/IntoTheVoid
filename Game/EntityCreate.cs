// Decompiled with JetBrains decompiler
// Type: EntityCreate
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
public class EntityCreate : ICreateFollowEffectType, IReference
{
  private List<EffectData> _effectDatas;
  private EntityUnit _entityUnit;

  public EffectData CreateFollowEffect(
    BaseUnit self,
    int effectCompID,
    EffectCompose compose,
    BuffEffectRefreshBehaviour buffRefreshBehaviour)
  {
    if (!(self is EntityUnit entityUnit))
      return (EffectData) null;
    this._entityUnit = entityUnit;
    if (this._effectDatas == null)
      this._effectDatas = IPool<EffectData>.Get();
    if (this._effectDatas.Count > 0 && buffRefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_将旧的特效重新播放)
    {
      EffectData followEffect = (EffectData) null;
      bool flag = false;
      for (int index = this._effectDatas.Count - 1; index >= 0; --index)
      {
        EffectData effectData = this._effectDatas[index];
        if ((Object) effectData?.BeObject == (Object) null || effectData.BeObject.Invalid)
        {
          if (effectData != null)
            this._entityUnit.Removeffect(effectData);
          this._effectDatas.RemoveAt(index);
        }
        else
        {
          effectData.BeObject.transform.SetScale(compose.Scale);
          effectData.BeObject.Replay();
          flag = true;
          followEffect = effectData;
          if ((double) compose.DurationTime > 0.0)
            effectData.BeObject.ResetDelayTime(compose.DurationTime / 1000f);
        }
      }
      if (flag && followEffect != null)
        return followEffect;
    }
    if (buffRefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_只刷新特效属性 && this._effectDatas.Count > 0)
    {
      EffectData followEffect = (EffectData) null;
      bool flag = false;
      for (int index = this._effectDatas.Count - 1; index >= 0; --index)
      {
        EffectData effectData = this._effectDatas[index];
        if ((Object) effectData?.BeObject == (Object) null || effectData.BeObject.Invalid)
        {
          this._effectDatas.RemoveAt(index);
          effectData?.Recycle();
        }
        else
        {
          effectData.BeObject.transform.SetScale(compose.Scale, false);
          flag = true;
          followEffect = effectData;
          break;
        }
      }
      if (flag && followEffect != null)
        return followEffect;
    }
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
    if (effectByIdAsync != null)
    {
      if (!compose.independentLife)
      {
        Singleton<EffectManager>.GetInstance().AddUnIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectCompID, effectByIdAsync, ComponentType.Buff);
        Singleton<EffectManager>.GetInstance().AddFollowEffects(effectByIdAsync);
        this._effectDatas.Add(effectByIdAsync);
        entityUnit.AddEffect(effectByIdAsync);
      }
      else
        Singleton<EffectManager>.GetInstance().AddIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectByIdAsync, ComponentType.Buff);
    }
    return effectByIdAsync;
  }

  public void Clear()
  {
    if (this._effectDatas == null)
      return;
    foreach (EffectData effectData in this._effectDatas)
      this._entityUnit.Removeffect(effectData);
    IPool<EffectData>.Release(this._effectDatas);
    this._effectDatas = (List<EffectData>) null;
    this._entityUnit = (EntityUnit) null;
  }
}
