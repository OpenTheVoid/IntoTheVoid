// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.ActionMessages.InputFrameData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer.ActionMessages;

public class InputFrameData : IPlayerActionMsg
{
  public float hors;
  public float vers;
  public float mouseX;
  public float mouseY;
  public Vector3 lookVector;
  public Vector3 firePosition;
  public Vector3 fireRotation;
  public Dictionary<string, int> buttonState = new Dictionary<string, int>();
  public Vector3 camLocalPos;
  public Vector3 camRot;
  public Vector3 crossHairDir;
  public Vector3 playerPos;
  public Vector3 playerRot;
  public bool autoFireState;
  private const float EPSILON = 0.01f;
  public static InputFrameData DEFAULT = new InputFrameData()
  {
    playerPos = new Vector3(989898f, 0.0f, 989898f)
  };

  private static Vector3 FromV3(v3 v) => new Vector3(v.X, v.Y, v.Z);

  private static v3 ToV3(Vector3 v)
  {
    return new v3() { X = v.x, Y = v.y, Z = v.z };
  }

  public static InputFrameData FromPb(CS_InputData data, InputFrameData ret)
  {
    ret.networkedId = data.NetworkedId;
    ret.hors = data.Hors;
    ret.vers = data.Vers;
    ret.mouseX = data.MouseX;
    ret.mouseY = data.MouseY;
    ret.lookVector = InputFrameData.FromV3(data.LookVector);
    ret.firePosition = InputFrameData.FromV3(data.FirePosition);
    ret.fireRotation = InputFrameData.FromV3(data.FireRotation);
    ret.camLocalPos = InputFrameData.FromV3(data.CamLocalPos);
    ret.camRot = InputFrameData.FromV3(data.CamRot);
    ret.crossHairDir = InputFrameData.FromV3(data.CrossHairDir);
    ret.playerPos = InputFrameData.FromV3(data.PlayerPos);
    ret.playerRot = InputFrameData.FromV3(data.PlayerRot);
    ret.autoFireState = data.AutoFireState;
    ret.buttonState = new Dictionary<string, int>((IDictionary<string, int>) data.ButtonState);
    return ret;
  }

  public static CS_InputData ToPb(InputFrameData data, CS_InputData ret)
  {
    ret.NetworkedId = data.networkedId;
    ret.Hors = data.hors;
    ret.Vers = data.vers;
    ret.MouseX = data.mouseX;
    ret.MouseY = data.mouseY;
    ret.LookVector = InputFrameData.ToV3(data.lookVector);
    ret.FirePosition = InputFrameData.ToV3(data.firePosition);
    ret.FireRotation = InputFrameData.ToV3(data.fireRotation);
    ret.CamLocalPos = InputFrameData.ToV3(data.camLocalPos);
    ret.CamRot = InputFrameData.ToV3(data.camRot);
    ret.CrossHairDir = InputFrameData.ToV3(data.crossHairDir);
    ret.PlayerPos = InputFrameData.ToV3(data.playerPos);
    ret.PlayerRot = InputFrameData.ToV3(data.playerRot);
    ret.AutoFireState = data.autoFireState;
    ret.ButtonState.Clear();
    ret.ButtonState.Add((IDictionary<string, int>) data.buttonState);
    return ret;
  }

  private bool NearlyEqual(float a, float b) => (double) Math.Abs(a - b) <= 0.0099999997764825821;

  private bool NearlyEqual(Vector3 a, Vector3 b)
  {
    return (double) Vector3.Distance(a, b) <= 0.0099999997764825821;
  }

  public bool IsSame(InputFrameData that)
  {
    if (!this.NearlyEqual(this.hors, that.hors) || !this.NearlyEqual(this.vers, that.vers) || !this.NearlyEqual(this.mouseX, that.mouseX) || !this.NearlyEqual(this.mouseY, that.mouseY) || !this.NearlyEqual(this.lookVector, that.lookVector) || !this.NearlyEqual(this.firePosition, that.firePosition) || !this.NearlyEqual(this.fireRotation, that.fireRotation) || !this.NearlyEqual(this.camLocalPos, that.camLocalPos) || !this.NearlyEqual(this.camRot, that.camRot) || !this.NearlyEqual(this.crossHairDir, that.crossHairDir) || !this.NearlyEqual(this.playerPos, that.playerPos) || this.autoFireState != that.autoFireState || this.buttonState.Count != that.buttonState.Count)
      return false;
    foreach (KeyValuePair<string, int> keyValuePair in this.buttonState)
    {
      keyValuePair.Deconstruct(out string str, out int num1);
      string key = str;
      int num2 = num1;
      int num3;
      if (!that.buttonState.TryGetValue(key, out num3) || num2 != num3)
        return false;
    }
    return true;
  }

  public void DeepCopy(InputFrameData to)
  {
    to.networkedId = this.networkedId;
    to.hors = this.hors;
    to.vers = this.vers;
    to.mouseX = this.mouseX;
    to.mouseY = this.mouseY;
    to.lookVector = this.lookVector;
    to.firePosition = this.firePosition;
    to.fireRotation = this.fireRotation;
    to.camLocalPos = this.camLocalPos;
    to.camRot = this.camRot;
    to.crossHairDir = this.crossHairDir;
    to.playerPos = this.playerPos;
    to.playerRot = this.playerRot;
    to.autoFireState = this.autoFireState;
    to.buttonState = new Dictionary<string, int>((IDictionary<string, int>) this.buttonState);
  }

  public static bool IsDefault(InputFrameData data)
  {
    return (double) (data.playerPos - InputFrameData.DEFAULT.playerPos).sqrMagnitude < 9.9999997473787516E-05;
  }
}
