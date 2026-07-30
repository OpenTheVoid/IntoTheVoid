// Decompiled with JetBrains decompiler
// Type: GameAPP
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using System;
using UniRx.Async;
using UnityEngine;
using YooAsset;

#nullable disable
public class GameAPP : MonoBehaviour
{
  private PatchLogic patchLogic;
  private PatchView patchView;

  private void Start()
  {
    this.InitSet();
    this.patchView = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("PatchView")).GetComponent<PatchView>();
    this.patchLogic = new PatchLogic(this.patchView, new Action(this.PatchFinishCB));
  }

  private void InitSet()
  {
    if (APPCofing.instance.debug)
      UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("DebugConsole"));
    Screen.sleepTimeout = -1;
    Debug.developerConsoleVisible = false;
    if (!Application.isMobilePlatform)
      return;
    int height = 720;
    float num = (float) Screen.currentResolution.width / (float) Screen.currentResolution.height;
    Screen.SetResolution(Mathf.RoundToInt((float) height * num), height, true);
  }

  public void PatchFinishCB() => this.PatchFinish();

  public async UniTask PatchFinish()
  {
    Debug.Log((object) "热更新流程结束");
    AssetHandle tempHandle = YooAssets.GetPackage("intothevoid").LoadAssetAsync<GameObject>("Assets/_Init/Res/Main.prefab");
    await tempHandle.Task;
    if (tempHandle.Status == EOperationStatus.Succeed)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.patchView.gameObject);
      UnityEngine.Object.Instantiate(tempHandle.AssetObject);
    }
    else
      this.patchLogic.GameError();
    this.patchView = (PatchView) null;
    this.patchLogic = (PatchLogic) null;
    tempHandle = (AssetHandle) null;
  }

  private void Update()
  {
    if (this.patchLogic == null)
      return;
    this.patchLogic.OnUpdate();
  }
}
