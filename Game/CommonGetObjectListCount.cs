// Decompiled with JetBrains decompiler
// Type: CommonGetObjectListCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetObjectListCount : CommonComponentBase
{
  public SharedPGameObjectList InputObjectList;
  public SharedPFloat OutCount;

  public override void EditorInit()
  {
    this.InputObjectList = SharedPGameObjectList.Acquire();
    this.OutCount = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputObjectList?.SafeSetReferenceID(uid);
    this.OutCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetObjectListCount getObjectListCount = ReferencePool.Acquire<CommonGetObjectListCount>();
    getObjectListCount.InputObjectList = this.InputObjectList?.Copy();
    getObjectListCount.OutCount = this.OutCount?.Copy();
    return (IComponent) getObjectListCount;
  }

  public override void Clear()
  {
    SharedPFloat outCount = this.OutCount;
    if (outCount != null)
      ((IReference) outCount).Release();
    SharedPGameObjectList inputObjectList = this.InputObjectList;
    if (inputObjectList == null)
      return;
    ((IReference) inputObjectList).Release();
  }

  public override bool OnEnter()
  {
    this.OutCount?.SetValue(0.0f);
    if (this.InputObjectList?.Value == null)
      return false;
    this.OutCount?.SetValue((float) this.InputObjectList.Value.Count);
    return true;
  }

  public override bool OnExit() => true;
}
