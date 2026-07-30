// Decompiled with JetBrains decompiler
// Type: Tutorial.ByFile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

public class ByFile : MonoBehaviour
{
  private LuaEnv luaenv;

  private void Start()
  {
    this.luaenv = new LuaEnv();
    this.luaenv.DoString("require 'byfile'");
  }

  private void Update()
  {
    if (this.luaenv == null)
      return;
    this.luaenv.Tick();
  }

  private void OnDestroy() => this.luaenv.Dispose();
}
