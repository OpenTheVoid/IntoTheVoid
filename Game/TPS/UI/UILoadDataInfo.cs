// Decompiled with JetBrains decompiler
// Type: TPS.UI.UILoadDataInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UILoadDataInfo : IReference
{
  public uint m_serialID { private set; get; }

  public int m_windowID { private set; get; }

  public Action<uint, GameObject> m_callBack { private set; get; }

  public GameObject m_parentRoot { private set; get; }

  public bool m_IsActive { private set; get; }

  public UILoadDataInfo() => this.Clear();

  public static UILoadDataInfo Create(
    uint serialId,
    Action<uint, GameObject> callBack,
    GameObject parent,
    bool isActive,
    int windowID = -1)
  {
    UILoadDataInfo uiLoadDataInfo = ReferencePool.Acquire<UILoadDataInfo>();
    uiLoadDataInfo.m_serialID = serialId;
    uiLoadDataInfo.m_callBack = callBack;
    uiLoadDataInfo.m_parentRoot = parent;
    uiLoadDataInfo.m_IsActive = isActive;
    uiLoadDataInfo.m_windowID = windowID;
    return uiLoadDataInfo;
  }

  public static UILoadDataInfo PreloadCreate(
    uint serialId,
    int windowID,
    Action<uint, GameObject> callBack)
  {
    UILoadDataInfo uiLoadDataInfo = ReferencePool.Acquire<UILoadDataInfo>();
    uiLoadDataInfo.m_serialID = serialId;
    uiLoadDataInfo.m_callBack = callBack;
    uiLoadDataInfo.m_windowID = windowID;
    return uiLoadDataInfo;
  }

  public void Clear()
  {
    this.m_serialID = 0U;
    this.m_callBack = (Action<uint, GameObject>) null;
    this.m_parentRoot = (GameObject) null;
    this.m_IsActive = false;
    this.m_windowID = -1;
  }
}
