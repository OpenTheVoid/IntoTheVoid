// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PoseState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public enum PoseState
{
  None = 0,
  Body = 1,
  Facial = 10, // 0x0000000A
  Mouth = 20, // 0x00000014
  EyeBlink = 30, // 0x0000001E
}
