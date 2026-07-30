// Decompiled with JetBrains decompiler
// Type: Protos.SettleActivityLevelRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SettleActivityLevelRequest : 
  IMessage<SettleActivityLevelRequest>,
  IMessage,
  IEquatable<SettleActivityLevelRequest>,
  IDeepCloneable<SettleActivityLevelRequest>
{
  private static readonly MessageParser<SettleActivityLevelRequest> _parser = new MessageParser<SettleActivityLevelRequest>((Func<SettleActivityLevelRequest>) (() => new SettleActivityLevelRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int PointFieldNumber = 2;
  private int point_;
  public const int LevelClearFieldNumber = 3;
  private bool levelClear_;

  [DebuggerNonUserCode]
  public static MessageParser<SettleActivityLevelRequest> Parser
  {
    get => SettleActivityLevelRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ActivityShootReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SettleActivityLevelRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelRequest()
  {
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelRequest(SettleActivityLevelRequest other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.point_ = other.point_;
    this.levelClear_ = other.levelClear_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SettleActivityLevelRequest Clone() => new SettleActivityLevelRequest(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public int Point
  {
    get => this.point_;
    set => this.point_ = value;
  }

  [DebuggerNonUserCode]
  public bool LevelClear
  {
    get => this.levelClear_;
    set => this.levelClear_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SettleActivityLevelRequest);

  [DebuggerNonUserCode]
  public bool Equals(SettleActivityLevelRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.Point == other.Point && this.LevelClear == other.LevelClear && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.Point != 0)
    {
      int num3 = hashCode1;
      num1 = this.Point;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.LevelClear)
      hashCode1 ^= this.LevelClear.GetHashCode();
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
    if (this.Point != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Point);
    }
    if (this.LevelClear)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.LevelClear);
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
    if (this.Point != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Point);
    if (this.LevelClear)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SettleActivityLevelRequest other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    if (other.Point != 0)
      this.Point = other.Point;
    if (other.LevelClear)
      this.LevelClear = other.LevelClear;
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
          this.Point = input.ReadInt32();
          continue;
        case 24:
          this.LevelClear = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
