// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MessageArgs
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[Serializable]
public struct MessageArgs
{
  public object sender;
  public object target;
  public string message;
  public string parameter;
  public object[] values;

  public bool hasTarget => this.target != null && !string.IsNullOrEmpty(this.targetString);

  public bool isTargetString
  {
    get
    {
      System.Type type = this.target != null ? this.target.GetType() : (System.Type) null;
      if (this.target == null)
        return false;
      return type == typeof (string) || type == typeof (StringField);
    }
  }

  public string targetString
  {
    get
    {
      if (this.target == null)
        return string.Empty;
      System.Type type = this.target.GetType();
      if (type == typeof (string))
        return (string) this.target;
      return !(type == typeof (StringField)) ? string.Empty : StringField.GetStringValue((StringField) this.target);
    }
  }

  public MessageArgs(
    object sender,
    object target,
    string message,
    string parameter,
    object[] values = null)
  {
    this.sender = sender;
    this.target = target;
    this.message = message;
    this.parameter = parameter;
    this.values = values;
  }

  public MessageArgs(object sender, string message, string parameter, object[] values = null)
  {
    this.sender = sender;
    this.target = (object) null;
    this.message = message;
    this.parameter = parameter;
    this.values = values;
  }

  public bool Matches(string message, string parameter)
  {
    if (!string.Equals(message, this.message))
      return false;
    return string.IsNullOrEmpty(parameter) || string.Equals(parameter, this.parameter);
  }

  public bool Matches(StringField message, StringField parameter)
  {
    if (!string.Equals(message.value, this.message))
      return false;
    return StringField.IsNullOrEmpty(parameter) || string.Equals(parameter.value, this.parameter);
  }

  public bool Matches(StringField message, string parameter)
  {
    if (!string.Equals(message.value, this.message))
      return false;
    return string.IsNullOrEmpty(parameter) || string.Equals(parameter, this.parameter);
  }

  public bool Matches(string message, StringField parameter)
  {
    if (!string.Equals(message, this.message))
      return false;
    return StringField.IsNullOrEmpty(parameter) || string.Equals(parameter.value, this.parameter);
  }

  public bool IsRequiredSender(string requiredSender)
  {
    return string.IsNullOrEmpty(requiredSender) || string.Equals(requiredSender, this.GetSenderString());
  }

  public bool IsRequiredTarget(string requiredTarget)
  {
    return string.IsNullOrEmpty(requiredTarget) || string.Equals(requiredTarget, this.GetTargetString());
  }

  public string GetSenderString() => this.GetObjectString(this.sender);

  public string GetTargetString() => this.GetObjectString(this.target);

  private string GetObjectString(object obj)
  {
    if (obj == null)
      return string.Empty;
    System.Type type = obj.GetType();
    if (type == typeof (string))
      return (string) obj;
    if (type == typeof (StringField))
      return StringField.GetStringValue((StringField) obj);
    if (type == typeof (GameObject))
      return (obj as GameObject).name;
    return type == typeof (Component) ? (obj as Component).name : obj.ToString();
  }

  public object firstValue
  {
    get => this.values == null || this.values.Length == 0 ? (object) null : this.values[0];
  }

  public int intValue
  {
    get
    {
      try
      {
        return (int) this.firstValue;
      }
      catch (Exception ex)
      {
        return 0;
      }
    }
  }
}
