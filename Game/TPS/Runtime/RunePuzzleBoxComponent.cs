// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RunePuzzleBoxComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class RunePuzzleBoxComponent : InteractionComponentBase
{
  [SerializeField]
  private RunePuzzleBoxComponent.RuneBoxData runeBoxData;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null)
      return;
    if (this.runeBoxData.onlyType == OnlyObjectType.Null)
      LogManager.LogError("@策划 RunePuzzleBoxComponent配置里onlyType为OnlyObjectType.Null");
    else if (LinqExtensions.IsNullOrEmpty<RuneType>((IList<RuneType>) this.runeBoxData.presetRunePool))
    {
      LogManager.LogError("@策划 RunePuzzleBoxComponent配置里presetRunePool为空");
    }
    else
    {
      Singleton<MapManager>.instance.RegisterOnlyObject(this.runeBoxData.onlyType, beUnit.beObject.gameObject);
      Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    }
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  private void Wait(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    GameEventManager.AddGameEvent<GameEventRuneBox>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RunePuzzleBoxComponent.RuneBoxData>((object) beUnit, "GameEventRunBox", this.runeBoxData);
  }

  public struct RuneEffectData
  {
    public int defaultEffect;
    public float defaultScale;
    public int failEffect;
    public float failScale;
    public int successEffect;
    public float successScale;
  }

  [Serializable]
  public class RuneBoxData
  {
    public OnlyObjectType onlyType;
    public RuneType[] presetRunePool;
    public bool isRandom;
    public bool canRepeat;
    public int puzzleStepCount;
    public float failEffectTime;
    public readonly Dictionary<RuneType, RunePuzzleBoxComponent.RuneEffectData> effectDict;
    public List<Vector3> stepEffectPos;
  }
}
