// Decompiled with JetBrains decompiler
// Type: MyInk.Example
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace MyInk;

public class Example : MonoBehaviour
{
  public TextDisplay m_typewriter;
  public float m_speed;

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Z))
      this.m_typewriter.Play("ABCDEFG HIJKLMN OPQRSTU", (Action) (() => Debug.Log((object) "完了")));
    if (Input.GetKeyDown(KeyCode.X))
      this.m_typewriter.Play("<size=64>ABCDEFG</size> <color=red>HIJKLMN</color> <sprite=0> <link=\"https://www.google.co.jp/\">OPQRSTU</link>", (Action) (() => Debug.Log((object) "完了")));
    if (Input.GetKeyDown(KeyCode.C))
      this.m_typewriter.Play("<sprite=0><sprite=0><sprite=1><sprite=2><sprite=3><sprite=4><sprite=5><sprite=6><sprite=7><sprite=8><sprite=9><sprite=10>", (Action) (() => Debug.Log((object) "完了")));
    if (Input.GetKeyDown(KeyCode.V))
      this.m_typewriter.Skip();
    if (Input.GetKeyDown(KeyCode.B))
      this.m_typewriter.Skip(false);
    if (Input.GetKeyDown(KeyCode.N))
      this.m_typewriter.Pause();
    if (!Input.GetKeyDown(KeyCode.M))
      return;
    this.m_typewriter.Resume();
  }
}
