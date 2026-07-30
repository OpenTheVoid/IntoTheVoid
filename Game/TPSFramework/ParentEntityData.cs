// Decompiled with JetBrains decompiler
// Type: TPSFramework.ParentEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPSFramework;

public class ParentEntityData : CommonEntityData
{
  public static ParentEntityData Acquire() => ReferencePool.Acquire<ParentEntityData>();
}
