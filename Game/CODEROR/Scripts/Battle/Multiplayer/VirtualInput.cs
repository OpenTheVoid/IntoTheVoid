// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.VirtualInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using Opsive.UltimateCharacterController.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class VirtualInput : PlayerInput
{
  private InputFrameData inputFrameData;

  public void GetFirePosition(out Vector3 pos, out Vector3 rot)
  {
    if (this.inputFrameData == null)
    {
      pos = new Vector3();
      rot = new Vector3();
    }
    else
    {
      pos = this.inputFrameData.firePosition;
      rot = this.inputFrameData.fireRotation;
    }
  }

  public void GetCamPosition(out Vector3 pos, out Vector3 rot)
  {
    if (this.inputFrameData == null)
    {
      pos = new Vector3();
      rot = new Vector3();
    }
    else
    {
      pos = this.inputFrameData.camLocalPos;
      rot = this.inputFrameData.camRot;
    }
  }

  public void GetCrossHairDir(out Vector3 dir)
  {
    if (this.inputFrameData == null)
      dir = new Vector3();
    else
      dir = this.inputFrameData.crossHairDir;
  }

  protected override float GetAxisRawInternal(string name)
  {
    if (this.inputFrameData == null)
      return 0.0f;
    float axisRawInternal = 0.0f;
    if (name == this.m_HorizontalLookInputName)
      axisRawInternal = this.inputFrameData.mouseX;
    else if (name == this.m_VerticalLookInputName)
    {
      axisRawInternal = this.inputFrameData.mouseY;
    }
    else
    {
      switch (name)
      {
        case "Horizontal":
          axisRawInternal = this.inputFrameData.hors;
          break;
        case "Vertical":
          axisRawInternal = this.inputFrameData.vers;
          break;
      }
    }
    return axisRawInternal;
  }

  public void Take(InputFrameData data)
  {
    if (this.inputFrameData == null)
    {
      this.inputFrameData = data;
    }
    else
    {
      Dictionary<string, int> dictionary = new Dictionary<string, int>();
      if (this.inputFrameData.buttonState != null)
      {
        foreach (KeyValuePair<string, int> keyValuePair in this.inputFrameData.buttonState)
          dictionary[keyValuePair.Key] = keyValuePair.Value;
      }
      this.inputFrameData = data;
      foreach (KeyValuePair<string, int> keyValuePair in data.buttonState)
        dictionary[keyValuePair.Key] = keyValuePair.Value;
      this.inputFrameData.buttonState = dictionary;
    }
  }

  protected override float GetAxisInternal(string name)
  {
    if (this.inputFrameData == null)
      return 0.0f;
    float axisInternal = 0.0f;
    if (name == "Horizontal")
      axisInternal = this.inputFrameData.hors;
    if (name == "Vertical")
      axisInternal = this.inputFrameData.vers;
    return axisInternal;
  }

  public override Vector2 GetLookVector(bool smoothed)
  {
    return this.inputFrameData == null ? new Vector2() : (Vector2) this.inputFrameData.lookVector;
  }

  protected override bool GetButtonDownInternal(string name)
  {
    int num;
    return name != null && this.inputFrameData != null && this.inputFrameData.buttonState.TryGetValue(name, out num) && num == 3;
  }

  protected override bool GetButtonUpInternal(string name)
  {
    int num;
    return name != null && this.inputFrameData != null && this.inputFrameData.buttonState.TryGetValue(name, out num) && num == 2;
  }

  protected override bool GetButtonInternal(string name)
  {
    if (name == "Change Speeds")
      return true;
    int num;
    return this.inputFrameData != null && this.inputFrameData.buttonState.TryGetValue(name, out num) && (num & 1) != 0;
  }

  public bool GetAutoFireState()
  {
    return this.inputFrameData != null && this.inputFrameData.autoFireState;
  }

  private new void Update()
  {
  }

  private void FixedUpdate()
  {
  }

  public void LateUpdate()
  {
    if (this.inputFrameData == null)
      return;
    this.inputFrameData.buttonState = this.inputFrameData.buttonState.ToDictionary<KeyValuePair<string, int>, string, int>((Func<KeyValuePair<string, int>, string>) (kv => kv.Key), (Func<KeyValuePair<string, int>, int>) (kv => kv.Value & 1));
  }
}
