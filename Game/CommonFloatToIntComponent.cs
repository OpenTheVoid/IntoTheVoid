// Decompiled with JetBrains decompiler
// Type: CommonFloatToIntComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonFloatToIntComponent : CommonComponentBase
{
  public SharedPFloat m_Float;
  public SharedPInt R_Int;

  public override void EditorInit()
  {
    this.m_Float = SharedPFloat.Acquire();
    this.R_Int = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_Float?.SafeSetReferenceID(uid);
    this.R_Int?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFloatToIntComponent floatToIntComponent = ReferencePool.Acquire<CommonFloatToIntComponent>();
    floatToIntComponent.m_Float = this.m_Float?.Copy();
    floatToIntComponent.R_Int = this.R_Int?.Copy();
    return (IComponent) floatToIntComponent;
  }

  public override void Clear()
  {
    SharedPFloat reference = this.m_Float;
    if (reference != null)
      ((IReference) reference).Release();
    SharedPInt rInt = this.R_Int;
    if (rInt == null)
      return;
    ((IReference) rInt).Release();
  }

  public override bool OnEnter()
  {
    this.R_Int?.SetValue((int) this.m_Float.Value);
    return base.OnEnter();
  }
}
