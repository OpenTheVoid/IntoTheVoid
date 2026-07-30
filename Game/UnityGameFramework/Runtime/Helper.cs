// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.Helper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public static class Helper
{
  public static T CreateHelper<T>(string helperTypeName, T customHelper) where T : MonoBehaviour
  {
    return Helper.CreateHelper<T>(helperTypeName, customHelper, 0);
  }

  public static T CreateHelper<T>(string helperTypeName, T customHelper, int index) where T : MonoBehaviour
  {
    T obj = default (T);
    T helper;
    if (!string.IsNullOrEmpty(helperTypeName))
    {
      System.Type type = Utility.Assembly.GetType(helperTypeName);
      if (type == (System.Type) null)
        return default (T);
      if (!typeof (T).IsAssignableFrom(type))
        return default (T);
      helper = (T) new GameObject().AddComponent(type);
    }
    else
    {
      if ((UnityEngine.Object) customHelper == (UnityEngine.Object) null)
        return default (T);
      helper = !customHelper.gameObject.InScene() ? UnityEngine.Object.Instantiate<T>(customHelper) : (index > 0 ? UnityEngine.Object.Instantiate<T>(customHelper) : customHelper);
    }
    return helper;
  }
}
