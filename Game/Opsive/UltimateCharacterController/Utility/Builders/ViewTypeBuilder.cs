// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.Builders.ViewTypeBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Camera.ViewTypes;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility.Builders;

public static class ViewTypeBuilder
{
  private static Dictionary<Type, AddState[]> s_AddStates = new Dictionary<Type, AddState[]>();

  public static ViewType AddViewType(Camera.CameraController cameraController, Type viewType)
  {
    ViewType[] array = cameraController.ViewTypes;
    if (array == null)
      array = new ViewType[1];
    else
      Array.Resize<ViewType>(ref array, array.Length + 1);
    ViewType instance = Activator.CreateInstance(viewType) as ViewType;
    array[array.Length - 1] = instance;
    cameraController.ViewTypes = array;
    ViewTypeBuilder.SerializeViewTypes(cameraController);
    if (!(instance is Transition))
      cameraController.SetViewType(viewType, false);
    return instance;
  }

  public static void SerializeViewTypes(Camera.CameraController cameraController)
  {
    List<ViewType> viewTypeList = new List<ViewType>((IEnumerable<ViewType>) cameraController.ViewTypes);
    cameraController.ViewTypeData = Serialization.Serialize<ViewType>((IList<ViewType>) viewTypeList);
    cameraController.ViewTypes = viewTypeList.ToArray();
  }

  private static AddState[] GetAddStates(Type type)
  {
    AddState[] customAttributes;
    if (ViewTypeBuilder.s_AddStates.TryGetValue(type, out customAttributes))
      return customAttributes;
    if (type.GetCustomAttributes(typeof (AddState), true).Length != 0)
      customAttributes = type.GetCustomAttributes(typeof (AddState), true) as AddState[];
    ViewTypeBuilder.s_AddStates.Add(type, customAttributes);
    return customAttributes;
  }
}
