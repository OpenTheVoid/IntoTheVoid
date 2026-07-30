// Decompiled with JetBrains decompiler
// Type: Tutorial.BaseClass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

[LuaCallCSharp(GenFlag.No)]
public class BaseClass
{
  public static int BSF = 1;

  public static void BSFunc()
  {
    Debug.Log((object) ("Derived Static Func, BSF = " + BaseClass.BSF.ToString()));
  }

  public void BMFunc() => Debug.Log((object) ("Derived Member Func, BMF = " + this.BMF.ToString()));

  public int BMF { get; set; }
}
