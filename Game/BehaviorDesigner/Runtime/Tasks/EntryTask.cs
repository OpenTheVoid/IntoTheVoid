// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.EntryTask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}EntryIcon.png")]
public class EntryTask : ParentTask
{
  public override int MaxChildren() => 1;
}
