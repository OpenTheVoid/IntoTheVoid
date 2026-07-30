// Decompiled with JetBrains decompiler
// Type: MyInk.ModelActionBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace MyInk;

public abstract class ModelActionBase : IModelAction
{
  public abstract void ChangeAction(int id, string posNodeName, string[] actionPars = null);

  public abstract void Exit();

  public abstract void StopTalking();
}
