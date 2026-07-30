// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillFrameData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public struct SkillFrameData
{
  public int iFrame;
  public float fFrame;
  public int iLastFrame;
  public float fLastFrame;
  public float fSpeed;

  public static SkillFrameData Default(int frame = 0)
  {
    return new SkillFrameData()
    {
      iFrame = frame,
      fFrame = (float) frame,
      iLastFrame = -1,
      fLastFrame = -1f,
      fSpeed = 1f
    };
  }

  public static SkillFrameData Crete(int logicFrame, float displayFrame, float speed = 1f)
  {
    return new SkillFrameData()
    {
      iFrame = logicFrame,
      fFrame = displayFrame,
      iLastFrame = logicFrame - 1,
      fLastFrame = displayFrame - Time.deltaTime,
      fSpeed = speed
    };
  }

  public static SkillFrameData Crete(
    int logicFrame,
    float displayFrame,
    int logicLastFrame,
    float displayLastFrame,
    float speed = 1f)
  {
    return new SkillFrameData()
    {
      iFrame = logicFrame,
      fFrame = displayFrame,
      iLastFrame = logicLastFrame,
      fLastFrame = displayLastFrame,
      fSpeed = speed
    };
  }
}
