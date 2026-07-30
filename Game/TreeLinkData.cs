// Decompiled with JetBrains decompiler
// Type: TreeLinkData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class TreeLinkData : LinkBase
{
  private NormalNode _parentNormalNode;
  private List<NormalNode> _childNodes;
  private TreeLinkData.ITreeLink _rayLine;

  public override bool OnEnter(MultiRayLinkComponent component)
  {
    if (this._childNodes == null)
      this._childNodes = IPool<NormalNode>.Get();
    this._childNodes.Clear();
    if (base.OnEnter(component))
    {
      NormalNode normalNode1 = new NormalNode();
      normalNode1.beUnit = this.beUnits[0];
      normalNode1.pointType = this.headPointType;
      this._parentNormalNode = normalNode1;
      for (int index = 1; index < this.beUnits.Count; ++index)
      {
        List<NormalNode> childNodes = this._childNodes;
        NormalNode normalNode2 = new NormalNode();
        normalNode2.beUnit = this.beUnits[index];
        normalNode2.pointType = this.childPointType;
        childNodes.Add(normalNode2);
      }
    }
    switch (this.linkType)
    {
      case RayLinkType.MultiLineRender:
        this._rayLine = (TreeLinkData.ITreeLink) new TreeLinkData.Draw_TreeMultLineRender();
        break;
      case RayLinkType.SingleLineRender:
        this._rayLine = (TreeLinkData.ITreeLink) new TreeLinkData.Draw_TreeSingleLineRender();
        break;
      case RayLinkType.BezierLineRender:
        this._rayLine = (TreeLinkData.ITreeLink) new TreeLinkData.Draw_BezierLineRender();
        break;
      default:
        this._rayLine = (TreeLinkData.ITreeLink) new TreeLinkData.Draw_TreeEffectScale();
        break;
    }
    this.updateTimer = this.dmgInterval;
    this.refreshTimer = this.refreshUnitTime;
    this.timerHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.01f, new Action(this.UpdateLine), new Action(this.LifeDone), MEC.Segment.LateUpdate);
    return true;
  }

  private void RefreshUtils()
  {
    if (!this.IsRefreshCurrentUnits())
      return;
    if (LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) this.curUnits))
    {
      this.Dispose();
    }
    else
    {
      BeUnit curUnit1 = this.curUnits[0];
      if (curUnit1 == null || curUnit1.Invalid())
        return;
      if (this._parentNormalNode == null)
      {
        NormalNode normalNode = new NormalNode();
        normalNode.beUnit = curUnit1;
        normalNode.pointType = this.headPointType;
        this._parentNormalNode = normalNode;
      }
      if (curUnit1 != this._parentNormalNode.beUnit)
        this._parentNormalNode.beUnit = this.curUnits[0];
      for (int index = this._childNodes.Count - 1; index >= 0; --index)
      {
        if (this._childNodes[index] != null)
        {
          BeUnit beUnit = this._childNodes[index].beUnit;
          if (beUnit == null || beUnit.Invalid() || !this.curUnits.Contains(beUnit))
          {
            this.ReleaseNode(this._childNodes[index]);
            this._childNodes.RemoveAt(index);
          }
        }
      }
      for (int index = 1; index < this.curUnits.Count; ++index)
      {
        BeUnit curUnit2 = this.curUnits[index];
        if (curUnit2 != null && !curUnit2.Invalid() && !this.beUnits.Contains(curUnit2))
        {
          this.beUnits.Add(curUnit2);
          List<NormalNode> childNodes = this._childNodes;
          NormalNode normalNode = new NormalNode();
          normalNode.beUnit = curUnit2;
          normalNode.pointType = this.childPointType;
          childNodes.Add(normalNode);
        }
      }
      this.updateTimer = 1000f;
    }
  }

  public override void OnExit()
  {
    this.Dispose();
    base.OnExit();
  }

  private void Dispose()
  {
    if (this._parentNormalNode != null)
    {
      this.ReleaseNode(this._parentNormalNode);
      this._parentNormalNode = (NormalNode) null;
    }
    if (this._childNodes != null)
    {
      foreach (NormalNode childNode in this._childNodes)
        this.ReleaseNode(childNode);
    }
    this.beUnits?.Clear();
    this._childNodes?.Clear();
  }

  private void ReleaseNode(NormalNode normalNode)
  {
    EffectData linkEffect = normalNode.linkEffect;
    if (linkEffect != null)
    {
      linkEffect?.Recycle();
      if ((bool) (UnityEngine.Object) linkEffect.BeObject && (bool) (UnityEngine.Object) normalNode.lineRenderGroup)
        normalNode.lineRenderGroup.Dispose();
    }
    List<EffectData> nodeEffects = normalNode.nodeEffects;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) nodeEffects))
    {
      foreach (EffectData effectData in nodeEffects)
        effectData?.Recycle();
    }
    if (this.beUnits.Contains(normalNode.beUnit))
      this.beUnits.Remove(normalNode.beUnit);
    normalNode.beUnit = (BeUnit) null;
    if (normalNode.nodeEffects != null)
    {
      IPool<EffectData>.Release(normalNode.nodeEffects);
      normalNode.nodeEffects = (List<EffectData>) null;
    }
    normalNode.linkEffect = (EffectData) null;
    normalNode.lineRenderGroup = (LineRendererGroup) null;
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
    if (( this._parentNormalNode?.beUnit?.Invalid() ?? true) != false || this._childNodes.Count <= 0)
    {
      this.Dispose();
    }
    else
    {
      if ((double) this.updateTimer >= (double) this.dmgInterval)
      {
        this.updateTimer = 0.0f;
        this.CalculateDmg(this._parentNormalNode.beUnit);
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
    if (this.dmgForStartNode && (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) this._parentNormalNode.nodeEffects) || this.repeatNodeEffect))
    {
      EffectData effectData = this.GetEffectData(this._parentNormalNode);
      if (effectData != null)
      {
        NormalNode parentNormalNode = this._parentNormalNode;
        if (parentNormalNode.nodeEffects == null)
          parentNormalNode.nodeEffects = IPool<EffectData>.Get();
        this._parentNormalNode.nodeEffects.Add(effectData);
      }
    }
    foreach (NormalNode childNode in this._childNodes)
    {
      if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) childNode.nodeEffects) || this.repeatNodeEffect)
      {
        EffectData effectData = this.GetEffectData(childNode);
        if (effectData != null)
          childNode.nodeEffects.Add(effectData);
      }
    }
  }

  private EffectData GetEffectData(NormalNode normalNode)
  {
    NormalNode normalNode1 = normalNode;
    if (normalNode1.nodeEffects == null)
      normalNode1.nodeEffects = IPool<EffectData>.Get();
    GameObject pointObj = normalNode.GetPointObj();
    Vector3 pos = normalNode.GetPos();
    Quaternion nodeEffectRotation = this.nodeEffectRotation;
    Vector3 vector3 = this.nodeEffectScale == Vector3.zero ? Vector3.one : this.nodeEffectScale;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) normalNode.nodeEffects) && !this.repeatNodeEffect)
      return (EffectData) null;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.nodeEffectID,
      Position = pos,
      Rotation = nodeEffectRotation,
      Scale = vector3,
      Independent = false,
      ForceFollow = true,
      Parent = normalNode.beUnit.beObject.gameObject,
      ForceFollowObject = pointObj,
      PosOffset = Vector3.zero,
      DurationTime = this.nodeEffectLifeTime,
      FollowRotation = false,
      OriginalCreator = this.creator
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private void RmvInvalidNode()
  {
    for (int index = this._childNodes.Count - 1; index >= 0; --index)
    {
      BeUnit beUnit = this._childNodes[index].beUnit;
      if (beUnit == null || beUnit.Invalid())
      {
        this.ReleaseNode(this._childNodes[index]);
        this._childNodes.RemoveAt(index);
      }
    }
  }

  private interface ITreeLink
  {
    void DrawLine(TreeLinkData treeData);
  }

  private class Draw_TreeSingleLineRender : TreeLinkData.ITreeLink
  {
    public void DrawLine(TreeLinkData treeData)
    {
      if (treeData._parentNormalNode.linkEffect == null)
      {
        GameObject pointObj = treeData._parentNormalNode.GetPointObj();
        Vector3 pos = treeData._parentNormalNode.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = treeData.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = treeData._parentNormalNode.beUnit.beObject.gameObject,
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = treeData.creator
        };
        treeData._parentNormalNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

        void CallBack(EffectObject effectObject)
        {
          if (!(bool) (UnityEngine.Object) effectObject)
            return;
          LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
          if (!(bool) (UnityEngine.Object) cachedComponent)
            LogManager.LogError("@策划 TreeRender连线 要使用LineRendererGroup");
          else if (treeData.IsInvalid())
          {
            Singleton<EffectManager>.instance.RecycleEffect(effectObject);
          }
          else
          {
            treeData._parentNormalNode.lineRenderGroup = cachedComponent;
            this.SetLinePos(cachedComponent, pos, treeData._childNodes);
          }
        }
      }
      else
      {
        if (!(bool) (UnityEngine.Object) treeData._parentNormalNode.lineRenderGroup)
          return;
        this.SetLinePos(treeData._parentNormalNode.lineRenderGroup, treeData._parentNormalNode.GetPos(), treeData._childNodes);
      }
    }

    private void SetLinePos(
      LineRendererGroup lineRender,
      Vector3 parentPos,
      List<NormalNode> childNodes)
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

  private class Draw_TreeMultLineRender : TreeLinkData.ITreeLink
  {
    public void DrawLine(TreeLinkData treeData)
    {
      foreach (NormalNode childNode in treeData._childNodes)
      {
        if (!childNode.beUnit.Equals((object) treeData._parentNormalNode.beUnit))
        {
          if (childNode.linkEffect == null)
            this.CreateTreeNode(treeData._parentNormalNode, childNode, treeData);
          else if ((bool) (UnityEngine.Object) childNode.lineRenderGroup)
          {
            Debug.DrawLine(childNode.GetPos(), treeData._parentNormalNode.GetPos(), Color.blue);
            GameObject pointObj1 = treeData._parentNormalNode.GetPointObj();
            GameObject pointObj2 = childNode.GetPointObj();
            this.SetLineRendererGroupBolt(childNode.lineRenderGroup, (LinkBase) treeData, pointObj1, pointObj2);
          }
        }
      }
    }

    private void CreateTreeNode(NormalNode parent, NormalNode childNormalNode, TreeLinkData data)
    {
      GameObject pointObj = childNormalNode.GetPointObj();
      Vector3 pos = childNormalNode.GetPos();
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = false,
        ForceFollow = true,
        Parent = childNormalNode.beUnit.beObject.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = data.creator
      };
      childNormalNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesCallBack(CallBack), (LoadSuccessesNextFrameCallBack) null);

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
        if (!(bool) (UnityEngine.Object) cachedComponent)
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup " + effectObject.name);
        else if (data.IsInvalid())
        {
          Singleton<EffectManager>.instance.RecycleEffect(effectObject);
        }
        else
        {
          childNormalNode.lineRenderGroup = cachedComponent;
          cachedComponent.SetUVRandomOffset();
          this.SetLineRendererGroupBolt(cachedComponent, (LinkBase) data, parent.GetPointObj(), childNormalNode.GetPointObj());
        }
      }
    }

    private void SetLineRendererGroupBolt(
      LineRendererGroup lineRenderer,
      LinkBase linkData,
      GameObject start,
      GameObject end)
    {
      SharedPBool showBolt = linkData.multiLinkCompent.m_ShowBolt;
      if ((showBolt != null ? (showBolt.Value ? 1 : 0) : 0) == 0)
      {
        lineRenderer.SetPosCount(2);
        Vector3 pos = start.transform.position + linkData.startOffset;
        lineRenderer.SetPos(0, pos);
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

  private class Draw_TreeEffectScale : TreeLinkData.ITreeLink
  {
    public void DrawLine(TreeLinkData treeData)
    {
      foreach (NormalNode childNode in treeData._childNodes)
      {
        if (childNode.linkEffect == null)
        {
          this.CreateEffectLine(treeData._parentNormalNode, childNode, treeData);
        }
        else
        {
          Vector3 pos = childNode.GetPos();
          Vector3 forward = treeData._parentNormalNode.GetPos() - pos;
          Quaternion quaternion = Quaternion.LookRotation(forward);
          childNode.linkEffect.BeObject.transform.rotation = quaternion;
          childNode.linkEffect.BeObject.transform.SetLocalScaleZ(forward.magnitude);
        }
      }
    }

    private void CreateEffectLine(NormalNode parent, NormalNode childNormalNode, TreeLinkData data)
    {
      GameObject pointObj = childNormalNode.GetPointObj();
      Vector3 pos = childNormalNode.GetPos();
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
        Parent = childNormalNode.beUnit.beObject.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = data.creator
      };
      childNormalNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        if (data.IsInvalid())
        {
          Singleton<EffectManager>.instance.RecycleEffect(effectObject);
        }
        else
        {
          Quaternion quaternion = Quaternion.LookRotation(dir);
          effectObject.transform.rotation = quaternion;
        }
      }
    }
  }

  private class Draw_BezierLineRender : TreeLinkData.ITreeLink
  {
    public void DrawLine(TreeLinkData treeData)
    {
      foreach (NormalNode childNode in treeData._childNodes)
      {
        if (!childNode.beUnit.Equals((object) treeData._parentNormalNode.beUnit))
        {
          if (childNode.linkEffect == null)
            this.CreateTreeNode(treeData._parentNormalNode, childNode, treeData);
          else if ((bool) (UnityEngine.Object) childNode.lineRenderGroup)
          {
            Debug.DrawLine(childNode.GetPos(), treeData._parentNormalNode.GetPos(), Color.blue);
            GameObject pointObj1 = treeData._parentNormalNode.GetPointObj();
            GameObject pointObj2 = childNode.GetPointObj();
            this.SetLineRendererGroupBolt(childNode.lineRenderGroup, (LinkBase) treeData, pointObj1, pointObj2);
          }
        }
      }
    }

    private void CreateTreeNode(NormalNode parent, NormalNode childNormalNode, TreeLinkData data)
    {
      GameObject pointObj = childNormalNode.GetPointObj();
      Vector3 pos = childNormalNode.GetPos();
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = false,
        ForceFollow = true,
        Parent = childNormalNode.beUnit.beObject.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = data.creator
      };
      childNormalNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesCallBack(CallBack), (LoadSuccessesNextFrameCallBack) null);

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
        if (!(bool) (UnityEngine.Object) cachedComponent)
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup " + effectObject.name);
        else if (data.IsInvalid())
        {
          Singleton<EffectManager>.instance.RecycleEffect(effectObject);
        }
        else
        {
          childNormalNode.lineRenderGroup = cachedComponent;
          cachedComponent.SetUVRandomOffset();
          this.SetLineRendererGroupBolt(cachedComponent, (LinkBase) data, parent.GetPointObj(), childNormalNode.GetPointObj());
        }
      }
    }

    private void SetLineRendererGroupBolt(
      LineRendererGroup lineRenderer,
      LinkBase linkData,
      GameObject start,
      GameObject end)
    {
      SharedPBool showBolt = linkData.multiLinkCompent.m_ShowBolt;
      if ((showBolt != null ? (showBolt.Value ? 1 : 0) : 0) == 0)
      {
        lineRenderer.SetPosCount(2);
        lineRenderer.SetBezier(start, end);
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
}
