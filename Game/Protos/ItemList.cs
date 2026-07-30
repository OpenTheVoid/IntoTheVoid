// Decompiled with JetBrains decompiler
// Type: Protos.ItemList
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

public sealed class ItemList : 
  IMessage<ItemList>,
  IMessage,
  IEquatable<ItemList>,
  IDeepCloneable<ItemList>
{
  private static readonly MessageParser<ItemList> _parser = new MessageParser<ItemList>((Func<ItemList>) (() => new ItemList()));
  private UnknownFieldSet _unknownFields;
  public const int ModItemsFieldNumber = 1;
  private static readonly FieldCodec<ModPackItem> _repeated_modItems_codec = FieldCodec.ForMessage<ModPackItem>(10U, ModPackItem.Parser);
  private readonly RepeatedField<ModPackItem> modItems_ = new RepeatedField<ModPackItem>();
  public const int FrameItemsFieldNumber = 2;
  private static readonly FieldCodec<FramePackItem> _repeated_frameItems_codec = FieldCodec.ForMessage<FramePackItem>(18U, FramePackItem.Parser);
  private readonly RepeatedField<FramePackItem> frameItems_ = new RepeatedField<FramePackItem>();
  public const int WeaponItemsFieldNumber = 3;
  private static readonly FieldCodec<WeaponPackItem> _repeated_weaponItems_codec = FieldCodec.ForMessage<WeaponPackItem>(26U, WeaponPackItem.Parser);
  private readonly RepeatedField<WeaponPackItem> weaponItems_ = new RepeatedField<WeaponPackItem>();
  public const int MechaItemsFieldNumber = 4;
  private static readonly FieldCodec<MechaPackItem> _repeated_mechaItems_codec = FieldCodec.ForMessage<MechaPackItem>(34U, MechaPackItem.Parser);
  private readonly RepeatedField<MechaPackItem> mechaItems_ = new RepeatedField<MechaPackItem>();
  public const int ServantItemsFieldNumber = 5;
  private static readonly FieldCodec<ServantPackItem> _repeated_servantItems_codec = FieldCodec.ForMessage<ServantPackItem>(42U, ServantPackItem.Parser);
  private readonly RepeatedField<ServantPackItem> servantItems_ = new RepeatedField<ServantPackItem>();
  public const int TowerItemsFieldNumber = 6;
  private static readonly FieldCodec<TowerPackItem> _repeated_towerItems_codec = FieldCodec.ForMessage<TowerPackItem>(50U, TowerPackItem.Parser);
  private readonly RepeatedField<TowerPackItem> towerItems_ = new RepeatedField<TowerPackItem>();
  public const int PetItemsFieldNumber = 7;
  private static readonly FieldCodec<PetItem> _repeated_petItems_codec = FieldCodec.ForMessage<PetItem>(58U, PetItem.Parser);
  private readonly RepeatedField<PetItem> petItems_ = new RepeatedField<PetItem>();
  public const int ItemsFieldNumber = 8;
  private static readonly FieldCodec<BackPackItem> _repeated_items_codec = FieldCodec.ForMessage<BackPackItem>(66U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> items_ = new RepeatedField<BackPackItem>();
  public const int TotalCountFieldNumber = 9;
  private static readonly FieldCodec<ItemTotalCount> _repeated_totalCount_codec = FieldCodec.ForMessage<ItemTotalCount>(74U, ItemTotalCount.Parser);
  private readonly RepeatedField<ItemTotalCount> totalCount_ = new RepeatedField<ItemTotalCount>();
  public const int PetSliceItemsFieldNumber = 10;
  private static readonly FieldCodec<PetSliceItem> _repeated_petSliceItems_codec = FieldCodec.ForMessage<PetSliceItem>(82U, PetSliceItem.Parser);
  private readonly RepeatedField<PetSliceItem> petSliceItems_ = new RepeatedField<PetSliceItem>();
  public const int TimedItemsFieldNumber = 11;
  private static readonly FieldCodec<TimedItem> _repeated_timedItems_codec = FieldCodec.ForMessage<TimedItem>(90U, TimedItem.Parser);
  private readonly RepeatedField<TimedItem> timedItems_ = new RepeatedField<TimedItem>();

  [DebuggerNonUserCode]
  public static MessageParser<ItemList> Parser => ItemList._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[113];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ItemList.Descriptor;
  }

  [DebuggerNonUserCode]
  public ItemList()
  {
  }

  [DebuggerNonUserCode]
  public ItemList(ItemList other)
    : this()
  {
    this.modItems_ = other.modItems_.Clone();
    this.frameItems_ = other.frameItems_.Clone();
    this.weaponItems_ = other.weaponItems_.Clone();
    this.mechaItems_ = other.mechaItems_.Clone();
    this.servantItems_ = other.servantItems_.Clone();
    this.towerItems_ = other.towerItems_.Clone();
    this.petItems_ = other.petItems_.Clone();
    this.items_ = other.items_.Clone();
    this.totalCount_ = other.totalCount_.Clone();
    this.petSliceItems_ = other.petSliceItems_.Clone();
    this.timedItems_ = other.timedItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ItemList Clone() => new ItemList(this);

  [DebuggerNonUserCode]
  public RepeatedField<ModPackItem> ModItems => this.modItems_;

  [DebuggerNonUserCode]
  public RepeatedField<FramePackItem> FrameItems => this.frameItems_;

  [DebuggerNonUserCode]
  public RepeatedField<WeaponPackItem> WeaponItems => this.weaponItems_;

  [DebuggerNonUserCode]
  public RepeatedField<MechaPackItem> MechaItems => this.mechaItems_;

  [DebuggerNonUserCode]
  public RepeatedField<ServantPackItem> ServantItems => this.servantItems_;

  [DebuggerNonUserCode]
  public RepeatedField<TowerPackItem> TowerItems => this.towerItems_;

  [DebuggerNonUserCode]
  public RepeatedField<PetItem> PetItems => this.petItems_;

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> Items => this.items_;

  [DebuggerNonUserCode]
  public RepeatedField<ItemTotalCount> TotalCount => this.totalCount_;

  [DebuggerNonUserCode]
  public RepeatedField<PetSliceItem> PetSliceItems => this.petSliceItems_;

  [DebuggerNonUserCode]
  public RepeatedField<TimedItem> TimedItems => this.timedItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ItemList);

  [DebuggerNonUserCode]
  public bool Equals(ItemList other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modItems_.Equals(other.modItems_) && this.frameItems_.Equals(other.frameItems_) && this.weaponItems_.Equals(other.weaponItems_) && this.mechaItems_.Equals(other.mechaItems_) && this.servantItems_.Equals(other.servantItems_) && this.towerItems_.Equals(other.towerItems_) && this.petItems_.Equals(other.petItems_) && this.items_.Equals(other.items_) && this.totalCount_.Equals(other.totalCount_) && this.petSliceItems_.Equals(other.petSliceItems_) && this.timedItems_.Equals(other.timedItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modItems_.GetHashCode() ^ this.frameItems_.GetHashCode() ^ this.weaponItems_.GetHashCode() ^ this.mechaItems_.GetHashCode() ^ this.servantItems_.GetHashCode() ^ this.towerItems_.GetHashCode() ^ this.petItems_.GetHashCode() ^ this.items_.GetHashCode() ^ this.totalCount_.GetHashCode() ^ this.petSliceItems_.GetHashCode() ^ this.timedItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.modItems_.WriteTo(output, ItemList._repeated_modItems_codec);
    this.frameItems_.WriteTo(output, ItemList._repeated_frameItems_codec);
    this.weaponItems_.WriteTo(output, ItemList._repeated_weaponItems_codec);
    this.mechaItems_.WriteTo(output, ItemList._repeated_mechaItems_codec);
    this.servantItems_.WriteTo(output, ItemList._repeated_servantItems_codec);
    this.towerItems_.WriteTo(output, ItemList._repeated_towerItems_codec);
    this.petItems_.WriteTo(output, ItemList._repeated_petItems_codec);
    this.items_.WriteTo(output, ItemList._repeated_items_codec);
    this.totalCount_.WriteTo(output, ItemList._repeated_totalCount_codec);
    this.petSliceItems_.WriteTo(output, ItemList._repeated_petSliceItems_codec);
    this.timedItems_.WriteTo(output, ItemList._repeated_timedItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modItems_.CalculateSize(ItemList._repeated_modItems_codec) + this.frameItems_.CalculateSize(ItemList._repeated_frameItems_codec) + this.weaponItems_.CalculateSize(ItemList._repeated_weaponItems_codec) + this.mechaItems_.CalculateSize(ItemList._repeated_mechaItems_codec) + this.servantItems_.CalculateSize(ItemList._repeated_servantItems_codec) + this.towerItems_.CalculateSize(ItemList._repeated_towerItems_codec) + this.petItems_.CalculateSize(ItemList._repeated_petItems_codec) + this.items_.CalculateSize(ItemList._repeated_items_codec) + this.totalCount_.CalculateSize(ItemList._repeated_totalCount_codec) + this.petSliceItems_.CalculateSize(ItemList._repeated_petSliceItems_codec) + this.timedItems_.CalculateSize(ItemList._repeated_timedItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ItemList other)
  {
    if (other == null)
      return;
    this.modItems_.Add((IEnumerable<ModPackItem>) other.modItems_);
    this.frameItems_.Add((IEnumerable<FramePackItem>) other.frameItems_);
    this.weaponItems_.Add((IEnumerable<WeaponPackItem>) other.weaponItems_);
    this.mechaItems_.Add((IEnumerable<MechaPackItem>) other.mechaItems_);
    this.servantItems_.Add((IEnumerable<ServantPackItem>) other.servantItems_);
    this.towerItems_.Add((IEnumerable<TowerPackItem>) other.towerItems_);
    this.petItems_.Add((IEnumerable<PetItem>) other.petItems_);
    this.items_.Add((IEnumerable<BackPackItem>) other.items_);
    this.totalCount_.Add((IEnumerable<ItemTotalCount>) other.totalCount_);
    this.petSliceItems_.Add((IEnumerable<PetSliceItem>) other.petSliceItems_);
    this.timedItems_.Add((IEnumerable<TimedItem>) other.timedItems_);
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
        case 10:
          this.modItems_.AddEntriesFrom(input, ItemList._repeated_modItems_codec);
          continue;
        case 18:
          this.frameItems_.AddEntriesFrom(input, ItemList._repeated_frameItems_codec);
          continue;
        case 26:
          this.weaponItems_.AddEntriesFrom(input, ItemList._repeated_weaponItems_codec);
          continue;
        case 34:
          this.mechaItems_.AddEntriesFrom(input, ItemList._repeated_mechaItems_codec);
          continue;
        case 42:
          this.servantItems_.AddEntriesFrom(input, ItemList._repeated_servantItems_codec);
          continue;
        case 50:
          this.towerItems_.AddEntriesFrom(input, ItemList._repeated_towerItems_codec);
          continue;
        case 58:
          this.petItems_.AddEntriesFrom(input, ItemList._repeated_petItems_codec);
          continue;
        case 66:
          this.items_.AddEntriesFrom(input, ItemList._repeated_items_codec);
          continue;
        case 74:
          this.totalCount_.AddEntriesFrom(input, ItemList._repeated_totalCount_codec);
          continue;
        case 82:
          this.petSliceItems_.AddEntriesFrom(input, ItemList._repeated_petSliceItems_codec);
          continue;
        case 90:
          this.timedItems_.AddEntriesFrom(input, ItemList._repeated_timedItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
