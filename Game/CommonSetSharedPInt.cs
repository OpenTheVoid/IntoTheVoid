// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CommonSetSharedPInt : CommonComponentBase
{
  public SharedPInt targetValue;
  public SharedPInt targetVariable;

  public override void EditorInit()
  {
    this.targetValue = SharedPInt.Acquire();
    this.targetVariable = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    if (this.targetValue == null || this.targetVariable == null)
      return;
    int num = this.targetVariable.GetValue(uid);
    this.targetValue.SetValue(uid, num);
  }

  public override bool OnEnter() => base.OnEnter();
}
