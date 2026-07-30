// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineSkinnedMeshRendererWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineSkinnedMeshRendererWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (SkinnedMeshRenderer);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 8, 8);
    Utils.RegisterFunc(L, -3, "GetBlendShapeWeight", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._m_GetBlendShapeWeight));
    Utils.RegisterFunc(L, -3, "SetBlendShapeWeight", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._m_SetBlendShapeWeight));
    Utils.RegisterFunc(L, -3, "BakeMesh", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._m_BakeMesh));
    Utils.RegisterFunc(L, -3, "GetVertexBuffer", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._m_GetVertexBuffer));
    Utils.RegisterFunc(L, -3, "GetPreviousVertexBuffer", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._m_GetPreviousVertexBuffer));
    Utils.RegisterFunc(L, -2, "quality", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_quality));
    Utils.RegisterFunc(L, -2, "updateWhenOffscreen", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_updateWhenOffscreen));
    Utils.RegisterFunc(L, -2, "forceMatrixRecalculationPerRender", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_forceMatrixRecalculationPerRender));
    Utils.RegisterFunc(L, -2, "rootBone", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_rootBone));
    Utils.RegisterFunc(L, -2, "bones", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_bones));
    Utils.RegisterFunc(L, -2, "sharedMesh", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_sharedMesh));
    Utils.RegisterFunc(L, -2, "skinnedMotionVectors", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_skinnedMotionVectors));
    Utils.RegisterFunc(L, -2, "vertexBufferTarget", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._g_get_vertexBufferTarget));
    Utils.RegisterFunc(L, -1, "quality", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_quality));
    Utils.RegisterFunc(L, -1, "updateWhenOffscreen", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_updateWhenOffscreen));
    Utils.RegisterFunc(L, -1, "forceMatrixRecalculationPerRender", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_forceMatrixRecalculationPerRender));
    Utils.RegisterFunc(L, -1, "rootBone", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_rootBone));
    Utils.RegisterFunc(L, -1, "bones", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_bones));
    Utils.RegisterFunc(L, -1, "sharedMesh", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_sharedMesh));
    Utils.RegisterFunc(L, -1, "skinnedMotionVectors", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_skinnedMotionVectors));
    Utils.RegisterFunc(L, -1, "vertexBufferTarget", new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap._s_set_vertexBufferTarget));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineSkinnedMeshRendererWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        SkinnedMeshRenderer o = new SkinnedMeshRenderer();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SkinnedMeshRenderer constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBlendShapeWeight(IntPtr L)
  {
    try
    {
      float blendShapeWeight = ((SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBlendShapeWeight(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) blendShapeWeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBlendShapeWeight(IntPtr L)
  {
    try
    {
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int index = num1;
      double num3 = (double) num2;
      csObj.SetBlendShapeWeight(index, (float) num3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BakeMesh(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Mesh>(L, 2))
      {
        Mesh mesh = (Mesh) objectTranslator.GetObject(L, 2, typeof (Mesh));
        csObj.BakeMesh(mesh);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Mesh>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Mesh mesh = (Mesh) objectTranslator.GetObject(L, 2, typeof (Mesh));
            bool useScale = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            csObj.BakeMesh(mesh, useScale);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SkinnedMeshRenderer.BakeMesh!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetVertexBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicsBuffer vertexBuffer = ((SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1)).GetVertexBuffer();
      objectTranslator.Push(L, (object) vertexBuffer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPreviousVertexBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicsBuffer previousVertexBuffer = ((SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1)).GetPreviousVertexBuffer();
      objectTranslator.Push(L, (object) previousVertexBuffer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_quality(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.quality);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_updateWhenOffscreen(IntPtr L)
  {
    try
    {
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.updateWhenOffscreen);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forceMatrixRecalculationPerRender(IntPtr L)
  {
    try
    {
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.forceMatrixRecalculationPerRender);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rootBone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rootBone);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bones(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.bones);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sharedMesh(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sharedMesh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_skinnedMotionVectors(IntPtr L)
  {
    try
    {
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.skinnedMotionVectors);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_vertexBufferTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.vertexBufferTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_quality(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      SkinQuality v;
      objectTranslator.Get<SkinQuality>(L, 2, out v);
      csObj.quality = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_updateWhenOffscreen(IntPtr L)
  {
    try
    {
      ((SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).updateWhenOffscreen = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_forceMatrixRecalculationPerRender(IntPtr L)
  {
    try
    {
      ((SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).forceMatrixRecalculationPerRender = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rootBone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1)).rootBone = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bones(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1)).bones = (Transform[]) objectTranslator.GetObject(L, 2, typeof (Transform[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sharedMesh(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1)).sharedMesh = (Mesh) objectTranslator.GetObject(L, 2, typeof (Mesh));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_skinnedMotionVectors(IntPtr L)
  {
    try
    {
      ((SkinnedMeshRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).skinnedMotionVectors = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_vertexBufferTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkinnedMeshRenderer csObj = (SkinnedMeshRenderer) objectTranslator.FastGetCSObj(L, 1);
      GraphicsBuffer.Target v;
      objectTranslator.Get<GraphicsBuffer.Target>(L, 2, out v);
      csObj.vertexBufferTarget = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
