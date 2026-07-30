// Decompiled with JetBrains decompiler
// Type: MyInk.UIObject3DModelAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace MyInk;

internal class UIObject3DModelAction : ModelActionBase
{
  private readonly Dictionary<string, IUIObject3DDialogue> _IUIObject3Ds;
  private Animator _lastTalkObject;

  public UIObject3DModelAction(Dictionary<string, IUIObject3DDialogue> boj)
  {
    this._IUIObject3Ds = boj;
  }

  public override void ChangeAction(int id, string posNodeName, string[] actionPars = null)
  {
    if ((bool) (UnityEngine.Object) this._lastTalkObject)
      this.SetMouth(this._lastTalkObject, false);
    if (actionPars == null)
    {
      foreach (KeyValuePair<string, IUIObject3DDialogue> iuiObject3D in this._IUIObject3Ds)
      {
        if (!((UnityEngine.Object) iuiObject3D.Value._UIObject3D.AnimatorControl == (UnityEngine.Object) null) && iuiObject3D.Value.modelID == id)
          this.SetMouth(iuiObject3D.Value._UIObject3D.AnimatorControl);
      }
    }
    else
    {
      string s1;
      MonoSingleton<DialogueManager>.Instance.GetVariableState(actionPars[0], out s1);
      int result1;
      if (!int.TryParse(s1, out result1))
      {
        LogManager.LogError($"Ink配置错误, actionPars[0]:{actionPars[0]}, facial:{s1},无法转换成int设置状态机>>>>>>>>>>>>>>");
      }
      else
      {
        string s2;
        MonoSingleton<DialogueManager>.Instance.GetVariableState(actionPars[1], out s2);
        int result2;
        if (!int.TryParse(s2, out result2))
          LogManager.LogError($"Ink配置错误, actionPars[1]:{actionPars[0]}, body:{s2},无法转换成int设置状态机>>>>>>>>>>>>>>");
        else
          this.SetUIObject3DAnimator(id, posNodeName, result1, result2);
      }
    }
  }

  private void SetUIObject3DAnimator(int modelID, string posNodeName, int facialInt, int bodyInit)
  {
    IUIObject3DDialogue UIObjectHandle;
    if (!this._IUIObject3Ds.TryGetValue(posNodeName, out UIObjectHandle))
      return;
    UIObject3D currentUIObject3D = UIObjectHandle._UIObject3D;
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(modelID);
    Action<GameObject> LoadFinish = (Action<GameObject>) (obj =>
    {
      UIObjectHandle.LoadEnd();
      UIObjectHandle.SetLookAt();
      currentUIObject3D.SetObjectActive(true);
      this.SetPartAnimation(currentUIObject3D.AnimatorControl, bodyInit, facialInt);
    });
    if (UIObjectHandle.CheckChange(modelID, facialInt, bodyInit))
    {
      Object3DAniData object3DaniData = new Object3DAniData(npcSht.LinkCharID, 0, AnimatorControllerParameterType.Trigger);
      UIObject3D uiObject3D = currentUIObject3D;
      int prefabShow = npcSht.PrefabShow;
      IUIObject3DAnimInter object3DanimInter = (IUIObject3DAnimInter) object3DaniData;
      Vector3? angle = new Vector3?();
      IUIObject3DAnimInter animData = object3DanimInter;
      Action<GameObject> callBack = (Action<GameObject>) (obj => LoadFinish(obj));
      uiObject3D.SetObjectByID(prefabShow, angle, animData, callBack: callBack);
      UIObjectHandle.Init(modelID, facialInt, bodyInit);
    }
    else
      LoadFinish((GameObject) null);
  }

  private void SetPartAnimation(Animator animator, int bodyInt, int facialInt)
  {
    if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
      return;
    animator.SetParameter(InkAnimatorDefine.Facial, AnimatorControllerParameterType.Int, (float) facialInt);
    animator.SetParameter(InkAnimatorDefine.Body, AnimatorControllerParameterType.Int, (float) bodyInt);
    this.SetMouth(animator);
    animator.SetTrigger(InkAnimatorDefine.EnterState);
  }

  private void SetMouth(Animator animator, bool isTalk = true)
  {
    animator.SetParameter(InkAnimatorDefine.MTalk, AnimatorControllerParameterType.Bool, bParam: isTalk);
    if (!isTalk)
      return;
    this._lastTalkObject = animator;
  }

  public override void StopTalking()
  {
    if (!(bool) (UnityEngine.Object) this._lastTalkObject)
      return;
    this.SetMouth(this._lastTalkObject, false);
  }

  public override void Exit()
  {
    foreach (KeyValuePair<string, IUIObject3DDialogue> iuiObject3D in this._IUIObject3Ds)
      iuiObject3D.Value.Exit();
  }
}
