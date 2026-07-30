// Decompiled with JetBrains decompiler
// Type: BuffPointEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSFramework;
using UnityEngine;

#nullable disable
public class BuffPointEffectComponent : BuffComponentBase
{
  public SharedPInt effect;
  public SharedPVector3 effectPositionOffset;
  public SharedPFloat effectTime;
  public DynSharedPFixedVector3 scale = new DynSharedPFixedVector3();
  public BuffEffectRefreshBehaviour m_RefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长;
  private Dictionary<int, List<BuffEffectInfo>> _effectGODict;

  public override void OnAwake(int uid)
  {
    this.effect?.SafeSetReferenceID(uid);
    this.effectPositionOffset?.SafeSetReferenceID(uid);
    this.effectTime?.SafeSetReferenceID(uid);
    this.scale?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffPointEffectComponent pointEffectComponent = ReferencePool.Acquire<BuffPointEffectComponent>();
    pointEffectComponent.effect = this.effect?.Copy();
    pointEffectComponent.effectPositionOffset = this.effectPositionOffset?.Copy();
    pointEffectComponent.effectTime = this.effectTime?.Copy();
    pointEffectComponent.scale = (DynSharedPFixedVector3) this.scale?.Copy();
    pointEffectComponent.m_RefreshBehaviour = this.m_RefreshBehaviour;
    return (IComponent) pointEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effect = this.effect;
    if (effect != null)
      ((IReference) effect).Release();
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    if (effectPositionOffset != null)
      ((IReference) effectPositionOffset).Release();
    SharedPFloat effectTime = this.effectTime;
    if (effectTime != null)
      ((IReference) effectTime).Release();
    DynSharedPFixedVector3 scale = this.scale;
    if (scale == null)
      return;
    ((IReference) scale).Release();
  }

  public override bool OnEnter()
  {
    if ((UnityEngine.Object) this.m_BuffTargetObj == (UnityEngine.Object) null)
      return false;
    if (!(this.m_BuffTargetObj is IAxisOfRotUnitPoint mBuffTargetObj))
    {
      LogManager.LogError($"@策划 目前只有角色和怪物才支持BuffPoint type={this.m_BuffTargetObj.GetType()}");
      return false;
    }
    if (this.effect == null)
      return false;
    this.BuffPointComponent_OnEnter(mBuffTargetObj);
    return true;
  }

  private void BuffPointComponent_OnEnter(IAxisOfRotUnitPoint buffPoint)
  {
    if (this._effectGODict == null)
    {
      this._effectGODict = new Dictionary<int, List<BuffEffectInfo>>();
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_Buff, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyEffect));
    }
    if (this._effectGODict.Count > 0 && this.m_RefreshBehaviour == BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长)
    {
      foreach (KeyValuePair<int, List<BuffEffectInfo>> keyValuePair in this._effectGODict)
      {
        List<BuffEffectInfo> buffEffectInfoList = keyValuePair.Value;
        if (!LinqExtensions.IsNullOrEmpty<BuffEffectInfo>((IList<BuffEffectInfo>) buffEffectInfoList))
        {
          foreach (BuffEffectInfo buffEffectInfo in buffEffectInfoList)
          {
            BuffEffectInfo effectInfo = buffEffectInfo;
            if (effectInfo != null)
            {
              Timing.KillCoroutines(effectInfo.timer);
              if ((double) this.effectTime.Value > 0.0)
                effectInfo.timer = Timing.CallDelayed(this.effectTime.Value / 1000f, new Action(OnComplete));
            }

            void OnComplete()
            {
              if (effectInfo.isDestory)
                return;
              effectInfo.isDestory = true;
              effectInfo.EffectData?.Recycle();
            }
          }
        }
      }
    }
    else
    {
      if (this._effectGODict.Count > 0 && this.m_RefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_将旧的特效重新播放)
      {
        bool flag = false;
        foreach (KeyValuePair<int, List<BuffEffectInfo>> keyValuePair in this._effectGODict.ToList<KeyValuePair<int, List<BuffEffectInfo>>>())
        {
          KeyValuePair<int, List<BuffEffectInfo>> kv = keyValuePair;
          List<BuffEffectInfo> buffEffectInfoList = kv.Value;
          if (!LinqExtensions.IsNullOrEmpty<BuffEffectInfo>((IList<BuffEffectInfo>) buffEffectInfoList))
          {
            for (int index = buffEffectInfoList.Count - 1; index >= 0; --index)
            {
              BuffEffectInfo effectInfo = buffEffectInfoList[index];
              if (effectInfo != null)
              {
                Timing.KillCoroutines(effectInfo.timer);
                if ((UnityEngine.Object) effectInfo.EffectData?.BeObject == (UnityEngine.Object) null || effectInfo.EffectData.BeObject.Invalid)
                {
                  effectInfo.isDestory = true;
                  buffEffectInfoList.RemoveAt(index);
                  if (buffEffectInfoList.Count == 0)
                  {
                    this._effectGODict.Remove(kv.Key);

                    void OnComplete()
                    {
                      if (effectInfo.isDestory)
                        return;
                      effectInfo.isDestory = true;
                      effectInfo.EffectData?.Recycle();
                      if (!((UnityEngine.Object) effectInfo.EffectData.BeObject != (UnityEngine.Object) null))
                        return;
                      buffPoint.RemoveAxisOfRotPointObj(TPSData.PointType.buffPoint, kv.Key, effectInfo.EffectData.BeObject.gameObject);
                    }
                  }
                }
                else
                {
                  effectInfo.EffectData.BeObject.Replay();
                  flag = true;
                  if ((double) this.effectTime.Value > 0.0)
                  {
                    effectInfo.EffectData.BeObject.ResetDelayTime(this.effectTime.Value / 1000f);
                    effectInfo.timer = Timing.CallDelayed(this.effectTime.Value / 1000f, new Action(OnComplete));
                  }
                }
              }
            }
          }
        }
        if (flag)
          return;
      }
      this.NewEffect(buffPoint);
    }
  }

  private bool NewEffect(IAxisOfRotUnitPoint buffPoint)
  {
    int index1;
    GameObject followObj;
    Vector3 axisOfRotPointPos1 = buffPoint.GetAxisOfRotPointPos(TPSData.PointType.buffPoint, out index1, out followObj);
    SharedPFloat effectTime = this.effectTime;
    float num1 = effectTime != null ? effectTime.Value : 0.0f;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = this.effect.Value;
    effectCompose.Position = axisOfRotPointPos1;
    ref EffectCompose local1 = ref effectCompose;
    DynSharedPFixedVector3 scale = this.scale;
    Vector3 vector3_1 = scale != null ? scale.Value : Vector3.one;
    local1.Scale = vector3_1;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.FollowRotation = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    ref EffectCompose local2 = ref effectCompose;
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    Vector3 vector3_2 = effectPositionOffset != null ? effectPositionOffset.Value : Vector3.zero;
    local2.PosOffset = vector3_2;
    effectCompose.DurationTime = (double) num1 == -1.0 ? -1f : num1 / 1000f;
    effectCompose.OriginalCreator = this.m_Buff.OriginalCreator;
    EffectCompose compose = effectCompose;
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (entityObj =>
    {
      if (!(bool) (UnityEngine.Object) entityObj)
        return;
      if ((bool) (UnityEngine.Object) followObj)
        entityObj.transform.SetParent(followObj.transform);
      int num2 = this.GetObjIndex(entityObj.gameObject);
      if (num2 <= 0)
      {
        LogManager.BCLogError($"objIndex<=0  {num2}");
        EntityExtension.HideCommonEntity((BaseObject) entityObj);
      }
      else
      {
        int index2;
        Vector3 axisOfRotPointPos2 = buffPoint.GetAxisOfRotPointPos(TPSData.PointType.buffPoint, out index2, out GameObject _);
        if (index2 != num2)
        {
          entityObj.transform.position = axisOfRotPointPos2;
          this.ReplaceEffectIndex(num2, index2);
          num2 = index2;
        }
        buffPoint.RegisterAxisOfRotPointObj(TPSData.PointType.buffPoint, num2, entityObj.gameObject);
      }
    }));
    if (effectByIdAsync == null)
      return false;
    List<BuffEffectInfo> buffEffectInfoList;
    if (!this._effectGODict.TryGetValue(index1, out buffEffectInfoList))
    {
      buffEffectInfoList = new List<BuffEffectInfo>();
      this._effectGODict[index1] = buffEffectInfoList;
    }
    CoroutineHandle coroutineHandle = new CoroutineHandle();
    buffEffectInfoList.Add(new BuffEffectInfo()
    {
      EffectData = effectByIdAsync,
      timer = coroutineHandle,
      isDestory = false
    });
    return true;
  }

  private void ReplaceEffectIndex(int oldIndex, int newIndex)
  {
    List<BuffEffectInfo> source;
    if (!this._effectGODict.TryGetValue(oldIndex, out source) || LinqExtensions.IsNullOrEmpty<BuffEffectInfo>((IList<BuffEffectInfo>) source))
      return;
    BuffEffectInfo buffEffectInfo = source.Last<BuffEffectInfo>();
    source.RemoveAt(source.Count - 1);
    if (source.Count == 0)
      this._effectGODict.Remove(oldIndex);
    List<BuffEffectInfo> buffEffectInfoList;
    if (!this._effectGODict.TryGetValue(newIndex, out buffEffectInfoList))
    {
      buffEffectInfoList = new List<BuffEffectInfo>();
      this._effectGODict[newIndex] = buffEffectInfoList;
    }
    buffEffectInfoList.Add(buffEffectInfo);
  }

  private int GetObjIndex(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return -1;
    foreach (KeyValuePair<int, List<BuffEffectInfo>> keyValuePair in this._effectGODict)
    {
      List<BuffEffectInfo> buffEffectInfoList = keyValuePair.Value;
      if (!LinqExtensions.IsNullOrEmpty<BuffEffectInfo>((IList<BuffEffectInfo>) buffEffectInfoList) && buffEffectInfoList.Find((Predicate<BuffEffectInfo>) (x => (bool) (UnityEngine.Object) x?.EffectData.BeObject && (UnityEngine.Object) x.EffectData.BeObject.gameObject == (UnityEngine.Object) obj)) != null)
        return keyValuePair.Key;
    }
    return -1;
  }

  private void DestroyEffect(int effectID, int number)
  {
    if (effectID == 0 || effectID != this.effect.Value)
      return;
    this.m_Buff.EffectNumber = this.DisposeAllEffect(this.m_Buff.EffectNumber);
  }

  private int DisposeAllEffect(int number)
  {
    if (this._effectGODict == null || (UnityEngine.Object) this.m_BuffTargetObj == (UnityEngine.Object) null || !(this.m_BuffTargetObj is IAxisOfRotUnitPoint mBuffTargetObj))
      return number;
    Dictionary<int, List<BuffEffectInfo>> dictionary = new Dictionary<int, List<BuffEffectInfo>>();
    foreach (KeyValuePair<int, List<BuffEffectInfo>> keyValuePair in this._effectGODict)
    {
      List<BuffEffectInfo> buffEffectInfoList = keyValuePair.Value;
      if (!LinqExtensions.IsNullOrEmpty<BuffEffectInfo>((IList<BuffEffectInfo>) buffEffectInfoList))
      {
        for (int index = 0; index < buffEffectInfoList.Count; ++index)
        {
          if (buffEffectInfoList[index] != null)
          {
            if (number > 0)
            {
              --number;
              if (dictionary.ContainsKey(keyValuePair.Key))
              {
                if (dictionary[keyValuePair.Key] == null)
                  dictionary[keyValuePair.Key] = new List<BuffEffectInfo>()
                  {
                    buffEffectInfoList[index]
                  };
                else
                  dictionary[keyValuePair.Key].Add(buffEffectInfoList[index]);
              }
              else
                dictionary.Add(keyValuePair.Key, new List<BuffEffectInfo>()
                {
                  buffEffectInfoList[index]
                });
              EffectData effectData = buffEffectInfoList[index].EffectData;
              if (effectData != null)
              {
                effectData?.Recycle();
                if ((UnityEngine.Object) effectData.BeObject != (UnityEngine.Object) null)
                  mBuffTargetObj.RemoveAxisOfRotPointObj(TPSData.PointType.buffPoint, keyValuePair.Key, effectData.BeObject.gameObject);
              }
            }
            else
              break;
          }
        }
      }
    }
    foreach (KeyValuePair<int, List<BuffEffectInfo>> keyValuePair in dictionary)
    {
      List<BuffEffectInfo> buffEffectInfoList;
      if (this._effectGODict.TryGetValue(keyValuePair.Key, out buffEffectInfoList))
      {
        foreach (BuffEffectInfo buffEffectInfo in keyValuePair.Value)
        {
          if (buffEffectInfoList.Contains(buffEffectInfo))
          {
            buffEffectInfoList.Remove(buffEffectInfo);
            this._effectGODict[keyValuePair.Key] = buffEffectInfoList;
            if (buffEffectInfoList.Count == 0)
              this._effectGODict.Remove(keyValuePair.Key);
          }
        }
      }
    }
    dictionary.Clear();
    if (this._effectGODict.Keys.Count == 0)
    {
      this._effectGODict.Clear();
      this._effectGODict = (Dictionary<int, List<BuffEffectInfo>>) null;
    }
    return number;
  }

  public override bool OnExit()
  {
    this.DisposeAllEffect(int.MaxValue);
    if (this.m_Buff != null && this._effectGODict == null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_Buff, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyEffect));
    return true;
  }
}
