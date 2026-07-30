// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WeaponData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class WeaponData
{
  public int seqID;
  public int resID;
  public int gridPosX;
  public int gridPosY;
  public int XCount;
  public int YCount;
  public int Direction;
  public float Scale = 1f;
  public float[] OriginDirection = new float[3];
  public float[] OrigonAxis = new float[3];
}
