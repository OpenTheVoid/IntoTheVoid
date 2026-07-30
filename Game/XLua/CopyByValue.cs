// Decompiled with JetBrains decompiler
// Type: XLua.CopyByValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace XLua;

public static class CopyByValue
{
  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Vector2 val)
  {
    val = new Vector2();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "x"))
      translator.Get<float>(L, num + 1, out val.x);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "y"))
      translator.Get<float>(L, num + 1, out val.y);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Vector2 field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float2(buff, offset, field.x, field.y);
  }

  public static bool UnPack(IntPtr buff, int offset, out Vector2 field)
  {
    field = new Vector2();
    float f1 = 0.0f;
    float f2 = 0.0f;
    if (!XLua.LuaDLL.Lua.xlua_unpack_float2(buff, offset, out f1, out f2))
      return false;
    field.x = f1;
    field.y = f2;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Vector3 val)
  {
    val = new Vector3();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "x"))
      translator.Get<float>(L, num + 1, out val.x);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "y"))
      translator.Get<float>(L, num + 1, out val.y);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "z"))
      translator.Get<float>(L, num + 1, out val.z);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Vector3 field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float3(buff, offset, field.x, field.y, field.z);
  }

  public static bool UnPack(IntPtr buff, int offset, out Vector3 field)
  {
    field = new Vector3();
    float f1 = 0.0f;
    float f2 = 0.0f;
    float f3 = 0.0f;
    if (!XLua.LuaDLL.Lua.xlua_unpack_float3(buff, offset, out f1, out f2, out f3))
      return false;
    field.x = f1;
    field.y = f2;
    field.z = f3;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Vector4 val)
  {
    val = new Vector4();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "x"))
      translator.Get<float>(L, num + 1, out val.x);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "y"))
      translator.Get<float>(L, num + 1, out val.y);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "z"))
      translator.Get<float>(L, num + 1, out val.z);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "w"))
      translator.Get<float>(L, num + 1, out val.w);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Vector4 field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.x, field.y, field.z, field.w);
  }

  public static bool UnPack(IntPtr buff, int offset, out Vector4 field)
  {
    field = new Vector4();
    float f1 = 0.0f;
    float f2 = 0.0f;
    float f3 = 0.0f;
    float f4 = 0.0f;
    if (!XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out f1, out f2, out f3, out f4))
      return false;
    field.x = f1;
    field.y = f2;
    field.z = f3;
    field.w = f4;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Color val)
  {
    val = new Color();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "r"))
      translator.Get<float>(L, num + 1, out val.r);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "g"))
      translator.Get<float>(L, num + 1, out val.g);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "b"))
      translator.Get<float>(L, num + 1, out val.b);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "a"))
      translator.Get<float>(L, num + 1, out val.a);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Color field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.r, field.g, field.b, field.a);
  }

  public static bool UnPack(IntPtr buff, int offset, out Color field)
  {
    field = new Color();
    float f1 = 0.0f;
    float f2 = 0.0f;
    float f3 = 0.0f;
    float f4 = 0.0f;
    if (!XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out f1, out f2, out f3, out f4))
      return false;
    field.r = f1;
    field.g = f2;
    field.b = f3;
    field.a = f4;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Quaternion val)
  {
    val = new Quaternion();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "x"))
      translator.Get<float>(L, num + 1, out val.x);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "y"))
      translator.Get<float>(L, num + 1, out val.y);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "z"))
      translator.Get<float>(L, num + 1, out val.z);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "w"))
      translator.Get<float>(L, num + 1, out val.w);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Quaternion field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float4(buff, offset, field.x, field.y, field.z, field.w);
  }

  public static bool UnPack(IntPtr buff, int offset, out Quaternion field)
  {
    field = new Quaternion();
    float f1 = 0.0f;
    float f2 = 0.0f;
    float f3 = 0.0f;
    float f4 = 0.0f;
    if (!XLua.LuaDLL.Lua.xlua_unpack_float4(buff, offset, out f1, out f2, out f3, out f4))
      return false;
    field.x = f1;
    field.y = f2;
    field.z = f3;
    field.w = f4;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Ray val)
  {
    val = new Ray();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "origin"))
    {
      Vector3 val1 = val.origin;
      translator.Get(L, num + 1, out val1);
      val.origin = val1;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "direction"))
    {
      Vector3 val2 = val.direction;
      translator.Get(L, num + 1, out val2);
      val.direction = val2;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Ray field)
  {
    return CopyByValue.Pack(buff, offset, field.origin) && CopyByValue.Pack(buff, offset + 12, field.direction);
  }

  public static bool UnPack(IntPtr buff, int offset, out Ray field)
  {
    field = new Ray();
    Vector3 field1 = field.origin;
    if (!CopyByValue.UnPack(buff, offset, out field1))
      return false;
    field.origin = field1;
    Vector3 field2 = field.direction;
    if (!CopyByValue.UnPack(buff, offset + 12, out field2))
      return false;
    field.direction = field2;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Bounds val)
  {
    val = new Bounds();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "center"))
    {
      Vector3 val1 = val.center;
      translator.Get(L, num + 1, out val1);
      val.center = val1;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "extents"))
    {
      Vector3 val2 = val.extents;
      translator.Get(L, num + 1, out val2);
      val.extents = val2;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Bounds field)
  {
    return CopyByValue.Pack(buff, offset, field.center) && CopyByValue.Pack(buff, offset + 12, field.extents);
  }

  public static bool UnPack(IntPtr buff, int offset, out Bounds field)
  {
    field = new Bounds();
    Vector3 field1 = field.center;
    if (!CopyByValue.UnPack(buff, offset, out field1))
      return false;
    field.center = field1;
    Vector3 field2 = field.extents;
    if (!CopyByValue.UnPack(buff, offset + 12, out field2))
      return false;
    field.extents = field2;
    return true;
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out Ray2D val)
  {
    val = new Ray2D();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "origin"))
    {
      Vector2 val1 = val.origin;
      translator.Get(L, num + 1, out val1);
      val.origin = val1;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "direction"))
    {
      Vector2 val2 = val.direction;
      translator.Get(L, num + 1, out val2);
      val.direction = val2;
    }
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, Ray2D field)
  {
    return CopyByValue.Pack(buff, offset, field.origin) && CopyByValue.Pack(buff, offset + 8, field.direction);
  }

  public static bool UnPack(IntPtr buff, int offset, out Ray2D field)
  {
    field = new Ray2D();
    Vector2 field1 = field.origin;
    if (!CopyByValue.UnPack(buff, offset, out field1))
      return false;
    field.origin = field1;
    Vector2 field2 = field.direction;
    if (!CopyByValue.UnPack(buff, offset + 8, out field2))
      return false;
    field.direction = field2;
    return true;
  }

  public static void UnPack(
    ObjectTranslator translator,
    IntPtr L,
    int idx,
    out CharaAccessoryData val)
  {
    val = new CharaAccessoryData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "accessory1ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory1ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory2ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory2ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory3ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory3ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory4ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory4ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory5ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory5ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory6ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory6ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory7ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory7ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "accessory8ShtID"))
      translator.Get<int>(L, num + 1, out val.accessory8ShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "helmetShtID"))
      translator.Get<int>(L, num + 1, out val.helmetShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "tailShtID"))
      translator.Get<int>(L, num + 1, out val.tailShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "cloakShtID"))
      translator.Get<int>(L, num + 1, out val.cloakShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "circletShtID"))
      translator.Get<int>(L, num + 1, out val.circletShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "afterimageShtID"))
      translator.Get<int>(L, num + 1, out val.afterimageShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "suspensionShtID"))
      translator.Get<int>(L, num + 1, out val.suspensionShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "phantomShtID"))
      translator.Get<int>(L, num + 1, out val.phantomShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "wingShtID"))
      translator.Get<int>(L, num + 1, out val.wingShtID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, CharaAccessoryData field)
  {
    return CopyByValue.Pack(buff, offset, field.accessory1ShtID) && CopyByValue.Pack(buff, offset + 4, field.accessory2ShtID) && CopyByValue.Pack(buff, offset + 8, field.accessory3ShtID) && CopyByValue.Pack(buff, offset + 12, field.accessory4ShtID) && CopyByValue.Pack(buff, offset + 16 /*0x10*/, field.accessory5ShtID) && CopyByValue.Pack(buff, offset + 20, field.accessory6ShtID) && CopyByValue.Pack(buff, offset + 24, field.accessory7ShtID) && CopyByValue.Pack(buff, offset + 28, field.accessory8ShtID) && CopyByValue.Pack(buff, offset + 32 /*0x20*/, field.helmetShtID) && CopyByValue.Pack(buff, offset + 36, field.tailShtID) && CopyByValue.Pack(buff, offset + 40, field.cloakShtID) && CopyByValue.Pack(buff, offset + 44, field.circletShtID) && CopyByValue.Pack(buff, offset + 48 /*0x30*/, field.afterimageShtID) && CopyByValue.Pack(buff, offset + 52, field.suspensionShtID) && CopyByValue.Pack(buff, offset + 56, field.phantomShtID) && CopyByValue.Pack(buff, offset + 60, field.wingShtID);
  }

  public static bool UnPack(IntPtr buff, int offset, out CharaAccessoryData field)
  {
    field = new CharaAccessoryData();
    return CopyByValue.UnPack(buff, offset, out field.accessory1ShtID) && CopyByValue.UnPack(buff, offset + 4, out field.accessory2ShtID) && CopyByValue.UnPack(buff, offset + 8, out field.accessory3ShtID) && CopyByValue.UnPack(buff, offset + 12, out field.accessory4ShtID) && CopyByValue.UnPack(buff, offset + 16 /*0x10*/, out field.accessory5ShtID) && CopyByValue.UnPack(buff, offset + 20, out field.accessory6ShtID) && CopyByValue.UnPack(buff, offset + 24, out field.accessory7ShtID) && CopyByValue.UnPack(buff, offset + 28, out field.accessory8ShtID) && CopyByValue.UnPack(buff, offset + 32 /*0x20*/, out field.helmetShtID) && CopyByValue.UnPack(buff, offset + 36, out field.tailShtID) && CopyByValue.UnPack(buff, offset + 40, out field.cloakShtID) && CopyByValue.UnPack(buff, offset + 44, out field.circletShtID) && CopyByValue.UnPack(buff, offset + 48 /*0x30*/, out field.afterimageShtID) && CopyByValue.UnPack(buff, offset + 52, out field.suspensionShtID) && CopyByValue.UnPack(buff, offset + 56, out field.phantomShtID) && CopyByValue.UnPack(buff, offset + 60, out field.wingShtID);
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out CharaModData val)
  {
    val = new CharaModData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "attriType"))
      translator.Get<int>(L, num + 1, out val.attriType);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "modMult"))
      translator.Get<float>(L, num + 1, out val.modMult);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "modAdd"))
      translator.Get<float>(L, num + 1, out val.modAdd);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, CharaModData field)
  {
    return CopyByValue.Pack(buff, offset, field.attriType) && CopyByValue.Pack(buff, offset + 4, field.modMult) && CopyByValue.Pack(buff, offset + 8, field.modAdd);
  }

  public static bool UnPack(IntPtr buff, int offset, out CharaModData field)
  {
    field = new CharaModData();
    return CopyByValue.UnPack(buff, offset, out field.attriType) && CopyByValue.UnPack(buff, offset + 4, out field.modMult) && CopyByValue.UnPack(buff, offset + 8, out field.modAdd);
  }

  public static void UnPack(
    ObjectTranslator translator,
    IntPtr L,
    int idx,
    out RivenAttribute val)
  {
    val = new RivenAttribute();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "AttrIconID"))
      translator.Get<int>(L, num + 1, out val.AttrIconID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "AttrValue"))
      translator.Get<float>(L, num + 1, out val.AttrValue);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "RivenModLv"))
      translator.Get<int>(L, num + 1, out val.RivenModLv);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, RivenAttribute field)
  {
    return CopyByValue.Pack(buff, offset, field.AttrIconID) && CopyByValue.Pack(buff, offset + 4, field.AttrValue) && CopyByValue.Pack(buff, offset + 8, field.RivenModLv);
  }

  public static bool UnPack(IntPtr buff, int offset, out RivenAttribute field)
  {
    field = new RivenAttribute();
    return CopyByValue.UnPack(buff, offset, out field.AttrIconID) && CopyByValue.UnPack(buff, offset + 4, out field.AttrValue) && CopyByValue.UnPack(buff, offset + 8, out field.RivenModLv);
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out BuildItemData val)
  {
    val = new BuildItemData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "itemID"))
      translator.Get<int>(L, num + 1, out val.itemID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "fromPoolID"))
      translator.Get<int>(L, num + 1, out val.fromPoolID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, BuildItemData field)
  {
    return CopyByValue.Pack(buff, offset, field.itemID) && CopyByValue.Pack(buff, offset + 4, field.fromPoolID);
  }

  public static bool UnPack(IntPtr buff, int offset, out BuildItemData field)
  {
    field = new BuildItemData();
    return CopyByValue.UnPack(buff, offset, out field.itemID) && CopyByValue.UnPack(buff, offset + 4, out field.fromPoolID);
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out QuestData val)
  {
    val = new QuestData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "questID"))
      translator.Get<int>(L, num + 1, out val.questID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "state"))
      translator.Get<int>(L, num + 1, out val.state);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, QuestData field)
  {
    return CopyByValue.Pack(buff, offset, field.questID) && CopyByValue.Pack(buff, offset + 4, field.state);
  }

  public static bool UnPack(IntPtr buff, int offset, out QuestData field)
  {
    field = new QuestData();
    return CopyByValue.UnPack(buff, offset, out field.questID) && CopyByValue.UnPack(buff, offset + 4, out field.state);
  }

  public static void UnPack(ObjectTranslator translator, IntPtr L, int idx, out SkillTreeData val)
  {
    val = new SkillTreeData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "skillTreeID"))
      translator.Get<int>(L, num + 1, out val.skillTreeID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "skillLevel"))
      translator.Get<int>(L, num + 1, out val.skillLevel);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, SkillTreeData field)
  {
    return CopyByValue.Pack(buff, offset, field.skillTreeID) && CopyByValue.Pack(buff, offset + 4, field.skillLevel);
  }

  public static bool UnPack(IntPtr buff, int offset, out SkillTreeData field)
  {
    field = new SkillTreeData();
    return CopyByValue.UnPack(buff, offset, out field.skillTreeID) && CopyByValue.UnPack(buff, offset + 4, out field.skillLevel);
  }

  public static void UnPack(
    ObjectTranslator translator,
    IntPtr L,
    int idx,
    out SimpleItemData val)
  {
    val = new SimpleItemData();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "SeqID"))
      translator.Get<int>(L, num + 1, out val.SeqID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "ItemID"))
      translator.Get<int>(L, num + 1, out val.ItemID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "PreinstallID"))
      translator.Get<int>(L, num + 1, out val.PreinstallID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "LevelLv"))
      translator.Get<int>(L, num + 1, out val.LevelLv);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "Exp"))
      translator.Get<int>(L, num + 1, out val.Exp);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "Rank"))
      translator.Get<int>(L, num + 1, out val.Rank);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "Amount"))
      translator.Get<int>(L, num + 1, out val.Amount);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "Lock"))
      translator.Get<int>(L, num + 1, out val.Lock);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "Electricity"))
      translator.Get<int>(L, num + 1, out val.Electricity);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "ModSlot"))
      translator.Get<int>(L, num + 1, out val.ModSlot);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "GainTimeStamp"))
      translator.Get<int>(L, num + 1, out val.GainTimeStamp);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "WeaponSeqID"))
      translator.Get<int>(L, num + 1, out val.WeaponSeqID);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, SimpleItemData field)
  {
    return CopyByValue.Pack(buff, offset, field.SeqID) && CopyByValue.Pack(buff, offset + 4, field.ItemID) && CopyByValue.Pack(buff, offset + 8, field.PreinstallID) && CopyByValue.Pack(buff, offset + 12, field.LevelLv) && CopyByValue.Pack(buff, offset + 16 /*0x10*/, field.Exp) && CopyByValue.Pack(buff, offset + 20, field.Rank) && CopyByValue.Pack(buff, offset + 24, field.Amount) && CopyByValue.Pack(buff, offset + 28, field.Lock) && CopyByValue.Pack(buff, offset + 32 /*0x20*/, field.Electricity) && CopyByValue.Pack(buff, offset + 36, field.ModSlot) && CopyByValue.Pack(buff, offset + 40, field.GainTimeStamp) && CopyByValue.Pack(buff, offset + 44, field.WeaponSeqID);
  }

  public static bool UnPack(IntPtr buff, int offset, out SimpleItemData field)
  {
    field = new SimpleItemData();
    return CopyByValue.UnPack(buff, offset, out field.SeqID) && CopyByValue.UnPack(buff, offset + 4, out field.ItemID) && CopyByValue.UnPack(buff, offset + 8, out field.PreinstallID) && CopyByValue.UnPack(buff, offset + 12, out field.LevelLv) && CopyByValue.UnPack(buff, offset + 16 /*0x10*/, out field.Exp) && CopyByValue.UnPack(buff, offset + 20, out field.Rank) && CopyByValue.UnPack(buff, offset + 24, out field.Amount) && CopyByValue.UnPack(buff, offset + 28, out field.Lock) && CopyByValue.UnPack(buff, offset + 32 /*0x20*/, out field.Electricity) && CopyByValue.UnPack(buff, offset + 36, out field.ModSlot) && CopyByValue.UnPack(buff, offset + 40, out field.GainTimeStamp) && CopyByValue.UnPack(buff, offset + 44, out field.WeaponSeqID);
  }

  public static void UnPack(
    ObjectTranslator translator,
    IntPtr L,
    int idx,
    out UnitFinalOutAttrResult val)
  {
    val = new UnitFinalOutAttrResult();
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (Utils.LoadField(L, idx, "charaBase"))
      translator.Get<float>(L, num + 1, out val.charaBase);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "weaponBase"))
      translator.Get<float>(L, num + 1, out val.weaponBase);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "frameBase"))
      translator.Get<float>(L, num + 1, out val.frameBase);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "modAdd"))
      translator.Get<float>(L, num + 1, out val.modAdd);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "modMult"))
      translator.Get<float>(L, num + 1, out val.modMult);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "finalNum"))
      translator.Get<float>(L, num + 1, out val.finalNum);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "attributeKey"))
      translator.Get<int>(L, num + 1, out val.attributeKey);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "finalNumExceptOther"))
      translator.Get<float>(L, num + 1, out val.finalNumExceptOther);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "otherModAdd"))
      translator.Get<float>(L, num + 1, out val.otherModAdd);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    if (Utils.LoadField(L, idx, "otherModMult"))
      translator.Get<float>(L, num + 1, out val.otherModMult);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool Pack(IntPtr buff, int offset, UnitFinalOutAttrResult field)
  {
    return CopyByValue.Pack(buff, offset, field.charaBase) && CopyByValue.Pack(buff, offset + 4, field.weaponBase) && CopyByValue.Pack(buff, offset + 8, field.frameBase) && CopyByValue.Pack(buff, offset + 12, field.modAdd) && CopyByValue.Pack(buff, offset + 16 /*0x10*/, field.modMult) && CopyByValue.Pack(buff, offset + 20, field.finalNum) && CopyByValue.Pack(buff, offset + 24, field.attributeKey) && CopyByValue.Pack(buff, offset + 28, field.finalNumExceptOther) && CopyByValue.Pack(buff, offset + 32 /*0x20*/, field.otherModAdd) && CopyByValue.Pack(buff, offset + 36, field.otherModMult);
  }

  public static bool UnPack(IntPtr buff, int offset, out UnitFinalOutAttrResult field)
  {
    field = new UnitFinalOutAttrResult();
    return CopyByValue.UnPack(buff, offset, out field.charaBase) && CopyByValue.UnPack(buff, offset + 4, out field.weaponBase) && CopyByValue.UnPack(buff, offset + 8, out field.frameBase) && CopyByValue.UnPack(buff, offset + 12, out field.modAdd) && CopyByValue.UnPack(buff, offset + 16 /*0x10*/, out field.modMult) && CopyByValue.UnPack(buff, offset + 20, out field.finalNum) && CopyByValue.UnPack(buff, offset + 24, out field.attributeKey) && CopyByValue.UnPack(buff, offset + 28, out field.finalNumExceptOther) && CopyByValue.UnPack(buff, offset + 32 /*0x20*/, out field.otherModAdd) && CopyByValue.UnPack(buff, offset + 36, out field.otherModMult);
  }

  public static bool Pack(IntPtr buff, int offset, byte field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int8_t(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out byte field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_int8_t(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, sbyte field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int8_t(buff, offset, (byte) field);
  }

  public static bool UnPack(IntPtr buff, int offset, out sbyte field)
  {
    byte field1;
    int num = XLua.LuaDLL.Lua.xlua_unpack_int8_t(buff, offset, out field1) ? 1 : 0;
    field = (sbyte) field1;
    return num != 0;
  }

  public static bool Pack(IntPtr buff, int offset, short field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int16_t(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out short field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_int16_t(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, ushort field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int16_t(buff, offset, (short) field);
  }

  public static bool UnPack(IntPtr buff, int offset, out ushort field)
  {
    short field1;
    int num = XLua.LuaDLL.Lua.xlua_unpack_int16_t(buff, offset, out field1) ? 1 : 0;
    field = (ushort) field1;
    return num != 0;
  }

  public static bool Pack(IntPtr buff, int offset, int field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int32_t(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out int field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_int32_t(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, uint field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int32_t(buff, offset, (int) field);
  }

  public static bool UnPack(IntPtr buff, int offset, out uint field)
  {
    int field1;
    int num = XLua.LuaDLL.Lua.xlua_unpack_int32_t(buff, offset, out field1) ? 1 : 0;
    field = (uint) field1;
    return num != 0;
  }

  public static bool Pack(IntPtr buff, int offset, long field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int64_t(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out long field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_int64_t(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, ulong field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_int64_t(buff, offset, (long) field);
  }

  public static bool UnPack(IntPtr buff, int offset, out ulong field)
  {
    long field1;
    int num = XLua.LuaDLL.Lua.xlua_unpack_int64_t(buff, offset, out field1) ? 1 : 0;
    field = (ulong) field1;
    return num != 0;
  }

  public static bool Pack(IntPtr buff, int offset, float field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_float(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out float field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_float(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, double field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_double(buff, offset, field);
  }

  public static bool UnPack(IntPtr buff, int offset, out double field)
  {
    return XLua.LuaDLL.Lua.xlua_unpack_double(buff, offset, out field);
  }

  public static bool Pack(IntPtr buff, int offset, Decimal field)
  {
    return XLua.LuaDLL.Lua.xlua_pack_decimal(buff, offset, ref field);
  }

  public static bool UnPack(IntPtr buff, int offset, out Decimal field)
  {
    byte scale;
    byte sign;
    int hi32;
    ulong lo64;
    if (!XLua.LuaDLL.Lua.xlua_unpack_decimal(buff, offset, out scale, out sign, out hi32, out lo64))
    {
      field = 0M;
      return false;
    }
    field = new Decimal((int) ((long) lo64 & (long) uint.MaxValue), (int) (lo64 >> 32 /*0x20*/), hi32, ((uint) sign & 128U /*0x80*/) > 0U, scale);
    return true;
  }

  public static bool IsStruct(System.Type type)
  {
    return type.IsValueType() && !type.IsEnum() && !type.IsPrimitive();
  }
}
