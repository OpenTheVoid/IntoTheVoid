// Decompiled with JetBrains decompiler
// Type: RootMotion.DemoGUIMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion;

public class DemoGUIMessage : MonoBehaviour
{
  public string text;
  public Color color = Color.white;

  private void OnGUI()
  {
    GUI.color = this.color;
    GUILayout.Label(this.text, Array.Empty<GUILayoutOption>());
    GUI.color = Color.white;
  }
}
