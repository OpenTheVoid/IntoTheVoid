// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedEvaluation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.CustomData;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class SharedEvaluation : SharedVariable<Evaluation>
{
  public static implicit operator SharedEvaluation(Evaluation value)
  {
    SharedEvaluation sharedEvaluation = new SharedEvaluation();
    sharedEvaluation.mValue = value;
    return sharedEvaluation;
  }
}
