// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.BaseVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal abstract class BaseVisualParam : MonoBehaviour
{
  public Text ParamNameText;

  public virtual void Init(string paramName, object defaultValue) => this.SetParamName(paramName);

  public abstract object GetResult();

  protected void SetParamName(string name) => this.ParamNameText.text = name;

  public virtual void OnClear()
  {
  }
}
