// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterStateInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterStateInfo : ICameraAsset
{
  public float lerpTimer;
  public bool bScreenEffects;
  public Vector3 forwardAxis;
  public Vector3 lookOffset;
  public float fov;
  public Vector3 anchorOffset;

  public Vector3 GetLookOffset() => this.lookOffset;

  public Vector3 GetEndOffset() => this.lookOffset;
}
