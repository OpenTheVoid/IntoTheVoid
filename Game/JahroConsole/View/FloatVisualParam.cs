// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.FloatVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace JahroConsole.View;

internal class FloatVisualParam : IntVisualParam
{
  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
  }

  public override object GetResult() => (object) float.Parse(this._draggerComponent.Value);

  protected override void OnApplyValue()
  {
    this._currentValue = float.Parse(this._draggerComponent.Value);
  }

  protected override void OnValueChange(float delta)
  {
    this._draggerComponent.Value = (this._currentValue + delta / 51f).ToString("0.00");
  }
}
