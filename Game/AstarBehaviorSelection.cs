// Decompiled with JetBrains decompiler
// Type: AstarBehaviorSelection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
public class AstarBehaviorSelection : MonoBehaviour
{
  public GameObject marker;
  public GameObject mainBot;
  public GameObject flockGroup;
  public GameObject followGroup;
  public GameObject queueGroup;
  public GameObject[] waypoints;
  public GameObject[] waypointsA;
  public GUISkin descriptionGUISkin;
  private Vector3[] flockGroupPosition;
  private Vector3[] followGroupPosition;
  private Vector3[] queueGroupPosition;
  private Quaternion[] flockGroupRotation;
  private Quaternion[] followGroupRotation;
  private Quaternion[] queueGroupRotation;
  private Dictionary<int, BehaviorTree> behaviorTreeGroup = new Dictionary<int, BehaviorTree>();
  private AstarBehaviorSelection.BehaviorSelectionType selectionType;
  private AstarBehaviorSelection.BehaviorSelectionType prevSelectionType;

  public void Start()
  {
    BehaviorTree[] components1 = this.mainBot.GetComponents<BehaviorTree>();
    for (int index = 0; index < components1.Length; ++index)
      this.behaviorTreeGroup.Add(components1[index].Group, components1[index]);
    BehaviorTree[] components2 = Camera.main.GetComponents<BehaviorTree>();
    for (int index = 0; index < components2.Length; ++index)
      this.behaviorTreeGroup.Add(components2[index].Group, components2[index]);
    this.flockGroupPosition = new Vector3[this.flockGroup.transform.childCount];
    this.flockGroupRotation = new Quaternion[this.flockGroup.transform.childCount];
    for (int index = 0; index < this.flockGroup.transform.childCount; ++index)
    {
      this.flockGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.flockGroupPosition[index] = this.flockGroup.transform.GetChild(index).transform.position;
      this.flockGroupRotation[index] = this.flockGroup.transform.GetChild(index).transform.rotation;
    }
    this.followGroupPosition = new Vector3[this.followGroup.transform.childCount];
    this.followGroupRotation = new Quaternion[this.followGroup.transform.childCount];
    for (int index = 0; index < this.followGroup.transform.childCount; ++index)
    {
      this.followGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.followGroupPosition[index] = this.followGroup.transform.GetChild(index).transform.position;
      this.followGroupRotation[index] = this.followGroup.transform.GetChild(index).transform.rotation;
    }
    this.queueGroupPosition = new Vector3[this.queueGroup.transform.childCount];
    this.queueGroupRotation = new Quaternion[this.queueGroup.transform.childCount];
    for (int index = 0; index < this.queueGroup.transform.childCount; ++index)
    {
      this.queueGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.queueGroupPosition[index] = this.queueGroup.transform.GetChild(index).transform.position;
      this.queueGroupRotation[index] = this.queueGroup.transform.GetChild(index).transform.rotation;
    }
    this.SelectionChanged();
  }

  public void OnGUI()
  {
    GUILayout.BeginVertical(new GUILayoutOption[1]
    {
      GUILayout.Width(300f)
    });
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    if (GUILayout.Button("<-", Array.Empty<GUILayoutOption>()))
    {
      this.prevSelectionType = this.selectionType;
      this.selectionType = (AstarBehaviorSelection.BehaviorSelectionType) ((int) (this.selectionType - 1) % 12);
      if (this.selectionType < AstarBehaviorSelection.BehaviorSelectionType.Seek)
        this.selectionType = AstarBehaviorSelection.BehaviorSelectionType.Queue;
      this.SelectionChanged();
    }
    GUILayout.Box(AstarBehaviorSelection.SplitCamelCase(this.selectionType.ToString()), new GUILayoutOption[1]
    {
      GUILayout.Width(220f)
    });
    if (GUILayout.Button("->", Array.Empty<GUILayoutOption>()))
    {
      this.prevSelectionType = this.selectionType;
      this.selectionType = (AstarBehaviorSelection.BehaviorSelectionType) ((int) (this.selectionType + 1) % 12);
      this.SelectionChanged();
    }
    GUILayout.EndHorizontal();
    GUILayout.Box(this.Description(), this.descriptionGUISkin.box, Array.Empty<GUILayoutOption>());
    GUILayout.EndVertical();
  }

  private string Description()
  {
    string str = "";
    switch (this.selectionType)
    {
      case AstarBehaviorSelection.BehaviorSelectionType.Seek:
        str = "The Seek task will move the agent towards the target with pathfinding. In this example the green agent is seeking the red dot (which moves).";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Flee:
        str = "The Flee task will move the agent away from the target with pathfinding. In this example the green agent is fleeing from red dot (which moves).";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Pursue:
        str = "The Pursue task is similar to the Seek task except the Pursue task predicts where the target is going to be in the future. This allows the agent to arrive at the target earlier than it would have with the Seek task.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Evade:
        str = "The Evade task is similar to the Flee task except the Evade task predicts where the target is going to be in the future. This allows the agent to flee from the target earlier than it would have with the Flee task.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Follow:
        str = "The Follow task will allow the agent to continuously follow a GameObject. In this example the green agent is following the red dot.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Patrol:
        str = "The Patrol task moves from waypoint to waypint. In this example the green agent is patrolling with four different waypoints (the white dots).";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Cover:
        str = "The Cover task will move the agent into cover from its current position. In this example the agent sees cover in front of it so takes cover behind the wall.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Wander:
        str = "The Wander task moves the agent randomly throughout the map with pathfinding.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Search:
        str = "The Search task will search the map by wandering until it finds the target. It can find the target by seeing or hearing the target. In this example the Search task is looking for the red dot.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Flock:
        str = "The Flock task moves a group of objects together in a pattern (which can be adjusted). In this example the Flock task is controlling all 30 objects.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.LeaderFollow:
        str = "The Leader Follow task moves a group of objects behind a leader object. There are two behavior trees running in this example - one for the leader (who is patrolling the area) and one for the group of objects.";
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Queue:
        str = "The Queue task will move a group of objects through a small space in an organized way. In this example the Queue task is controlling all of the objects. Another way to move all of the objects through the doorway is with the seek task, however with this approach the objects would group up at hte doorway.";
        break;
    }
    return str;
  }

  private static string SplitCamelCase(string s)
  {
    s = new Regex("(?<=[A-Z])(?=[A-Z][a-z])|(?<=[^A-Z])(?=[A-Z])|(?<=[A-Za-z])(?=[^A-Za-z])", RegexOptions.IgnorePatternWhitespace).Replace(s, " ");
    return (char.ToUpper(s[0]).ToString() + s.Substring(1)).Trim();
  }

  private void SelectionChanged()
  {
    this.DisableAll();
    switch (this.selectionType)
    {
      case AstarBehaviorSelection.BehaviorSelectionType.Seek:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.marker.GetComponent<Animation>()["MarkerSeek"].time = 0.0f;
        this.marker.GetComponent<Animation>()["MarkerSeek"].speed = 1f;
        this.marker.GetComponent<Animation>().Play("MarkerSeek");
        this.mainBot.transform.position = new Vector3(-20f, 0.0f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Flee:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.marker.GetComponent<Animation>()["MarkerFlee"].time = 0.0f;
        this.marker.GetComponent<Animation>()["MarkerFlee"].speed = 1f;
        this.marker.GetComponent<Animation>().Play("MarkerFlee");
        this.mainBot.transform.position = new Vector3(10f, 0.0f, 18f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Pursue:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.marker.GetComponent<Animation>()["MarkerPersue"].time = 0.0f;
        this.marker.GetComponent<Animation>()["MarkerPersue"].speed = 1f;
        this.marker.GetComponent<Animation>().Play("MarkerPersue");
        this.mainBot.transform.position = new Vector3(-20f, 0.0f, 0.0f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 90f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Evade:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.marker.GetComponent<Animation>()["MarkerEvade"].time = 0.0f;
        this.marker.GetComponent<Animation>()["MarkerEvade"].speed = 1f;
        this.marker.GetComponent<Animation>().Play("MarkerEvade");
        this.mainBot.transform.position = new Vector3(0.0f, 0.0f, 18f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Follow:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.marker.GetComponent<Animation>()["MarkerFollow"].time = 0.0f;
        this.marker.GetComponent<Animation>()["MarkerFollow"].speed = 1f;
        this.marker.GetComponent<Animation>().Play("MarkerFollow");
        this.mainBot.transform.position = new Vector3(20f, 0.0f, 15f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Patrol:
        for (int index = 0; index < this.waypoints.Length; ++index)
          this.waypoints[index].SetActive(true);
        this.mainBot.transform.position = new Vector3(-20f, 0.0f, 20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Cover:
        this.mainBot.transform.position = new Vector3(-5f, 0.0f, -10f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Wander:
        this.mainBot.transform.position = new Vector3(-20f, 0.0f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Search:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.mainBot.transform.position = new Vector3(-20f, 0.0f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Flock:
        Camera.main.transform.position = new Vector3(0.0f, 90f, -150f);
        for (int index = 0; index < this.flockGroup.transform.childCount; ++index)
          this.flockGroup.transform.GetChild(index).gameObject.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.LeaderFollow:
        for (int index = 0; index < this.waypointsA.Length; ++index)
          this.waypointsA[index].SetActive(true);
        this.mainBot.transform.position = new Vector3(0.0f, 0.0f, -130f);
        this.mainBot.SetActive(true);
        Camera.main.transform.position = new Vector3(0.0f, 90f, -150f);
        for (int index = 0; index < this.followGroup.transform.childCount; ++index)
          this.followGroup.transform.GetChild(index).gameObject.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
      case AstarBehaviorSelection.BehaviorSelectionType.Queue:
        this.marker.transform.position = new Vector3(45f, 0.0f, 0.0f);
        for (int index = 0; index < this.queueGroup.transform.childCount; ++index)
          this.queueGroup.transform.GetChild(index).gameObject.SetActive(true);
        this.StartCoroutine("EnableBehavior");
        break;
    }
  }

  private void DisableAll()
  {
    this.StopCoroutine("EnableBehavior");
    this.behaviorTreeGroup[(int) this.prevSelectionType].DisableBehavior();
    if (this.prevSelectionType == AstarBehaviorSelection.BehaviorSelectionType.LeaderFollow)
      this.behaviorTreeGroup[12].DisableBehavior();
    this.marker.GetComponent<Animation>().Stop();
    this.marker.SetActive(false);
    this.mainBot.SetActive(false);
    Camera.main.transform.position = new Vector3(0.0f, 90f, 0.0f);
    for (int index = 0; index < this.flockGroup.transform.childCount; ++index)
    {
      this.flockGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.flockGroup.transform.GetChild(index).transform.SetPositionAndRotation(this.flockGroupPosition[index], this.flockGroupRotation[index]);
    }
    for (int index = 0; index < this.followGroup.transform.childCount; ++index)
    {
      this.followGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.followGroup.transform.GetChild(index).transform.SetPositionAndRotation(this.followGroupPosition[index], this.followGroupRotation[index]);
    }
    for (int index = 0; index < this.queueGroup.transform.childCount; ++index)
    {
      this.queueGroup.transform.GetChild(index).gameObject.SetActive(false);
      this.queueGroup.transform.GetChild(index).transform.SetPositionAndRotation(this.queueGroupPosition[index], this.queueGroupRotation[index]);
    }
    for (int index = 0; index < this.waypoints.Length; ++index)
      this.waypoints[index].SetActive(false);
    for (int index = 0; index < this.waypointsA.Length; ++index)
      this.waypointsA[index].SetActive(false);
  }

  private IEnumerator EnableBehavior()
  {
    yield return (object) new WaitForSeconds(0.5f);
    this.behaviorTreeGroup[(int) this.selectionType].EnableBehavior();
    if (this.selectionType == AstarBehaviorSelection.BehaviorSelectionType.LeaderFollow)
      this.behaviorTreeGroup[12].EnableBehavior();
  }

  private enum BehaviorSelectionType
  {
    Seek,
    Flee,
    Pursue,
    Evade,
    Follow,
    Patrol,
    Cover,
    Wander,
    Search,
    Flock,
    LeaderFollow,
    Queue,
    Last,
  }
}
