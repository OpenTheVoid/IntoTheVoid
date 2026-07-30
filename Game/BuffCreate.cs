// Decompiled with JetBrains decompiler
// Type: BuffCreate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
public class BuffCreate : ICreateFollowEffectType, IReference
{
  private List<BuffEffectInfo> _buffEffectInfos;
  private int _comID;
  private BuffUnit _buffUnit;

  public EffectData CreateFollowEffect(
    BaseUnit self,
    int effectCompID,
    EffectCompose compose,
    BuffEffectRefreshBehaviour buffRefreshBehaviour)
  {
    if (self is BuffUnit buffUnit)
    {
      this._buffUnit = buffUnit;
      this._comID = effectCompID;
      if (this._buffEffectInfos == null)
        this._buffEffectInfos = IPool<BuffEffectInfo>.Get();
      if (this._buffEffectInfos.Count > 0 && buffRefreshBehaviour == BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长)
      {
        EffectData followEffect = (EffectData) null;
        bool flag = false;
        for (int index = this._buffEffectInfos.Count - 1; index >= 0; --index)
        {
          BuffEffectInfo buffEffectInfo = this._buffEffectInfos[index];
          Timing.KillCoroutines(buffEffectInfo.timer);
          if ((Object) buffEffectInfo.EffectData.BeObject == (Object) null || buffEffectInfo.EffectData.BeObject.Invalid)
          {
            flag = true;
            this._buffEffectInfos.RemoveAt(index);
          }
          else if ((double) compose.DurationTime > 0.0)
          {
            buffEffectInfo.EffectData.BeObject.ResetDelayTime(compose.DurationTime / 1000f);
            followEffect = buffEffectInfo.EffectData;
          }
          else if ((int) compose.DurationTime == -1)
            followEffect = buffEffectInfo.EffectData;
        }
        if (!flag && followEffect != null)
          return followEffect;
      }
      else if (this._buffEffectInfos.Count > 0 && buffRefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_将旧的特效重新播放)
      {
        EffectData followEffect = (EffectData) null;
        bool flag = false;
        for (int index = this._buffEffectInfos.Count - 1; index >= 0; --index)
        {
          BuffEffectInfo buffEffectInfo = this._buffEffectInfos[index];
          Timing.KillCoroutines(buffEffectInfo.timer);
          if ((Object) buffEffectInfo.EffectData.BeObject == (Object) null || buffEffectInfo.EffectData.BeObject.Invalid)
          {
            this._buffEffectInfos.RemoveAt(index);
          }
          else
          {
            followEffect = buffEffectInfo.EffectData;
            followEffect.BeObject.transform.SetScale(compose.Scale);
            followEffect.BeObject.Replay();
            if ((double) compose.DurationTime > 0.0)
              followEffect.BeObject.ResetDelayTime(compose.DurationTime / 1000f);
          }
        }
        if (!flag && followEffect != null)
          return followEffect;
      }
      EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
      if (effectByIdAsync != null)
      {
        if (!compose.independentLife)
        {
          this._buffEffectInfos.Add(new BuffEffectInfo()
          {
            EffectData = effectByIdAsync,
            timer = new CoroutineHandle(),
            isDestory = false
          });
          Singleton<EffectManager>.GetInstance().AddUnIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectCompID, effectByIdAsync, ComponentType.Buff);
          Singleton<EffectManager>.GetInstance().AddFollowEffects(effectByIdAsync);
        }
        else
          Singleton<EffectManager>.GetInstance().AddIndependentEffects(self, compose.OriginalCreator, compose.ExcelID, effectByIdAsync, ComponentType.Buff);
      }
      return effectByIdAsync;
    }
    LogManager.LogError("@策划 非buff 组件却使用了buff特效");
    return (EffectData) null;
  }

  public void Clear()
  {
    if (this._buffEffectInfos != null)
    {
      foreach (BuffEffectInfo buffEffectInfo in this._buffEffectInfos)
      {
        if (buffEffectInfo.EffectData != null)
          buffEffectInfo.EffectData.Recycle();
        Timing.KillCoroutines(buffEffectInfo.timer);
      }
      IPool<BuffEffectInfo>.Release(this._buffEffectInfos);
      this._buffEffectInfos = (List<BuffEffectInfo>) null;
    }
    Singleton<EffectManager>.instance.RemoveUnIndependentCompIDEffects(this._comID, (BaseUnit) this._buffUnit, ComponentType.Buff);
  }
}
