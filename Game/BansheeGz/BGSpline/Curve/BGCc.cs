// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

[RequireComponent(typeof (BGCurve))]
public abstract class BGCc : MonoBehaviour
{
  private BGCurve curve;
  [SerializeField]
  private BGCc parent;
  [SerializeField]
  private string ccName;
  private int transactionLevel;
  private BGCc.CcDescriptor descriptor;

  public event EventHandler ChangedParams;

  public virtual string Info => (string) null;

  public virtual string Warning => (string) null;

  public virtual string Error => (string) null;

  public virtual bool SupportHandles => false;

  public virtual bool SupportHandlesSettings => false;

  public virtual bool HideHandlesInInspector => false;

  public BGCurve Curve
  {
    get
    {
      if ((UnityEngine.Object) this.curve == (UnityEngine.Object) null)
        this.curve = this.GetComponent<BGCurve>();
      return this.curve;
    }
  }

  public void SetParent(BGCc parent) => this.parent = parent;

  public T GetParent<T>() where T : BGCc => (T) this.GetParent(typeof (T));

  public BGCc GetParent(System.Type type)
  {
    if ((UnityEngine.Object) this.parent != (UnityEngine.Object) null)
      return this.parent;
    this.parent = (BGCc) this.GetComponent(type);
    return this.parent;
  }

  public string CcName
  {
    get => !string.IsNullOrEmpty(this.ccName) ? this.ccName : this.GetInstanceID().ToString() ?? "";
    set => this.ParamChanged<string>(ref this.ccName, value);
  }

  public BGCc.CcDescriptor Descriptor
  {
    get
    {
      if (this.descriptor == null)
        this.descriptor = BGCc.GetDescriptor(this.GetType());
      return this.descriptor;
    }
  }

  public virtual string HelpURL => BGCc.GetHelpUrl(this.GetType())?.URL;

  public virtual void Start()
  {
  }

  public virtual void OnDestroy()
  {
  }

  protected bool ParamChanged<T>(ref T oldValue, T newValue)
  {
    bool flag1 = (object) oldValue == null;
    bool flag2 = (object) newValue == null;
    if (flag1 & flag2 || flag1 == flag2 && oldValue.Equals((object) newValue))
      return false;
    oldValue = newValue;
    this.FireChangedParams();
    return true;
  }

  public bool HasError() => !string.IsNullOrEmpty(this.Error);

  public bool HasWarning() => !string.IsNullOrEmpty(this.Warning);

  protected string ChoseMessage(string baseError, Func<string> childError)
  {
    return string.IsNullOrEmpty(baseError) ? childError() : baseError;
  }

  public void FireChangedParams()
  {
    if (this.ChangedParams == null || this.transactionLevel != 0)
      return;
    this.ChangedParams((object) this, (EventArgs) null);
  }

  public virtual void AddedInEditor()
  {
  }

  public System.Type GetParentClass() => BGCc.GetParentClass(this.GetType());

  public static System.Type GetParentClass(System.Type ccType)
  {
    object[] customAttributes = BGReflectionAdapter.GetCustomAttributes(ccType, typeof (RequireComponent), true);
    if (customAttributes.Length == 0)
      return (System.Type) null;
    List<System.Type> result = new List<System.Type>();
    foreach (RequireComponent requireComponent in customAttributes)
    {
      BGCc.CheckRequired(requireComponent.m_Type0, result);
      BGCc.CheckRequired(requireComponent.m_Type1, result);
      BGCc.CheckRequired(requireComponent.m_Type2, result);
    }
    if (result.Count == 0)
      return (System.Type) null;
    return result.Count <= 1 ? result[0] : throw new BGCc.CcException(ccType?.ToString() + " has more than one parent (extended from BGCc class), calculated by RequireComponent attribute");
  }

  private static void CheckRequired(System.Type type, List<System.Type> result)
  {
    if (type == (System.Type) null || BGReflectionAdapter.IsAbstract(type) || !BGReflectionAdapter.IsClass(type) || !BGReflectionAdapter.IsSubclassOf(type, typeof (BGCc)))
      return;
    result.Add(type);
  }

  public static bool IsSingle(System.Type ccType)
  {
    return BGReflectionAdapter.GetCustomAttributes(ccType, typeof (DisallowMultipleComponent), true).Length != 0;
  }

  public void Transaction(Action action)
  {
    ++this.transactionLevel;
    try
    {
      action();
    }
    finally
    {
      --this.transactionLevel;
      if (this.transactionLevel == 0 && this.ChangedParams != null)
        this.ChangedParams((object) this, (EventArgs) null);
    }
  }

  public static BGCc.CcDescriptor GetDescriptor(System.Type type)
  {
    object[] customAttributes = BGReflectionAdapter.GetCustomAttributes(type, typeof (BGCc.CcDescriptor), false);
    return customAttributes.Length != 0 ? (BGCc.CcDescriptor) customAttributes[0] : (BGCc.CcDescriptor) null;
  }

  private static HelpURLAttribute GetHelpUrl(System.Type type)
  {
    object[] customAttributes = BGReflectionAdapter.GetCustomAttributes(type, typeof (HelpURLAttribute), false);
    return customAttributes.Length != 0 ? (HelpURLAttribute) customAttributes[0] : (HelpURLAttribute) null;
  }

  [ContextMenu("Reset", true)]
  [ContextMenu("Copy Component", true)]
  [ContextMenu("Paste Component Values", true)]
  [ContextMenu("Remove Component", true)]
  private bool ContextMenuItems() => false;

  [ContextMenu("Reset")]
  [ContextMenu("Copy Component")]
  [ContextMenu("Paste Component Values")]
  [ContextMenu("Remove Component")]
  private void ContextMenuValidate()
  {
    BGCc.ShowError("BGCurve components do not support this function");
  }

  [ContextMenu("BGCurve: Why menu items are disabled?")]
  private void WhyDisabled()
  {
    BGCc.ShowError("BGCurve components do not support Resetting, Copy/Pasting and Removing components from standard Unity menu. Use colored tree view to remove components");
  }

  private static void ShowError(string message) => Debug.Log((object) message);

  [AttributeUsage(AttributeTargets.Class)]
  public class CcDescriptor : Attribute
  {
    public string Name { get; set; }

    public string Description { get; set; }

    public string Image { get; set; }

    public string Icon { get; set; }
  }

  [AttributeUsage(AttributeTargets.Class)]
  public class CcExcludeFromMenu : Attribute
  {
  }

  public class CcException(string message) : Exception(message)
  {
  }
}
