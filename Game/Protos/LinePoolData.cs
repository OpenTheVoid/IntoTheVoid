// Decompiled with JetBrains decompiler
// Type: Protos.LinePoolData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LinePoolData : 
  IMessage<LinePoolData>,
  IMessage,
  IEquatable<LinePoolData>,
  IDeepCloneable<LinePoolData>
{
  private static readonly MessageParser<LinePoolData> _parser = new MessageParser<LinePoolData>((Func<LinePoolData>) (() => new LinePoolData()));
  private UnknownFieldSet _unknownFields;
  public const int LineIDFieldNumber = 1;
  private int lineID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;

  [DebuggerNonUserCode]
  public static MessageParser<LinePoolData> Parser => LinePoolData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[58];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LinePoolData.Descriptor;
  }

  [DebuggerNonUserCode]
  public LinePoolData()
  {
  }

  [DebuggerNonUserCode]
  public LinePoolData(LinePoolData other)
    : this()
  {
    this.lineID_ = other.lineID_;
    this.state_ = other.state_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LinePoolData Clone() => new LinePoolData(this);

  [DebuggerNonUserCode]
  public int LineID
  {
    get => this.lineID_;
    set => this.lineID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LinePoolData);

  [DebuggerNonUserCode]
  public bool Equals(LinePoolData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LineID == other.LineID && this.State == other.State && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LineID != 0)
      hashCode ^= this.LineID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      hashCode ^= this.State.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LineID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LineID);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LineID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LineID);
    if (this.State != RewardStateType.QuestStateInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LinePoolData other)
  {
    if (other == null)
      return;
    if (other.LineID != 0)
      this.LineID = other.LineID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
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
          this.LineID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
