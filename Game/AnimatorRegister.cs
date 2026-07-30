// Decompiled with JetBrains decompiler
// Type: AnimatorRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (Animator))]
public class AnimatorRegister : MonoBehaviour
{
  public int index;
  public bool registerOnAwake;

  private void Awake()
  {
    if (this.registerOnAwake)
      Singleton<CutSceneManager>.instance.RegisterAnimator(this);
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
  }

  private void Init(GameState gameState)
  {
    if (gameState != GameState.GameFight || this.registerOnAwake)
      return;
    Singleton<CutSceneManager>.instance.RegisterAnimator(this);
  }
}
