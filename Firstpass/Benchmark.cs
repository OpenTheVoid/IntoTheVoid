// Decompiled with JetBrains decompiler
// Type: Benchmark
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Exploder;
using Exploder.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class Benchmark : MonoBehaviour
{
  public GameObject testObjects;
  private MeshRenderer[] objects;
  private int index;
  private int rounds = 5;
  private int batchIndex;
  private int[] batches = new int[3]{ 30, 60, 100 };
  private readonly Dictionary<string, Benchmark.Report> report = new Dictionary<string, Benchmark.Report>();

  private void AddReport(Benchmark.Report r)
  {
    if (this.report.ContainsKey(r.name))
    {
      this.report[r.name].ms += r.ms;
      ++this.report[r.name].count;
      this.report[r.name].frames += r.frames;
    }
    else
      this.report.Add(r.name, r);
  }

  private void PrintReport()
  {
    Debug.Log((object) "PrintReportTotal");
    string contents = "Report:\n\n";
    foreach (Benchmark.Report report in this.report.Values)
    {
      string str = $"{report.name}: {(ValueType) (float) ((double) report.ms / (double) report.count)}[ms] {report.frames / report.count}[frames]";
      contents = $"{contents}{str}\n";
    }
    File.WriteAllText("c:\\Development\\Unity\\AssetStore\\exploder-git\\benchmark.txt", contents);
  }

  private void Start()
  {
    this.objects = this.testObjects.GetComponentsInChildren<MeshRenderer>(true);
  }

  private void OnGUI()
  {
    if (!GUI.Button(new Rect(10f, 10f, 100f, 50f), "Start"))
      return;
    this.ExplodeObject();
  }

  private void ExplodeObject()
  {
    if (this.rounds == 0)
    {
      ++this.batchIndex;
      this.rounds = 5;
      if (this.batchIndex >= this.batches.Length)
      {
        this.PrintReport();
        return;
      }
    }
    int targetFragments = this.batches[this.batchIndex];
    ExploderSingleton.Instance.TargetFragments = targetFragments;
    if (this.index >= this.objects.Length)
    {
      FragmentPool.Instance.DeactivateFragments();
      --this.rounds;
      this.index = 0;
    }
    this.objects[this.index].gameObject.SetActive(true);
    ExploderSingleton.Instance.ExplodeObject(this.objects[this.index].gameObject, (ExploderObject.OnExplosion) ((ms, state) =>
    {
      if (state != ExploderObject.ExplosionState.ExplosionFinished)
        return;
      int processingFrames = ExploderSingleton.Instance.ProcessingFrames;
      this.AddReport(new Benchmark.Report()
      {
        name = $"{this.objects[this.index].gameObject.name}[{targetFragments.ToString()}]",
        ms = ms,
        frames = processingFrames,
        count = 1
      });
      ++this.index;
      this.ExplodeObject();
    }));
  }

  private class Report
  {
    public string name;
    public float ms;
    public int frames;
    public int count;
  }
}
