// Decompiled with JetBrains decompiler
// Type: CharacterAccessoryMatCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;

#nullable disable
public class CharacterAccessoryMatCtrl
{
  private Dictionary<int, List<CharacterFrameComponent.FrameColorMatData>> accessoryDataDict;
  private Transform root;

  public CharacterAccessoryMatCtrl(Transform rootObj)
  {
    this.root = rootObj;
    this.accessoryDataDict = new Dictionary<int, List<CharacterFrameComponent.FrameColorMatData>>();
  }

  public void ForEach(
    AccessoryType type,
    Action<CharacterFrameComponent.FrameColorMatData> action)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList1;
    if ((type & AccessoryType.Frame) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(4096 /*0x1000*/, out frameColorMatDataList1) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList1))
    {
      for (int index = 0; index < frameColorMatDataList1.Count; ++index)
        action(frameColorMatDataList1[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList2;
    if ((type & AccessoryType.Cloak) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(4, out frameColorMatDataList2) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList2))
    {
      for (int index = 0; index < frameColorMatDataList2.Count; ++index)
        action(frameColorMatDataList2[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList3;
    if ((type & AccessoryType.Helmet) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(2, out frameColorMatDataList3) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList3))
    {
      for (int index = 0; index < frameColorMatDataList3.Count; ++index)
        action(frameColorMatDataList3[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList4;
    if ((type & AccessoryType.Tail) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(1, out frameColorMatDataList4) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList4))
    {
      for (int index = 0; index < frameColorMatDataList4.Count; ++index)
        action(frameColorMatDataList4[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList5;
    if ((type & AccessoryType.Circlet) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(8, out frameColorMatDataList5) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList5))
    {
      for (int index = 0; index < frameColorMatDataList5.Count; ++index)
        action(frameColorMatDataList5[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList6;
    if ((type & AccessoryType.Afterimage) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(16 /*0x10*/, out frameColorMatDataList6) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList6))
    {
      for (int index = 0; index < frameColorMatDataList6.Count; ++index)
        action(frameColorMatDataList6[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList7;
    if ((type & AccessoryType.Suspension) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(32 /*0x20*/, out frameColorMatDataList7) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList7))
    {
      for (int index = 0; index < frameColorMatDataList7.Count; ++index)
        action(frameColorMatDataList7[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList8;
    if ((type & AccessoryType.Wing) != (AccessoryType) 0 && this.accessoryDataDict.TryGetValue(128 /*0x80*/, out frameColorMatDataList8) && !LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList8))
    {
      for (int index = 0; index < frameColorMatDataList8.Count; ++index)
        action(frameColorMatDataList8[index]);
    }
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList9;
    if ((type & AccessoryType.Phantom) == (AccessoryType) 0 || !this.accessoryDataDict.TryGetValue(64 /*0x40*/, out frameColorMatDataList9) || LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList9))
      return;
    for (int index = 0; index < frameColorMatDataList9.Count; ++index)
      action(frameColorMatDataList9[index]);
  }

  public void AddRenderer(
    AccessoryType type,
    Renderer render,
    CharacterFrameComponent.MatCacheType addType)
  {
    if (!(bool) (UnityEngine.Object) render)
      return;
    Material[] materials = render.materials;
    if (materials == null || materials.Length == 0)
      return;
    foreach (Material mat in materials)
    {
      if ((bool) (UnityEngine.Object) mat)
      {
        CharacterFrameComponent.FrameColorMatData frameColorMatData = new CharacterFrameComponent.FrameColorMatData(render, mat, addType);
        this.SetNewMaterialColor(type, frameColorMatData);
        if ((type & AccessoryType.All) != (AccessoryType) 0)
          this.SetNewAdvanceMaterial(type, frameColorMatData);
        List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
        if (!this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || frameColorMatDataList == null)
        {
          frameColorMatDataList = new List<CharacterFrameComponent.FrameColorMatData>();
          this.accessoryDataDict[(int) type] = frameColorMatDataList;
        }
        frameColorMatDataList.Add(frameColorMatData);
        this.SetSpecialMatProperty(frameColorMatData);
      }
    }
  }

  public void RmvRendererCache(AccessoryType type, Renderer[] renderers)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (LinqExtensions.IsNullOrEmpty<Renderer>((IList<Renderer>) renderers) || !this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || frameColorMatDataList == null)
      return;
    for (int index = frameColorMatDataList.Count - 1; index >= 0; --index)
    {
      Renderer renderer = frameColorMatDataList[index].renderer;
      if (!((UnityEngine.Object) renderer == (UnityEngine.Object) null) && ((IEnumerable<Renderer>) renderers).Contains<Renderer>(renderer))
      {
        this.RmvSpecialMatProperty(frameColorMatDataList[index]);
        frameColorMatDataList[index].Dispose();
        frameColorMatDataList.RemoveAt(index);
      }
    }
  }

  public void RmvAllAccTypeRendererCache(AccessoryType type)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (!this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || frameColorMatDataList == null)
      return;
    for (int index = frameColorMatDataList.Count - 1; index >= 0; --index)
    {
      if (!((UnityEngine.Object) frameColorMatDataList[index].renderer == (UnityEngine.Object) null))
      {
        this.RmvSpecialMatProperty(frameColorMatDataList[index]);
        frameColorMatDataList[index].Dispose();
        frameColorMatDataList.RemoveAt(index);
      }
    }
  }

  public void RmvAllDynamicAccTypeRendererCache(AccessoryType type)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (!this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || frameColorMatDataList == null)
      return;
    for (int index = frameColorMatDataList.Count - 1; index >= 0; --index)
    {
      if (frameColorMatDataList[index].matCacheType == CharacterFrameComponent.MatCacheType.Dynamic && !((UnityEngine.Object) frameColorMatDataList[index].renderer == (UnityEngine.Object) null))
      {
        this.RmvSpecialMatProperty(frameColorMatDataList[index]);
        frameColorMatDataList[index].Dispose();
        frameColorMatDataList.RemoveAt(index);
      }
    }
  }

  private void SetNewMaterialColor(
    AccessoryType type,
    CharacterFrameComponent.FrameColorMatData matData)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (!this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList) || type != AccessoryType.Frame)
      return;
    for (int areaID = 1; areaID <= 7; ++areaID)
    {
      string proName;
      if (Singleton<CharacterFrameColorMgr>.instance.Area2Property(areaID, out proName))
      {
        foreach (CharacterFrameComponent.FrameColorMatData frameColorMatData in frameColorMatDataList)
        {
          Color color;
          if (frameColorMatData != null && frameColorMatData.GetCurrentColor(proName, out color))
          {
            matData.ChangeMatColor(proName, color);
            break;
          }
        }
      }
    }
  }

  private void SetNewAdvanceMaterial(
    AccessoryType type,
    CharacterFrameComponent.FrameColorMatData matData)
  {
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (!this.accessoryDataDict.TryGetValue((int) type, out frameColorMatDataList) || LinqExtensions.IsNullOrEmpty<CharacterFrameComponent.FrameColorMatData>((IList<CharacterFrameComponent.FrameColorMatData>) frameColorMatDataList))
      return;
    for (int areaID = 1; areaID <= 7; ++areaID)
    {
      foreach (CharacterFrameComponent.FrameColorMatData frameColorMatData in frameColorMatDataList)
      {
        int channelVal;
        int channelSubVal;
        int channelBlendVal;
        float colorNormalVal;
        float colorOffsetVal;
        Color colorA;
        Color colorB;
        Color colorC;
        if (frameColorMatData != null && frameColorMatData.GetAdvanceColor(areaID, out channelVal, out channelSubVal, out channelBlendVal, out colorNormalVal, out colorOffsetVal, out colorA, out colorB, out colorC))
        {
          matData.ChangeAdvanceMatColor(areaID, channelVal, channelSubVal, channelBlendVal, colorNormalVal, colorOffsetVal, colorA, colorB, colorC);
          break;
        }
      }
    }
  }

  private void SetSpecialMatProperty(
    CharacterFrameComponent.FrameColorMatData frameColorMatData)
  {
    if (!(bool) (UnityEngine.Object) this.root || !(this.root.transform.GetComponent<UIObject3DObjectBase>() is TeamEntityObj) || frameColorMatData == null)
      return;
    frameColorMatData.ChangeMatFloat(TeamCharacterManager.TeamLightShaderProperty, 1f);
  }

  private void RmvSpecialMatProperty(
    CharacterFrameComponent.FrameColorMatData frameColorMatData)
  {
    if (!(bool) (UnityEngine.Object) this.root || !(this.root.transform.GetComponent<UIObject3DObjectBase>() is TeamEntityObj) || frameColorMatData == null)
      return;
    frameColorMatData.ChangeMatFloat(TeamCharacterManager.TeamLightShaderProperty, 0.0f);
  }

  public void ChangeCloakMat(Material mat)
  {
    this.ForEach(AccessoryType.Cloak, (Action<CharacterFrameComponent.FrameColorMatData>) (x => x?.Dispose()));
    List<CharacterFrameComponent.FrameColorMatData> frameColorMatDataList;
    if (this.accessoryDataDict.TryGetValue(4, out frameColorMatDataList))
    {
      frameColorMatDataList.Clear();
    }
    else
    {
      frameColorMatDataList = new List<CharacterFrameComponent.FrameColorMatData>();
      this.accessoryDataDict[4] = frameColorMatDataList;
    }
    CharacterFrameComponent.FrameColorMatData frameColorMatData = new CharacterFrameComponent.FrameColorMatData((Renderer) null, mat, CharacterFrameComponent.MatCacheType.Dynamic);
    frameColorMatDataList.Add(frameColorMatData);
    this.SetSpecialMatProperty(frameColorMatData);
  }

  public void Dispose()
  {
    this.ForEach(AccessoryType.All, (Action<CharacterFrameComponent.FrameColorMatData>) (x =>
    {
      if (x == null)
        return;
      this.RmvSpecialMatProperty(x);
      x.Dispose();
    }));
    foreach (KeyValuePair<int, List<CharacterFrameComponent.FrameColorMatData>> keyValuePair in this.accessoryDataDict)
      keyValuePair.Value?.Clear();
  }
}
