// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraOffsetType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public enum CameraOffsetType
{
  None = 0,
  Walk = 1,
  WalkJump = 2,
  WalkFall = 3,
  Run = 10, // 0x0000000A
  RunJump = 11, // 0x0000000B
  RunFall = 12, // 0x0000000C
  Focus = 20, // 0x00000014
  FocusJump = 21, // 0x00000015
  FocusFall = 22, // 0x00000016
  CityWalk = 40, // 0x00000028
  CityJump = 41, // 0x00000029
  CityFall = 42, // 0x0000002A
  PDA = 43, // 0x0000002B
  RiderWalk = 50, // 0x00000032
  RiderJump = 51, // 0x00000033
  RiderFall = 52, // 0x00000034
  FlightWalk = 60, // 0x0000003C
  FlightJump = 61, // 0x0000003D
  FlightFall = 62, // 0x0000003E
  RiderFocusWalk = 70, // 0x00000046
  RiderFocusJump = 71, // 0x00000047
  RiderFocusFall = 72, // 0x00000048
}
