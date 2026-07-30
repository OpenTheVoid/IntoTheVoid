// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.Vector2VisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class Vector2VisualParam : BaseVisualParam
{
  public ValueDraggerComponent ValueDraggerX;
  public ValueDraggerComponent ValueDraggerY;
  private float _currentValueX;
  private float _currentValueY;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    if (defaultParam == null)
    {
      this.ValueDraggerX.Value = "0";
      this.ValueDraggerY.Value = "0";
    }
    else
    {
      Vector2 vector2 = (Vector2) defaultParam;
      this.ValueDraggerX.Value = vector2.x.ToString();
      this.ValueDraggerY.Value = vector2.y.ToString();
    }
    this.ValueDraggerX.OnDragValueChanged += new Action<float>(this.OnValueChangedX);
    this.ValueDraggerY.OnDragValueChanged += new Action<float>(this.OnValueChangedY);
    this.ValueDraggerX.OnDragValueApply += new Action(this.OnApplyValue);
    this.ValueDraggerY.OnDragValueApply += new Action(this.OnApplyValue);
  }

  public override object GetResult()
  {
    return (object) new Vector2(float.Parse(this.ValueDraggerX.Value), float.Parse(this.ValueDraggerY.Value));
  }

  private void OnApplyValue()
  {
    this._currentValueX = float.Parse(this.ValueDraggerX.Value);
    this._currentValueY = float.Parse(this.ValueDraggerY.Value);
  }

  private void OnValueChangedX(float delta)
  {
    this.ValueDraggerX.Value = (this._currentValueX + delta / 51f).ToString("0.00");
  }

  private void OnValueChangedY(float delta)
  {
    this.ValueDraggerY.Value = (this._currentValueY + delta / 51f).ToString("0.00");
  }
}
