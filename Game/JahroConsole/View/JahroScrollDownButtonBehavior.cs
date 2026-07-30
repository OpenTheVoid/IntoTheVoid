// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.JahroScrollDownButtonBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class JahroScrollDownButtonBehavior : MonoBehaviour
{
  public JahroScrollView ScrollView;

  private void Start()
  {
    this.ScrollView.OnAutoscrollStateChanged += new Action<bool>(this.OnAutoscrollStateChanged);
    this.gameObject.CustomActive(false);
  }

  private void OnAutoscrollStateChanged(bool obj) => this.gameObject.CustomActive(!obj);
}
