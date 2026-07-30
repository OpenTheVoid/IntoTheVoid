// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetSharedPBeUnit : CommonComponentBase
{
  public SharedPBeUnit BeUnitValue;
  public SharedPBeUnit BeUnitVariable;

  public override void EditorInit()
  {
    this.BeUnitValue = SharedPBeUnit.Acquire();
    this.BeUnitVariable = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnitValue?.SafeSetReferenceID(uid);
    this.BeUnitVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetSharedPBeUnit setSharedPbeUnit = ReferencePool.Acquire<CommonSetSharedPBeUnit>();
    setSharedPbeUnit.BeUnitValue = this.BeUnitValue?.Copy();
    setSharedPbeUnit.BeUnitVariable = this.BeUnitVariable?.Copy();
    return (IComponent) setSharedPbeUnit;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnitValue = this.BeUnitValue;
    if (beUnitValue != null)
      ((IReference) beUnitValue).Release();
    SharedPBeUnit beUnitVariable = this.BeUnitVariable;
    if (beUnitVariable == null)
      return;
    ((IReference) beUnitVariable).Release();
  }

  public override bool OnEnter()
  {
    this.BeUnitValue.SetValue(this.BeUnitVariable.Value);
    return base.OnEnter();
  }
}
