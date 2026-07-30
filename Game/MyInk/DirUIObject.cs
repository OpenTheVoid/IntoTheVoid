// Decompiled with JetBrains decompiler
// Type: MyInk.DirUIObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TPS.RunTime;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace MyInk;

public abstract class DirUIObject : IUIObject3DDialogue
{
  private int bodyValue;
  private int facialValue;
  private const string _NeckName = "Bip001 Neck";
  protected Vector3 cameraDefaultPos;
  private Coroutine _Look;

  protected DirUIObject(UIObject3D uiObject3D) => this._UIObject3D = uiObject3D;

  public UIObject3D _UIObject3D { get; set; }

  public int modelID { get; private set; }

  public void Init(int _modelID, int _bodyValue, int _facialValue)
  {
    this.modelID = _modelID;
    this.bodyValue = _bodyValue;
    this.facialValue = _facialValue;
  }

  public bool CheckChange(int _modelID, int _bodyValue, int _facialValue)
  {
    return this.modelID != _modelID || this.bodyValue != _bodyValue || this.facialValue != _facialValue;
  }

  public abstract void LoadEnd();

  protected abstract void OnSetLookAt();

  public void SetLookAt()
  {
    if (this._Look != null)
      GameEntry.Base.StopCoroutine(this.LookCoroutine());
    this._Look = GameEntry.Base.StartCoroutine(this.LookCoroutine());
  }

  public void Exit()
  {
    this.modelID = 0;
    this.bodyValue = 0;
    this.facialValue = 0;
    if (this._Look != null)
      GameEntry.Base.StopCoroutine(this.LookCoroutine());
    this._UIObject3D.Release();
  }

  private IEnumerator LookCoroutine()
  {
    if ((bool) (Object) this._UIObject3D.targetCamera)
    {
      while (true)
      {
        Animator animatorControl = this._UIObject3D.AnimatorControl;
        if ((bool) (Object) this._UIObject3D.targetCamera && (bool) (Object) animatorControl && (bool) (Object) this._UIObject3D.target)
        {
          Transform neckTransform = this.GetNeckTransform();
          if ((bool) (Object) neckTransform)
          {
            this.cameraDefaultPos = new Vector3(neckTransform.position.x, neckTransform.position.y, this._UIObject3D.targetCamera.transform.position.z);
            this._UIObject3D.targetCamera.transform.LookAt(new Vector3(this.cameraDefaultPos.x, this.cameraDefaultPos.y + 0.15f, neckTransform.position.z));
            this.OnSetLookAt();
          }
        }
        yield return (object) null;
      }
    }
  }

  private Transform GetNeckTransform()
  {
    Transform neckTransform = (Transform) null;
    NamePointConfig componentInChildren = this._UIObject3D.target.GetComponentInChildren<NamePointConfig>();
    if (!(bool) (Object) componentInChildren)
    {
      LogManager.LogError("@对话模型, 既没有Animator.Neck节点,又没有NamePointConfig挂点>>>>>>>>>>>>>>>>>>>>>>");
    }
    else
    {
      Transform transform;
      if (componentInChildren.DeepFindPointObj("Bip001 Neck", out transform))
        neckTransform = transform;
    }
    return neckTransform;
  }
}
