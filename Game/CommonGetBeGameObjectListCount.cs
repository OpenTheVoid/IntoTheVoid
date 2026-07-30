// Decompiled with JetBrains decompiler
// Type: CommonGetBeGameObjectListCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetBeGameObjectListCount : CommonComponentBase
{
  public SharedPGameObjectList InputGameObjectList;
  public SharedPFloat OutCount;

  public override void EditorInit()
  {
    this.InputGameObjectList = SharedPGameObjectList.Acquire();
    this.OutCount = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputGameObjectList?.SafeSetReferenceID(uid);
    this.OutCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBeGameObjectListCount gameObjectListCount = ReferencePool.Acquire<CommonGetBeGameObjectListCount>();
    gameObjectListCount.InputGameObjectList = this.InputGameObjectList?.Copy();
    gameObjectListCount.OutCount = this.OutCount?.Copy();
    return (IComponent) gameObjectListCount;
  }

  public override void Clear()
  {
    SharedPGameObjectList inputGameObjectList = this.InputGameObjectList;
    if (inputGameObjectList != null)
      ((IReference) inputGameObjectList).Release();
    SharedPFloat outCount = this.OutCount;
    if (outCount == null)
      return;
    ((IReference) outCount).Release();
  }

  public override bool OnEnter()
  {
    this.OutCount?.SetValue(0.0f);
    if (this.InputGameObjectList?.Value == null)
      return false;
    this.OutCount?.SetValue((float) this.InputGameObjectList.Value.Count);
    return true;
  }

  public override bool OnExit() => true;
}
