// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetSharedPObject : CommonComponentBase
{
  public SharedPGameObject ObjectValue;
  public SharedPGameObject ObjectVariable;

  public override void EditorInit()
  {
    this.ObjectValue = SharedPGameObject.Acquire();
    this.ObjectVariable = SharedPGameObject.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.ObjectValue?.SafeSetReferenceID(uid);
    this.ObjectVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetSharedPObject setSharedPobject = ReferencePool.Acquire<CommonSetSharedPObject>();
    setSharedPobject.ObjectValue = this.ObjectValue?.Copy();
    setSharedPobject.ObjectVariable = this.ObjectVariable?.Copy();
    return (IComponent) setSharedPobject;
  }

  public override void Clear()
  {
    SharedPGameObject objectValue = this.ObjectValue;
    if (objectValue != null)
      ((IReference) objectValue).Release();
    SharedPGameObject objectVariable = this.ObjectVariable;
    if (objectVariable == null)
      return;
    ((IReference) objectVariable).Release();
  }

  public override bool OnEnter()
  {
    this.ObjectValue.SetValue(this.ObjectVariable.Value);
    return base.OnEnter();
  }
}
