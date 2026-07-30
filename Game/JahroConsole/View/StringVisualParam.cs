// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.StringVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class StringVisualParam : BaseVisualParam
{
  private InputField _inputField;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    this._inputField = this.GetComponentInChildren<InputField>();
    if (defaultParam == null)
      this._inputField.text = string.Empty;
    else
      this._inputField.text = (string) defaultParam;
  }

  public override object GetResult() => (object) this._inputField.text;
}
