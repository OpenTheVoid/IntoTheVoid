// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraBlockManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class CameraBlockManager
{
  private static CameraBlockManager.CameraFlag _flag;

  public static void AddState(CameraBlockManager.CameraFlag flag)
  {
    CameraBlockManager._flag |= flag;
    CameraBlockManager.CheckFlag();
  }

  public static void RemoveState(CameraBlockManager.CameraFlag flag)
  {
    CameraBlockManager._flag &= ~flag;
    CameraBlockManager.CheckFlag();
  }

  private static void CheckFlag()
  {
    if (CameraBlockManager._flag != CameraBlockManager.CameraFlag.none)
    {
      foreach (IBeUnitState self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
        self.AddState(StateFlag.BlockInputCamera);
    }
    else
    {
      foreach (IBeUnitState self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
        self.RemoveState(StateFlag.BlockInputCamera);
    }
  }

  [Flags]
  public enum CameraFlag
  {
    none = 0,
    PlayCutScene = 1,
    PlayCinemaCamera = 2,
    PlayDialogue = 4,
    CursorEnabled = 8,
    ProcedureBattle = 16, // 0x00000010
  }
}
