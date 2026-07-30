// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.VisualParamFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal static class VisualParamFactory
{
  public static BaseVisualParam CreateVisualParam(ParamsModalView paramsView, System.Type type)
  {
    RectTransform paramsContentHolder = paramsView.ParamsContentHolder;
    BaseVisualParam visualParam = (BaseVisualParam) null;
    if (type == typeof (string))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.StringParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (int))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.IntParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (bool))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.BoolParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (float))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.FloatParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (double))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.DoubleParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (Vector2))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.Vector2ParamPrefab).GetComponent<BaseVisualParam>();
    else if (type == typeof (Vector3))
      visualParam = UnityEngine.Object.Instantiate<GameObject>(paramsView.Vector3ParamPrefab).GetComponent<BaseVisualParam>();
    else if (type.IsEnum)
    {
      EnumVisualParam component = UnityEngine.Object.Instantiate<GameObject>(paramsView.EnumParamPrefab).GetComponent<EnumVisualParam>();
      component.SetEnumOptions(type);
      visualParam = (BaseVisualParam) component;
    }
    else if (type.IsArray)
    {
      ArrayVisualParam component = UnityEngine.Object.Instantiate<GameObject>(paramsView.ArrayParamPrefab).GetComponent<ArrayVisualParam>();
      component.SetArray(type, paramsView);
      visualParam = (BaseVisualParam) component;
    }
    if ((UnityEngine.Object) visualParam != (UnityEngine.Object) null)
    {
      RectTransform component = visualParam.gameObject.GetComponent<RectTransform>();
      component.SetParent((Transform) paramsContentHolder);
      component.localScale = Vector3.one;
    }
    return visualParam;
  }
}
