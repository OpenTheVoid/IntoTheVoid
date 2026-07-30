// Decompiled with JetBrains decompiler
// Type: BehaviorSelection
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
public class BehaviorSelection : MonoBehaviour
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
  private Animation markerAnimation;
  private BehaviorSelection.BehaviorSelectionType selectionType;
  private BehaviorSelection.BehaviorSelectionType prevSelectionType;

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
    this.markerAnimation = this.marker.GetComponent<Animation>();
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
      this.selectionType = (BehaviorSelection.BehaviorSelectionType) ((int) (this.selectionType - 1) % 17);
      if (this.selectionType < BehaviorSelection.BehaviorSelectionType.MoveTowards)
        this.selectionType = BehaviorSelection.BehaviorSelectionType.Queue;
      this.SelectionChanged();
    }
    GUILayout.Box(BehaviorSelection.SplitCamelCase(this.selectionType.ToString()), new GUILayoutOption[1]
    {
      GUILayout.Width(220f)
    });
    if (GUILayout.Button("->", Array.Empty<GUILayoutOption>()))
    {
      this.prevSelectionType = this.selectionType;
      this.selectionType = (BehaviorSelection.BehaviorSelectionType) ((int) (this.selectionType + 1) % 17);
      this.SelectionChanged();
    }
    GUILayout.EndHorizontal();
    GUILayout.Box(this.Description(), this.descriptionGUISkin.box, Array.Empty<GUILayoutOption>());
    if (this.selectionType == BehaviorSelection.BehaviorSelectionType.CanHearObject && GUILayout.Button("Play Sound", Array.Empty<GUILayoutOption>()))
      this.marker.GetComponent<AudioSource>().Play();
    GUILayout.EndVertical();
  }

  private string Description()
  {
    string str = "";
    switch (this.selectionType)
    {
      case BehaviorSelection.BehaviorSelectionType.MoveTowards:
        str = "The Move Towards task will move the agent towards the target (without pathfinding). In this example the green agent is moving towards the red dot.";
        break;
      case BehaviorSelection.BehaviorSelectionType.RotateTowards:
        str = "The Rotate Towards task rotate the agent towards the target. In this example the green agent is rotating towards the red dot.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Seek:
        str = "The Seek task will move the agent towards the target with pathfinding. In this example the green agent is seeking the red dot (which moves).";
        break;
      case BehaviorSelection.BehaviorSelectionType.Flee:
        str = "The Flee task will move the agent away from the target with pathfinding. In this example the green agent is fleeing from red dot (which moves).";
        break;
      case BehaviorSelection.BehaviorSelectionType.Pursue:
        str = "The Pursue task is similar to the Seek task except the Pursue task predicts where the target is going to be in the future. This allows the agent to arrive at the target earlier than it would have with the Seek task.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Evade:
        str = "The Evade task is similar to the Flee task except the Evade task predicts where the target is going to be in the future. This allows the agent to flee from the target earlier than it would have with the Flee task.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Follow:
        str = "The Follow task will allow the agent to continuously follow a GameObject. In this example the green agent is following the red dot.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Patrol:
        str = "The Patrol task moves from waypoint to waypint. In this example the green agent is patrolling with four different waypoints (the white dots).";
        break;
      case BehaviorSelection.BehaviorSelectionType.Cover:
        str = "The Cover task will move the agent into cover from its current position. In this example the agent sees cover in front of it so takes cover behind the wall.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Wander:
        str = "The Wander task moves the agent randomly throughout the map with pathfinding.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Search:
        str = "The Search task will search the map by wandering until it finds the target. It can find the target by seeing or hearing the target. In this example the Search task is looking for the red dot.";
        break;
      case BehaviorSelection.BehaviorSelectionType.WithinDistance:
        str = "The Within Distance task is a conditional task that returns success when another object comes within distance of the current agent. In this example the Within Distance task is paired with the Seek task so the agent will move towards the target as soon as the target within distance.";
        break;
      case BehaviorSelection.BehaviorSelectionType.CanSeeObject:
        str = "The Can See Object task is a conditional task that returns success when it sees an object in front of the current agent. In this example the Can See Object task is paired with the Seek task so the agent will move towards the target as soon as the target is seen.";
        break;
      case BehaviorSelection.BehaviorSelectionType.CanHearObject:
        str = "The Can Hear Object task is a conditional task that returns success when it hears another object. Press the \"Play\" button to emit a sound from the red dot. If the red dot is within range of the agent when the sound is played then the agent will move towards the red dot with the Seek task.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Flock:
        str = "The Flock task moves a group of objects together in a pattern (which can be adjusted). In this example the Flock task is controlling all 30 objects. There are no colliders on the objects - the Flock task is completing managing the position of all of the objects";
        break;
      case BehaviorSelection.BehaviorSelectionType.LeaderFollow:
        str = "The Leader Follow task moves a group of objects behind a leader object. There are two behavior trees running in this example - one for the leader (who is patrolling the area) and one for the group of objects. Again, there is are no colliders on the objects.";
        break;
      case BehaviorSelection.BehaviorSelectionType.Queue:
        str = "The Queue task will move a group of objects through a small space in an organized way. In this example the Queue task is controlling all of the objects. Another way to move all of the objects through the doorway is with the seek task, however with this approach the objects would group up at the doorway.";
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
      case BehaviorSelection.BehaviorSelectionType.MoveTowards:
        this.marker.transform.position = new Vector3(20f, 1f, -20f);
        this.marker.SetActive(true);
        this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.RotateTowards:
        this.marker.transform.position = new Vector3(20f, 1f, 10f);
        this.marker.SetActive(true);
        this.mainBot.transform.position = new Vector3(0.0f, 1f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Seek:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.markerAnimation["MarkerSeek"].time = 0.0f;
        this.markerAnimation["MarkerSeek"].speed = 1f;
        this.markerAnimation.Play("MarkerSeek");
        this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Flee:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.markerAnimation["MarkerFlee"].time = 0.0f;
        this.markerAnimation["MarkerFlee"].speed = 1f;
        this.markerAnimation.Play("MarkerFlee");
        this.mainBot.transform.position = new Vector3(10f, 1f, 18f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Pursue:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.markerAnimation["MarkerPersue"].time = 0.0f;
        this.markerAnimation["MarkerPersue"].speed = 1f;
        this.markerAnimation.Play("MarkerPersue");
        this.mainBot.transform.position = new Vector3(-20f, 1f, 0.0f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 90f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Evade:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.markerAnimation["MarkerEvade"].time = 0.0f;
        this.markerAnimation["MarkerEvade"].speed = 1f;
        this.markerAnimation.Play("MarkerEvade");
        this.mainBot.transform.position = new Vector3(0.0f, 1f, 18f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Follow:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.markerAnimation["MarkerFollow"].time = 0.0f;
        this.markerAnimation["MarkerFollow"].speed = 1f;
        this.markerAnimation.Play("MarkerFollow");
        this.mainBot.transform.position = new Vector3(20f, 1f, 15f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Patrol:
        for (int index = 0; index < this.waypoints.Length; ++index)
          this.waypoints[index].SetActive(true);
        this.mainBot.transform.position = new Vector3(-20f, 1f, 20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 180f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Cover:
        this.mainBot.transform.position = new Vector3(-5f, 1f, -10f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Wander:
        this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Search:
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.marker.SetActive(true);
        this.mainBot.transform.position = new Vector3(-20f, 1f, -20f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.WithinDistance:
        this.marker.SetActive(true);
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.markerAnimation["MarkerPersue"].time = 0.0f;
        this.markerAnimation["MarkerPersue"].speed = 1f;
        this.markerAnimation.Play("MarkerPersue");
        this.mainBot.transform.position = new Vector3(-15f, 1f, 2f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.CanSeeObject:
        this.marker.SetActive(true);
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.markerAnimation["MarkerPersue"].time = 0.0f;
        this.markerAnimation["MarkerPersue"].speed = 1f;
        this.markerAnimation.Play("MarkerPersue");
        this.markerAnimation.enabled = true;
        this.mainBot.transform.position = new Vector3(-15f, 1f, -10f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.CanHearObject:
        this.marker.SetActive(true);
        this.marker.transform.position = new Vector3(20f, 1f, 20f);
        this.markerAnimation["MarkerPersue"].time = 0.0f;
        this.markerAnimation["MarkerPersue"].speed = 1f;
        this.markerAnimation.Play("MarkerPersue");
        this.mainBot.transform.position = new Vector3(-15f, 1f, -10f);
        this.mainBot.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        this.mainBot.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Flock:
        Camera.main.transform.position = new Vector3(0.0f, 90f, -150f);
        for (int index = 0; index < this.flockGroup.transform.childCount; ++index)
          this.flockGroup.transform.GetChild(index).gameObject.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.LeaderFollow:
        for (int index = 0; index < this.waypointsA.Length; ++index)
          this.waypointsA[index].SetActive(true);
        this.mainBot.transform.position = new Vector3(0.0f, 1f, -130f);
        this.mainBot.SetActive(true);
        Camera.main.transform.position = new Vector3(0.0f, 90f, -150f);
        for (int index = 0; index < this.followGroup.transform.childCount; ++index)
          this.followGroup.transform.GetChild(index).gameObject.SetActive(true);
        break;
      case BehaviorSelection.BehaviorSelectionType.Queue:
        this.marker.transform.position = new Vector3(45f, 1f, 0.0f);
        for (int index = 0; index < this.queueGroup.transform.childCount; ++index)
          this.queueGroup.transform.GetChild(index).gameObject.SetActive(true);
        break;
    }
    this.StartCoroutine("EnableBehavior");
  }

  private void DisableAll()
  {
    this.StopCoroutine("EnableBehavior");
    this.behaviorTreeGroup[(int) this.prevSelectionType].DisableBehavior();
    if (this.prevSelectionType == BehaviorSelection.BehaviorSelectionType.LeaderFollow)
      this.behaviorTreeGroup[17].DisableBehavior();
    this.markerAnimation.Stop();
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
    if (this.selectionType == BehaviorSelection.BehaviorSelectionType.LeaderFollow)
      this.behaviorTreeGroup[17].EnableBehavior();
  }

  private enum BehaviorSelectionType
  {
    MoveTowards,
    RotateTowards,
    Seek,
    Flee,
    Pursue,
    Evade,
    Follow,
    Patrol,
    Cover,
    Wander,
    Search,
    WithinDistance,
    CanSeeObject,
    CanHearObject,
    Flock,
    LeaderFollow,
    Queue,
    Last,
  }
}
