// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CommonSetSharedPFloat : CommonComponentBase
{
  public SharedPFloat targetValue;
  public SharedPFloat targetVariable;

  public override void EditorInit()
  {
    this.targetValue = SharedPFloat.Acquire();
    this.targetVariable = SharedPFloat.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    if (this.targetValue == null || this.targetVariable == null)
      return;
    this.targetValue.SetValue(uid, this.targetVariable.GetValue(uid));
  }
}
