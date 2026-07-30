// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.JahroInputField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

[RequireComponent(typeof (InputField))]
internal class JahroInputField : MonoBehaviour
{
  public Action<string> onSubmit;
  private InputField inputField;

  private void Awake()
  {
    this.inputField = this.GetComponent<InputField>();
    this.inputField.lineType = InputField.LineType.MultiLineNewline;
  }

  private void OnEnable()
  {
    this.inputField.onValidateInput += new InputField.OnValidateInput(this.CheckForEnter);
  }

  private void OnDisable()
  {
    this.inputField.onValidateInput -= new InputField.OnValidateInput(this.CheckForEnter);
  }

  private char CheckForEnter(string text, int charIndex, char addedChar)
  {
    if (addedChar != '\n' || this.onSubmit == null)
      return addedChar;
    this.onSubmit(text);
    return char.MinValue;
  }
}
