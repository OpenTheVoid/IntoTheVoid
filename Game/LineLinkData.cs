// Decompiled with JetBrains decompiler
// Type: LineLinkData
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
public class LineLinkData : LinkBase
{
  private List<NormalNode> _nodeList;
  private LineLinkData.IRayLink _rayLine;
  private ILaserTrigger m_LaserTrigger;
  private Vector3 _radius;
  private BeObject _caster;

  public override bool OnEnter(MultiRayLinkComponent component)
  {
    if (base.OnEnter(component))
    {
      this.beUnits.QuickSortBeUnitsByDistanceWith0(1, this.beUnits.Count - 1);
      if (this._nodeList == null)
        this._nodeList = IPool<NormalNode>.Get();
      this._nodeList?.Clear();
      for (int index = 0; index < this.beUnits.Count; ++index)
      {
        NormalNode normalNode = new NormalNode();
        normalNode.beUnit = this.beUnits[index];
        normalNode.pointType = index == 0 ? this.headPointType : this.childPointType;
        this._nodeList.Add(normalNode);
      }
    }
    switch (this.linkType)
    {
      case RayLinkType.MultiLineRender:
        this._rayLine = (LineLinkData.IRayLink) new LineLinkData.Draw_MultiLineRender();
        break;
      case RayLinkType.SingleLineRender:
        this._rayLine = (LineLinkData.IRayLink) new LineLinkData.Draw_SingleLineRender();
        break;
      case RayLinkType.BezierLineRender:
        this._rayLine = (LineLinkData.IRayLink) new LineLinkData.Draw_BezierLineRender();
        break;
      default:
        this._rayLine = (LineLinkData.IRayLink) new LineLinkData.Draw_EffectScaleLine();
        break;
    }
    this.m_LaserTrigger = component.m_LaserTrigger;
    this.nodeType = component.nodeType;
    this._radius = component.m_RayCollisionRadius.Value;
    this._caster = component.Owner?.beObject;
    this.updateTimer = this.dmgInterval;
    this.refreshTimer = this.refreshUnitTime;
    this.timerHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.01f, new Action(this.UpdateLine), new Action(this.LifeDone), MEC.Segment.LateUpdate);
    return true;
  }

  public override void OnExit()
  {
    this.Dispose();
    this.m_LaserTrigger?.Dispose();
    base.OnExit();
  }

  private void Dispose()
  {
    if (this._nodeList == null)
      return;
    foreach (NormalNode node in this._nodeList)
    {
      if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) node.nodeEffects))
      {
        foreach (EffectData nodeEffect in node.nodeEffects)
          nodeEffect?.Recycle();
      }
      if (node.linkEffect != null)
      {
        node.linkEffect.Recycle();
        node.linkEffect = (EffectData) null;
      }
      if (node.nodeEffects != null)
      {
        IPool<EffectData>.Release(node.nodeEffects);
        node.nodeEffects = (List<EffectData>) null;
      }
      node.lineRenderGroup = (LineRendererGroup) null;
    }
    this.beUnits?.Clear();
    IPool<NormalNode>.Release(this._nodeList);
    this._nodeList = (List<NormalNode>) null;
  }

  private void DisposeEffect()
  {
    if (this._nodeList == null)
      return;
    foreach (NormalNode node in this._nodeList)
    {
      node.linkEffect?.Recycle();
      node.linkEffect = (EffectData) null;
      node.lineRenderGroup = (LineRendererGroup) null;
    }
  }

  private void RefreshUtils()
  {
    if (!this.IsRefreshCurrentUnits())
      return;
    if (LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) this.curUnits))
    {
      this.Dispose();
      this.m_LaserTrigger?.Dispose();
    }
    else
    {
      if (this._nodeList != null)
      {
        for (int index = this._nodeList.Count - 1; index >= 0; --index)
        {
          if (this._nodeList[index] != null)
          {
            BeUnit beUnit = this._nodeList[index].beUnit;
            if (beUnit == null || beUnit.Invalid() || !this.curUnits.Contains(beUnit))
            {
              this.ReleaseLinkNode(this._nodeList[index]);
              this._nodeList.RemoveAt(index);
            }
          }
        }
      }
      foreach (BeUnit curUnit in this.curUnits)
      {
        if (curUnit != null && !curUnit.Invalid() && !this.beUnits.Contains(curUnit))
          this.InsertNewUnit(curUnit);
      }
      this.beUnits.QuickSortBeUnitsByDistanceWith0(1, this.beUnits.Count - 1);
    }
  }

  private void RefreshEffect()
  {
    if (!this.IsRefreshEffect())
      return;
    this.DisposeEffect();
  }

  private void ReleaseLinkNode(NormalNode normalNode)
  {
    if (this.beUnits.Contains(normalNode.beUnit))
      this.beUnits.Remove(normalNode.beUnit);
    List<EffectData> nodeEffects = normalNode.nodeEffects;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) nodeEffects))
    {
      foreach (EffectData effectData in nodeEffects)
        effectData?.Recycle();
    }
    normalNode.linkEffect?.Recycle();
    if (normalNode.nodeEffects != null)
    {
      IPool<EffectData>.Release(normalNode.nodeEffects);
      normalNode.nodeEffects = (List<EffectData>) null;
    }
    if ((bool) (UnityEngine.Object) normalNode.lineRenderGroup)
      normalNode.lineRenderGroup.Dispose();
    normalNode.lineRenderGroup = (LineRendererGroup) null;
    normalNode.linkEffect = (EffectData) null;
  }

  private void InsertNewUnit(BeUnit unit)
  {
    this.beUnits.Add(unit);
    if (this.NodeLength() <= 0)
    {
      if (this._nodeList == null)
        this._nodeList = IPool<NormalNode>.Get();
      NormalNode normalNode = new NormalNode();
      normalNode.beUnit = unit;
      normalNode.pointType = this.headPointType;
      this._nodeList.Add(normalNode);
    }
    else
    {
      Vector3 position = this._nodeList[0].beUnit.beObject.CachedTransform.position;
      NormalNode normalNode1 = new NormalNode();
      normalNode1.beUnit = unit;
      normalNode1.pointType = this.childPointType;
      NormalNode normalNode2 = normalNode1;
      float sqrMagnitude1 = (unit.beObject.CachedTransform.position - position).sqrMagnitude;
      for (int index = this._nodeList.Count - 1; index >= 0; --index)
      {
        float sqrMagnitude2 = (this._nodeList[index].beUnit.beObject.CachedTransform.position - position).sqrMagnitude;
        if ((double) sqrMagnitude1 >= (double) sqrMagnitude2)
        {
          this._nodeList.Insert(index + 1, normalNode2);
          break;
        }
      }
    }
  }

  private void UpdateLine()
  {
    float globalDeltaTime = GameGlobalManager.GlobalDeltaTime;
    this.updateTimer += globalDeltaTime;
    this.refreshTimer += globalDeltaTime;
    if ((double) this.refreshTimer >= (double) this.refreshUnitTime)
    {
      this.refreshTimer -= this.refreshUnitTime;
      this.RefreshUtils();
      this.RefreshEffect();
    }
    if (this.NodeLength() <= 1)
    {
      this.Dispose();
    }
    else
    {
      this.RmvInvalidLink();
      if (this.NodeLength() <= 1)
      {
        this.Dispose();
      }
      else
      {
        NormalNode node = this._nodeList[0];
        if (node == null)
          return;
        if ((double) this.updateTimer >= (double) this.dmgInterval)
        {
          this.updateTimer = 0.0f;
          this.CalculateDmg(node.beUnit);
          this.CalculateAttr();
          if (this.repeatNodeEffect)
            this.CreateNodeEffect();
        }
        if (!this.repeatNodeEffect)
          this.CreateNodeEffect();
        this.UpdateLaserTrigger();
        this.ReDrawLine();
      }
    }
  }

  private void UpdateLaserTrigger()
  {
    switch (this.nodeType)
    {
      case MultiRayLinkComponent.NodeType.None:
        break;
      case MultiRayLinkComponent.NodeType.StartNode:
        this.LaserStartNode();
        break;
      case MultiRayLinkComponent.NodeType.EndNode:
        this.LaserEndNode();
        break;
      case MultiRayLinkComponent.NodeType.StartAndEndNode:
        this.LaserStartNode();
        this.LaserEndNode();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void LaserEndNode()
  {
    if (this._nodeList.Count <= 0)
      return;
    List<NormalNode> nodeList1 = this._nodeList;
    if (nodeList1[nodeList1.Count - 1] == null)
      return;
    List<NormalNode> nodeList2 = this._nodeList;
    NormalNode normalNode = nodeList2[nodeList2.Count - 1];
    if (normalNode.nodeEffects == null || normalNode.nodeEffects.Count <= 0)
      return;
    EffectData nodeEffect = normalNode.nodeEffects[0];
    if (nodeEffect == null || !((UnityEngine.Object) nodeEffect.BeObject != (UnityEngine.Object) null))
      return;
    this.m_LaserTrigger?.UpdateLaserTrigger(nodeEffect.BeObject.transform.position, nodeEffect.BeObject.transform.forward, this._radius, nodeEffect.BeObject.transform, this._caster);
  }

  private void LaserStartNode()
  {
    if (this._nodeList.Count <= 0 || this._nodeList[0] == null)
      return;
    NormalNode node = this._nodeList[0];
    if (node.linkEffect == null)
      return;
    this.m_LaserTrigger?.UpdateLaserTrigger(node.linkEffect.BeObject.transform.position, node.linkEffect.BeObject.transform.forward, this._radius, node.linkEffect.BeObject.transform, this._caster);
  }

  private void LifeDone() => this.Dispose();

  private void RmvInvalidLink()
  {
    for (int index = this._nodeList.Count - 1; index >= 0; --index)
    {
      BeUnit beUnit = this._nodeList[index].beUnit;
      if (beUnit == null || beUnit.Invalid())
      {
        this.ReleaseLinkNode(this._nodeList[index]);
        this._nodeList.RemoveAt(index);
      }
    }
  }

  private void ReDrawLine() => this._rayLine?.DrawLine(this);

  private void CreateNodeEffect()
  {
    if (this._nodeList == null)
      return;
    foreach (NormalNode node in this._nodeList)
    {
      if (this.dmgForStartNode || !node.Equals((object) this._nodeList[0]))
      {
        NormalNode normalNode = node;
        if (normalNode.nodeEffects == null)
          normalNode.nodeEffects = IPool<EffectData>.Get();
        GameObject pointObj = node.GetPointObj();
        Vector3 pos = node.GetPos();
        Quaternion nodeEffectRotation = this.nodeEffectRotation;
        Vector3 scale = this.nodeEffectScale == Vector3.zero ? Vector3.one : this.nodeEffectScale;
        if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) node.nodeEffects) || this.repeatNodeEffect)
        {
          EffectData effect = this.CreateEffect(pos, pointObj, nodeEffectRotation, scale, node.beUnit.beObject.gameObject);
          node.nodeEffects.Add(effect);
        }
        EffectData linkEffect = node.linkEffect;
        int num = (UnityEngine.Object) node.lineRenderGroup != (UnityEngine.Object) null ? 1 : 0;
      }
    }
  }

  private EffectData CreateEffect(
    Vector3 pos,
    GameObject followObj,
    Quaternion rotation,
    Vector3 scale,
    GameObject parent)
  {
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.nodeEffectID,
      Position = pos,
      Rotation = rotation,
      Scale = scale,
      Independent = false,
      ForceFollow = true,
      Parent = parent,
      ForceFollowObject = followObj,
      PosOffset = Vector3.zero,
      DurationTime = this.nodeEffectLifeTime,
      FollowRotation = false,
      OriginalCreator = this.creator
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private int NodeLength()
  {
    List<NormalNode> nodeList = this._nodeList;
    // ISSUE: explicit non-virtual call
    return nodeList == null ? 0 : (nodeList.Count);
  }

  public interface IRayLink
  {
    bool DrawLine(LineLinkData data);
  }

  private class Draw_SingleLineRender : LineLinkData.IRayLink
  {
    public bool DrawLine(LineLinkData data)
    {
      if (data?._nodeList?[0] == null)
        return false;
      NormalNode head = data._nodeList[0];
      if (head.linkEffect == null)
      {
        GameObject pointObj = head.GetPointObj();
        Vector3 pos = head.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = data.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = head.beUnit.beObject.gameObject,
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = data.creator
        };
        data._nodeList[0].linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
      }
      else if ((UnityEngine.Object) head.lineRenderGroup != (UnityEngine.Object) null)
        this.SingleLingRenderSetPos(head.lineRenderGroup, data._nodeList);
      return true;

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
          LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
          if (!(bool) (UnityEngine.Object) cachedComponent)
          {
            LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup  " + effectObject.name);
          }
          else
          {
            head.lineRenderGroup = cachedComponent;
            this.SingleLingRenderSetPos(cachedComponent, data._nodeList);
          }
        }
      }
    }

    private void SingleLingRenderSetPos(LineRendererGroup renderGroup, List<NormalNode> nodeList)
    {
      renderGroup.SetPosCount(nodeList.Count);
      for (int index = 0; index < nodeList.Count; ++index)
        renderGroup.SetPos(index, nodeList[index].GetPos());
    }
  }

  private class Draw_MultiLineRender : LineLinkData.IRayLink
  {
    public bool DrawLine(LineLinkData data)
    {
      if (data?._nodeList == null)
        return false;
      for (int index = 0; index < data._nodeList.Count - 1; ++index)
      {
        NormalNode node1 = data._nodeList[index];
        NormalNode node2 = data._nodeList[index + 1];
        if (node1 != null && node2 != null)
        {
          if (node1.linkEffect == null)
          {
            this.CreateLineRender((NodeBase) node1, (NodeBase) node2, data);
          }
          else
          {
            if ((UnityEngine.Object) node1.lineRenderGroup == (UnityEngine.Object) null)
              this.SetLineRendererGroup((NodeBase) node1, (NodeBase) node2, data);
            if ((UnityEngine.Object) node1.lineRenderGroup != (UnityEngine.Object) null)
            {
              GameObject pointObj1 = node1.GetPointObj();
              GameObject pointObj2 = node2.GetPointObj();
              this.SetLineRendererGroupBolt(node1.lineRenderGroup, (LinkBase) data, pointObj1, pointObj2);
            }
          }
        }
        else
          break;
      }
      return true;
    }

    private void CreateLineRender(NodeBase node, NodeBase next, LineLinkData data)
    {
      GameObject pointObj = node.GetPointObj();
      Vector3 pos = node.GetPos();
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = false,
        ForceFollow = true,
        Parent = node.beUnit.beObject.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = data.creator
      };
      node.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        this.SetLineRendererGroup(node, next, data);
      }
    }

    private void SetLineRendererGroup(NodeBase node, NodeBase next, LineLinkData data)
    {
      if (node?.linkEffect == null || !((UnityEngine.Object) node.linkEffect.BeObject != (UnityEngine.Object) null))
        return;
      LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(node.linkEffect.BeObject.gameObject);
      if (!(bool) (UnityEngine.Object) cachedComponent)
        LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup " + node.linkEffect.BeObject.name);
      else if (data.IsInvalid())
      {
        Singleton<EffectManager>.instance.RecycleEffect(node.linkEffect);
      }
      else
      {
        node.lineRenderGroup = cachedComponent;
        cachedComponent.SetUVRandomOffset();
        cachedComponent.name = $"{cachedComponent.name}_{node.beUnit.beObject.name}";
        this.SetLineRendererGroupBolt(cachedComponent, (LinkBase) data, node.GetPointObj(), next.GetPointObj());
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
        lineRenderer.SetPos(0, start.transform.position + linkData.startOffset);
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

  private class Draw_EffectScaleLine : LineLinkData.IRayLink
  {
    public bool DrawLine(LineLinkData data)
    {
      if (data?._nodeList == null)
        return false;
      for (int index = 0; index < data._nodeList.Count - 1; ++index)
      {
        NormalNode node1 = data._nodeList[index];
        NormalNode node2 = data._nodeList[index + 1];
        if (node1 != null && node2 != null)
        {
          if (node1.linkEffect == null || !(bool) (UnityEngine.Object) node1.linkEffect.BeObject)
          {
            this.CreateEffectLine((NodeBase) node1, (NodeBase) node2, data);
          }
          else
          {
            Vector3 pos = node1.GetPos();
            Vector3 forward = node2.GetPos() - pos;
            Quaternion quaternion = Quaternion.LookRotation(forward);
            node1.linkEffect.BeObject.transform.rotation = quaternion;
            node1.linkEffect.BeObject.transform.SetLocalScaleZ(forward.magnitude);
          }
        }
        else
          break;
      }
      return true;
    }

    private void CreateEffectLine(NodeBase curNode, NodeBase nextNode, LineLinkData data)
    {
      GameObject pointObj = curNode.GetPointObj();
      Vector3 pos = curNode.GetPos();
      Vector3 dir = nextNode.GetPos() - pos;
      Vector3 vector3 = new Vector3(data.linkEffectScale.x, data.linkEffectScale.y, dir.magnitude);
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = vector3,
        Independent = false,
        ForceFollow = true,
        Parent = curNode.beUnit.beObject.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = data.creator
      };
      curNode.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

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

  private class Draw_BezierLineRender : LineLinkData.IRayLink
  {
    public bool DrawLine(LineLinkData data)
    {
      if (data?._nodeList == null || data._nodeList.Count < 2)
        return false;
      NormalNode head = data._nodeList[0];
      NormalNode second = data._nodeList[1];
      if (head == null || second == null)
        return false;
      if (head.linkEffect == null)
      {
        GameObject pointObj = head.GetPointObj();
        Vector3 pos = head.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = data.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = head.beUnit.beObject.gameObject,
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = data.creator
        };
        head.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
      }
      else if ((UnityEngine.Object) head.lineRenderGroup != (UnityEngine.Object) null)
        head.lineRenderGroup.SetBezier(head.GetPointObj(), second.GetPointObj());
      return true;

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
        if (!(bool) (UnityEngine.Object) cachedComponent)
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup  " + effectObject.name);
        else if (data.IsInvalid())
        {
          Singleton<EffectManager>.instance.RecycleEffect(effectObject);
        }
        else
        {
          head.lineRenderGroup = cachedComponent;
          cachedComponent.SetBezier(head.GetPointObj(), second.GetPointObj());
        }
      }
    }
  }
}
