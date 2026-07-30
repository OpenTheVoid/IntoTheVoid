// Decompiled with JetBrains decompiler
// Type: CollisionSphere
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
[Serializable]
public class CollisionSphere
{
  public float offset;
  public bool isFeet;
  public bool isHead;

  public CollisionSphere(float offset, bool isFeet, bool isHead)
  {
    this.offset = offset;
    this.isFeet = isFeet;
    this.isHead = isHead;
  }
}
