// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetSharedPObjectList : CommonComponentBase
{
  public SharedPGameObjectList ObjectListValue;
  public SharedPGameObjectList ObjectListVariable;

  public override void EditorInit()
  {
    this.ObjectListValue = SharedPGameObjectList.Acquire();
    this.ObjectListVariable = SharedPGameObjectList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.ObjectListValue?.SafeSetReferenceID(uid);
    this.ObjectListVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetSharedPObjectList sharedPobjectList = ReferencePool.Acquire<CommonSetSharedPObjectList>();
    sharedPobjectList.ObjectListValue = this.ObjectListValue?.Copy();
    sharedPobjectList.ObjectListVariable = this.ObjectListVariable?.Copy();
    return (IComponent) sharedPobjectList;
  }

  public override void Clear()
  {
    SharedPGameObjectList objectListValue = this.ObjectListValue;
    if (objectListValue != null)
      ((IReference) objectListValue).Release();
    SharedPGameObjectList objectListVariable = this.ObjectListVariable;
    if (objectListVariable == null)
      return;
    ((IReference) objectListVariable).Release();
  }

  public override bool OnEnter()
  {
    this.ObjectListValue.SetValue(this.ObjectListVariable.Value);
    return base.OnEnter();
  }
}
