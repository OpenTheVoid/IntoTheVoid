// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSoundEffectTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPSFramework;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventSoundEffectTrigger : IGameEvent
{
  private CommonEntityData soundEffectTrigger;
  private CoroutineHandle handle;

  public override string GameEventTag => nameof (GameEventSoundEffectTrigger);

  private int RES_SoundEffectTrigger => 61230951;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.CreateTrigger();
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this.handle);
    if (this.soundEffectTrigger != null)
    {
      EntityExtension.HideEntityWithLoading(this.soundEffectTrigger.Id);
      this.soundEffectTrigger = (CommonEntityData) null;
    }
    this.target = (BaseUnit) null;
  }

  private void CreateTrigger()
  {
    this.soundEffectTrigger = EntityExtension.ShowCommonEntity(this.RES_SoundEffectTrigger, (TPSFramework.CreateBeObjectSuccessCallback) (entity => this.handle = Timing.CallContinuously(float.MaxValue, (Action) (() =>
    {
      if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
        return;
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (!((UnityEngine.Object) character?.beObject != (UnityEngine.Object) null))
        return;
      entity.transform.position = character.beObject.transform.position;
    }))));
  }
}
