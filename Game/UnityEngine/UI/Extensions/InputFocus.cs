// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.InputFocus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (InputField))]
[AddComponentMenu("UI/Extensions/InputFocus")]
public class InputFocus : MonoBehaviour
{
  protected InputField _inputField;
  public bool _ignoreNextActivation;

  private void Start() => this._inputField = this.GetComponent<InputField>();

  private void Update()
  {
    if (!UIExtensionsInputManager.GetKeyUp(KeyCode.Return) || this._inputField.isFocused)
      return;
    if (this._ignoreNextActivation)
    {
      this._ignoreNextActivation = false;
    }
    else
    {
      this._inputField.Select();
      this._inputField.ActivateInputField();
    }
  }

  public void buttonPressed()
  {
    int num = this._inputField.text == "" ? 1 : 0;
    this._inputField.text = "";
    if (num != 0)
      return;
    this._inputField.Select();
    this._inputField.ActivateInputField();
  }

  public void OnEndEdit(string textString)
  {
    if (!UIExtensionsInputManager.GetKeyDown(KeyCode.Return))
      return;
    int num = this._inputField.text == "" ? 1 : 0;
    this._inputField.text = "";
    if (num == 0)
      return;
    this._ignoreNextActivation = true;
  }
}
