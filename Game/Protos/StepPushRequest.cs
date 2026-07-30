// Decompiled with JetBrains decompiler
// Type: Protos.StepPushRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class StepPushRequest : 
  IMessage<StepPushRequest>,
  IMessage,
  IEquatable<StepPushRequest>,
  IDeepCloneable<StepPushRequest>
{
  private static readonly MessageParser<StepPushRequest> _parser = new MessageParser<StepPushRequest>((Func<StepPushRequest>) (() => new StepPushRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int StepIDFieldNumber = 2;
  private int stepID_;

  [DebuggerNonUserCode]
  public static MessageParser<StepPushRequest> Parser => StepPushRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => LevelReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StepPushRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public StepPushRequest()
  {
  }

  [DebuggerNonUserCode]
  public StepPushRequest(StepPushRequest other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.stepID_ = other.stepID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StepPushRequest Clone() => new StepPushRequest(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public int StepID
  {
    get => this.stepID_;
    set => this.stepID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StepPushRequest);

  [DebuggerNonUserCode]
  public bool Equals(StepPushRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.StepID == other.StepID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.LevelID != 0)
    {
      int num2 = hashCode1;
      num1 = this.LevelID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.StepID != 0)
    {
      int num3 = hashCode1;
      num1 = this.StepID;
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
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LevelID);
    }
    if (this.StepID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.StepID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    if (this.StepID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StepID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StepPushRequest other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    if (other.StepID != 0)
      this.StepID = other.StepID;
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
          this.LevelID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.StepID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
