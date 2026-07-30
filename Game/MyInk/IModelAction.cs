// Decompiled with JetBrains decompiler
// Type: MyInk.IModelAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace MyInk;

public interface IModelAction
{
  void ChangeAction(int id, string posNodeName, string[] actionPars = null);

  void Exit();

  void StopTalking();
}
