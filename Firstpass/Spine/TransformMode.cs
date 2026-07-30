// Decompiled with JetBrains decompiler
// Type: Spine.TransformMode
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Spine;

[Flags]
public enum TransformMode
{
  Normal = 0,
  OnlyTranslation = 7,
  NoRotationOrReflection = 1,
  NoScale = 2,
  NoScaleOrReflection = 6,
}
