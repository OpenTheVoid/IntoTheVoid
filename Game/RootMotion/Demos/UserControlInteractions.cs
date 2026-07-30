// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.UserControlInteractions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class UserControlInteractions : UserControlThirdPerson
{
  public CharacterThirdPerson character;
  public InteractionSystem interactionSystem;
  public bool disableInputInInteraction = true;
  public float enableInputAtProgress = 0.8f;

  protected override void Update()
  {
    if (this.disableInputInInteraction && (UnityEngine.Object) this.interactionSystem != (UnityEngine.Object) null && (this.interactionSystem.inInteraction || this.interactionSystem.IsPaused()))
    {
      float minActiveProgress = this.interactionSystem.GetMinActiveProgress();
      if ((double) minActiveProgress > 0.0 && (double) minActiveProgress < (double) this.enableInputAtProgress)
      {
        this.state.move = Vector3.zero;
        this.state.jump = false;
        return;
      }
    }
    base.Update();
  }

  private void OnGUI()
  {
    if (!this.character.onGround)
      return;
    if (this.interactionSystem.IsPaused() && this.interactionSystem.IsInSync())
    {
      GUILayout.Label("Press E to resume interaction", Array.Empty<GUILayoutOption>());
      if (!Input.GetKey(KeyCode.E))
        return;
      this.interactionSystem.ResumeAll();
    }
    else
    {
      int closestTriggerIndex = this.interactionSystem.GetClosestTriggerIndex();
      if (closestTriggerIndex == -1 || !this.interactionSystem.TriggerEffectorsReady(closestTriggerIndex))
        return;
      GUILayout.Label("Press E to start interaction", Array.Empty<GUILayoutOption>());
      if (!Input.GetKey(KeyCode.E))
        return;
      this.interactionSystem.TriggerInteraction(closestTriggerIndex, false);
    }
  }
}
