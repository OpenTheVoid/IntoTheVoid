// Decompiled with JetBrains decompiler
// Type: Protos.LoadTowerRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LoadTowerRequest : 
  IMessage<LoadTowerRequest>,
  IMessage,
  IEquatable<LoadTowerRequest>,
  IDeepCloneable<LoadTowerRequest>
{
  private static readonly MessageParser<LoadTowerRequest> _parser = new MessageParser<LoadTowerRequest>((Func<LoadTowerRequest>) (() => new LoadTowerRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIdxFieldNumber = 1;
  private int squadIdx_;
  public const int SlotFieldNumber = 2;
  private int slot_;
  public const int TowerSeqIDFieldNumber = 3;
  private int towerSeqID_;

  [DebuggerNonUserCode]
  public static MessageParser<LoadTowerRequest> Parser => LoadTowerRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[40];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoadTowerRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoadTowerRequest()
  {
  }

  [DebuggerNonUserCode]
  public LoadTowerRequest(LoadTowerRequest other)
    : this()
  {
    this.squadIdx_ = other.squadIdx_;
    this.slot_ = other.slot_;
    this.towerSeqID_ = other.towerSeqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoadTowerRequest Clone() => new LoadTowerRequest(this);

  [DebuggerNonUserCode]
  public int SquadIdx
  {
    get => this.squadIdx_;
    set => this.squadIdx_ = value;
  }

  [DebuggerNonUserCode]
  public int Slot
  {
    get => this.slot_;
    set => this.slot_ = value;
  }

  [DebuggerNonUserCode]
  public int TowerSeqID
  {
    get => this.towerSeqID_;
    set => this.towerSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoadTowerRequest);

  [DebuggerNonUserCode]
  public bool Equals(LoadTowerRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadIdx == other.SquadIdx && this.Slot == other.Slot && this.TowerSeqID == other.TowerSeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SquadIdx != 0)
    {
      int num2 = hashCode1;
      num1 = this.SquadIdx;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Slot != 0)
    {
      int num3 = hashCode1;
      num1 = this.Slot;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.TowerSeqID != 0)
    {
      int num4 = hashCode1;
      num1 = this.TowerSeqID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.SquadIdx != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadIdx);
    }
    if (this.Slot != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Slot);
    }
    if (this.TowerSeqID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.TowerSeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SquadIdx != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SquadIdx);
    if (this.Slot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Slot);
    if (this.TowerSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TowerSeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoadTowerRequest other)
  {
    if (other == null)
      return;
    if (other.SquadIdx != 0)
      this.SquadIdx = other.SquadIdx;
    if (other.Slot != 0)
      this.Slot = other.Slot;
    if (other.TowerSeqID != 0)
      this.TowerSeqID = other.TowerSeqID;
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
          this.SquadIdx = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Slot = input.ReadInt32();
          continue;
        case 24:
          this.TowerSeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
