// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.EffectPlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using TPSFramework;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Map;

public class EffectPlay : ILoadTransitionEffect
{
  private CommonEntityData effect;
  private bool inRunning;

  public void Run(RoomSht roomSht, int val)
  {
    if (this.inRunning)
      return;
    this.inRunning = true;
    this.effect = EntityExtension.ShowCommonEntity(61232091, (TPSFramework.CreateBeObjectSuccessCallback) (effect => effect.name = "SwitchRoomEntity_61232091Effect"));
  }

  public async UniTask WaitLoadEnd()
  {
    await UniTask.WaitWhile((Func<bool>) (() => !(bool) (UnityEngine.Object) this.effect.BeObject), cancellationToken: GameGlobalManager.Token.Token);
  }

  public async UniTask WaitPlayEnd()
  {
    int num = await UniTask.DelayFrame(0);
  }

  public void Dispose()
  {
    this.inRunning = false;
    if (this.effect == null)
      return;
    EntityExtension.HideEntityWithLoading(this.effect.Id);
  }
}
