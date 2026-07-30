// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineSpriteWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineSpriteWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Sprite);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 16 /*0x10*/, 0);
    Utils.RegisterFunc(L, -3, "GetPhysicsShapeCount", new lua_CSFunction(UnityEngineSpriteWrap._m_GetPhysicsShapeCount));
    Utils.RegisterFunc(L, -3, "GetPhysicsShapePointCount", new lua_CSFunction(UnityEngineSpriteWrap._m_GetPhysicsShapePointCount));
    Utils.RegisterFunc(L, -3, "GetPhysicsShape", new lua_CSFunction(UnityEngineSpriteWrap._m_GetPhysicsShape));
    Utils.RegisterFunc(L, -3, "OverridePhysicsShape", new lua_CSFunction(UnityEngineSpriteWrap._m_OverridePhysicsShape));
    Utils.RegisterFunc(L, -3, "OverrideGeometry", new lua_CSFunction(UnityEngineSpriteWrap._m_OverrideGeometry));
    Utils.RegisterFunc(L, -2, "bounds", new lua_CSFunction(UnityEngineSpriteWrap._g_get_bounds));
    Utils.RegisterFunc(L, -2, "rect", new lua_CSFunction(UnityEngineSpriteWrap._g_get_rect));
    Utils.RegisterFunc(L, -2, "border", new lua_CSFunction(UnityEngineSpriteWrap._g_get_border));
    Utils.RegisterFunc(L, -2, "texture", new lua_CSFunction(UnityEngineSpriteWrap._g_get_texture));
    Utils.RegisterFunc(L, -2, "pixelsPerUnit", new lua_CSFunction(UnityEngineSpriteWrap._g_get_pixelsPerUnit));
    Utils.RegisterFunc(L, -2, "spriteAtlasTextureScale", new lua_CSFunction(UnityEngineSpriteWrap._g_get_spriteAtlasTextureScale));
    Utils.RegisterFunc(L, -2, "associatedAlphaSplitTexture", new lua_CSFunction(UnityEngineSpriteWrap._g_get_associatedAlphaSplitTexture));
    Utils.RegisterFunc(L, -2, "pivot", new lua_CSFunction(UnityEngineSpriteWrap._g_get_pivot));
    Utils.RegisterFunc(L, -2, "packed", new lua_CSFunction(UnityEngineSpriteWrap._g_get_packed));
    Utils.RegisterFunc(L, -2, "packingMode", new lua_CSFunction(UnityEngineSpriteWrap._g_get_packingMode));
    Utils.RegisterFunc(L, -2, "packingRotation", new lua_CSFunction(UnityEngineSpriteWrap._g_get_packingRotation));
    Utils.RegisterFunc(L, -2, "textureRect", new lua_CSFunction(UnityEngineSpriteWrap._g_get_textureRect));
    Utils.RegisterFunc(L, -2, "textureRectOffset", new lua_CSFunction(UnityEngineSpriteWrap._g_get_textureRectOffset));
    Utils.RegisterFunc(L, -2, "vertices", new lua_CSFunction(UnityEngineSpriteWrap._g_get_vertices));
    Utils.RegisterFunc(L, -2, "triangles", new lua_CSFunction(UnityEngineSpriteWrap._g_get_triangles));
    Utils.RegisterFunc(L, -2, "uv", new lua_CSFunction(UnityEngineSpriteWrap._g_get_uv));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineSpriteWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "Create", new lua_CSFunction(UnityEngineSpriteWrap._m_Create_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.Sprite does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPhysicsShapeCount(IntPtr L)
  {
    try
    {
      int physicsShapeCount = ((Sprite) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPhysicsShapeCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, physicsShapeCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPhysicsShapePointCount(IntPtr L)
  {
    try
    {
      int physicsShapePointCount = ((Sprite) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPhysicsShapePointCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, physicsShapePointCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPhysicsShape(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int physicsShape = ((Sprite) objectTranslator.FastGetCSObj(L, 1)).GetPhysicsShape(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (List<Vector2>) objectTranslator.GetObject(L, 3, typeof (List<Vector2>)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, physicsShape);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OverridePhysicsShape(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Sprite) objectTranslator.FastGetCSObj(L, 1)).OverridePhysicsShape((IList<Vector2[]>) objectTranslator.GetObject(L, 2, typeof (IList<Vector2[]>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OverrideGeometry(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Sprite) objectTranslator.FastGetCSObj(L, 1)).OverrideGeometry((Vector2[]) objectTranslator.GetObject(L, 2, typeof (Vector2[])), (ushort[]) objectTranslator.GetObject(L, 3, typeof (ushort[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Create_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
        Rect v;
        objectTranslator.Get<Rect>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        Rect rect = v;
        Vector2 pivot = val;
        Sprite o = Sprite.Create(texture, rect, pivot);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
        Rect v;
        objectTranslator.Get<Rect>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Rect rect = v;
        Vector2 pivot = val;
        double pixelsPerUnit = (double) num2;
        Sprite o = Sprite.Create(texture, rect, pivot, (float) pixelsPerUnit);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
        Rect v;
        objectTranslator.Get<Rect>(L, 2, out v);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        uint num4 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        Rect rect = v;
        Vector2 pivot = val;
        double pixelsPerUnit = (double) num3;
        int extrude = (int) num4;
        Sprite o = Sprite.Create(texture, rect, pivot, (float) pixelsPerUnit, (uint) extrude);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<SpriteMeshType>(L, 6))
      {
        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
        Rect v1;
        objectTranslator.Get<Rect>(L, 2, out v1);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        uint num6 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        SpriteMeshType v2;
        objectTranslator.Get<SpriteMeshType>(L, 6, out v2);
        Rect rect = v1;
        Vector2 pivot = val;
        double pixelsPerUnit = (double) num5;
        int extrude = (int) num6;
        int meshType = (int) v2;
        Sprite o = Sprite.Create(texture, rect, pivot, (float) pixelsPerUnit, (uint) extrude, (SpriteMeshType) meshType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && objectTranslator.Assignable<SpriteMeshType>(L, 6) && objectTranslator.Assignable<Vector4>(L, 7))
      {
        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
        Rect v3;
        objectTranslator.Get<Rect>(L, 2, out v3);
        Vector2 val1;
        objectTranslator.Get(L, 3, out val1);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        uint num8 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
        SpriteMeshType v4;
        objectTranslator.Get<SpriteMeshType>(L, 6, out v4);
        Vector4 val2;
        objectTranslator.Get(L, 7, out val2);
        Rect rect = v3;
        Vector2 pivot = val1;
        double pixelsPerUnit = (double) num7;
        int extrude = (int) num8;
        int meshType = (int) v4;
        Vector4 border = val2;
        Sprite o = Sprite.Create(texture, rect, pivot, (float) pixelsPerUnit, (uint) extrude, (SpriteMeshType) meshType, border);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 8)
      {
        if (objectTranslator.Assignable<Texture2D>(L, 1))
        {
          if (objectTranslator.Assignable<Rect>(L, 2))
          {
            if (objectTranslator.Assignable<Vector2>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (objectTranslator.Assignable<SpriteMeshType>(L, 6))
                  {
                    if (objectTranslator.Assignable<Vector4>(L, 7))
                    {
                      if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
                      {
                        Texture2D texture = (Texture2D) objectTranslator.GetObject(L, 1, typeof (Texture2D));
                        Rect v5;
                        objectTranslator.Get<Rect>(L, 2, out v5);
                        Vector2 val3;
                        objectTranslator.Get(L, 3, out val3);
                        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                        uint num10 = XLua.LuaDLL.Lua.xlua_touint(L, 5);
                        SpriteMeshType v6;
                        objectTranslator.Get<SpriteMeshType>(L, 6, out v6);
                        Vector4 val4;
                        objectTranslator.Get(L, 7, out val4);
                        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
                        Rect rect = v5;
                        Vector2 pivot = val3;
                        double pixelsPerUnit = (double) num9;
                        int extrude = (int) num10;
                        int meshType = (int) v6;
                        Vector4 border = val4;
                        int num11 = flag ? 1 : 0;
                        Sprite o = Sprite.Create(texture, rect, pivot, (float) pixelsPerUnit, (uint) extrude, (SpriteMeshType) meshType, border, num11 != 0);
                        objectTranslator.Push(L, (object) o);
                        return 1;
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Sprite.Create!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.bounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_border(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.border);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_texture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.texture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelsPerUnit(IntPtr L)
  {
    try
    {
      Sprite csObj = (Sprite) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pixelsPerUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_spriteAtlasTextureScale(IntPtr L)
  {
    try
    {
      Sprite csObj = (Sprite) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.spriteAtlasTextureScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_associatedAlphaSplitTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.associatedAlphaSplitTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pivot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.pivot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_packed(IntPtr L)
  {
    try
    {
      Sprite csObj = (Sprite) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.packed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_packingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.packingMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_packingRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.packingRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textureRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textureRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textureRectOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.textureRectOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_vertices(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.vertices);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_triangles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.triangles);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uv(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sprite csObj = (Sprite) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.uv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
