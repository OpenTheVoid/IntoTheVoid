// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedVariable`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

public abstract class SharedVariable<T> : SharedVariable
{
  private Func<T> mGetter;
  private Action<T> mSetter;
  [SerializeField]
  protected T mValue;

  public override void InitializePropertyMapping(BehaviorSource behaviorSource)
  {
    if (!BehaviorManager.IsPlaying || !(behaviorSource.Owner.GetObject() is Behavior) || string.IsNullOrEmpty(this.PropertyMapping))
      return;
    string[] strArray = this.PropertyMapping.Split('/', StringSplitOptions.None);
    GameObject gameObject = (GameObject) null;
    try
    {
      gameObject = object.Equals((object) this.PropertyMappingOwner, (object) null) ? (behaviorSource.Owner.GetObject() as Behavior).gameObject : this.PropertyMappingOwner;
    }
    catch (Exception ex)
    {
      Behavior behavior = behaviorSource.Owner.GetObject() as Behavior;
      if ((UnityEngine.Object) behavior != (UnityEngine.Object) null)
      {
        if (behavior.AsynchronousLoad)
        {
          Debug.LogError((object) "Error: Unable to retrieve GameObject. Properties cannot be mapped while using asynchronous load.");
          return;
        }
      }
    }
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"Error: Unable to find GameObject on {behaviorSource.behaviorName} for property mapping with variable {this.Name}");
    }
    else
    {
      Component component = gameObject.GetComponent(TaskUtility.GetTypeWithinAssembly(strArray[0]));
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: Unable to find component on {behaviorSource.behaviorName} for property mapping with variable {this.Name}");
      }
      else
      {
        PropertyInfo property = component.GetType().GetProperty(strArray[1]);
        if (!(property != (PropertyInfo) null))
          return;
        MethodInfo getMethod = property.GetGetMethod();
        if (getMethod != (MethodInfo) null)
          this.mGetter = (Func<T>) Delegate.CreateDelegate(typeof (Func<T>), (object) component, getMethod);
        MethodInfo setMethod = property.GetSetMethod();
        if (!(setMethod != (MethodInfo) null))
          return;
        this.mSetter = (Action<T>) Delegate.CreateDelegate(typeof (Action<T>), (object) component, setMethod);
      }
    }
  }

  public T Value
  {
    get => this.mGetter == null ? this.mValue : this.mGetter();
    set
    {
      bool flag = (object) this.mValue == null && (object) value != null || (object) this.mValue != null && !this.mValue.Equals((object) value);
      if (this.mSetter != null)
        this.mSetter(value);
      else
        this.mValue = value;
      if (!(this.NetworkSync & flag))
        return;
      this.ValueChanged();
    }
  }

  public override object GetValue() => (object) this.Value;

  public override void SetValue(object value)
  {
    if (this.mSetter != null)
      this.mSetter((T) value);
    else
      this.mValue = (T) value;
  }

  public override string ToString()
  {
    return (object) this.Value != null ? this.Value.ToString() : "(null)";
  }
}
