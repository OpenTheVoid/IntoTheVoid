// Decompiled with JetBrains decompiler
// Type: XLua.TemplateEngine.LuaTemplate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using XLuaBase;

#nullable disable
namespace XLua.TemplateEngine;

public class LuaTemplate
{
  private static lua_CSFunction templateCompileFunction = new lua_CSFunction(LuaTemplate.Compile);
  private static lua_CSFunction templateExecuteFunction = new lua_CSFunction(LuaTemplate.Execute);

  public static string ComposeCode(List<Chunk> chunks)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append("local __text_gen = {}\r\n");
    foreach (Chunk chunk in chunks)
    {
      switch (chunk.Type)
      {
        case TokenType.Code:
          stringBuilder.Append(chunk.Text + "\r\n");
          continue;
        case TokenType.Eval:
          stringBuilder.Append($"table.insert(__text_gen, tostring({chunk.Text}))\r\n");
          continue;
        case TokenType.Text:
          stringBuilder.Append($"table.insert(__text_gen, \"{chunk.Text}\")\r\n");
          continue;
        default:
          continue;
      }
    }
    stringBuilder.Append("return table.concat(__text_gen)\r\n");
    return stringBuilder.ToString();
  }

  public static LuaFunction Compile(LuaEnv luaenv, string snippet)
  {
    return luaenv.LoadString(LuaTemplate.ComposeCode(Parser.Parse(snippet)), "luatemplate");
  }

  public static string Execute(LuaFunction compiledTemplate, LuaTable parameters)
  {
    compiledTemplate.SetEnv(parameters);
    return compiledTemplate.Call()[0].ToString();
  }

  public static string Execute(LuaFunction compiledTemplate)
  {
    return compiledTemplate.Call()[0].ToString();
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int Compile(IntPtr L)
  {
    string snippet = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    string buff;
    try
    {
      buff = LuaTemplate.ComposeCode(Parser.Parse(snippet));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, $"template compile error:{ex.Message}\r\n");
    }
    return XLua.LuaDLL.Lua.luaL_loadbuffer(L, buff, "luatemplate") != 0 ? XLua.LuaDLL.Lua.lua_error(L) : 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int Execute(IntPtr L)
  {
    if (!XLua.LuaDLL.Lua.lua_isfunction(L, 1))
      return XLua.LuaDLL.Lua.luaL_error(L, "invalid compiled template, function needed!\r\n");
    if (XLua.LuaDLL.Lua.lua_istable(L, 2))
      XLua.LuaDLL.Lua.lua_setfenv(L, 1);
    XLua.LuaDLL.Lua.lua_pcall(L, 0, 1, 0);
    return 1;
  }

  public static void OpenLib(IntPtr L)
  {
    XLua.LuaDLL.Lua.lua_newtable(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "compile");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, LuaTemplate.templateCompileFunction);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "execute");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, LuaTemplate.templateExecuteFunction);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    if (XLua.LuaDLL.Lua.xlua_setglobal(L, "template") != 0)
      throw new Exception("call xlua_setglobal fail!");
  }
}
