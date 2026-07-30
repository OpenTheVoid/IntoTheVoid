// Decompiled with JetBrains decompiler
// Type: ReplaceSkyBoxComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class ReplaceSkyBoxComponent : BuffComponentBase
{
  public SharedPBool RevertOnExit;
  public SharedPInt ResID;
  private Material normalMaterial;
  private Material _newMaterial;
  private bool revert;

  public override void OnAwake(int uid)
  {
    this.RevertOnExit?.SafeSetReferenceID(uid);
    this.ResID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ReplaceSkyBoxComponent replaceSkyBoxComponent = ReferencePool.Acquire<ReplaceSkyBoxComponent>();
    replaceSkyBoxComponent.ResID = this.ResID?.Copy();
    replaceSkyBoxComponent.RevertOnExit = this.RevertOnExit?.Copy();
    return (IComponent) replaceSkyBoxComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPBool revertOnExit = this.RevertOnExit;
    if (revertOnExit == null)
      return;
    ((IReference) revertOnExit).Release();
  }

  public override bool OnEnter()
  {
    if (this.ResID == null)
      return false;
    SharedPBool revertOnExit = this.RevertOnExit;
    this.revert = revertOnExit != null && revertOnExit.Value;
    int resID = this.ResID.Value;
    string empty = string.Empty;
    this.normalMaterial = RenderSettings.skybox;
    ref string local = ref empty;
    if (ResourceSheetMananger.GetPath(resID, ref local))
      ResourceManager.LoadAsset<Material>(AssetPathUtility.GetVFXMaterialAsset(empty), (CallBack<Material>) (material =>
      {
        this._newMaterial = material;
        Singleton<CutSceneManager>.instance.SetSkyBox(material);
      }));
    return true;
  }

  public override bool OnExit()
  {
    if (this.revert)
      Singleton<CutSceneManager>.instance.SetSkyBox(this.normalMaterial);
    if ((Object) this._newMaterial != (Object) null)
    {
      ResourceManager.UnloadAsset((object) this._newMaterial);
      this._newMaterial = (Material) null;
    }
    return true;
  }
}
