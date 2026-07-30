// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ValueType
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public enum ValueType
{
  Bool = -1, // 0xFFFFFFFF
  Int = 0,
  Float = 1,
  List = 2,
  String = 3,
  DivertTarget = 4,
  VariablePointer = 5,
}
