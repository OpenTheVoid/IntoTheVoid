// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.InputFieldEnterSubmit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (InputField))]
[AddComponentMenu("UI/Extensions/Input Field Submit")]
public class InputFieldEnterSubmit : MonoBehaviour
{
  public InputFieldEnterSubmit.EnterSubmitEvent EnterSubmit;
  public bool defocusInput = true;
  private InputField _input;

  private void Awake()
  {
    this._input = this.GetComponent<InputField>();
    this._input.onEndEdit.AddListener(new UnityAction<string>(this.OnEndEdit));
  }

  public void OnEndEdit(string txt)
  {
    if (!UIExtensionsInputManager.GetKeyDown(KeyCode.Return) && !UIExtensionsInputManager.GetKeyDown(KeyCode.KeypadEnter))
      return;
    this.EnterSubmit.Invoke(txt);
    if (!this.defocusInput)
      return;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
  }

  [Serializable]
  public class EnterSubmitEvent : UnityEvent<string>
  {
  }
}
