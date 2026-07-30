// Decompiled with JetBrains decompiler
// Type: Tutorial.CustomLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Text;
using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

public class CustomLoader : MonoBehaviour
{
  private LuaEnv luaenv;

  private void Start()
  {
    this.luaenv = new LuaEnv();
    this.luaenv.AddLoader((LuaEnv.CustomLoader) ((ref string filename) => filename == "InMemory" ? Encoding.UTF8.GetBytes("return {ccc = 9999}") : (byte[]) null));
    this.luaenv.DoString("print('InMemory.ccc=', require('InMemory').ccc)");
  }

  private void Update()
  {
    if (this.luaenv == null)
      return;
    this.luaenv.Tick();
  }

  private void OnDestroy() => this.luaenv.Dispose();
}
