// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.LinkTraversalAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("筛选Link点，决定是否可以行走 (高度以及是否被占领)")]
[TaskCategory("RORCustom/Link")]
[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
[Obsolete("废弃组件")]
public class LinkTraversalAct : Action, IPathModifier
{
  public SharedFloat jumpHeight = (SharedFloat) 10f;
  private EnemyUnit emyUnit;
  private Seeker seeker;
  private bool registerModifier;
  private int prevPenalty;
  private RichAI agent;
  private List<NodeLink2> prevLinks = new List<NodeLink2>();
  public SharedFloat initialAngle = (SharedFloat) 30f;
  public SharedFloat gravity = -9.8f;

  public override void OnStart()
  {
    if (this.jumpHeight == null)
      return;
    this.emyUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
    if (this.emyUnit == null)
    {
      LogManager.LogError("EnemyUnit == null");
    }
    else
    {
      this.seeker = this.emyUnit.beObject.GetComponent<Seeker>();
      if ((UnityEngine.Object) this.seeker == (UnityEngine.Object) null)
      {
        LogManager.LogError("dont find seeker component");
      }
      else
      {
        this.agent = this.emyUnit.beObject.GetComponent<RichAI>();
        this.seeker.RegisterModifier((IPathModifier) this);
        this.prevLinks = this.prevLinks ?? new List<NodeLink2>();
        this.registerModifier = true;
        this.agent.onTraverseOffMeshLink += new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
      }
    }
  }

  private IEnumerator TraverseOffMeshLink(RichSpecial link)
  {
    LinkTraversalAct linkTraversalAct = this;
    if (link.nodeLink.link != null)
    {
      Vector3 firstPostion = link.first.position;
      Vector3 secondPosition = link.second.position;
      Vector3 velocity = Parabola.JobSafe_ParabolaVelocityCalc(firstPostion, secondPosition, linkTraversalAct.initialAngle.Value, linkTraversalAct.gravity.Value);
      bool toHeighter = (double) firstPostion.y < (double) secondPosition.y;
      float lastY = firstPostion.y;
      while (!linkTraversalAct.IsArrive(link.second))
      {
        velocity += Vector3.up * linkTraversalAct.gravity.Value * Time.deltaTime * 1f;
        linkTraversalAct.transform.position += velocity * Time.deltaTime * 1f;
        float offsetY = linkTraversalAct.transform.position.y - lastY;
        if (!linkTraversalAct.IsSkipCurve(offsetY, firstPostion.y, secondPosition.y, toHeighter))
        {
          lastY = linkTraversalAct.transform.position.y;
          yield return (object) new WaitForEndOfFrame();
        }
        else
          break;
      }
      yield return (object) null;
      linkTraversalAct.transform.position = link.second.position;
      firstPostion = new Vector3();
      secondPosition = new Vector3();
      velocity = new Vector3();
    }
    yield return (object) null;
  }

  private bool IsSkipCurve(float offsetY, float firstY, float secondY, bool toHeighter)
  {
    Vector3 position = this.transform.position;
    if (toHeighter)
    {
      if ((double) position.y <= (double) firstY || (double) position.y >= (double) secondY || (double) offsetY >= 0.0)
        goto label_4;
    }
    else if ((double) this.transform.position.y >= (double) secondY)
      goto label_4;
    return true;
label_4:
    return false;
  }

  private bool IsArrive(Transform target)
  {
    return (double) Vector3.Distance(this.transform.position, target.transform.position) <= 0.30000001192092896;
  }

  private bool IsArrive(FakeTransform target)
  {
    return (double) Vector3.Distance(this.transform.position, target.position) <= 0.30000001192092896;
  }

  public override void OnEnd()
  {
  }

  public override void OnBehaviorComplete() => this.RmvModifer();

  public override void OnReset()
  {
    base.OnReset();
    this.emyUnit = (EnemyUnit) null;
    this.seeker = (Seeker) null;
    this.registerModifier = false;
    this.prevPenalty = 0;
    this.agent = (RichAI) null;
    this.prevLinks = (List<NodeLink2>) null;
  }

  public override TaskStatus OnUpdate()
  {
    return (UnityEngine.Object) this.seeker == (UnityEngine.Object) null || this.emyUnit == null || this.jumpHeight == null ? TaskStatus.Failure : TaskStatus.Success;
  }

  private void RmvModifer()
  {
    if (!this.registerModifier)
      return;
    if ((bool) (UnityEngine.Object) this.seeker)
      this.seeker.DeregisterModifier((IPathModifier) this);
    if ((bool) (UnityEngine.Object) this.agent)
      this.agent.onTraverseOffMeshLink -= new Func<RichSpecial, IEnumerator>(this.TraverseOffMeshLink);
    this.registerModifier = false;
  }

  private void InverseLinks()
  {
    if (this.prevLinks == null)
      return;
    for (int index = 0; index < this.prevLinks.Count; ++index)
    {
      this.prevLinks[index].beOccupied = false;
      this.prevLinks[index].occupiedUnit = (ILinkUnitOwner) null;
    }
  }

  public int Order => 100;

  public void PreProcess(Path path)
  {
  }

  public void Apply(Path p)
  {
    this.InverseLinks();
    this.prevLinks.Clear();
    List<GraphNode> path = p.path;
    if (LinqExtensions.IsNullOrEmpty<GraphNode>((IList<GraphNode>) path))
      return;
    for (int index1 = 0; index1 < path.Count; ++index1)
    {
      NodeLink2 nodeLink = NodeLink2.GetNodeLink(path[index1]);
      if ((bool) (UnityEngine.Object) nodeLink)
      {
        int index2 = index1;
        uint graphIndex = path[index2].GraphIndex;
        int index3 = index1 + 1;
        while (index3 < path.Count && (int) path[index3].GraphIndex == (int) graphIndex)
          ++index3;
        index1 = index3 - 1;
        if (index1 - index2 > 1)
          LogManager.LogError("NodeLink2 path length greater than two (2) nodes. " + (index1 - index2).ToString());
        else if (index1 - index2 == 0)
          continue;
        nodeLink.beOccupied = true;
        nodeLink.occupiedUnit = (ILinkUnitOwner) this.emyUnit;
        this.prevLinks.Add(nodeLink);
      }
    }
  }
}
