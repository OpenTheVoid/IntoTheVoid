// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetMileScoreRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatSetMileScoreRequest : 
  IMessage<CheatSetMileScoreRequest>,
  IMessage,
  IEquatable<CheatSetMileScoreRequest>,
  IDeepCloneable<CheatSetMileScoreRequest>
{
  private static readonly MessageParser<CheatSetMileScoreRequest> _parser = new MessageParser<CheatSetMileScoreRequest>((Func<CheatSetMileScoreRequest>) (() => new CheatSetMileScoreRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CampIDFieldNumber = 1;
  private int campID_;
  public const int ScoreFieldNumber = 2;
  private int score_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetMileScoreRequest> Parser => CheatSetMileScoreRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[61];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetMileScoreRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreRequest(CheatSetMileScoreRequest other)
    : this()
  {
    this.campID_ = other.campID_;
    this.score_ = other.score_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetMileScoreRequest Clone() => new CheatSetMileScoreRequest(this);

  [DebuggerNonUserCode]
  public int CampID
  {
    get => this.campID_;
    set => this.campID_ = value;
  }

  [DebuggerNonUserCode]
  public int Score
  {
    get => this.score_;
    set => this.score_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetMileScoreRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetMileScoreRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CampID == other.CampID && this.Score == other.Score && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CampID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CampID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Score != 0)
    {
      int num3 = hashCode1;
      num1 = this.Score;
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
    if (this.CampID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CampID);
    }
    if (this.Score != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Score);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CampID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CampID);
    if (this.Score != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Score);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetMileScoreRequest other)
  {
    if (other == null)
      return;
    if (other.CampID != 0)
      this.CampID = other.CampID;
    if (other.Score != 0)
      this.Score = other.Score;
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
          this.CampID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Score = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
