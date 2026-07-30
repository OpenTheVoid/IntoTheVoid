// Decompiled with JetBrains decompiler
// Type: Protos.MissionData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MissionData : 
  IMessage<MissionData>,
  IMessage,
  IEquatable<MissionData>,
  IDeepCloneable<MissionData>
{
  private static readonly MessageParser<MissionData> _parser = new MessageParser<MissionData>((Func<MissionData>) (() => new MissionData()));
  private UnknownFieldSet _unknownFields;
  public const int MissionIDFieldNumber = 1;
  private int missionID_;
  public const int ProgressFieldNumber = 2;
  private int progress_;

  [DebuggerNonUserCode]
  public static MessageParser<MissionData> Parser => MissionData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[246];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MissionData.Descriptor;
  }

  [DebuggerNonUserCode]
  public MissionData()
  {
  }

  [DebuggerNonUserCode]
  public MissionData(MissionData other)
    : this()
  {
    this.missionID_ = other.missionID_;
    this.progress_ = other.progress_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MissionData Clone() => new MissionData(this);

  [DebuggerNonUserCode]
  public int MissionID
  {
    get => this.missionID_;
    set => this.missionID_ = value;
  }

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MissionData);

  [DebuggerNonUserCode]
  public bool Equals(MissionData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MissionID == other.MissionID && this.Progress == other.Progress && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.MissionID != 0)
    {
      int num2 = hashCode1;
      num1 = this.MissionID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Progress != 0)
    {
      int num3 = hashCode1;
      num1 = this.Progress;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MissionID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MissionID);
    }
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Progress);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MissionID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MissionID);
    if (this.Progress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MissionData other)
  {
    if (other == null)
      return;
    if (other.MissionID != 0)
      this.MissionID = other.MissionID;
    if (other.Progress != 0)
      this.Progress = other.Progress;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.MissionID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Progress = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
