// Decompiled with JetBrains decompiler
// Type: MEC.Segment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace MEC;

public enum Segment
{
  Invalid = -1, // 0xFFFFFFFF
  Update = 0,
  FixedUpdate = 1,
  LateUpdate = 2,
  SlowUpdate = 3,
}
