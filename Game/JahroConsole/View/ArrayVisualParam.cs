// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ArrayVisualParam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ArrayVisualParam : BaseVisualParam
{
  public Text ElementsLength;
  private Slider _slider;
  private string _paramName;
  private ParamsModalView _modalView;
  private System.Type _arrayType;
  private System.Type _elementType;
  private List<BaseVisualParam> _elements = new List<BaseVisualParam>();
  private object[] _defaultParam;

  public override void Init(string paramName, object defaultParam)
  {
    base.Init(paramName, defaultParam);
    this._paramName = paramName;
    this._slider = this.GetComponentInChildren<Slider>();
    this._slider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
    if (defaultParam == null)
    {
      this._slider.value = 0.0f;
    }
    else
    {
      IEnumerable enumerable = (IEnumerable) defaultParam;
      int length = 0;
      foreach (object obj in enumerable)
        ++length;
      this._defaultParam = new object[length];
      int index = 0;
      foreach (object obj in enumerable)
      {
        this._defaultParam[index] = obj;
        ++index;
      }
      this._slider.value = (float) index;
    }
    this.UpdateParamNameWithSize((int) this._slider.value);
  }

  public void SetArray(System.Type type, ParamsModalView modalView)
  {
    this._arrayType = type;
    this._modalView = modalView;
    if (type == typeof (string[]))
      this._elementType = typeof (string);
    else if (type == typeof (int[]))
      this._elementType = typeof (int);
    else if (type == typeof (float[]))
      this._elementType = typeof (float);
    else if (type == typeof (double[]))
      this._elementType = typeof (double);
    else if (type == typeof (bool[]))
      this._elementType = typeof (bool);
    else if (type == typeof (Vector3[]))
      this._elementType = typeof (Vector3);
    else if (type == typeof (Vector2[]))
    {
      this._elementType = typeof (Vector2);
    }
    else
    {
      if (!type.IsArray)
        return;
      System.Type elementType = type.GetElementType();
      if ((object) elementType == null || !elementType.IsEnum)
        return;
      this._elementType = type.GetElementType();
    }
  }

  public override object GetResult()
  {
    int count = this._elements.Count;
    if (this._arrayType == typeof (string[]))
    {
      string[] result = new string[count];
      for (int index = 0; index < count; ++index)
        result[index] = (string) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (int[]))
    {
      int[] result = new int[count];
      for (int index = 0; index < count; ++index)
        result[index] = (int) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (float[]))
    {
      float[] result = new float[count];
      for (int index = 0; index < count; ++index)
        result[index] = (float) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (bool[]))
    {
      bool[] result = new bool[count];
      for (int index = 0; index < count; ++index)
        result[index] = (bool) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (Vector3[]))
    {
      Vector3[] result = new Vector3[count];
      for (int index = 0; index < count; ++index)
        result[index] = (Vector3) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (double[]))
    {
      double[] result = new double[count];
      for (int index = 0; index < count; ++index)
        result[index] = (double) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType == typeof (Vector2[]))
    {
      Vector2[] result = new Vector2[count];
      for (int index = 0; index < count; ++index)
        result[index] = (Vector2) this._elements[index].GetResult();
      return (object) result;
    }
    if (this._arrayType.IsArray)
    {
      System.Type elementType1 = this._arrayType.GetElementType();
      if ((object) elementType1 != null && elementType1.IsEnum)
      {
        System.Type elementType2 = this._arrayType.GetElementType();
        if (elementType2 == (System.Type) null)
          return (object) null;
        Array instance = Array.CreateInstance(elementType2, count);
        for (int index = 0; index < count; ++index)
          instance.SetValue(this._elements[index].GetResult(), index);
        return (object) instance;
      }
    }
    return (object) null;
  }

  public override void OnClear()
  {
    base.OnClear();
    foreach (BaseVisualParam element in this._elements)
    {
      element.OnClear();
      UnityEngine.Object.Destroy((UnityEngine.Object) element.gameObject);
    }
    this._elements.Clear();
  }

  private void OnSliderValueChanged(float value)
  {
    int size = Mathf.RoundToInt(value);
    this.UpdateParamNameWithSize(size);
    this.UpdateElements(size);
  }

  private void UpdateElements(int size)
  {
    if (size > this._elements.Count)
    {
      for (int count = this._elements.Count; count < size; ++count)
        this._elements.Add(this.CreateElement(count));
    }
    else if (size < this._elements.Count)
    {
      for (int index = this._elements.Count - 1; index >= size; --index)
      {
        BaseVisualParam element = this._elements[index];
        element.OnClear();
        UnityEngine.Object.Destroy((UnityEngine.Object) element.gameObject);
        this._elements.RemoveAt(index);
      }
    }
    this._modalView.UpdateDynamicContentHolder();
  }

  private BaseVisualParam CreateElement(int elementIndex)
  {
    BaseVisualParam visualParam = VisualParamFactory.CreateVisualParam(this._modalView, this._elementType);
    object defaultValue = (object) null;
    if (this._defaultParam != null && this._defaultParam.Length > elementIndex)
      defaultValue = this._defaultParam[elementIndex];
    visualParam.Init("element " + elementIndex.ToString(), defaultValue);
    return visualParam;
  }

  private void UpdateParamNameWithSize(int size)
  {
    this.ElementsLength.text = ": " + size.ToString();
  }
}
