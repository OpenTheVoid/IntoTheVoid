// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ScaleControlBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ScaleControlBehaviour : MonoBehaviour
{
  public Button ScaleInButton;
  public Button ScaleOutButton;
  public Text ScaleText;
  private CanvasScalingBehaviour _scalingBehaviour;

  public void Init(CanvasScalingBehaviour scalingBehaviour)
  {
    this._scalingBehaviour = scalingBehaviour;
    this._scalingBehaviour.OnScaleChanged += new Action<float>(this.OnScaleChanged);
    this.ScaleText.text = this._scalingBehaviour.GetReadableScale();
  }

  private void OnScaleChanged(float scale)
  {
    this.ScaleText.text = this._scalingBehaviour.GetReadableScale();
  }

  public void OnScaleInClick() => this._scalingBehaviour.ScaleIn();

  public void OnScaleOutClick() => this._scalingBehaviour.ScaleOut();
}
