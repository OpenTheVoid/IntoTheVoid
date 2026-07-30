// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Profiler
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class Profiler
{
  private Stopwatch _continueWatch = new Stopwatch();
  private Stopwatch _stepWatch = new Stopwatch();
  private Stopwatch _snapWatch = new Stopwatch();
  private double _continueTotal;
  private double _snapTotal;
  private double _stepTotal;
  private string[] _currStepStack;
  private Profiler.StepDetails _currStepDetails;
  private ProfileNode _rootNode;
  private int _numContinues;
  private List<Profiler.StepDetails> _stepDetails = new List<Profiler.StepDetails>();
  private static double _millisecsPerTick = 1000.0 / (double) Stopwatch.Frequency;

  public ProfileNode rootNode => this._rootNode;

  public Profiler() => this._rootNode = new ProfileNode();

  public string Report()
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendFormat("{0} CONTINUES / LINES:\n", (object) this._numContinues);
    stringBuilder.AppendFormat("TOTAL TIME: {0}\n", (object) Profiler.FormatMillisecs(this._continueTotal));
    stringBuilder.AppendFormat("SNAPSHOTTING: {0}\n", (object) Profiler.FormatMillisecs(this._snapTotal));
    stringBuilder.AppendFormat("OTHER: {0}\n", (object) Profiler.FormatMillisecs(this._continueTotal - (this._stepTotal + this._snapTotal)));
    stringBuilder.Append(this._rootNode.ToString());
    return stringBuilder.ToString();
  }

  public void PreContinue()
  {
    this._continueWatch.Reset();
    this._continueWatch.Start();
  }

  public void PostContinue()
  {
    this._continueWatch.Stop();
    this._continueTotal += this.Millisecs(this._continueWatch);
    ++this._numContinues;
  }

  public void PreStep()
  {
    this._currStepStack = (string[]) null;
    this._stepWatch.Reset();
    this._stepWatch.Start();
  }

  public void Step(CallStack callstack)
  {
    this._stepWatch.Stop();
    string[] strArray = new string[callstack.elements.Count];
    for (int index1 = 0; index1 < strArray.Length; ++index1)
    {
      string str = "";
      if (!callstack.elements[index1].currentPointer.isNull)
      {
        Path path = callstack.elements[index1].currentPointer.path;
        for (int index2 = 0; index2 < path.length; ++index2)
        {
          Path.Component component = path.GetComponent(index2);
          if (!component.isIndex)
          {
            str = component.name;
            break;
          }
        }
      }
      strArray[index1] = str;
    }
    this._currStepStack = strArray;
    Object @object = callstack.currentElement.currentPointer.Resolve();
    ControlCommand controlCommand = @object as ControlCommand;
    string str1 = !(bool) (Object) controlCommand ? @object.GetType().Name : controlCommand.commandType.ToString() + " CC";
    this._currStepDetails = new Profiler.StepDetails()
    {
      type = str1,
      obj = @object
    };
    this._stepWatch.Start();
  }

  public void PostStep()
  {
    this._stepWatch.Stop();
    double duration = this.Millisecs(this._stepWatch);
    this._stepTotal += duration;
    this._rootNode.AddSample(this._currStepStack, duration);
    this._currStepDetails.time = duration;
    this._stepDetails.Add(this._currStepDetails);
  }

  public string StepLengthReport()
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine($"TOTAL: {this._rootNode.totalMillisecs.ToString()}ms");
    stringBuilder.AppendLine("AVERAGE STEP TIMES: " + string.Join(", ", this._stepDetails.GroupBy<Profiler.StepDetails, string>((Func<Profiler.StepDetails, string>) (s => s.type)).Select<IGrouping<string, Profiler.StepDetails>, KeyValuePair<string, double>>((Func<IGrouping<string, Profiler.StepDetails>, KeyValuePair<string, double>>) (typeToDetails => new KeyValuePair<string, double>(typeToDetails.Key, typeToDetails.Average<Profiler.StepDetails>((Func<Profiler.StepDetails, double>) (d => d.time))))).OrderByDescending<KeyValuePair<string, double>, double>((Func<KeyValuePair<string, double>, double>) (stepTypeToAverage => stepTypeToAverage.Value)).Select<KeyValuePair<string, double>, string>((Func<KeyValuePair<string, double>, string>) (stepTypeToAverage => $"{stepTypeToAverage.Key}: {stepTypeToAverage.Value.ToString()}ms")).ToArray<string>()));
    stringBuilder.AppendLine("ACCUMULATED STEP TIMES: " + string.Join(", ", this._stepDetails.GroupBy<Profiler.StepDetails, string>((Func<Profiler.StepDetails, string>) (s => s.type)).Select<IGrouping<string, Profiler.StepDetails>, KeyValuePair<string, double>>((Func<IGrouping<string, Profiler.StepDetails>, KeyValuePair<string, double>>) (typeToDetails => new KeyValuePair<string, double>($"{typeToDetails.Key} (x{typeToDetails.Count<Profiler.StepDetails>().ToString()})", typeToDetails.Sum<Profiler.StepDetails>((Func<Profiler.StepDetails, double>) (d => d.time))))).OrderByDescending<KeyValuePair<string, double>, double>((Func<KeyValuePair<string, double>, double>) (stepTypeToAccum => stepTypeToAccum.Value)).Select<KeyValuePair<string, double>, string>((Func<KeyValuePair<string, double>, string>) (stepTypeToAccum => $"{stepTypeToAccum.Key}: {stepTypeToAccum.Value.ToString()}")).ToArray<string>()));
    return stringBuilder.ToString();
  }

  public string Megalog()
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.AppendLine("Step type\tDescription\tPath\tTime");
    foreach (Profiler.StepDetails stepDetail in this._stepDetails)
    {
      stringBuilder.Append(stepDetail.type);
      stringBuilder.Append("\t");
      stringBuilder.Append(stepDetail.obj.ToString());
      stringBuilder.Append("\t");
      stringBuilder.Append((object) stepDetail.obj.path);
      stringBuilder.Append("\t");
      stringBuilder.AppendLine(stepDetail.time.ToString("F8"));
    }
    return stringBuilder.ToString();
  }

  public void PreSnapshot()
  {
    this._snapWatch.Reset();
    this._snapWatch.Start();
  }

  public void PostSnapshot()
  {
    this._snapWatch.Stop();
    this._snapTotal += this.Millisecs(this._snapWatch);
  }

  private double Millisecs(Stopwatch watch)
  {
    return (double) watch.ElapsedTicks * Profiler._millisecsPerTick;
  }

  public static string FormatMillisecs(double num)
  {
    if (num > 5000.0)
      return $"{num / 1000.0:N1} secs";
    if (num > 1000.0)
      return $"{num / 1000.0:N2} secs";
    if (num > 100.0)
      return $"{num:N0} ms";
    if (num > 1.0)
      return $"{num:N1} ms";
    return num > 0.01 ? $"{num:N3} ms" : $"{num:N} ms";
  }

  private struct StepDetails
  {
    public string type;
    public Object obj;
    public double time;
  }
}
