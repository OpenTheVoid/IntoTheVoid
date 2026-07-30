// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.InteractionSystemTestGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (InteractionSystem))]
public class InteractionSystemTestGUI : MonoBehaviour
{
  [Tooltip("The object to interact to")]
  public InteractionObject interactionObject;
  [Tooltip("The effectors to interact with")]
  public FullBodyBipedEffector[] effectors;
  private InteractionSystem interactionSystem;

  private void Awake() => this.interactionSystem = this.GetComponent<InteractionSystem>();

  private void OnGUI()
  {
    if ((UnityEngine.Object) this.interactionSystem == (UnityEngine.Object) null)
      return;
    if (GUILayout.Button("Start Interaction With " + this.interactionObject.name, Array.Empty<GUILayoutOption>()))
    {
      if (this.effectors.Length == 0)
        Debug.Log((object) "Please select the effectors to interact with.");
      foreach (FullBodyBipedEffector effector in this.effectors)
        this.interactionSystem.StartInteraction(effector, this.interactionObject, true);
    }
    if (this.effectors.Length == 0 || !this.interactionSystem.IsPaused(this.effectors[0]) || !GUILayout.Button("Resume Interaction With " + this.interactionObject.name, Array.Empty<GUILayoutOption>()))
      return;
    this.interactionSystem.ResumeAll();
  }
}
