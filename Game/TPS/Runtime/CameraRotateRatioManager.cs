// Decompiled with JetBrains decompiler
// Type: TPS.Runtime.CameraRotateRatioManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPS.Runtime;

public class CameraRotateRatioManager
{
  private static CameraRatioType _flag;

  public static void AddState(CameraRatioType flag)
  {
    CameraRotateRatioManager._flag |= flag;
    CameraRotateRatioManager.CheckFlag();
  }

  public static void RemoveState(CameraRatioType flag)
  {
    CameraRotateRatioManager._flag &= ~flag;
    CameraRotateRatioManager.CheckFlag();
  }

  private static void CheckFlag()
  {
    if (CameraRotateRatioManager._flag != CameraRatioType.none)
    {
      if ((CameraRotateRatioManager._flag & CameraRatioType.Town) != CameraRatioType.none)
        Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.zero;
      else if ((CameraRotateRatioManager._flag & CameraRatioType.Alt) != CameraRatioType.none)
        Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.zero;
      else
        Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.zero;
    }
    else
      Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.one;
  }
}
