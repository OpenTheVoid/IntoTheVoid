// Decompiled with JetBrains decompiler
// Type: CinemachineRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (CinemachineVirtualCamera))]
public class CinemachineRegister : MonoBehaviour
{
  public int index;

  private void Awake()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
  }

  private void Init(GameState gameState)
  {
    if (gameState != GameState.GameFight)
      return;
    Singleton<CameraManager>.instance.RegisterVirtualCamera(this);
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
  }
}
