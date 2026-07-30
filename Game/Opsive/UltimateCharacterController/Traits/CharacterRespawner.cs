// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.CharacterRespawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class CharacterRespawner : Respawner
{
  private bool m_Active;

  protected override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterActivate", new Action<bool>(this.OnActivate));
    this.m_Active = true;
  }

  public override void Respawn(Vector3 position, Quaternion rotation, bool transformChange)
  {
    base.Respawn(position, rotation, transformChange);
    if (!transformChange)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterImmediateTransformChange", true);
  }

  protected override void OnDisable()
  {
    if (!this.m_Active)
      return;
    base.OnDisable();
  }

  private void OnActivate(bool activate) => this.m_Active = activate;

  protected override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterActivate", new Action<bool>(this.OnActivate));
  }
}
