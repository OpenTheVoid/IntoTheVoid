// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventRuneBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Quest;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventRuneBox : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private RuneType[] runePool;
  private int curRuneID;
  private Dictionary<RuneType, RuneEffect> runeEffectDict;
  private List<Vector3> posList;
  private float failEffectTime;
  private CoroutineHandle failTimingHandle;
  private bool inFailTime;
  public Action OnRunePuzzleSolved;
  public Action OnRunePuzzleReset;
  public Action<RuneType> OnRunePuzzleSuccess;
  public Action<RuneType> OnRunePuzzleFail;

  public override bool AllowMultiple => false;

  public override string GameEventTag => "GameEventRunBox";

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if (this._interactiveUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<RunePuzzleBoxComponent.RuneBoxData>((object) this._interactiveUnit, this.GameEventTag, new Action<RunePuzzleBoxComponent.RuneBoxData>(this.SetData));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RuneType>((object) this._interactiveUnit, "OnRuneActivate", new Action<RuneType>(this.OnRuneActivate));
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RunePuzzleBoxComponent.RuneBoxData>((object) this._interactiveUnit, this.GameEventTag, new Action<RunePuzzleBoxComponent.RuneBoxData>(this.SetData));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RuneType>((object) this._interactiveUnit, "OnRuneActivate", new Action<RuneType>(this.OnRuneActivate));
    }
    this._interactiveUnit = (InteractiveUnit) null;
    this.runePool = (RuneType[]) null;
    this.curRuneID = 0;
    this.OnRunePuzzleSolved = (Action) null;
    this.OnRunePuzzleReset = (Action) null;
    this.runePool = (RuneType[]) null;
    this.posList?.Clear();
    this.posList = (List<Vector3>) null;
    Dictionary<RuneType, RuneEffect> runeEffectDict = this.runeEffectDict;
    // ISSUE: explicit non-virtual call
    if ((runeEffectDict != null ? ((runeEffectDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<RuneType, RuneEffect> keyValuePair in this.runeEffectDict)
        keyValuePair.Value?.Dispose();
    }
    this.runeEffectDict?.Clear();
    this.runeEffectDict = (Dictionary<RuneType, RuneEffect>) null;
    if (!this.failTimingHandle.IsValid)
      return;
    Timing.KillCoroutines(this.failTimingHandle);
  }

  private void SetData(RunePuzzleBoxComponent.RuneBoxData data)
  {
    this.curRuneID = 0;
    this.inFailTime = false;
    this.InitRunePool(data);
    this.CreateDefaultEffect();
  }

  private void InitRunePool(RunePuzzleBoxComponent.RuneBoxData runeBoxData)
  {
    int num = runeBoxData.isRandom ? 1 : 0;
    int puzzleStepCount = runeBoxData.puzzleStepCount;
    bool canRepeat = runeBoxData.canRepeat;
    RuneType[] presetRunePool = runeBoxData.presetRunePool;
    this.failEffectTime = runeBoxData.failEffectTime;
    List<Vector3> stepEffectPos = runeBoxData.stepEffectPos;
    this.posList = stepEffectPos != null ? stepEffectPos.ToList<Vector3>() : (List<Vector3>) null;
    if (num != 0)
    {
      this.runePool = new RuneType[puzzleStepCount];
      if (canRepeat)
      {
        for (int index = 0; index < puzzleStepCount; ++index)
          this.runePool[index] = presetRunePool[UnityEngine.Random.Range(0, presetRunePool.Length)];
      }
      else
      {
        if (puzzleStepCount > presetRunePool.Length)
        {
          this.runePool = presetRunePool;
          LogManager.LogError($"@策划 {this._interactiveUnit.beObject.gameObject.name}的RunePuzzleBoxRegisterComponent,解密所需次数大于符文预设池数量,必然重复");
          return;
        }
        List<RuneType> runeTypeList = new List<RuneType>();
        for (int index = 0; index < presetRunePool.Length; ++index)
          runeTypeList.Add(presetRunePool[index]);
        for (int index1 = 0; index1 < puzzleStepCount; ++index1)
        {
          int index2 = UnityEngine.Random.Range(0, runeTypeList.Count);
          this.runePool[index1] = runeTypeList[index2];
          runeTypeList.RemoveAt(index2);
        }
      }
    }
    else
      this.runePool = presetRunePool;
    this.InitEffectDict(runeBoxData);
  }

  private void InitEffectDict(RunePuzzleBoxComponent.RuneBoxData runeBoxData)
  {
    if (this.runeEffectDict == null)
      this.runeEffectDict = new Dictionary<RuneType, RuneEffect>();
    this.runeEffectDict.Clear();
    Dictionary<RuneType, RunePuzzleBoxComponent.RuneEffectData> effectDict = runeBoxData.effectDict;
    if (effectDict == null || effectDict.Count <= 0)
      return;
    for (int index = 0; index < this.runePool.Length; ++index)
    {
      Vector3 runePos = this.GetRunePos(index);
      RunePuzzleBoxComponent.RuneEffectData effect;
      if (effectDict.TryGetValue(this.runePool[index], out effect))
        this.runeEffectDict[this.runePool[index]] = new RuneEffect(this._interactiveUnit, effect, runePos);
    }
  }

  public Vector3 GetRunePos(int index)
  {
    if (index < this.posList.Count)
      return this.posList[index];
    LogManager.LogError($"index={index}>=posList={this.posList.Count}");
    return this._interactiveUnit.beObject.CachedTransform.position;
  }

  private void CreateDefaultEffect()
  {
    for (int index = 0; index < this.runePool.Length; ++index)
    {
      RuneEffect runeEffect;
      if (this.runeEffectDict.TryGetValue(this.runePool[index], out runeEffect))
        runeEffect.ShowDefaultEffect();
    }
  }

  private void ResetToDefaultEffect()
  {
    for (int index = 0; index < this.runePool.Length; ++index)
    {
      RuneEffect runeEffect;
      if (this.runeEffectDict.TryGetValue(this.runePool[index], out runeEffect))
      {
        runeEffect.ShowDefaultEffect();
        runeEffect.HideFailEffect();
        runeEffect.HideSuccessEffect();
      }
    }
  }

  private void OnRuneActivate(RuneType runeType)
  {
    EntityUnit linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this.curRuneID > this.runePool.Length - 1 || this.inFailTime)
      return;
    RuneType runeType1 = this.runePool[this.curRuneID];
    this.ProcessRuneActivate(linkEntity, runeType, runeType1 == runeType);
  }

  private void ProcessRuneActivate(EntityUnit linkUnit, RuneType runeType, bool isSuccess)
  {
    if (isSuccess)
    {
      RuneEffect runeEffect;
      if (this.runeEffectDict.TryGetValue(runeType, out runeEffect))
        runeEffect.ShowSuccessEffect();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) linkUnit, "OnRuneActivateSuccess", runeType);
      Action<RuneType> runePuzzleSuccess = this.OnRunePuzzleSuccess;
      if (runePuzzleSuccess != null)
        runePuzzleSuccess(runeType);
      if (this.curRuneID == this.runePool.Length - 1)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) linkUnit, "OnRunePuzzleSolved");
        Action runePuzzleSolved = this.OnRunePuzzleSolved;
        if (runePuzzleSolved != null)
          runePuzzleSolved();
        QuestEvent.RunePuzzleSolved();
      }
      ++this.curRuneID;
    }
    else
    {
      this.curRuneID = 0;
      this.inFailTime = true;
      RuneEffect runeEffect;
      if (this.runeEffectDict.TryGetValue(runeType, out runeEffect))
        runeEffect.ShowFailEffect();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) linkUnit, "OnRuneActivateFail", runeType);
      Action<RuneType> onRunePuzzleFail = this.OnRunePuzzleFail;
      if (onRunePuzzleFail != null)
        onRunePuzzleFail(runeType);
      this.failTimingHandle = Timing.CallDelayed(this.failEffectTime / 1000f, (Action) (() =>
      {
        this.ResetToDefaultEffect();
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) linkUnit, "OnRunePuzzleReset");
        Action onRunePuzzleReset = this.OnRunePuzzleReset;
        if (onRunePuzzleReset != null)
          onRunePuzzleReset();
        QuestEvent.RunePuzzleReset();
        this.inFailTime = false;
      }));
    }
  }

  public int GetDefaultEffectIDByRunType(RuneType runeType)
  {
    RuneEffect runeEffect;
    if (this.runeEffectDict.TryGetValue(runeType, out runeEffect))
      return runeEffect.effectData.defaultEffect;
    LogManager.LogError($"@策划 interID={this._interactiveUnit.ExcelID}没有{runeType}所对应的条目,请检查配置");
    return 0;
  }

  public int GetEffectIDByIndex(int index)
  {
    if (index >= this.runePool.Length)
      return 0;
    RuneEffect runeEffect;
    if (this.runeEffectDict.TryGetValue(this.runePool[index], out runeEffect))
      return runeEffect.effectData.defaultEffect;
    LogManager.LogError($"@策划 interID={this._interactiveUnit.ExcelID}没有{this.runePool[index]}所对应的条目,请检查配置");
    return 0;
  }
}
