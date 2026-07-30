// Decompiled with JetBrains decompiler
// Type: Protos.ExaminationSettleRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExaminationSettleRequest : 
  IMessage<ExaminationSettleRequest>,
  IMessage,
  IEquatable<ExaminationSettleRequest>,
  IDeepCloneable<ExaminationSettleRequest>
{
  private static readonly MessageParser<ExaminationSettleRequest> _parser = new MessageParser<ExaminationSettleRequest>((Func<ExaminationSettleRequest>) (() => new ExaminationSettleRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelClearFieldNumber = 1;
  private bool levelClear_;
  public const int LevelIDFieldNumber = 2;
  private int levelID_;

  [DebuggerNonUserCode]
  public static MessageParser<ExaminationSettleRequest> Parser => ExaminationSettleRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[67];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExaminationSettleRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExaminationSettleRequest()
  {
  }

  [DebuggerNonUserCode]
  public ExaminationSettleRequest(ExaminationSettleRequest other)
    : this()
  {
    this.levelClear_ = other.levelClear_;
    this.levelID_ = other.levelID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExaminationSettleRequest Clone() => new ExaminationSettleRequest(this);

  [DebuggerNonUserCode]
  public bool LevelClear
  {
    get => this.levelClear_;
    set => this.levelClear_ = value;
  }

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExaminationSettleRequest);

  [DebuggerNonUserCode]
  public bool Equals(ExaminationSettleRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelClear == other.LevelClear && this.LevelID == other.LevelID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LevelClear)
      hashCode ^= this.LevelClear.GetHashCode();
    if (this.LevelID != 0)
      hashCode ^= this.LevelID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelClear)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.LevelClear);
    }
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.LevelID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LevelClear)
      size += 2;
    if (this.LevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExaminationSettleRequest other)
  {
    if (other == null)
      return;
    if (other.LevelClear)
      this.LevelClear = other.LevelClear;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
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
          this.LevelClear = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.LevelID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
