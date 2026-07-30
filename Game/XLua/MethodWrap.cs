// Decompiled with JetBrains decompiler
// Type: XLua.MethodWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class MethodWrap
{
  private string methodName;
  private List<OverloadMethodWrap> overloads = new List<OverloadMethodWrap>();
  private bool forceCheck;

  public MethodWrap(string methodName, List<OverloadMethodWrap> overloads, bool forceCheck)
  {
    this.methodName = methodName;
    this.overloads = overloads;
    this.forceCheck = forceCheck;
  }

  public int Call(IntPtr L)
  {
    try
    {
      if (this.overloads.Count == 1 && !this.overloads[0].HasDefalutValue && !this.forceCheck)
        return this.overloads[0].Call(L);
      for (int index = 0; index < this.overloads.Count; ++index)
      {
        OverloadMethodWrap overload = this.overloads[index];
        if (overload.Check(L))
          return overload.Call(L);
      }
      return Lua.luaL_error(L, "invalid arguments to " + this.methodName);
    }
    catch (TargetInvocationException ex)
    {
      return Lua.luaL_error(L, $"c# exception:{ex.InnerException.Message},stack:{ex.InnerException.StackTrace}");
    }
    catch (Exception ex)
    {
      return Lua.luaL_error(L, $"c# exception:{ex.Message},stack:{ex.StackTrace}");
    }
  }
}
