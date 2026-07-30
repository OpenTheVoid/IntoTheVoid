// Decompiled with JetBrains decompiler
// Type: Tutorial.DerivedClassExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

[LuaCallCSharp(GenFlag.No)]
public static class DerivedClassExtensions
{
  public static int GetSomeData(this DerivedClass obj)
  {
    Debug.Log((object) ("GetSomeData ret = " + obj.DMF.ToString()));
    return obj.DMF;
  }

  public static int GetSomeBaseData(this BaseClass obj)
  {
    Debug.Log((object) ("GetSomeBaseData ret = " + obj.BMF.ToString()));
    return obj.BMF;
  }

  public static void GenericMethodOfString(this DerivedClass obj) => obj.GenericMethod<string>();
}
