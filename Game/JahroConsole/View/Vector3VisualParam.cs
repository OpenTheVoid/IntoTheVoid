// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.Vector3VisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class Vector3VisualParam : BaseVisualParam
{
  public ValueDraggerComponent ValueDraggerX;
  public ValueDraggerComponent ValueDraggerY;
  public ValueDraggerComponent ValueDraggerZ;
  private float _currentValueX;
  private float _currentValueY;
  private float _currentValueZ;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    if (defaultParam == null)
    {
      this.ValueDraggerX.Value = "0";
      this.ValueDraggerY.Value = "0";
      this.ValueDraggerZ.Value = "0";
    }
    else
    {
      Vector3 vector3 = (Vector3) defaultParam;
      this.ValueDraggerX.Value = vector3.x.ToString();
      this.ValueDraggerY.Value = vector3.y.ToString();
      this.ValueDraggerZ.Value = vector3.z.ToString();
    }
    this.ValueDraggerX.OnDragValueChanged += new Action<float>(this.OnValueChangedX);
    this.ValueDraggerY.OnDragValueChanged += new Action<float>(this.OnValueChangedY);
    this.ValueDraggerZ.OnDragValueChanged += new Action<float>(this.OnValueChangedZ);
    this.ValueDraggerX.OnDragValueApply += new Action(this.OnApplyValue);
    this.ValueDraggerY.OnDragValueApply += new Action(this.OnApplyValue);
    this.ValueDraggerZ.OnDragValueApply += new Action(this.OnApplyValue);
  }

  public override object GetResult()
  {
    return (object) new Vector3(float.Parse(this.ValueDraggerX.Value), float.Parse(this.ValueDraggerY.Value), float.Parse(this.ValueDraggerZ.Value));
  }

  private void OnApplyValue()
  {
    this._currentValueX = float.Parse(this.ValueDraggerX.Value);
    this._currentValueY = float.Parse(this.ValueDraggerY.Value);
    this._currentValueZ = float.Parse(this.ValueDraggerZ.Value);
  }

  private void OnValueChangedX(float delta)
  {
    this.ValueDraggerX.Value = (this._currentValueX + delta / 51f).ToString("0.00");
  }

  private void OnValueChangedY(float delta)
  {
    this.ValueDraggerY.Value = (this._currentValueY + delta / 51f).ToString("0.00");
  }

  private void OnValueChangedZ(float delta)
  {
    this.ValueDraggerZ.Value = (this._currentValueZ + delta / 51f).ToString("0.00");
  }
}
