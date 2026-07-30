// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.InteractionDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class InteractionDemo : MonoBehaviour
{
  public InteractionSystem interactionSystem;
  public bool interrupt;
  public InteractionObject ball;
  public InteractionObject benchMain;
  public InteractionObject benchHands;
  public InteractionObject button;
  public InteractionObject cigarette;
  public InteractionObject door;
  private bool isSitting;

  private void OnGUI()
  {
    this.interrupt = GUILayout.Toggle(this.interrupt, "Interrupt", Array.Empty<GUILayoutOption>());
    if (this.isSitting)
    {
      if (this.interactionSystem.inInteraction || !GUILayout.Button("Stand Up", Array.Empty<GUILayoutOption>()))
        return;
      this.interactionSystem.ResumeAll();
      this.isSitting = false;
    }
    else
    {
      if (GUILayout.Button("Pick Up Ball", Array.Empty<GUILayoutOption>()))
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightHand, this.ball, this.interrupt);
      if (GUILayout.Button("Button Left Hand", Array.Empty<GUILayoutOption>()))
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftHand, this.button, this.interrupt);
      if (GUILayout.Button("Button Right Hand", Array.Empty<GUILayoutOption>()))
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightHand, this.button, this.interrupt);
      if (GUILayout.Button("Put Out Cigarette", Array.Empty<GUILayoutOption>()))
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightFoot, this.cigarette, this.interrupt);
      if (GUILayout.Button("Open Door", Array.Empty<GUILayoutOption>()))
        this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftHand, this.door, this.interrupt);
      if (this.interactionSystem.inInteraction || !GUILayout.Button("Sit Down", Array.Empty<GUILayoutOption>()))
        return;
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.Body, this.benchMain, this.interrupt);
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftThigh, this.benchMain, this.interrupt);
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightThigh, this.benchMain, this.interrupt);
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftFoot, this.benchMain, this.interrupt);
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.LeftHand, this.benchHands, this.interrupt);
      this.interactionSystem.StartInteraction(FullBodyBipedEffector.RightHand, this.benchHands, this.interrupt);
      this.isSitting = true;
    }
  }
}
