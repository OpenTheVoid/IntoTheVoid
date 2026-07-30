// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public interface IComponent : IReference
{
  int UID { get; set; }

  int OwnerExcelID { get; set; }

  ComponentType Type { get; set; }

  void EditorInit();

  void OnAwake(int uid);

  bool IsStateless { get; } //=> false;

  void OnEnter(BaseUnit context);
  // {
  // }

  bool OnEnter();

  bool OnExit();

  void OnRuntimeExit(int uid);

  IComponent Copy();
}
