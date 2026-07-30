// Decompiled with JetBrains decompiler
// Type: Protos.EnemyDropInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EnemyDropInfo : 
  IMessage<EnemyDropInfo>,
  IMessage,
  IEquatable<EnemyDropInfo>,
  IDeepCloneable<EnemyDropInfo>
{
  private static readonly MessageParser<EnemyDropInfo> _parser = new MessageParser<EnemyDropInfo>((Func<EnemyDropInfo>) (() => new EnemyDropInfo()));
  private UnknownFieldSet _unknownFields;
  public const int DropByPositionFieldNumber = 1;
  private static readonly MapField<int, SingleEnemyDrop>.Codec _map_dropByPosition_codec = new MapField<int, SingleEnemyDrop>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SingleEnemyDrop>(18U, SingleEnemyDrop.Parser), 10U);
  private readonly MapField<int, SingleEnemyDrop> dropByPosition_ = new MapField<int, SingleEnemyDrop>();

  [DebuggerNonUserCode]
  public static MessageParser<EnemyDropInfo> Parser => EnemyDropInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EnemyDropInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public EnemyDropInfo()
  {
  }

  [DebuggerNonUserCode]
  public EnemyDropInfo(EnemyDropInfo other)
    : this()
  {
    this.dropByPosition_ = other.dropByPosition_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EnemyDropInfo Clone() => new EnemyDropInfo(this);

  [DebuggerNonUserCode]
  public MapField<int, SingleEnemyDrop> DropByPosition => this.dropByPosition_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EnemyDropInfo);

  [DebuggerNonUserCode]
  public bool Equals(EnemyDropInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.DropByPosition.Equals(other.DropByPosition) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.DropByPosition.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.dropByPosition_.WriteTo(output, EnemyDropInfo._map_dropByPosition_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.dropByPosition_.CalculateSize(EnemyDropInfo._map_dropByPosition_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EnemyDropInfo other)
  {
    if (other == null)
      return;
    this.dropByPosition_.Add((IDictionary<int, SingleEnemyDrop>) other.dropByPosition_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.dropByPosition_.AddEntriesFrom(input, EnemyDropInfo._map_dropByPosition_codec);
    }
  }
}
