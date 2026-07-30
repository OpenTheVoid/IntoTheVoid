// Decompiled with JetBrains decompiler
// Type: XLua.DelegateBridge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AOTSDKManager;
using BansheeGz.BGSpline.Components;
using BansheeGz.BGSpline.Curve;
using BansheeGz.BGSpline.Lite;
using BestHTTP;
using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using CODEROR.Scripts.Manager;
using ControlFreak2;
using ControlFreak2.Internal;
using ControlFreak2.UI;
using EnergyBarToolkit;
using FSM;
using GameFramework;
using GameFramework.Download;
using GameFramework.Event;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using GameFramework.Sound;
using GameFramework.UI;
using GameFramework.WebRequest;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Guirao.UltimateTextDamage;
using JahroConsole;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Objects;
using Pathfinding;
using Protos;
using RootMotion;
using RootMotion.FinalIK;
using SuperScrollView;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.RunTime.Movement;
using TPS.RunTime.Quest;
using TPS.RunTime.Shield;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPS.UI;
using TPSData;
using TPSFramework;
using Tutorial;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI.Extensions;
using UnityEngine.Video;
using UnityGameFramework.Editor;

#nullable disable
namespace XLua;

public class DelegateBridge(int reference, LuaEnv luaenv) : DelegateBridgeBase(reference, luaenv)
{
  internal static DelegateBridge[] DelegateBridgeList = new DelegateBridge[0];
  public static bool Gen_Flag = false;

  public void __Gen_Delegate_Imp0()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.PCall(rawL, 0, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp1(InputUIEventType p0, float p1, float p2, float p3, float p4)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushInputUIEventType(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p3);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p4);
    this.PCall(rawL, 5, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp2(int p0, System.Action p1, System.Action p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    translator.Push(rawL, (object) p1);
    translator.Push(rawL, (object) p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp3(
    TipType p0,
    int p1,
    string p2,
    System.Action p3,
    System.Action p4,
    bool p5,
    string[] p6)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushTPSDataTipType(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p2);
    translator.Push(rawL, (object) p3);
    translator.Push(rawL, (object) p4);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p5);
    if (p6 != null)
    {
      for (int index = 0; index < p6.Length; ++index)
        XLua.LuaDLL.Lua.lua_pushstring(rawL, p6[index]);
    }
    this.PCall(rawL, 6 + (p6 == null ? 0 : p6.Length), 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public ItemData __Gen_Delegate_Imp4(int p0, ItemType p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    translator.PushTPSDataItemType(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    ItemData itemData = (ItemData) translator.GetObject(rawL, errFunc + 1, typeof (ItemData));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return itemData;
  }

  public MilestoneInfo __Gen_Delegate_Imp5(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (MilestoneInfo);
    MilestoneInfo milestoneInfo = (MilestoneInfo) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return milestoneInfo;
  }

  public void __Gen_Delegate_Imp6(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp7(Dictionary<int, int> p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public int __Gen_Delegate_Imp8(int p0, string p1, out CSCallLua.DClass p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p1);
    this.PCall(rawL, 2, 2, errFunc);
    p2 = (CSCallLua.DClass) translator.GetObject(rawL, errFunc + 2, typeof (CSCallLua.DClass));
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public System.Action __Gen_Delegate_Imp9()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    this.PCall(rawL, 0, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Action action = translator.GetDelegate<System.Action>(L, index);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return action;
  }

  public void __Gen_Delegate_Imp10(Color p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushUnityEngineColor(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp11(LuaTable p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (LuaBase) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp12(MonoBehaviour p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp13(float p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp14(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp15(uint p0, GameObject p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushuint(rawL, p0);
    IntPtr L = rawL;
    GameObject o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp16(string p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp17(string p0, string p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp18(string p0, string p1, bool p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp19(string p0, bool p1, bool p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp20(string p0, bool p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp21(int p0, bool p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp22(int p0, int p1, Vector2 p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    IntPtr L = rawL;
    Vector2 val = p2;
    translator.PushUnityEngineVector2(L, val);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp23(LayerType p0, bool p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushTPSLuaLayerType(rawL, p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp24(object p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp25(Exception p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp26(int p0, Vector3 p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    IntPtr L = rawL;
    Vector3 val = p1;
    translator.PushUnityEngineVector3(L, val);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp27(bool p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp28(Vector2 p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushUnityEngineVector2(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp29(object p0, EventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public Transform __Gen_Delegate_Imp30(bool p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Transform);
    Transform transform = (Transform) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return transform;
  }

  public RepeatedField<int> __Gen_Delegate_Imp31(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (RepeatedField<int>);
    RepeatedField<int> repeatedField = (RepeatedField<int>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return repeatedField;
  }

  public string __Gen_Delegate_Imp32(bool p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    string str = XLua.LuaDLL.Lua.lua_tostring(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return str;
  }

  public int __Gen_Delegate_Imp33(string p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public object __Gen_Delegate_Imp34()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    this.PCall(rawL, 0, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (object);
    object obj = translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return obj;
  }

  public int __Gen_Delegate_Imp35()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.PCall(rawL, 0, 1, errFunc);
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public bool __Gen_Delegate_Imp36(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public int __Gen_Delegate_Imp37(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public Transform __Gen_Delegate_Imp38(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Transform);
    Transform transform = (Transform) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return transform;
  }

  public List<int> __Gen_Delegate_Imp39(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (List<int>);
    List<int> intList = (List<int>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return intList;
  }

  public float __Gen_Delegate_Imp40(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public void __Gen_Delegate_Imp41(int p0, LoopListViewItem2 p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    IntPtr L = rawL;
    LoopListViewItem2 o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public string __Gen_Delegate_Imp42(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    string str = XLua.LuaDLL.Lua.lua_tostring(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return str;
  }

  public LoopListViewItem2 __Gen_Delegate_Imp43(LoopListView2 p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    LoopListViewItem2 loopListViewItem2 = (LoopListViewItem2) translator.GetObject(rawL, errFunc + 1, typeof (LoopListViewItem2));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return loopListViewItem2;
  }

  public LoopListViewItem2 __Gen_Delegate_Imp44(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (LoopListViewItem2);
    LoopListViewItem2 loopListViewItem2 = (LoopListViewItem2) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return loopListViewItem2;
  }

  public Dictionary<string, int> __Gen_Delegate_Imp45(int p0, ItemType p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    translator.PushTPSDataItemType(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    Dictionary<string, int> dictionary = (Dictionary<string, int>) translator.GetObject(rawL, errFunc + 1, typeof (Dictionary<string, int>));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public Dictionary<int, string> __Gen_Delegate_Imp46(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Dictionary<int, string>);
    Dictionary<int, string> dictionary = (Dictionary<int, string>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public Dictionary<int, string> __Gen_Delegate_Imp47(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Dictionary<int, string>);
    Dictionary<int, string> dictionary = (Dictionary<int, string>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public Dictionary<int, int> __Gen_Delegate_Imp48(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Dictionary<int, int>);
    Dictionary<int, int> dictionary = (Dictionary<int, int>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public Dictionary<int, int> __Gen_Delegate_Imp49(CommonAccessoryType p0, int p1, int p2, int p3)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushTPSDataCommonAccessoryType(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p3);
    this.PCall(rawL, 4, 1, errFunc);
    Dictionary<int, int> dictionary = (Dictionary<int, int>) translator.GetObject(rawL, errFunc + 1, typeof (Dictionary<int, int>));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public Dictionary<int, string> __Gen_Delegate_Imp50(
    CommonAccessoryType p0,
    int p1,
    int p2,
    int p3)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushTPSDataCommonAccessoryType(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p3);
    this.PCall(rawL, 4, 1, errFunc);
    Dictionary<int, string> dictionary = (Dictionary<int, string>) translator.GetObject(rawL, errFunc + 1, typeof (Dictionary<int, string>));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public int __Gen_Delegate_Imp51(CommonAccessoryType p0, int p1, int p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushTPSDataCommonAccessoryType(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    this.PCall(rawL, 3, 1, errFunc);
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public bool __Gen_Delegate_Imp52(string p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public void __Gen_Delegate_Imp53(LoadState p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp54(HTTPRequest p0, HTTPResponse p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public (bool, GameObject) __Gen_Delegate_Imp55(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    (bool, GameObject) valueTuple = (false, null);
    ref (bool, GameObject) local = ref valueTuple;
    translator.Get<(bool, GameObject)>(L, index, out local);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return valueTuple;
  }

  public bool __Gen_Delegate_Imp56(int p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public List<ItemData> __Gen_Delegate_Imp57(ItemType p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushTPSDataItemType(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    List<ItemData> itemDataList = (List<ItemData>) translator.GetObject(rawL, errFunc + 1, typeof (List<ItemData>));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return itemDataList;
  }

  public int __Gen_Delegate_Imp58(string p0, StatActionType p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    IntPtr L = rawL;
    // ISSUE: variable of a boxed type
    var o = (Enum) p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 1, errFunc);
    int num = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public long __Gen_Delegate_Imp59()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.PCall(rawL, 0, 1, errFunc);
    long num = XLua.LuaDLL.Lua.lua_toint64(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num;
  }

  public void __Gen_Delegate_Imp60(UnityEngine.Event p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public string __Gen_Delegate_Imp61(int p0, int p1, Dictionary<int, float> p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    IntPtr L = rawL;
    Dictionary<int, float> o = p2;
    translator.Push(L, (object) o);
    this.PCall(rawL, 3, 1, errFunc);
    string str = XLua.LuaDLL.Lua.lua_tostring(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return str;
  }

  public EventData __Gen_Delegate_Imp62(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (EventData);
    EventData eventData = (EventData) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return eventData;
  }

  public Dictionary<int, TPS.Lua.StageEventInfo> __Gen_Delegate_Imp63(int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    this.PCall(rawL, 1, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (Dictionary<int, TPS.Lua.StageEventInfo>);
    Dictionary<int, TPS.Lua.StageEventInfo> dictionary = (Dictionary<int, TPS.Lua.StageEventInfo>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return dictionary;
  }

  public void __Gen_Delegate_Imp64(Vector3 p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushUnityEngineVector3(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp65(Vector3 p0, Quaternion p1, TPS.RunTime.CreateBeObjectSuccessCallback p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushUnityEngineVector3(rawL, p0);
    translator.PushUnityEngineQuaternion(rawL, p1);
    translator.Push(rawL, (object) p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp66(string p0, UIShareLinkTMPInputField.ModInfo p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    IntPtr L = rawL;
    UIShareLinkTMPInputField.ModInfo o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp67(UIShareLinkTMPInputField.ModBuildInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp68(UIShareLinkTMPInputField.FrameExteriorInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp69(string p0, UIShareLinkTMPText.ModInfo p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    IntPtr L = rawL;
    UIShareLinkTMPText.ModInfo o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp70(UIShareLinkTMPText.ModBuildInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp71(UIShareLinkTMPText.FrameExteriorInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp72(object[] p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    if (p0 != null)
    {
      for (int index = 0; index < p0.Length; ++index)
        translator.PushAny(rawL, p0[index]);
    }
    this.PCall(rawL, p0 == null ? 0 : p0.Length, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp73(Vector4 p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushUnityEngineVector4(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp74(int p0, VolumeManager.VolumeConfig p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    IntPtr L = rawL;
    VolumeManager.VolumeConfig o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp75(PostProcessingLevel p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp76(InputUIEventType p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushInputUIEventType(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp77(PointerEventData p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp78(string p0, IInputEventBase p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    IntPtr L = rawL;
    IInputEventBase o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp79(FullBodyBipedEffector p0, InteractionObject p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp80(
    FullBodyBipedEffector p0,
    InteractionObject p1,
    InteractionObject.InteractionEvent p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    translator.Push(rawL, (object) p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public string __Gen_Delegate_Imp81(InputBindingBase p0, string p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p1);
    this.PCall(rawL, 2, 1, errFunc);
    string str = XLua.LuaDLL.Lua.lua_tostring(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return str;
  }

  public bool __Gen_Delegate_Imp82(FSM.Transition p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public bool __Gen_Delegate_Imp83(TransitionAfter p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public float __Gen_Delegate_Imp84(TransitionAfterDynamic p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public bool __Gen_Delegate_Imp85(TransitionAfterDynamic p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public UnityEngine.Object __Gen_Delegate_Imp86(UnityEngine.Object p0, Vector3 p1, Quaternion p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.PushUnityEngineVector3(rawL, p1);
    translator.PushUnityEngineQuaternion(rawL, p2);
    this.PCall(rawL, 3, 1, errFunc);
    UnityEngine.Object @object = (UnityEngine.Object) translator.GetObject(rawL, errFunc + 1, typeof (UnityEngine.Object));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return @object;
  }

  public void __Gen_Delegate_Imp87(UnityEngine.Object p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp88(JahroViewManager.ConsoleViewStates p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp89(Rect p0, float p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp90(GameObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp91(Vector3Int p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public IEnumerator __Gen_Delegate_Imp92(RichSpecial p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    IEnumerator enumerator = (IEnumerator) translator.GetObject(rawL, errFunc + 1, typeof (IEnumerator));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return enumerator;
  }

  public void __Gen_Delegate_Imp93(NetWorkMessage p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp94(TPS.Net.Message p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp95(Vector3 p0, Quaternion p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushUnityEngineVector3(rawL, p0);
    translator.PushUnityEngineQuaternion(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp96(ICommandParameter p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public bool __Gen_Delegate_Imp97(int p0, int p1, out int p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 2, errFunc);
    p2 = XLua.LuaDLL.Lua.xlua_tointeger(rawL, errFunc + 2);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public void __Gen_Delegate_Imp98(EffectObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp99(RuneType p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushTPSDataRuneType(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public QuestActionResult __Gen_Delegate_Imp100(ValuePars p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    QuestActionResult v;
    translator.Get<QuestActionResult>(rawL, errFunc + 1, out v);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return v;
  }

  public Vector3 __Gen_Delegate_Imp101()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    this.PCall(rawL, 0, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    Vector3 vector3 = default;
    ref Vector3 local = ref vector3;
    translator.Get(L, index, out local);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return vector3;
  }

  public void __Gen_Delegate_Imp102(HitFlyAdsorbedUnitState p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public float __Gen_Delegate_Imp103(ShieldBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public bool __Gen_Delegate_Imp104()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.PCall(rawL, 0, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public void __Gen_Delegate_Imp105(IObject3DLoad p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp106(TeamCharacterManager.TeamLoadRequest p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp107(BeObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp108(Material p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp109(CharacterFrameComponent.FrameColorMatData p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp110(IAsyncResult p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp111(CommonEntityObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp112(bool p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp113(int p0, GameObject p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    IntPtr L = rawL;
    GameObject o = p1;
    translator.Push(L, (object) o);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp114(AnimationClip p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public bool __Gen_Delegate_Imp115(UIArrowGuid p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public float __Gen_Delegate_Imp116(float p0, float p1, float p2, float p3)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p0);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p3);
    this.PCall(rawL, 4, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public void __Gen_Delegate_Imp117(IInputEventBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp118(InputUIOnClickEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp119(InputUISliderChangeEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp120(InputUIToggleChangeEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp121(InputUIOnScrollEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp122(InputUIOnBeginDragEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp123(InputUIOnEndDragEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp124(InputUILongPressEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp125(InputUIInputFieldEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp126(InputUIInputEndEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp127(InputUIInputSelectEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp128(InputUIDropDownEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp129(InputUIOnDragEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp130(InputUIOnMouseEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp131(InputUIDoubleClickEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp132(InputUIOnRightClickEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp133(InputUICustomButtonEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp134(InputUIHorizontalSelectorEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp135(Sprite p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp136(Texture p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp137(LoadState p0, object p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.PushAny(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp138(LoadState p0, AssetBundle p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp139(object p0, DownloadAgentHelperUpdateBytesEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp140(object p0, DownloadAgentHelperUpdateLengthEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp141(object p0, DownloadAgentHelperCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp142(object p0, DownloadAgentHelperErrorEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp143(object p0, GameEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public bool __Gen_Delegate_Imp144(ObjectPoolBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public void __Gen_Delegate_Imp145(object p0, LoadResourceAgentHelperUpdateEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp146(
    object p0,
    LoadResourceAgentHelperReadFileCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp147(
    object p0,
    LoadResourceAgentHelperReadBytesCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp148(
    object p0,
    LoadResourceAgentHelperParseBytesCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp149(object p0, LoadResourceAgentHelperLoadCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp150(object p0, LoadResourceAgentHelperErrorEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp151(object p0, ResourceVerifyStartEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp152(object p0, ResourceVerifySuccessEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp153(object p0, ResourceVerifyFailureEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp154(object p0, ResourceApplyStartEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp155(object p0, ResourceApplySuccessEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp156(object p0, ResourceApplyFailureEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp157(object p0, ResourceUpdateStartEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp158(object p0, ResourceUpdateChangedEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp159(object p0, ResourceUpdateSuccessEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp160(object p0, ResourceUpdateFailureEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp161(object p0, ResourceUpdateAllCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp162(
    byte[] p0,
    int p1,
    int p2,
    string p3,
    string p4,
    string p5,
    bool p6,
    string p7,
    byte p8,
    int p9,
    int p10)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p3);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p4);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p5);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p6);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p7);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, (int) p8);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p9);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p10);
    this.PCall(rawL, 11, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp163(int p0, int p1, int p2, long p3, long p4)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    XLua.LuaDLL.Lua.lua_pushint64(rawL, p3);
    XLua.LuaDLL.Lua.lua_pushint64(rawL, p4);
    this.PCall(rawL, 5, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp164(IResourceGroup p0, bool p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp165(object p0, ResetSoundAgentEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp166(object p0, WebRequestAgentHelperCompleteEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp167(object p0, WebRequestAgentHelperErrorEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp168(ResourceLoadInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp169(UITextDamage p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp170(Animator p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp171(List<Transform> p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp172(Transform p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp173(MadSprite p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public float __Gen_Delegate_Imp174(float p0, float p1, float p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p0);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    this.PCall(rawL, 3, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public void __Gen_Delegate_Imp175(
    GamepadManager.Gamepad p0,
    GamepadManager.DisconnectionReason p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp176(GamepadManager.Gamepad p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp177(object p0, BGLiCurveChangedArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp178(object p0, BGLiCurveChangedArgs.BeforeChange p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp179(BGLiCurvePoint p0, int p1, int p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp180(object p0, BGCurveChangedArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp181(object p0, BGCurveChangedArgs.BeforeChange p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp182(BGCurvePointI p0, int p1, int p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public Quaternion __Gen_Delegate_Imp183(Quaternion p0, Quaternion p1, float p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushUnityEngineQuaternion(rawL, p0);
    translator.PushUnityEngineQuaternion(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    this.PCall(rawL, 3, 1, errFunc);
    Quaternion val;
    translator.Get(rawL, errFunc + 1, out val);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return val;
  }

  public Vector3 __Gen_Delegate_Imp184(Vector3 p0, Vector3 p1, float p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushUnityEngineVector3(rawL, p0);
    translator.PushUnityEngineVector3(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    this.PCall(rawL, 3, 1, errFunc);
    Vector3 val;
    translator.Get(rawL, errFunc + 1, out val);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return val;
  }

  public Color __Gen_Delegate_Imp185(Color p0, Color p1, float p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushUnityEngineColor(rawL, p0);
    translator.PushUnityEngineColor(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p2);
    this.PCall(rawL, 3, 1, errFunc);
    Color val;
    translator.Get(rawL, errFunc + 1, out val);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return val;
  }

  public void __Gen_Delegate_Imp186(object p0, BGCcCursorChangeLinear.PointReachedArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public float __Gen_Delegate_Imp187(float p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushnumber(rawL, (double) p0);
    this.PCall(rawL, 1, 1, errFunc);
    double num = XLua.LuaDLL.Lua.lua_tonumber(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return (float) num;
  }

  public void __Gen_Delegate_Imp188(SurfaceObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp189(IOSPurchaseResult p0, string p1, string p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp190(ShopDisplayEntityData p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp191(TeamEntityData p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp192(MultiplayerRoomState p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp193(NetworkedEntity p0, EnemyUnit p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp194(NetworkedEntity p0, PlayerUnit p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp195(InputFrameData p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public byte[] __Gen_Delegate_Imp196(ref string p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    this.PCall(rawL, 1, 2, errFunc);
    p0 = XLua.LuaDLL.Lua.lua_tostring(rawL, errFunc + 2);
    byte[] numArray = XLua.LuaDLL.Lua.lua_tobytes(rawL, errFunc + 1);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return numArray;
  }

  public void __Gen_Delegate_Imp197(IMessage p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushAny(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp198(InputNetworkConnectStatusEvent p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp199(object p0, OpenLuaWindowSuccessEventArgs p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushAny(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp200(BaseObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp201(PlayableDirector p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp202(SpawnerBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp203(string p0, BeObject p1, bool p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    XLua.LuaDLL.Lua.lua_pushstring(rawL, p0);
    IntPtr L = rawL;
    BeObject o = p1;
    translator.Push(L, (object) o);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp204(ChatShortcutAsset p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp205(VideoPlayer p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp206(ref EntityMetaInfo p0, ref EntityComposer p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 2, errFunc);
    p0 = (EntityMetaInfo) translator.GetObject(rawL, errFunc + 1, typeof (EntityMetaInfo));
    p1 = (EntityComposer) translator.GetObject(rawL, errFunc + 2, typeof (EntityComposer));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp207(BuffUnit p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp208(DamageProcessInfo p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp209(ResourceType p0, UnityEngine.Object p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.PushTPSDataResourceType(rawL, p0);
    translator.Push(rawL, (object) p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp210(CharacterObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public bool __Gen_Delegate_Imp211(EnemyUnit p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  public void __Gen_Delegate_Imp212(WaveSpawnerAsset p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp213(OneTouchDrawAsset p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp214(LockPickingAsset p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp215(TrainingUnit p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp216(TimelineAsset p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp217(DialogueType p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushTPSDataDialogueType(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp218(VideoClip p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp219(SkillButtonUIBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public StepCheatItem __Gen_Delegate_Imp220(GameObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    StepCheatItem stepCheatItem = (StepCheatItem) translator.GetObject(rawL, errFunc + 1, typeof (StepCheatItem));
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return stepCheatItem;
  }

  public void __Gen_Delegate_Imp221(InvokeActionParams p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp222(int[] p0, bool p1, bool p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p1);
    XLua.LuaDLL.Lua.lua_pushboolean(rawL, p2);
    this.PCall(rawL, 3, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp223(EnemyGroupAsset p0, int p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    XLua.LuaDLL.Lua.xlua_pushinteger(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp224(GateObject p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp225(HitFlyAdsorbedUnitState p0, Vector3 p1)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.PushUnityEngineVector3(rawL, p1);
    this.PCall(rawL, 2, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp226(EntityUnit p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public void __Gen_Delegate_Imp227(CalculateOperateType p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.PushTPSRunTimeBattleCalculateOperateType(rawL, p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public Vector3 __Gen_Delegate_Imp228(CharacterIKBase.IKGoal p0, Vector3 p1, Quaternion p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.PushUnityEngineVector3(rawL, p1);
    translator.PushUnityEngineQuaternion(rawL, p2);
    this.PCall(rawL, 3, 1, errFunc);
    Vector3 val;
    translator.Get(rawL, errFunc + 1, out val);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return val;
  }

  public Quaternion __Gen_Delegate_Imp229(CharacterIKBase.IKGoal p0, Quaternion p1, Vector3 p2)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    translator.Push(rawL, (object) p0);
    translator.PushUnityEngineQuaternion(rawL, p1);
    translator.PushUnityEngineVector3(rawL, p2);
    this.PCall(rawL, 3, 1, errFunc);
    Quaternion val;
    translator.Get(rawL, errFunc + 1, out val);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return val;
  }

  public IEnumerable<Transform> __Gen_Delegate_Imp230()
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    ObjectTranslator translator = this.luaEnv.translator;
    this.PCall(rawL, 0, 1, errFunc);
    IntPtr L = rawL;
    int index = errFunc + 1;
    System.Type type = typeof (IEnumerable<Transform>);
    IEnumerable<Transform> transforms = (IEnumerable<Transform>) translator.GetObject(L, index, type);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return transforms;
  }

  public void __Gen_Delegate_Imp231(EnergyBarBase p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 0, errFunc);
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
  }

  public bool __Gen_Delegate_Imp232(TouchControl p0)
  {
    IntPtr rawL = this.luaEnv.rawL;
    int errFunc = XLua.LuaDLL.Lua.pcall_prepare(rawL, this.errorFuncRef, this.luaReference);
    this.luaEnv.translator.Push(rawL, (object) p0);
    this.PCall(rawL, 1, 1, errFunc);
    int num = XLua.LuaDLL.Lua.lua_toboolean(rawL, errFunc + 1) ? 1 : 0;
    XLua.LuaDLL.Lua.lua_settop(rawL, errFunc - 1);
    return num != 0;
  }

  static DelegateBridge() => DelegateBridge.Gen_Flag = true;

  public override Delegate GetDelegateByType(System.Type type)
  {
    if (type == typeof (HotUpdateDelegate))
      return (Delegate) new HotUpdateDelegate(this.__Gen_Delegate_Imp0);
    if (type == typeof (System.Action))
      return (Delegate) new System.Action(this.__Gen_Delegate_Imp0);
    if (type == typeof (UnityAction))
      return (Delegate) new UnityAction(this.__Gen_Delegate_Imp0);
    if (type == typeof (ApplicationVoidCallback))
      return (Delegate) new ApplicationVoidCallback(this.__Gen_Delegate_Imp0);
    if (type == typeof (CallBack))
      return (Delegate) new CallBack(this.__Gen_Delegate_Imp0);
    if (type == typeof (Grounder.GrounderDelegate))
      return (Delegate) new Grounder.GrounderDelegate(this.__Gen_Delegate_Imp0);
    if (type == typeof (IKSolver.UpdateDelegate))
      return (Delegate) new IKSolver.UpdateDelegate(this.__Gen_Delegate_Imp0);
    if (type == typeof (GameSettingManager.OnLoadSettingAssetBeforeCallBack))
      return (Delegate) new GameSettingManager.OnLoadSettingAssetBeforeCallBack(this.__Gen_Delegate_Imp0);
    if (type == typeof (GameSettingManager.OnLoadSettingAssetAfterCallBack))
      return (Delegate) new GameSettingManager.OnLoadSettingAssetAfterCallBack(this.__Gen_Delegate_Imp0);
    if (type == typeof (AudioCtrl.EventCallback))
      return (Delegate) new AudioCtrl.EventCallback(this.__Gen_Delegate_Imp0);
    if (type == typeof (InitResourcesCompleteCallback))
      return (Delegate) new InitResourcesCompleteCallback(this.__Gen_Delegate_Imp0);
    if (type == typeof (TimelineManager.TimelineDelegateEvent))
      return (Delegate) new TimelineManager.TimelineDelegateEvent(this.__Gen_Delegate_Imp0);
    if (type == typeof (CalculateDelegateEvent))
      return (Delegate) new CalculateDelegateEvent(this.__Gen_Delegate_Imp0);
    if (type == typeof (InputDragHandleEvent))
      return (Delegate) new InputDragHandleEvent(this.__Gen_Delegate_Imp1);
    if (type == typeof (OpenPuzzleUIDel))
      return (Delegate) new OpenPuzzleUIDel(this.__Gen_Delegate_Imp2);
    if (type == typeof (TipShowDel))
      return (Delegate) new TipShowDel(this.__Gen_Delegate_Imp3);
    if (type == typeof (GetItemDel))
      return (Delegate) new GetItemDel(this.__Gen_Delegate_Imp4);
    if (type == typeof (GetMilestoneInfoDel))
      return (Delegate) new GetMilestoneInfoDel(this.__Gen_Delegate_Imp5);
    if (type == typeof (ShowAwardItemTip))
      return (Delegate) new ShowAwardItemTip(this.__Gen_Delegate_Imp6);
    if (type == typeof (System.Action<int, int>))
      return (Delegate) new System.Action<int, int>(this.__Gen_Delegate_Imp6);
    if (type == typeof (ShowAwardItemTipsByDict))
      return (Delegate) new ShowAwardItemTipsByDict(this.__Gen_Delegate_Imp7);
    if (type == typeof (CSCallLua.FDelegate))
      return (Delegate) new CSCallLua.FDelegate(this.__Gen_Delegate_Imp8);
    if (type == typeof (CSCallLua.GetE))
      return (Delegate) new CSCallLua.GetE(this.__Gen_Delegate_Imp9);
    if (type == typeof (System.Action<Color>))
      return (Delegate) new System.Action<Color>(this.__Gen_Delegate_Imp10);
    if (type == typeof (System.Action<LuaTable>))
      return (Delegate) new System.Action<LuaTable>(this.__Gen_Delegate_Imp11);
    if (type == typeof (System.Action<MonoBehaviour>))
      return (Delegate) new System.Action<MonoBehaviour>(this.__Gen_Delegate_Imp12);
    if (type == typeof (System.Action<float>))
      return (Delegate) new System.Action<float>(this.__Gen_Delegate_Imp13);
    if (type == typeof (AnimCustomMethodFloat))
      return (Delegate) new AnimCustomMethodFloat(this.__Gen_Delegate_Imp13);
    if (type == typeof (UnityAction<float>))
      return (Delegate) new UnityAction<float>(this.__Gen_Delegate_Imp13);
    if (type == typeof (GameFrameworkAction<float>))
    {
      // ISSUE: method pointer
      return (Delegate) new GameFrameworkAction<float>(this.__Gen_Delegate_Imp13);
    }
    if (type == typeof (System.Action<int>))
      return (Delegate) new System.Action<int>(this.__Gen_Delegate_Imp14);
    if (type == typeof (UnityAction<int>))
      return (Delegate) new UnityAction<int>(this.__Gen_Delegate_Imp14);
    if (type == typeof (IKSolver.IterationDelegate))
      return (Delegate) new IKSolver.IterationDelegate(this.__Gen_Delegate_Imp14);
    if (type == typeof (MadDragStopDraggable.DragStopCallback))
      return (Delegate) new MadDragStopDraggable.DragStopCallback(this.__Gen_Delegate_Imp14);
    if (type == typeof (LeftRightMenu.OptionSwitchCallback))
      return (Delegate) new LeftRightMenu.OptionSwitchCallback(this.__Gen_Delegate_Imp14);
    if (type == typeof (RandomHandel))
      return (Delegate) new RandomHandel(this.__Gen_Delegate_Imp14);
    if (type == typeof (ScrollSnap.PageSnapChange))
      return (Delegate) new ScrollSnap.PageSnapChange(this.__Gen_Delegate_Imp14);
    if (type == typeof (System.Action<uint, GameObject>))
      return (Delegate) new System.Action<uint, GameObject>(this.__Gen_Delegate_Imp15);
    if (type == typeof (System.Action<string>))
      return (Delegate) new System.Action<string>(this.__Gen_Delegate_Imp16);
    if (type == typeof (UnityAction<string>))
      return (Delegate) new UnityAction<string>(this.__Gen_Delegate_Imp16);
    if (type == typeof (CallBack<string>))
      return (Delegate) new CallBack<string>(this.__Gen_Delegate_Imp16);
    if (type == typeof (FileExecuteHandle))
      return (Delegate) new FileExecuteHandle(this.__Gen_Delegate_Imp16);
    if (type == typeof (Warning.Logger))
      return (Delegate) new Warning.Logger(this.__Gen_Delegate_Imp16);
    if (type == typeof (System.Action<string, string>))
      return (Delegate) new System.Action<string, string>(this.__Gen_Delegate_Imp17);
    if (type == typeof (System.Action<string, string, bool>))
      return (Delegate) new System.Action<string, string, bool>(this.__Gen_Delegate_Imp18);
    if (type == typeof (System.Action<string, bool, bool>))
      return (Delegate) new System.Action<string, bool, bool>(this.__Gen_Delegate_Imp19);
    if (type == typeof (System.Action<string, bool>))
      return (Delegate) new System.Action<string, bool>(this.__Gen_Delegate_Imp20);
    if (type == typeof (ApplyResourcesCompleteCallback))
      return (Delegate) new ApplyResourcesCompleteCallback(this.__Gen_Delegate_Imp20);
    if (type == typeof (System.Action<int, bool>))
      return (Delegate) new System.Action<int, bool>(this.__Gen_Delegate_Imp21);
    if (type == typeof (System.Action<int, int, Vector2>))
      return (Delegate) new System.Action<int, int, Vector2>(this.__Gen_Delegate_Imp22);
    if (type == typeof (System.Action<LayerType, bool>))
      return (Delegate) new System.Action<LayerType, bool>(this.__Gen_Delegate_Imp23);
    if (type == typeof (System.Action<object>))
      return (Delegate) new System.Action<object>(this.__Gen_Delegate_Imp24);
    if (type == typeof (System.Action<Exception>))
      return (Delegate) new System.Action<Exception>(this.__Gen_Delegate_Imp25);
    if (type == typeof (System.Action<int, Vector3>))
      return (Delegate) new System.Action<int, Vector3>(this.__Gen_Delegate_Imp26);
    if (type == typeof (UnityAction<bool>))
      return (Delegate) new UnityAction<bool>(this.__Gen_Delegate_Imp27);
    if (type == typeof (ApplicationBoolCallback))
      return (Delegate) new ApplicationBoolCallback(this.__Gen_Delegate_Imp27);
    if (type == typeof (CallBack<bool>))
      return (Delegate) new CallBack<bool>(this.__Gen_Delegate_Imp27);
    if (type == typeof (System.Action<bool>))
      return (Delegate) new System.Action<bool>(this.__Gen_Delegate_Imp27);
    if (type == typeof (VerifyResourcesCompleteCallback))
      return (Delegate) new VerifyResourcesCompleteCallback(this.__Gen_Delegate_Imp27);
    if (type == typeof (UnityAction<Vector2>))
      return (Delegate) new UnityAction<Vector2>(this.__Gen_Delegate_Imp28);
    if (type == typeof (AnimCustomMethodVector2))
      return (Delegate) new AnimCustomMethodVector2(this.__Gen_Delegate_Imp28);
    if (type == typeof (System.EventHandler))
      return (Delegate) new System.EventHandler(this.__Gen_Delegate_Imp29);
    if (type == typeof (System.Func<bool, Transform>))
      return (Delegate) new System.Func<bool, Transform>(this.__Gen_Delegate_Imp30);
    if (type == typeof (System.Func<int, RepeatedField<int>>))
      return (Delegate) new System.Func<int, RepeatedField<int>>(this.__Gen_Delegate_Imp31);
    if (type == typeof (System.Func<bool, string>))
      return (Delegate) new System.Func<bool, string>(this.__Gen_Delegate_Imp32);
    if (type == typeof (System.Func<string, int>))
      return (Delegate) new System.Func<string, int>(this.__Gen_Delegate_Imp33);
    if (type == typeof (System.Func<object>))
      return (Delegate) new System.Func<object>(this.__Gen_Delegate_Imp34);
    if (type == typeof (System.Func<int>))
      return (Delegate) new System.Func<int>(this.__Gen_Delegate_Imp35);
    if (type == typeof (System.Func<int, bool>))
      return (Delegate) new System.Func<int, bool>(this.__Gen_Delegate_Imp36);
    if (type == typeof (CondCheckSkillIDDelegate))
      return (Delegate) new CondCheckSkillIDDelegate(this.__Gen_Delegate_Imp36);
    if (type == typeof (CondCheckFrameIDDelegate))
      return (Delegate) new CondCheckFrameIDDelegate(this.__Gen_Delegate_Imp36);
    if (type == typeof (System.Func<int, int>))
      return (Delegate) new System.Func<int, int>(this.__Gen_Delegate_Imp37);
    if (type == typeof (System.Func<int, Transform>))
      return (Delegate) new System.Func<int, Transform>(this.__Gen_Delegate_Imp38);
    if (type == typeof (System.Func<int, List<int>>))
      return (Delegate) new System.Func<int, List<int>>(this.__Gen_Delegate_Imp39);
    if (type == typeof (System.Func<int, float>))
      return (Delegate) new System.Func<int, float>(this.__Gen_Delegate_Imp40);
    if (type == typeof (System.Action<int, LoopListViewItem2>))
      return (Delegate) new System.Action<int, LoopListViewItem2>(this.__Gen_Delegate_Imp41);
    if (type == typeof (System.Func<int, string>))
      return (Delegate) new System.Func<int, string>(this.__Gen_Delegate_Imp42);
    if (type == typeof (System.Func<LoopListView2, int, LoopListViewItem2>))
      return (Delegate) new System.Func<LoopListView2, int, LoopListViewItem2>(this.__Gen_Delegate_Imp43);
    if (type == typeof (System.Func<int, LoopListViewItem2>))
      return (Delegate) new System.Func<int, LoopListViewItem2>(this.__Gen_Delegate_Imp44);
    if (type == typeof (System.Func<int, ItemType, Dictionary<string, int>>))
      return (Delegate) new System.Func<int, ItemType, Dictionary<string, int>>(this.__Gen_Delegate_Imp45);
    if (type == typeof (System.Func<int, Dictionary<int, string>>))
      return (Delegate) new System.Func<int, Dictionary<int, string>>(this.__Gen_Delegate_Imp46);
    if (type == typeof (System.Func<int, int, Dictionary<int, string>>))
      return (Delegate) new System.Func<int, int, Dictionary<int, string>>(this.__Gen_Delegate_Imp47);
    if (type == typeof (System.Func<int, int, Dictionary<int, int>>))
      return (Delegate) new System.Func<int, int, Dictionary<int, int>>(this.__Gen_Delegate_Imp48);
    if (type == typeof (System.Func<CommonAccessoryType, int, int, int, Dictionary<int, int>>))
      return (Delegate) new System.Func<CommonAccessoryType, int, int, int, Dictionary<int, int>>(this.__Gen_Delegate_Imp49);
    if (type == typeof (System.Func<CommonAccessoryType, int, int, int, Dictionary<int, string>>))
      return (Delegate) new System.Func<CommonAccessoryType, int, int, int, Dictionary<int, string>>(this.__Gen_Delegate_Imp50);
    if (type == typeof (System.Func<CommonAccessoryType, int, int, int>))
      return (Delegate) new System.Func<CommonAccessoryType, int, int, int>(this.__Gen_Delegate_Imp51);
    if (type == typeof (System.Func<string, bool>))
      return (Delegate) new System.Func<string, bool>(this.__Gen_Delegate_Imp52);
    if (type == typeof (System.Action<LoadState>))
      return (Delegate) new System.Action<LoadState>(this.__Gen_Delegate_Imp53);
    if (type == typeof (OnRequestFinishedDelegate))
      return (Delegate) new OnRequestFinishedDelegate(this.__Gen_Delegate_Imp54);
    if (type == typeof (System.Func<int, int, (bool, GameObject)>))
      return (Delegate) new System.Func<int, int, (bool, GameObject)>(this.__Gen_Delegate_Imp55);
    if (type == typeof (System.Func<int, int, bool>))
      return (Delegate) new System.Func<int, int, bool>(this.__Gen_Delegate_Imp56);
    if (type == typeof (System.Func<ItemType, List<ItemData>>))
      return (Delegate) new System.Func<ItemType, List<ItemData>>(this.__Gen_Delegate_Imp57);
    if (type == typeof (System.Func<string, StatActionType, int>))
      return (Delegate) new System.Func<string, StatActionType, int>(this.__Gen_Delegate_Imp58);
    if (type == typeof (System.Func<long>))
      return (Delegate) new System.Func<long>(this.__Gen_Delegate_Imp59);
    if (type == typeof (InputEventHandle<UnityEngine.Event>))
      return (Delegate) new InputEventHandle<UnityEngine.Event>(this.__Gen_Delegate_Imp60);
    if (type == typeof (System.Func<int, int, Dictionary<int, float>, string>))
      return (Delegate) new System.Func<int, int, Dictionary<int, float>, string>(this.__Gen_Delegate_Imp61);
    if (type == typeof (System.Func<int, EventData>))
      return (Delegate) new System.Func<int, EventData>(this.__Gen_Delegate_Imp62);
    if (type == typeof (System.Func<int, Dictionary<int, TPS.Lua.StageEventInfo>>))
      return (Delegate) new System.Func<int, Dictionary<int, TPS.Lua.StageEventInfo>>(this.__Gen_Delegate_Imp63);
    if (type == typeof (System.Action<Vector3>))
      return (Delegate) new System.Action<Vector3>(this.__Gen_Delegate_Imp64);
    if (type == typeof (AnimCustomMethodVector3))
      return (Delegate) new AnimCustomMethodVector3(this.__Gen_Delegate_Imp64);
    if (type == typeof (System.Action<Vector3, Quaternion, TPS.RunTime.CreateBeObjectSuccessCallback>))
      return (Delegate) new System.Action<Vector3, Quaternion, TPS.RunTime.CreateBeObjectSuccessCallback>(this.__Gen_Delegate_Imp65);
    if (type == typeof (System.Action<string, UIShareLinkTMPInputField.ModInfo>))
      return (Delegate) new System.Action<string, UIShareLinkTMPInputField.ModInfo>(this.__Gen_Delegate_Imp66);
    if (type == typeof (System.Action<UIShareLinkTMPInputField.ModBuildInfo>))
      return (Delegate) new System.Action<UIShareLinkTMPInputField.ModBuildInfo>(this.__Gen_Delegate_Imp67);
    if (type == typeof (System.Action<UIShareLinkTMPInputField.FrameExteriorInfo>))
      return (Delegate) new System.Action<UIShareLinkTMPInputField.FrameExteriorInfo>(this.__Gen_Delegate_Imp68);
    if (type == typeof (System.Action<string, UIShareLinkTMPText.ModInfo>))
      return (Delegate) new System.Action<string, UIShareLinkTMPText.ModInfo>(this.__Gen_Delegate_Imp69);
    if (type == typeof (System.Action<UIShareLinkTMPText.ModBuildInfo>))
      return (Delegate) new System.Action<UIShareLinkTMPText.ModBuildInfo>(this.__Gen_Delegate_Imp70);
    if (type == typeof (System.Action<UIShareLinkTMPText.FrameExteriorInfo>))
      return (Delegate) new System.Action<UIShareLinkTMPText.FrameExteriorInfo>(this.__Gen_Delegate_Imp71);
    if (type == typeof (AnimCallBack))
      return (Delegate) new AnimCallBack(this.__Gen_Delegate_Imp72);
    if (type == typeof (EventHandle))
      return (Delegate) new EventHandle(this.__Gen_Delegate_Imp72);
    if (type == typeof (AnimCustomMethodVector4))
      return (Delegate) new AnimCustomMethodVector4(this.__Gen_Delegate_Imp73);
    if (type == typeof (System.Action<int, VolumeManager.VolumeConfig>))
      return (Delegate) new System.Action<int, VolumeManager.VolumeConfig>(this.__Gen_Delegate_Imp74);
    if (type == typeof (System.Action<PostProcessingLevel>))
      return (Delegate) new System.Action<PostProcessingLevel>(this.__Gen_Delegate_Imp75);
    if (type == typeof (InputUIEventLongPressCallBack))
      return (Delegate) new InputUIEventLongPressCallBack(this.__Gen_Delegate_Imp76);
    if (type == typeof (InputUIEventDoubleClickCallBack))
      return (Delegate) new InputUIEventDoubleClickCallBack(this.__Gen_Delegate_Imp76);
    if (type == typeof (InputUIEventDragCallBack))
      return (Delegate) new InputUIEventDragCallBack(this.__Gen_Delegate_Imp77);
    if (type == typeof (InputUIEventMouseCallBack))
      return (Delegate) new InputUIEventMouseCallBack(this.__Gen_Delegate_Imp77);
    if (type == typeof (UnityAction<PointerEventData>))
      return (Delegate) new UnityAction<PointerEventData>(this.__Gen_Delegate_Imp77);
    if (type == typeof (InputEventCallBack))
      return (Delegate) new InputEventCallBack(this.__Gen_Delegate_Imp78);
    if (type == typeof (InteractionSystem.InteractionDelegate))
      return (Delegate) new InteractionSystem.InteractionDelegate(this.__Gen_Delegate_Imp79);
    if (type == typeof (InteractionSystem.InteractionEventDelegate))
      return (Delegate) new InteractionSystem.InteractionEventDelegate(this.__Gen_Delegate_Imp80);
    if (type == typeof (BindingDescriptionList.NameFormatter))
      return (Delegate) new BindingDescriptionList.NameFormatter(this.__Gen_Delegate_Imp81);
    if (type == typeof (System.Func<FSM.Transition, bool>))
      return (Delegate) new System.Func<FSM.Transition, bool>(this.__Gen_Delegate_Imp82);
    if (type == typeof (System.Func<TransitionAfter, bool>))
      return (Delegate) new System.Func<TransitionAfter, bool>(this.__Gen_Delegate_Imp83);
    if (type == typeof (System.Func<TransitionAfterDynamic, float>))
      return (Delegate) new System.Func<TransitionAfterDynamic, float>(this.__Gen_Delegate_Imp84);
    if (type == typeof (System.Func<TransitionAfterDynamic, bool>))
      return (Delegate) new System.Func<TransitionAfterDynamic, bool>(this.__Gen_Delegate_Imp85);
    if (type == typeof (System.Func<UnityEngine.Object, Vector3, Quaternion, UnityEngine.Object>))
      return (Delegate) new System.Func<UnityEngine.Object, Vector3, Quaternion, UnityEngine.Object>(this.__Gen_Delegate_Imp86);
    if (type == typeof (System.Action<UnityEngine.Object>))
      return (Delegate) new System.Action<UnityEngine.Object>(this.__Gen_Delegate_Imp87);
    if (type == typeof (UnityAction<JahroViewManager.ConsoleViewStates>))
      return (Delegate) new UnityAction<JahroViewManager.ConsoleViewStates>(this.__Gen_Delegate_Imp88);
    if (type == typeof (System.Action<Rect, float>))
      return (Delegate) new System.Action<Rect, float>(this.__Gen_Delegate_Imp89);
    if (type == typeof (System.Action<GameObject>))
      return (Delegate) new System.Action<GameObject>(this.__Gen_Delegate_Imp90);
    if (type == typeof (System.Action<Vector3Int>))
      return (Delegate) new System.Action<Vector3Int>(this.__Gen_Delegate_Imp91);
    if (type == typeof (System.Func<RichSpecial, IEnumerator>))
      return (Delegate) new System.Func<RichSpecial, IEnumerator>(this.__Gen_Delegate_Imp92);
    if (type == typeof (MessageCallBack))
      return (Delegate) new MessageCallBack(this.__Gen_Delegate_Imp93);
    if (type == typeof (NetMessageCallBack))
      return (Delegate) new NetMessageCallBack(this.__Gen_Delegate_Imp94);
    if (type == typeof (System.Action<Vector3, Quaternion>))
      return (Delegate) new System.Action<Vector3, Quaternion>(this.__Gen_Delegate_Imp95);
    if (type == typeof (CommandMethodActionDelegate))
      return (Delegate) new CommandMethodActionDelegate(this.__Gen_Delegate_Imp96);
    if (type == typeof (AttrDelegate))
      return (Delegate) new AttrDelegate(this.__Gen_Delegate_Imp97);
    if (type == typeof (System.Action<EffectObject>))
      return (Delegate) new System.Action<EffectObject>(this.__Gen_Delegate_Imp98);
    if (type == typeof (LoadSuccessesCallBack))
      return (Delegate) new LoadSuccessesCallBack(this.__Gen_Delegate_Imp98);
    if (type == typeof (LoadSuccessesNextFrameCallBack))
      return (Delegate) new LoadSuccessesNextFrameCallBack(this.__Gen_Delegate_Imp98);
    if (type == typeof (System.Action<RuneType>))
      return (Delegate) new System.Action<RuneType>(this.__Gen_Delegate_Imp99);
    if (type == typeof (QuestActionDelegate))
      return (Delegate) new QuestActionDelegate(this.__Gen_Delegate_Imp100);
    if (type == typeof (System.Func<Vector3>))
      return (Delegate) new System.Func<Vector3>(this.__Gen_Delegate_Imp101);
    if (type == typeof (System.Action<HitFlyAdsorbedUnitState>))
      return (Delegate) new System.Action<HitFlyAdsorbedUnitState>(this.__Gen_Delegate_Imp102);
    if (type == typeof (RegAction))
      return (Delegate) new RegAction(this.__Gen_Delegate_Imp103);
    if (type == typeof (System.Func<bool>))
      return (Delegate) new System.Func<bool>(this.__Gen_Delegate_Imp104);
    if (type == typeof (System.Action<IObject3DLoad>))
      return (Delegate) new System.Action<IObject3DLoad>(this.__Gen_Delegate_Imp105);
    if (type == typeof (System.Action<TeamCharacterManager.TeamLoadRequest>))
      return (Delegate) new System.Action<TeamCharacterManager.TeamLoadRequest>(this.__Gen_Delegate_Imp106);
    if (type == typeof (TPS.RunTime.CreateBeObjectSuccessCallback))
      return (Delegate) new TPS.RunTime.CreateBeObjectSuccessCallback(this.__Gen_Delegate_Imp107);
    if (type == typeof (System.Action<BeObject>))
      return (Delegate) new System.Action<BeObject>(this.__Gen_Delegate_Imp107);
    if (type == typeof (System.Action<Material>))
      return (Delegate) new System.Action<Material>(this.__Gen_Delegate_Imp108);
    if (type == typeof (MadSprite.SetupShader))
      return (Delegate) new MadSprite.SetupShader(this.__Gen_Delegate_Imp108);
    if (type == typeof (System.Action<CharacterFrameComponent.FrameColorMatData>))
      return (Delegate) new System.Action<CharacterFrameComponent.FrameColorMatData>(this.__Gen_Delegate_Imp109);
    if (type == typeof (AsyncCallback))
      return (Delegate) new AsyncCallback(this.__Gen_Delegate_Imp110);
    if (type == typeof (System.Action<CommonEntityObject>))
      return (Delegate) new System.Action<CommonEntityObject>(this.__Gen_Delegate_Imp111);
    if (type == typeof (TPSFramework.CreateBeObjectSuccessCallback))
      return (Delegate) new TPSFramework.CreateBeObjectSuccessCallback(this.__Gen_Delegate_Imp111);
    if (type == typeof (System.Action<bool, int>))
      return (Delegate) new System.Action<bool, int>(this.__Gen_Delegate_Imp112);
    if (type == typeof (System.Action<int, GameObject>))
      return (Delegate) new System.Action<int, GameObject>(this.__Gen_Delegate_Imp113);
    if (type == typeof (System.Action<AnimationClip>))
      return (Delegate) new System.Action<AnimationClip>(this.__Gen_Delegate_Imp114);
    if (type == typeof (System.Func<UIArrowGuid, bool>))
      return (Delegate) new System.Func<UIArrowGuid, bool>(this.__Gen_Delegate_Imp115);
    if (type == typeof (FEasing.Function))
      return (Delegate) new FEasing.Function(this.__Gen_Delegate_Imp116);
    if (type == typeof (InputEventHandle<IInputEventBase>))
      return (Delegate) new InputEventHandle<IInputEventBase>(this.__Gen_Delegate_Imp117);
    if (type == typeof (InputEventHandle<InputUIOnClickEvent>))
      return (Delegate) new InputEventHandle<InputUIOnClickEvent>(this.__Gen_Delegate_Imp118);
    if (type == typeof (InputEventHandle<InputUISliderChangeEvent>))
      return (Delegate) new InputEventHandle<InputUISliderChangeEvent>(this.__Gen_Delegate_Imp119);
    if (type == typeof (InputEventHandle<InputUIToggleChangeEvent>))
      return (Delegate) new InputEventHandle<InputUIToggleChangeEvent>(this.__Gen_Delegate_Imp120);
    if (type == typeof (InputEventHandle<InputUIOnScrollEvent>))
      return (Delegate) new InputEventHandle<InputUIOnScrollEvent>(this.__Gen_Delegate_Imp121);
    if (type == typeof (InputEventHandle<InputUIOnBeginDragEvent>))
      return (Delegate) new InputEventHandle<InputUIOnBeginDragEvent>(this.__Gen_Delegate_Imp122);
    if (type == typeof (InputEventHandle<InputUIOnEndDragEvent>))
      return (Delegate) new InputEventHandle<InputUIOnEndDragEvent>(this.__Gen_Delegate_Imp123);
    if (type == typeof (InputEventHandle<InputUILongPressEvent>))
      return (Delegate) new InputEventHandle<InputUILongPressEvent>(this.__Gen_Delegate_Imp124);
    if (type == typeof (InputEventHandle<InputUIInputFieldEvent>))
      return (Delegate) new InputEventHandle<InputUIInputFieldEvent>(this.__Gen_Delegate_Imp125);
    if (type == typeof (InputEventHandle<InputUIInputEndEvent>))
      return (Delegate) new InputEventHandle<InputUIInputEndEvent>(this.__Gen_Delegate_Imp126);
    if (type == typeof (InputEventHandle<InputUIInputSelectEvent>))
      return (Delegate) new InputEventHandle<InputUIInputSelectEvent>(this.__Gen_Delegate_Imp127);
    if (type == typeof (InputEventHandle<InputUIDropDownEvent>))
      return (Delegate) new InputEventHandle<InputUIDropDownEvent>(this.__Gen_Delegate_Imp128);
    if (type == typeof (InputEventHandle<InputUIOnDragEvent>))
      return (Delegate) new InputEventHandle<InputUIOnDragEvent>(this.__Gen_Delegate_Imp129);
    if (type == typeof (InputEventHandle<InputUIOnMouseEvent>))
      return (Delegate) new InputEventHandle<InputUIOnMouseEvent>(this.__Gen_Delegate_Imp130);
    if (type == typeof (InputEventHandle<InputUIDoubleClickEvent>))
      return (Delegate) new InputEventHandle<InputUIDoubleClickEvent>(this.__Gen_Delegate_Imp131);
    if (type == typeof (InputEventHandle<InputUIOnRightClickEvent>))
      return (Delegate) new InputEventHandle<InputUIOnRightClickEvent>(this.__Gen_Delegate_Imp132);
    if (type == typeof (InputEventHandle<InputUICustomButtonEvent>))
      return (Delegate) new InputEventHandle<InputUICustomButtonEvent>(this.__Gen_Delegate_Imp133);
    if (type == typeof (InputEventHandle<InputUIHorizontalSelectorEvent>))
      return (Delegate) new InputEventHandle<InputUIHorizontalSelectorEvent>(this.__Gen_Delegate_Imp134);
    if (type == typeof (CallBack<Sprite>))
      return (Delegate) new CallBack<Sprite>(this.__Gen_Delegate_Imp135);
    if (type == typeof (System.Action<Sprite>))
      return (Delegate) new System.Action<Sprite>(this.__Gen_Delegate_Imp135);
    if (type == typeof (CallBack<Texture>))
      return (Delegate) new CallBack<Texture>(this.__Gen_Delegate_Imp136);
    if (type == typeof (LoadCallBack))
      return (Delegate) new LoadCallBack(this.__Gen_Delegate_Imp137);
    if (type == typeof (AssetBundleLoadCallBack))
      return (Delegate) new AssetBundleLoadCallBack(this.__Gen_Delegate_Imp138);
    if (type == typeof (EventHandler<DownloadAgentHelperUpdateBytesEventArgs>))
      return (Delegate) new EventHandler<DownloadAgentHelperUpdateBytesEventArgs>(this.__Gen_Delegate_Imp139);
    if (type == typeof (EventHandler<DownloadAgentHelperUpdateLengthEventArgs>))
      return (Delegate) new EventHandler<DownloadAgentHelperUpdateLengthEventArgs>(this.__Gen_Delegate_Imp140);
    if (type == typeof (EventHandler<DownloadAgentHelperCompleteEventArgs>))
      return (Delegate) new EventHandler<DownloadAgentHelperCompleteEventArgs>(this.__Gen_Delegate_Imp141);
    if (type == typeof (EventHandler<DownloadAgentHelperErrorEventArgs>))
      return (Delegate) new EventHandler<DownloadAgentHelperErrorEventArgs>(this.__Gen_Delegate_Imp142);
    if (type == typeof (EventHandler<GameEventArgs>))
      return (Delegate) new EventHandler<GameEventArgs>(this.__Gen_Delegate_Imp143);
    if (type == typeof (System.Predicate<ObjectPoolBase>))
      return (Delegate) new System.Predicate<ObjectPoolBase>(this.__Gen_Delegate_Imp144);
    if (type == typeof (EventHandler<LoadResourceAgentHelperUpdateEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperUpdateEventArgs>(this.__Gen_Delegate_Imp145);
    if (type == typeof (EventHandler<LoadResourceAgentHelperReadFileCompleteEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperReadFileCompleteEventArgs>(this.__Gen_Delegate_Imp146);
    if (type == typeof (EventHandler<LoadResourceAgentHelperReadBytesCompleteEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperReadBytesCompleteEventArgs>(this.__Gen_Delegate_Imp147);
    if (type == typeof (EventHandler<LoadResourceAgentHelperParseBytesCompleteEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperParseBytesCompleteEventArgs>(this.__Gen_Delegate_Imp148);
    if (type == typeof (EventHandler<LoadResourceAgentHelperLoadCompleteEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperLoadCompleteEventArgs>(this.__Gen_Delegate_Imp149);
    if (type == typeof (EventHandler<LoadResourceAgentHelperErrorEventArgs>))
      return (Delegate) new EventHandler<LoadResourceAgentHelperErrorEventArgs>(this.__Gen_Delegate_Imp150);
    if (type == typeof (EventHandler<ResourceVerifyStartEventArgs>))
      return (Delegate) new EventHandler<ResourceVerifyStartEventArgs>(this.__Gen_Delegate_Imp151);
    if (type == typeof (EventHandler<ResourceVerifySuccessEventArgs>))
      return (Delegate) new EventHandler<ResourceVerifySuccessEventArgs>(this.__Gen_Delegate_Imp152);
    if (type == typeof (EventHandler<ResourceVerifyFailureEventArgs>))
      return (Delegate) new EventHandler<ResourceVerifyFailureEventArgs>(this.__Gen_Delegate_Imp153);
    if (type == typeof (EventHandler<ResourceApplyStartEventArgs>))
      return (Delegate) new EventHandler<ResourceApplyStartEventArgs>(this.__Gen_Delegate_Imp154);
    if (type == typeof (EventHandler<ResourceApplySuccessEventArgs>))
      return (Delegate) new EventHandler<ResourceApplySuccessEventArgs>(this.__Gen_Delegate_Imp155);
    if (type == typeof (EventHandler<ResourceApplyFailureEventArgs>))
      return (Delegate) new EventHandler<ResourceApplyFailureEventArgs>(this.__Gen_Delegate_Imp156);
    if (type == typeof (EventHandler<ResourceUpdateStartEventArgs>))
      return (Delegate) new EventHandler<ResourceUpdateStartEventArgs>(this.__Gen_Delegate_Imp157);
    if (type == typeof (EventHandler<ResourceUpdateChangedEventArgs>))
      return (Delegate) new EventHandler<ResourceUpdateChangedEventArgs>(this.__Gen_Delegate_Imp158);
    if (type == typeof (EventHandler<ResourceUpdateSuccessEventArgs>))
      return (Delegate) new EventHandler<ResourceUpdateSuccessEventArgs>(this.__Gen_Delegate_Imp159);
    if (type == typeof (EventHandler<ResourceUpdateFailureEventArgs>))
      return (Delegate) new EventHandler<ResourceUpdateFailureEventArgs>(this.__Gen_Delegate_Imp160);
    if (type == typeof (EventHandler<ResourceUpdateAllCompleteEventArgs>))
      return (Delegate) new EventHandler<ResourceUpdateAllCompleteEventArgs>(this.__Gen_Delegate_Imp161);
    if (type == typeof (DecryptResourceCallback))
      return (Delegate) new DecryptResourceCallback(this.__Gen_Delegate_Imp162);
    if (type == typeof (CheckResourcesCompleteCallback))
      return (Delegate) new CheckResourcesCompleteCallback(this.__Gen_Delegate_Imp163);
    if (type == typeof (UpdateResourcesCompleteCallback))
      return (Delegate) new UpdateResourcesCompleteCallback(this.__Gen_Delegate_Imp164);
    if (type == typeof (EventHandler<ResetSoundAgentEventArgs>))
      return (Delegate) new EventHandler<ResetSoundAgentEventArgs>(this.__Gen_Delegate_Imp165);
    if (type == typeof (EventHandler<WebRequestAgentHelperCompleteEventArgs>))
      return (Delegate) new EventHandler<WebRequestAgentHelperCompleteEventArgs>(this.__Gen_Delegate_Imp166);
    if (type == typeof (EventHandler<WebRequestAgentHelperErrorEventArgs>))
      return (Delegate) new EventHandler<WebRequestAgentHelperErrorEventArgs>(this.__Gen_Delegate_Imp167);
    if (type == typeof (System.Action<ResourceLoadInfo>))
      return (Delegate) new System.Action<ResourceLoadInfo>(this.__Gen_Delegate_Imp168);
    if (type == typeof (System.Action<UITextDamage>))
      return (Delegate) new System.Action<UITextDamage>(this.__Gen_Delegate_Imp169);
    if (type == typeof (System.Action<Animator>))
      return (Delegate) new System.Action<Animator>(this.__Gen_Delegate_Imp170);
    if (type == typeof (System.Action<List<Transform>>))
      return (Delegate) new System.Action<List<Transform>>(this.__Gen_Delegate_Imp171);
    if (type == typeof (System.Action<Transform>))
      return (Delegate) new System.Action<Transform>(this.__Gen_Delegate_Imp172);
    if (type == typeof (SkillUIBase.LoadCallBack))
      return (Delegate) new SkillUIBase.LoadCallBack(this.__Gen_Delegate_Imp172);
    if (type == typeof (System.Action<MadSprite>))
      return (Delegate) new System.Action<MadSprite>(this.__Gen_Delegate_Imp173);
    if (type == typeof (MadPanel.Event1<MadSprite>))
      return (Delegate) new MadPanel.Event1<MadSprite>(this.__Gen_Delegate_Imp173);
    if (type == typeof (MadSprite.Action))
      return (Delegate) new MadSprite.Action(this.__Gen_Delegate_Imp173);
    if (type == typeof (MadiTween.EasingFunction))
      return (Delegate) new MadiTween.EasingFunction(this.__Gen_Delegate_Imp174);
    if (type == typeof (System.Func<float, float, float, float>))
      return (Delegate) new System.Func<float, float, float, float>(this.__Gen_Delegate_Imp174);
    if (type == typeof (GamepadManager.OnDisconnectionCallback))
      return (Delegate) new GamepadManager.OnDisconnectionCallback(this.__Gen_Delegate_Imp175);
    if (type == typeof (GamepadManager.OnConnectionChnageCallback))
      return (Delegate) new GamepadManager.OnConnectionChnageCallback(this.__Gen_Delegate_Imp176);
    if (type == typeof (EventHandler<BGLiCurveChangedArgs>))
      return (Delegate) new EventHandler<BGLiCurveChangedArgs>(this.__Gen_Delegate_Imp177);
    if (type == typeof (EventHandler<BGLiCurveChangedArgs.BeforeChange>))
      return (Delegate) new EventHandler<BGLiCurveChangedArgs.BeforeChange>(this.__Gen_Delegate_Imp178);
    if (type == typeof (BGLiCurve.IterationCallback))
      return (Delegate) new BGLiCurve.IterationCallback(this.__Gen_Delegate_Imp179);
    if (type == typeof (EventHandler<BGCurveChangedArgs>))
      return (Delegate) new EventHandler<BGCurveChangedArgs>(this.__Gen_Delegate_Imp180);
    if (type == typeof (EventHandler<BGCurveChangedArgs.BeforeChange>))
      return (Delegate) new EventHandler<BGCurveChangedArgs.BeforeChange>(this.__Gen_Delegate_Imp181);
    if (type == typeof (BGCurve.IterationCallback))
      return (Delegate) new BGCurve.IterationCallback(this.__Gen_Delegate_Imp182);
    if (type == typeof (System.Func<Quaternion, Quaternion, float, Quaternion>))
      return (Delegate) new System.Func<Quaternion, Quaternion, float, Quaternion>(this.__Gen_Delegate_Imp183);
    if (type == typeof (System.Func<Vector3, Vector3, float, Vector3>))
      return (Delegate) new System.Func<Vector3, Vector3, float, Vector3>(this.__Gen_Delegate_Imp184);
    if (type == typeof (System.Func<Color, Color, float, Color>))
      return (Delegate) new System.Func<Color, Color, float, Color>(this.__Gen_Delegate_Imp185);
    if (type == typeof (EventHandler<BGCcCursorChangeLinear.PointReachedArgs>))
      return (Delegate) new EventHandler<BGCcCursorChangeLinear.PointReachedArgs>(this.__Gen_Delegate_Imp186);
    if (type == typeof (UnityEngine.UI.Extensions.EasingCore.EasingFunction))
      return (Delegate) new UnityEngine.UI.Extensions.EasingCore.EasingFunction(this.__Gen_Delegate_Imp187);
    if (type == typeof (CreateSurfaceSuccessCallback))
      return (Delegate) new CreateSurfaceSuccessCallback(this.__Gen_Delegate_Imp188);
    if (type == typeof (IOSPurchaseResultCallback))
      return (Delegate) new IOSPurchaseResultCallback(this.__Gen_Delegate_Imp189);
    if (type == typeof (System.Action<ShopDisplayEntityData>))
      return (Delegate) new System.Action<ShopDisplayEntityData>(this.__Gen_Delegate_Imp190);
    if (type == typeof (System.Action<TeamEntityData>))
      return (Delegate) new System.Action<TeamEntityData>(this.__Gen_Delegate_Imp191);
    if (type == typeof (System.Action<MultiplayerRoomState>))
      return (Delegate) new System.Action<MultiplayerRoomState>(this.__Gen_Delegate_Imp192);
    if (type == typeof (System.Action<NetworkedEntity, EnemyUnit>))
      return (Delegate) new System.Action<NetworkedEntity, EnemyUnit>(this.__Gen_Delegate_Imp193);
    if (type == typeof (System.Action<NetworkedEntity, PlayerUnit>))
      return (Delegate) new System.Action<NetworkedEntity, PlayerUnit>(this.__Gen_Delegate_Imp194);
    if (type == typeof (System.Action<InputFrameData>))
      return (Delegate) new System.Action<InputFrameData>(this.__Gen_Delegate_Imp195);
    if (type == typeof (LuaEnv.CustomLoader))
      return (Delegate) new LuaEnv.CustomLoader(this.__Gen_Delegate_Imp196);
    if (type == typeof (MessageHandler))
      return (Delegate) new MessageHandler(this.__Gen_Delegate_Imp197);
    if (type == typeof (InputEventHandle<InputNetworkConnectStatusEvent>))
      return (Delegate) new InputEventHandle<InputNetworkConnectStatusEvent>(this.__Gen_Delegate_Imp198);
    if (type == typeof (EventHandler<OpenLuaWindowSuccessEventArgs>))
      return (Delegate) new EventHandler<OpenLuaWindowSuccessEventArgs>(this.__Gen_Delegate_Imp199);
    if (type == typeof (System.Action<BaseObject>))
      return (Delegate) new System.Action<BaseObject>(this.__Gen_Delegate_Imp200);
    if (type == typeof (System.Action<PlayableDirector>))
      return (Delegate) new System.Action<PlayableDirector>(this.__Gen_Delegate_Imp201);
    if (type == typeof (System.Action<SpawnerBase>))
      return (Delegate) new System.Action<SpawnerBase>(this.__Gen_Delegate_Imp202);
    if (type == typeof (System.Action<string, BeObject, bool>))
      return (Delegate) new System.Action<string, BeObject, bool>(this.__Gen_Delegate_Imp203);
    if (type == typeof (System.Action<ChatShortcutAsset>))
      return (Delegate) new System.Action<ChatShortcutAsset>(this.__Gen_Delegate_Imp204);
    if (type == typeof (System.Action<VideoPlayer>))
      return (Delegate) new System.Action<VideoPlayer>(this.__Gen_Delegate_Imp205);
    if (type == typeof (ActionRef<EntityMetaInfo, EntityComposer>))
      return (Delegate) new ActionRef<EntityMetaInfo, EntityComposer>(this.__Gen_Delegate_Imp206);
    if (type == typeof (System.Action<BuffUnit>))
      return (Delegate) new System.Action<BuffUnit>(this.__Gen_Delegate_Imp207);
    if (type == typeof (System.Action<DamageProcessInfo>))
      return (Delegate) new System.Action<DamageProcessInfo>(this.__Gen_Delegate_Imp208);
    if (type == typeof (System.Action<ResourceType, UnityEngine.Object>))
      return (Delegate) new System.Action<ResourceType, UnityEngine.Object>(this.__Gen_Delegate_Imp209);
    if (type == typeof (System.Action<CharacterObject>))
      return (Delegate) new System.Action<CharacterObject>(this.__Gen_Delegate_Imp210);
    if (type == typeof (System.Func<EnemyUnit, bool>))
      return (Delegate) new System.Func<EnemyUnit, bool>(this.__Gen_Delegate_Imp211);
    if (type == typeof (System.Action<WaveSpawnerAsset>))
      return (Delegate) new System.Action<WaveSpawnerAsset>(this.__Gen_Delegate_Imp212);
    if (type == typeof (System.Action<OneTouchDrawAsset>))
      return (Delegate) new System.Action<OneTouchDrawAsset>(this.__Gen_Delegate_Imp213);
    if (type == typeof (System.Action<LockPickingAsset>))
      return (Delegate) new System.Action<LockPickingAsset>(this.__Gen_Delegate_Imp214);
    if (type == typeof (System.Action<TrainingUnit>))
      return (Delegate) new System.Action<TrainingUnit>(this.__Gen_Delegate_Imp215);
    if (type == typeof (System.Action<TimelineAsset>))
      return (Delegate) new System.Action<TimelineAsset>(this.__Gen_Delegate_Imp216);
    if (type == typeof (TimelineManager.TimelineWithDialogueTypeDelegateEvent))
      return (Delegate) new TimelineManager.TimelineWithDialogueTypeDelegateEvent(this.__Gen_Delegate_Imp217);
    if (type == typeof (System.Action<VideoClip>))
      return (Delegate) new System.Action<VideoClip>(this.__Gen_Delegate_Imp218);
    if (type == typeof (CallBack<SkillButtonUIBase>))
      return (Delegate) new CallBack<SkillButtonUIBase>(this.__Gen_Delegate_Imp219);
    if (type == typeof (System.Func<GameObject, StepCheatItem>))
      return (Delegate) new System.Func<GameObject, StepCheatItem>(this.__Gen_Delegate_Imp220);
    if (type == typeof (InvokeAction))
      return (Delegate) new InvokeAction(this.__Gen_Delegate_Imp221);
    if (type == typeof (QuestUpdateEvent))
      return (Delegate) new QuestUpdateEvent(this.__Gen_Delegate_Imp222);
    if (type == typeof (System.Action<EnemyGroupAsset, int>))
      return (Delegate) new System.Action<EnemyGroupAsset, int>(this.__Gen_Delegate_Imp223);
    if (type == typeof (System.Action<GateObject>))
      return (Delegate) new System.Action<GateObject>(this.__Gen_Delegate_Imp224);
    if (type == typeof (System.Action<HitFlyAdsorbedUnitState, Vector3>))
      return (Delegate) new System.Action<HitFlyAdsorbedUnitState, Vector3>(this.__Gen_Delegate_Imp225);
    if (type == typeof (System.Action<EntityUnit>))
      return (Delegate) new System.Action<EntityUnit>(this.__Gen_Delegate_Imp226);
    if (type == typeof (CalculateOperateDelegateEvent))
      return (Delegate) new CalculateOperateDelegateEvent(this.__Gen_Delegate_Imp227);
    if (type == typeof (System.Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3>))
      return (Delegate) new System.Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3>(this.__Gen_Delegate_Imp228);
    if (type == typeof (System.Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion>))
      return (Delegate) new System.Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion>(this.__Gen_Delegate_Imp229);
    if (type == typeof (ReflectProjectile.DelegateGetTargetList))
      return (Delegate) new ReflectProjectile.DelegateGetTargetList(this.__Gen_Delegate_Imp230);
    if (type == typeof (System.Action<EnergyBarBase>))
      return (Delegate) new System.Action<EnergyBarBase>(this.__Gen_Delegate_Imp231);
    return type == typeof (TouchControl.HitPool.TouchControlFilterFunc) ? (Delegate) new TouchControl.HitPool.TouchControlFilterFunc(this.__Gen_Delegate_Imp232) : (Delegate) null;
  }

  public void PCall(IntPtr L, int nArgs, int nResults, int errFunc)
  {
    if (XLua.LuaDLL.Lua.lua_pcall(L, nArgs, nResults, errFunc) == 0)
      return;
    this.luaEnv.ThrowExceptionFromError(errFunc - 1);
  }

  public void Action()
  {
    IntPtr l = this.luaEnv.L;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 0, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    XLua.LuaDLL.Lua.lua_settop(l, num);
  }

  public void Action<T1>(T1 p1)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    IntPtr L = l;
    T1 v = p1;
    translator.PushByType<T1>(L, v);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 1, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    XLua.LuaDLL.Lua.lua_settop(l, num);
  }

  public void Action<T1, T2>(T1 p1, T2 p2)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 2, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    XLua.LuaDLL.Lua.lua_settop(l, num);
  }

  public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    translator.PushByType<T3>(l, p3);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 3, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    XLua.LuaDLL.Lua.lua_settop(l, num);
  }

  public void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    translator.PushByType<T3>(l, p3);
    translator.PushByType<T4>(l, p4);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 4, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    XLua.LuaDLL.Lua.lua_settop(l, num);
  }

  public TResult Func<TResult>()
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 0, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      XLua.LuaDLL.Lua.lua_settop(l, num);
    }
    return v;
  }

  public TResult Func<T1, TResult>(T1 p1)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 1, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      XLua.LuaDLL.Lua.lua_settop(l, num);
    }
    return v;
  }

  public TResult Func<T1, T2, TResult>(T1 p1, T2 p2)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 2, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      XLua.LuaDLL.Lua.lua_settop(l, num);
    }
    return v;
  }

  public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    translator.PushByType<T3>(l, p3);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 3, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      XLua.LuaDLL.Lua.lua_settop(l, num);
    }
    return v;
  }

  public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = XLua.LuaDLL.Lua.lua_gettop(l);
    int errfunc = XLua.LuaDLL.Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    XLua.LuaDLL.Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, p1);
    translator.PushByType<T2>(l, p2);
    translator.PushByType<T3>(l, p3);
    translator.PushByType<T4>(l, p4);
    if (XLua.LuaDLL.Lua.lua_pcall(l, 4, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      XLua.LuaDLL.Lua.lua_settop(l, num);
    }
    return v;
  }
}
