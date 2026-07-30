// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.Preset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class Preset : ScriptableObject
{
  protected Preset.BaseDelegate[] m_Delegates;

  public bool IsInitialized => this.m_Delegates != null;

  public Preset.BaseDelegate[] Delegates => this.m_Delegates;

  public static Preset CreatePreset()
  {
    Preset instance = ScriptableObject.CreateInstance<Preset>();
    instance.hideFlags = HideFlags.HideAndDontSave;
    return instance;
  }

  public void Initialize(object obj) => this.Initialize(obj, (MemberVisibility) 1);

  public virtual void Initialize(object obj, MemberVisibility visibility)
  {
    PropertyInfo[] serializedProperties = Serialization.GetSerializedProperties(obj.GetType(), visibility);
    int newSize = 0;
    this.m_Delegates = new Preset.BaseDelegate[serializedProperties.Length];
    for (int index = 0; index < serializedProperties.Length; ++index)
    {
      if (!(Serialization.GetValidGetMethod(serializedProperties[index], visibility) == (MethodInfo) null))
      {
        System.Type type = typeof (Preset.GenericDelegate<>).MakeGenericType(serializedProperties[index].PropertyType);
        this.m_Delegates[newSize] = Activator.CreateInstance(type) as Preset.BaseDelegate;
        if (this.m_Delegates[newSize] != null)
          this.m_Delegates[newSize].Initialize(obj, serializedProperties[index], visibility);
        else
          Debug.LogWarning((object) ("Warning: Unable to create preset of type " + serializedProperties[index].PropertyType?.ToString()));
        ++newSize;
      }
    }
    if (this.m_Delegates.Length == newSize)
      return;
    Array.Resize<Preset.BaseDelegate>(ref this.m_Delegates, newSize);
  }

  public virtual void UpdateValue()
  {
    for (int index = 0; index < this.m_Delegates.Length; ++index)
      this.m_Delegates[index].UpdateValue();
  }

  public void ApplyValues()
  {
    for (int index = 0; index < this.m_Delegates.Length; ++index)
      this.m_Delegates[index].ApplyValue();
  }

  public virtual void ApplyValues(Preset.BaseDelegate[] delegates)
  {
  }

  [Preserve]
  public abstract class BaseDelegate
  {
    public abstract MethodInfo SetMethod { get; }

    public abstract void Initialize(
      object obj,
      PropertyInfo property,
      Dictionary<int, int> valuePositionMap,
      Serialization data,
      MemberVisibility visibility);

    public abstract void Initialize(object obj, PropertyInfo property, MemberVisibility visibility);

    public abstract void UpdateValue();

    public abstract void ApplyValue();
  }

  [Preserve]
  public class GenericDelegate<T> : Preset.BaseDelegate
  {
    private T m_Value;
    private MethodInfo m_SetMethod;
    private Action<T> m_Setter;
    private Func<T> m_Getter;
    private bool m_IsIList;

    public override MethodInfo SetMethod => this.m_SetMethod;

    public override void Initialize(
      object obj,
      PropertyInfo property,
      Dictionary<int, int> valuePositionMap,
      Serialization data,
      MemberVisibility visibility)
    {
      this.m_SetMethod = property.GetSetMethod(visibility != (MemberVisibility)1);
      if (!(this.m_SetMethod != (MethodInfo) null))
        return;
      this.m_Setter = (Action<T>) Delegate.CreateDelegate(typeof (Action<T>), obj, this.m_SetMethod);
      bool flag = new Version(data.Version).CompareTo(new Version("3.1")) >= 0;
      object obj1 = Shared.Utility.Serializer.BytesToValue(typeof (T), property.Name, valuePositionMap, 0, data.Values, data.ValuePositions, data.UnityObjects, false, visibility, flag, (Func<System.Type, object, object>) null);
      if (obj1 != null && !obj1.Equals((object) null))
        this.m_Value = (T) obj1;
      this.m_IsIList = typeof (IList).IsAssignableFrom(typeof (T));
      if (!this.m_IsIList)
        return;
      MethodInfo getMethod = property.GetGetMethod(visibility != (MemberVisibility)1);
      if (!(getMethod != (MethodInfo) null))
        return;
      this.m_Getter = (Func<T>) Delegate.CreateDelegate(typeof (Func<T>), obj, getMethod);
    }

    public override void Initialize(object obj, PropertyInfo property, MemberVisibility visibility)
    {
      this.m_SetMethod = property.GetSetMethod(visibility != (MemberVisibility)1);
      if (this.m_SetMethod != (MethodInfo) null)
        this.m_Setter = (Action<T>) Delegate.CreateDelegate(typeof (Action<T>), obj, this.m_SetMethod);
      MethodInfo getMethod = property.GetGetMethod(visibility != (MemberVisibility)1);
      if (!(getMethod != (MethodInfo) null))
        return;
      this.m_Getter = (Func<T>) Delegate.CreateDelegate(typeof (Func<T>), obj, getMethod);
      System.Type type1 = typeof (T);
      this.m_IsIList = typeof (IList).IsAssignableFrom(type1);
      if (this.m_IsIList)
      {
        if (typeof (T).IsArray)
        {
          Array array = (object) this.m_Getter() as Array;
          this.m_Value = (T) Array.CreateInstance(type1.GetElementType(), array?.Length ?? 0);
        }
        else
        {
          System.Type type2 = type1;
          while (!type2.IsGenericType)
            type2 = type2.BaseType;
          System.Type genericArgument = type2.GetGenericArguments()[0];
          if (type1.IsGenericType)
            this.m_Value = (T) Activator.CreateInstance(typeof (List<>).MakeGenericType(genericArgument));
          else
            this.m_Value = (T) Activator.CreateInstance(type1);
        }
      }
      this.UpdateValue();
    }

    public override void UpdateValue()
    {
      if (this.m_Getter == null)
        Debug.LogError((object) "Error: Unable to retrieve an updated value - the Get method is null.");
      else if (this.m_IsIList)
        this.UpdateIList(this.m_Getter(), this.m_Value);
      else
        this.m_Value = this.m_Getter();
    }

    public override void ApplyValue()
    {
      if (this.m_IsIList)
        this.UpdateIList(this.m_Value, this.m_Getter());
      else
        this.m_Setter(this.m_Value);
    }

    private void UpdateIList(T source, T destination)
    {
      if (typeof (T).IsArray)
      {
        Array array1 = (object) source as Array;
        Array array2 = (object) destination as Array;
        if (array1 == null || array2 == null)
          return;
        if (array2 != null && array1.Length != array2.Length)
        {
          array2 = Array.CreateInstance(typeof (T).GetElementType(), array1.Length);
          this.m_Setter((T) array2);
        }
        for (int index = 0; index < array1.Length; ++index)
          array2.SetValue(array1.GetValue(index), index);
      }
      else
      {
        IList<T> objList1 = (object) source as IList<T>;
        IList<T> objList2 = (object) destination as IList<T>;
        if (objList2.Count > objList1.Count)
        {
          int num = objList2.Count - objList1.Count;
          for (int index = 0; index < num; ++index)
            objList2.RemoveAt(objList2.Count - 1);
        }
        for (int index = 0; index < objList1.Count; ++index)
        {
          if (index < objList2.Count)
            objList2[index] = objList1[index];
          else
            objList2.Add(objList1[index]);
        }
      }
    }
  }
}
