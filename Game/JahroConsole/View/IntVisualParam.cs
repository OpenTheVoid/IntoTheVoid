// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.IntVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class IntVisualParam : BaseVisualParam
{
  protected ValueDraggerComponent _draggerComponent;
  protected float _currentValue;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    this._draggerComponent = this.GetComponent<ValueDraggerComponent>();
    this._draggerComponent.OnDragValueChanged += new Action<float>(this.OnValueChange);
    this._draggerComponent.OnDragValueApply += new Action(this.OnApplyValue);
    if (defaultParam == null)
      this._draggerComponent.Value = "0";
    else
      this._draggerComponent.Value = defaultParam.ToString();
  }

  public override object GetResult() => (object) int.Parse(this._draggerComponent.Value);

  protected virtual float DragValueToNumber(float deltaDrag) => deltaDrag / 10f;

  protected virtual void OnApplyValue()
  {
    this._currentValue = (float) int.Parse(this._draggerComponent.Value);
  }

  protected virtual void OnValueChange(float delta)
  {
    this._draggerComponent.Value = Mathf.RoundToInt(this._currentValue + delta / 2f).ToString();
  }
}
