// Decompiled with JetBrains decompiler
// Type: Protos.StalkerDropResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class StalkerDropResponse : 
  IMessage<StalkerDropResponse>,
  IMessage,
  IEquatable<StalkerDropResponse>,
  IDeepCloneable<StalkerDropResponse>
{
  private static readonly MessageParser<StalkerDropResponse> _parser = new MessageParser<StalkerDropResponse>((Func<StalkerDropResponse>) (() => new StalkerDropResponse()));
  private UnknownFieldSet _unknownFields;
  public const int EnemyIDFieldNumber = 1;
  private int enemyID_;
  public const int StalkerDropFieldNumber = 2;
  private SingleEnemyDrop stalkerDrop_;

  [DebuggerNonUserCode]
  public static MessageParser<StalkerDropResponse> Parser => StalkerDropResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StalkerDropResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public StalkerDropResponse()
  {
  }

  [DebuggerNonUserCode]
  public StalkerDropResponse(StalkerDropResponse other)
    : this()
  {
    this.enemyID_ = other.enemyID_;
    this.stalkerDrop_ = other.stalkerDrop_ != null ? other.stalkerDrop_.Clone() : (SingleEnemyDrop) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StalkerDropResponse Clone() => new StalkerDropResponse(this);

  [DebuggerNonUserCode]
  public int EnemyID
  {
    get => this.enemyID_;
    set => this.enemyID_ = value;
  }

  [DebuggerNonUserCode]
  public SingleEnemyDrop StalkerDrop
  {
    get => this.stalkerDrop_;
    set => this.stalkerDrop_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StalkerDropResponse);

  [DebuggerNonUserCode]
  public bool Equals(StalkerDropResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EnemyID == other.EnemyID && object.Equals((object) this.StalkerDrop, (object) other.StalkerDrop) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.EnemyID != 0)
      hashCode ^= this.EnemyID.GetHashCode();
    if (this.stalkerDrop_ != null)
      hashCode ^= this.StalkerDrop.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EnemyID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EnemyID);
    }
    if (this.stalkerDrop_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.StalkerDrop);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EnemyID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyID);
    if (this.stalkerDrop_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.StalkerDrop);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StalkerDropResponse other)
  {
    if (other == null)
      return;
    if (other.EnemyID != 0)
      this.EnemyID = other.EnemyID;
    if (other.stalkerDrop_ != null)
    {
      if (this.stalkerDrop_ == null)
        this.StalkerDrop = new SingleEnemyDrop();
      this.StalkerDrop.MergeFrom(other.StalkerDrop);
    }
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
          this.EnemyID = input.ReadInt32();
          continue;
        case 18:
          if (this.stalkerDrop_ == null)
            this.StalkerDrop = new SingleEnemyDrop();
          input.ReadMessage((IMessage) this.StalkerDrop);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
