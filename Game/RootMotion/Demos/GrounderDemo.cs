// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.GrounderDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class GrounderDemo : MonoBehaviour
{
  public GameObject[] characters;

  private void OnGUI()
  {
    if (GUILayout.Button("Biped", Array.Empty<GUILayoutOption>()))
      this.Activate(0);
    if (GUILayout.Button("Quadruped", Array.Empty<GUILayoutOption>()))
      this.Activate(1);
    if (GUILayout.Button("Mech", Array.Empty<GUILayoutOption>()))
      this.Activate(2);
    if (!GUILayout.Button("Bot", Array.Empty<GUILayoutOption>()))
      return;
    this.Activate(3);
  }

  public void Activate(int index)
  {
    for (int index1 = 0; index1 < this.characters.Length; ++index1)
      this.characters[index1].SetActive(index1 == index);
  }
}
