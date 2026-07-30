// Decompiled with JetBrains decompiler
// Type: ObjectTreeLinkData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ObjectTreeLinkData : ObjectLinkBase
{
  private ObjectLinkBase.NodeBase _parentNode;
  private List<ObjectLinkBase.NodeBase> _childNodes;
  private ObjectTreeLinkData.ITreeLink _rayLine;

  public override void OnEnter(MultiObjectRayLinkComponent compent)
  {
    base.OnEnter(compent);
    if (this._parentNode != null)
    {
      LogManager.LogError("已经串联过，无法重置串联");
    }
    else
    {
      this._rayLine = this.linkType == RayLinkType.SingleLineRender ? (ObjectTreeLinkData.ITreeLink) new ObjectTreeLinkData.Draw_TreeSingleLineRender() : (this.linkType == RayLinkType.MultiLineRender ? (ObjectTreeLinkData.ITreeLink) new ObjectTreeLinkData.Draw_TreeMultLineRender() : (ObjectTreeLinkData.ITreeLink) new ObjectTreeLinkData.Draw_TreeEffectScale());
      this._childNodes = this._childNodes ?? new List<ObjectLinkBase.NodeBase>();
      this._childNodes.Clear();
      List<HurtBox> beUnits = this.beUnits;
      // ISSUE: explicit non-virtual call
      if ((beUnits != null ? ((beUnits.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        this._parentNode = new ObjectLinkBase.NodeBase()
        {
          hurtBox = this.beUnits[0]
        };
        foreach (HurtBox beUnit in this.beUnits)
        {
          if ((UnityEngine.Object) beUnit != (UnityEngine.Object) null && !beUnit.Equals((object) this.beUnits[0]))
            this._childNodes.Add(new ObjectLinkBase.NodeBase()
            {
              hurtBox = beUnit
            });
        }
      }
      this.updateTimer = this.dmgInterval;
      this.timerHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.0f, new Action(this.UpdateLine), new Action(this.LifeDone), MEC.Segment.LateUpdate);
    }
  }

  public void RefreshUtils()
  {
    if (!this.IsRefreshCurrentUnits())
      return;
    HurtBox curUnit1 = this.curUnits[0];
    if (!(bool) (UnityEngine.Object) curUnit1)
    {
      LogManager.LogError("射线组件 第一个元素为空 不能刷新");
    }
    else
    {
      if (this._parentNode == null)
        this._parentNode = new ObjectLinkBase.NodeBase()
        {
          hurtBox = curUnit1
        };
      if ((UnityEngine.Object) curUnit1 != (UnityEngine.Object) this._parentNode.hurtBox)
      {
        LogManager.LogError("更换树形射线的头部节点");
        this._parentNode.hurtBox = this.curUnits[0];
      }
      for (int index = this._childNodes.Count - 1; index >= 0; --index)
      {
        ObjectLinkBase.NodeBase childNode = this._childNodes[index];
        if (childNode == null || !this.curUnits.Contains(childNode.hurtBox))
        {
          this.ReleaseNode(this._childNodes[index]);
          this._childNodes.RemoveAt(index);
        }
      }
      for (int index = 1; index < this.curUnits.Count; ++index)
      {
        HurtBox curUnit2 = this.curUnits[index];
        if ((bool) (UnityEngine.Object) curUnit2 && !this.beUnits.Contains(curUnit2))
        {
          this.beUnits.Add(curUnit2);
          this._childNodes.Add(new ObjectLinkBase.NodeBase()
          {
            hurtBox = curUnit2
          });
        }
      }
      this.updateTimer = 1000f;
    }
  }

  public override void OnExit()
  {
    this.Dispose();
    this._parentNode = (ObjectLinkBase.NodeBase) null;
    this._childNodes?.Clear();
    this._childNodes = (List<ObjectLinkBase.NodeBase>) null;
    this.beUnits?.Clear();
    base.OnExit();
  }

  private void Dispose()
  {
    if (this._parentNode != null)
    {
      this.ReleaseNode(this._parentNode);
      this._parentNode = (ObjectLinkBase.NodeBase) null;
    }
    foreach (ObjectLinkBase.NodeBase childNode in this._childNodes)
      this.ReleaseNode(childNode);
    this.beUnits?.Clear();
    this._childNodes?.Clear();
  }

  private void ReleaseNode(ObjectLinkBase.NodeBase node)
  {
    EffectData linkEffect = node.linkEffect;
    if (linkEffect != null)
    {
      linkEffect?.Recycle();
      if ((bool) (UnityEngine.Object) linkEffect.BeObject && (bool) (UnityEngine.Object) node.lineRenderGroup)
        node.lineRenderGroup.Dispose();
    }
    List<EffectData> nodeEffects = node.nodeEffects;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) nodeEffects))
    {
      foreach (EffectData effectData in nodeEffects)
        effectData?.Recycle();
    }
    if (this.beUnits.Contains(node.hurtBox))
      this.beUnits.Remove(node.hurtBox);
    node.hurtBox = (HurtBox) null;
    node.nodeEffects?.Clear();
    node.nodeEffects = (List<EffectData>) null;
    node.linkEffect = (EffectData) null;
    node.lineRenderGroup = (LineRendererGroup) null;
  }

  private void UpdateLine()
  {
    this.RmvInvalidNode();
    float globalDeltaTime = GameGlobalManager.GlobalDeltaTime;
    this.updateTimer += globalDeltaTime;
    this.refreshTimer += globalDeltaTime;
    if ((double) this.refreshTimer >= (double) this.refreshUnitTime)
    {
      this.refreshTimer = 0.0f;
      this.RefreshUtils();
    }
    if (!(bool) (UnityEngine.Object) this._parentNode?.hurtBox || this._childNodes.Count <= 0)
    {
      this.Dispose();
    }
    else
    {
      if ((double) this.updateTimer >= (double) this.dmgInterval)
      {
        this.updateTimer = 0.0f;
        this.CalculateDmg(this._parentNode.hurtBox);
        this.CalculateAttr();
        if (this.repeatNodeEffect)
          this.CreateNodeEffect();
      }
      if (!this.repeatNodeEffect)
        this.CreateNodeEffect();
      this._rayLine?.DrawLine(this);
    }
  }

  private void LifeDone() => this.Dispose();

  private void CreateNodeEffect()
  {
    if (this.dmgForStartNode && (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) this._parentNode.nodeEffects) || this.repeatNodeEffect))
    {
      EffectData effectData = this.GetEffectData(this._parentNode);
      if (effectData != null)
      {
        this._parentNode.nodeEffects = this._parentNode.nodeEffects ?? new List<EffectData>();
        this._parentNode.nodeEffects.Add(effectData);
      }
    }
    foreach (ObjectLinkBase.NodeBase childNode in this._childNodes)
    {
      if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) childNode.nodeEffects) || this.repeatNodeEffect)
      {
        EffectData effectData = this.GetEffectData(childNode);
        if (effectData != null)
          childNode.nodeEffects.Add(effectData);
      }
    }
  }

  private EffectData GetEffectData(ObjectLinkBase.NodeBase nodeBase)
  {
    nodeBase.nodeEffects = nodeBase.nodeEffects ?? new List<EffectData>();
    GameObject pointObj = nodeBase.GetPointObj();
    Vector3 pos = nodeBase.GetPos();
    Vector3 vector3 = this.nodeEffectScale == Vector3.zero ? Vector3.one : this.nodeEffectScale;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) nodeBase.nodeEffects) && !this.repeatNodeEffect)
      return (EffectData) null;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.nodeEffectID,
      Position = pos,
      Rotation = Quaternion.identity,
      Scale = vector3,
      Independent = false,
      ForceFollow = true,
      Parent = nodeBase.hurtBox.gameObject,
      ForceFollowObject = pointObj,
      PosOffset = Vector3.zero,
      DurationTime = this.nodeEffectLifeTime,
      FollowRotation = true,
      OriginalCreator = (BeUnit) this.creator
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private void RmvInvalidNode()
  {
    for (int index = this._childNodes.Count - 1; index >= 0; --index)
    {
      if (!(bool) (UnityEngine.Object) this._childNodes[index].hurtBox)
      {
        this.ReleaseNode(this._childNodes[index]);
        this._childNodes.RemoveAt(index);
      }
    }
  }

  private interface ITreeLink
  {
    void DrawLine(ObjectTreeLinkData treeData);
  }

  private class Draw_TreeSingleLineRender : ObjectTreeLinkData.ITreeLink
  {
    public void DrawLine(ObjectTreeLinkData treeData)
    {
      if (treeData._parentNode.linkEffect == null)
      {
        GameObject pointObj = treeData._parentNode.GetPointObj();
        Vector3 pos = treeData._parentNode.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = treeData.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = treeData._parentNode.hurtBox.gameObject,
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = (BeUnit) treeData.creator
        };
        treeData._parentNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

        void CallBack(EffectObject effectObject)
        {
          if (!(bool) (UnityEngine.Object) effectObject)
            return;
          LineRendererGroup component = effectObject.GetComponent<LineRendererGroup>();
          if (!(bool) (UnityEngine.Object) component)
          {
            LogManager.LogError("@策划 TreeRender连线 要使用LineRendererGroup");
          }
          else
          {
            treeData._parentNode.lineRenderGroup = component;
            this.SetLinePos(component, pos, treeData._childNodes);
          }
        }
      }
      else
      {
        if (!(bool) (UnityEngine.Object) treeData._parentNode.lineRenderGroup)
          return;
        this.SetLinePos(treeData._parentNode.lineRenderGroup, treeData._parentNode.GetPos(), treeData._childNodes);
      }
    }

    private void SetLinePos(
      LineRendererGroup lineRender,
      Vector3 parentPos,
      List<ObjectLinkBase.NodeBase> childNodes)
    {
      lineRender.SetPosCount(childNodes.Count * 2 + 1);
      lineRender.SetPos(0, parentPos);
      int num1 = 0;
      for (int index = 0; index < childNodes.Count; ++index)
      {
        int num2;
        lineRender.SetPos(num2 = num1 + 1, childNodes[index].GetPos());
        lineRender.SetPos(num1 = num2 + 1, parentPos);
      }
    }
  }

  private class Draw_TreeMultLineRender : ObjectTreeLinkData.ITreeLink
  {
    public void DrawLine(ObjectTreeLinkData treeData)
    {
      foreach (ObjectLinkBase.NodeBase childNode in treeData._childNodes)
      {
        if (!childNode.hurtBox.Equals((object) treeData._parentNode.hurtBox))
        {
          if (childNode.linkEffect == null)
            this.CreateTreeNode(treeData._parentNode, childNode, treeData);
          else if ((bool) (UnityEngine.Object) childNode.lineRenderGroup)
          {
            Debug.DrawLine(childNode.GetPos(), treeData._parentNode.GetPos(), Color.blue);
            GameObject pointObj1 = treeData._parentNode.GetPointObj();
            GameObject pointObj2 = childNode.GetPointObj();
            this.SetLineRendererGroupBolt(childNode.lineRenderGroup, (ObjectLinkBase) treeData, pointObj1, pointObj2);
          }
        }
      }
    }

    private void CreateTreeNode(
      ObjectLinkBase.NodeBase parent,
      ObjectLinkBase.NodeBase childNode,
      ObjectTreeLinkData data)
    {
      GameObject pointObj = childNode.GetPointObj();
      Vector3 pos = childNode.GetPos();
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = false,
        ForceFollow = true,
        Parent = childNode.hurtBox.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = (BeUnit) data.creator
      };
      childNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup component = effectObject.GetComponent<LineRendererGroup>();
        if (!(bool) (UnityEngine.Object) component)
        {
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup");
        }
        else
        {
          childNode.lineRenderGroup = component;
          component.SetUVRandomOffset();
          this.SetLineRendererGroupBolt(component, (ObjectLinkBase) data, parent.GetPointObj(), childNode.GetPointObj());
        }
      }
    }

    private void SetLineRendererGroupBolt(
      LineRendererGroup lineRenderer,
      ObjectLinkBase linkData,
      GameObject start,
      GameObject end)
    {
      SharedPBool showBolt = linkData.multiLinkCompent.m_ShowBolt;
      if ((showBolt != null ? (showBolt.Value ? 1 : 0) : 0) == 0)
      {
        lineRenderer.SetPosCount(2);
        Vector3 position = start.transform.position;
        Vector3 vector3 = position + linkData.startOffset;
        lineRenderer.SetPos(0, position + linkData.startOffset);
        lineRenderer.SetPos(1, end.transform.position);
      }
      else
      {
        SharedPInt boltGenerations = linkData.multiLinkCompent.m_BoltGenerations;
        int generations = boltGenerations != null ? boltGenerations.Value : 1;
        SharedPFloat boltChaosFactor = linkData.multiLinkCompent.m_BoltChaosFactor;
        float chaosFactor = boltChaosFactor != null ? boltChaosFactor.Value : 0.2f;
        SharedPFloat boltDuration = linkData.multiLinkCompent.m_BoltDuration;
        float duration = boltDuration != null ? boltDuration.Value : 1f;
        lineRenderer.SetLightningBolt(start, end, generations, chaosFactor, duration, linkData.startOffset);
      }
    }
  }

  private class Draw_TreeEffectScale : ObjectTreeLinkData.ITreeLink
  {
    public void DrawLine(ObjectTreeLinkData treeData)
    {
      foreach (ObjectLinkBase.NodeBase childNode in treeData._childNodes)
      {
        if (childNode.linkEffect == null)
        {
          this.CreateEffectLine(treeData._parentNode, childNode, treeData);
        }
        else
        {
          Vector3 pos = childNode.GetPos();
          Vector3 forward = treeData._parentNode.GetPos() - pos;
          Quaternion quaternion = Quaternion.LookRotation(forward);
          childNode.linkEffect.BeObject.transform.rotation = quaternion;
          childNode.linkEffect.BeObject.transform.SetLocalScaleZ(forward.magnitude);
        }
      }
    }

    private void CreateEffectLine(
      ObjectLinkBase.NodeBase parent,
      ObjectLinkBase.NodeBase childNode,
      ObjectTreeLinkData data)
    {
      GameObject pointObj = childNode.GetPointObj();
      Vector3 pos = childNode.GetPos();
      Vector3 dir = parent.GetPos() - pos;
      Vector3 vector3 = new Vector3(data.linkEffectScale.x, data.linkEffectScale.y, dir.magnitude);
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = vector3,
        Independent = false,
        ForceFollow = true,
        Parent = childNode.hurtBox.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = (BeUnit) data.creator
      };
      childNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        Quaternion quaternion = Quaternion.LookRotation(dir);
        effectObject.transform.rotation = quaternion;
      }
    }
  }
}
