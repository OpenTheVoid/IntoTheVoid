// Decompiled with JetBrains decompiler
// Type: MyInk.IUIObject3DDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UI.ThreeDimensional;

#nullable disable
namespace MyInk;

internal interface IUIObject3DDialogue
{
  UIObject3D _UIObject3D { get; set; }

  void Init(int modelID, int bodyValue, int facialValue);

  int modelID { get; }

  bool CheckChange(int modelID, int bodyValue, int facialValue);

  void LoadEnd();

  void SetLookAt();

  void Exit();
}
