// Decompiled with JetBrains decompiler
// Type: Tutorial.CSCallLua
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;

#nullable disable
namespace Tutorial;

public class CSCallLua : MonoBehaviour
{
  private LuaEnv luaenv;
  private string script = "\r\n        a = 1\r\n        b = 'hello world'\r\n        c = true\r\n\r\n        d = {\r\n           f1 = 12, f2 = 34, \r\n           1, 2, 3,\r\n           add = function(self, a, b) \r\n              print('d.add called')\r\n              return a + b \r\n           end\r\n        }\r\n\r\n        function e()\r\n            print('i am e')\r\n        end\r\n\r\n        function f(a, b)\r\n            print('a', a, 'b', b)\r\n            return 1, {f1 = 1024}\r\n        end\r\n        \r\n        function ret_e()\r\n            print('ret_e called')\r\n            return e\r\n        end\r\n    ";

  private void Start()
  {
    this.luaenv = new LuaEnv();
    this.luaenv.DoString(this.script);
    Debug.Log((object) ("_G.a = " + this.luaenv.Global.Get<int>("a").ToString()));
    Debug.Log((object) ("_G.b = " + this.luaenv.Global.Get<string>("b")));
    Debug.Log((object) ("_G.c = " + this.luaenv.Global.Get<bool>("c").ToString()));
    CSCallLua.DClass dclass = this.luaenv.Global.Get<CSCallLua.DClass>("d");
    Debug.Log((object) $"_G.d = {{f1={dclass.f1.ToString()}, f2={dclass.f2.ToString()}}}");
    Dictionary<string, double> dictionary = this.luaenv.Global.Get<Dictionary<string, double>>("d");
    Debug.Log((object) $"_G.d = {{f1={dictionary["f1"].ToString()}, f2={dictionary["f2"].ToString()}}}, d.Count={dictionary.Count.ToString()}");
    Debug.Log((object) ("_G.d.len = " + this.luaenv.Global.Get<List<double>>("d").Count.ToString()));
    CSCallLua.ItfD tfD = this.luaenv.Global.Get<CSCallLua.ItfD>("d");
    tfD.f2 = 1000;
    Debug.Log((object) $"_G.d = {{f1={tfD.f1.ToString()}, f2={tfD.f2.ToString()}}}");
    Debug.Log((object) ("_G.d:add(1, 2)=" + tfD.add(1, 2).ToString()));
    LuaTable luaTable = this.luaenv.Global.Get<LuaTable>("d");
    Debug.Log((object) $"_G.d = {{f1={luaTable.Get<int>("f1").ToString()}, f2={luaTable.Get<int>("f2").ToString()}}}");
    this.luaenv.Global.Get<Action>("e")();
    CSCallLua.DClass c;
    int num = this.luaenv.Global.Get<CSCallLua.FDelegate>("f")(100, "John", out c);
    Debug.Log((object) $"ret.d = {{f1={c.f1.ToString()}, f2={c.f2.ToString()}}}, ret={num.ToString()}");
    this.luaenv.Global.Get<CSCallLua.GetE>("ret_e")()();
    this.luaenv.Global.Get<LuaFunction>("e").Call();
  }

  private void Update()
  {
    if (this.luaenv == null)
      return;
    this.luaenv.Tick();
  }

  private void OnDestroy() => this.luaenv.Dispose();

  public class DClass
  {
    public int f1;
    public int f2;
  }

  [CSharpCallLua]
  public interface ItfD
  {
    int f1 { get; set; }

    int f2 { get; set; }

    int add(int a, int b);
  }

  [CSharpCallLua]
  public delegate int FDelegate(int a, string b, out CSCallLua.DClass c);

  [CSharpCallLua]
  public delegate Action GetE();
}
