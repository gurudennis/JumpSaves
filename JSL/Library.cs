using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;

namespace JSL
{
    public enum ConflictBehavior
    {
        Error,
        Skip,
        Overwrite,
    }

    public class Library
    {
        public Library(string path)
        {
            Path = path;
            Load();
        }

        public string Path { get; private set; }

        public class Entry
        {
            public string FileName { get; internal set; }

            public LibraryMajorItem Item { get; internal set; }
        }

        public IReadOnlyList<Entry> Entries
        {
            get
            {
                return entries_;
            }
        }

        public void Reload()
        {
            entries_.Clear();
            failures_.Clear();
            warnings_.Clear();
            Load();
        }

        public IReadOnlyList<string> TakeFailures()
        {
            IReadOnlyList<string> prev = failures_;
            failures_ = new List<string>();
            return prev;
        }

        public IReadOnlyList<string> TakeWarnings()
        {
            IReadOnlyList<string> prev = warnings_;
            warnings_ = new List<string>();
            return prev;
        }

        public bool ContainsEntry(MajorItem item)
        {
            return FindByBlueprint(item?.Blueprint) != null;
        }

        public bool AddEntry(LibraryMajorItem item, ConflictBehavior onConflict)
        {
            if (onConflict == ConflictBehavior.Overwrite)
            {
                Entry previous = FindByBlueprint(item?.Blueprint);
                if (previous != null)
                {
                    ReplaceEntry(entries_.IndexOf(previous), item);
                    return true;
                }
            }

            return AddEntry(item, item.Bytes, MakeHash(item), onConflict);
        }

        public bool AddEntryFromCode(string code, ConflictBehavior onConflict, out LibraryMajorItem item)
        {
            byte[] bytes = Codes.FromCode(code, out Codes.CodeType type);
            if (type != Codes.CodeType.LibraryItemLong)
            {
                throw new ArgumentException("Invalid code type", nameof(code));
            }

            item = new LibraryMajorItem(bytes);
            return AddEntry(item, onConflict);
        }

        public string GetEntryCode(int index)
        {
            if (index < 0 || index >= entries_.Count)
            {
                throw new ArgumentOutOfRangeException($"Invalid index {index} for a collection of {entries_.Count} entries");
            }

            return Codes.ToCode(Codes.CodeType.LibraryItemLong, entries_[index].Item.Bytes);
        }

        public static string GetEntryCode(MajorItem item)
        {
            LibraryMajorItem libraryMajorItem;

            if (item is LibraryMajorItem)
            {
                libraryMajorItem = (LibraryMajorItem)item;
            }
            else if (item is StoredMajorItem)
            {
                libraryMajorItem = LibraryMajorItem.FromStored((StoredMajorItem)item);
            }
            else if (item is RecentMajorItem)
            {
                libraryMajorItem = LibraryMajorItem.FromRecent((RecentMajorItem)item);
            }
            else
            {
                throw new ArgumentException("Invalid item type", nameof(item));
            }

            return Codes.ToCode(Codes.CodeType.LibraryItemLong, libraryMajorItem.Bytes);
        }

        public void ReplaceEntry(int index, LibraryMajorItem item)
        {
            if (item == null || ContainsItem(item))
            {
                throw new ArgumentException("Invalid or duplicate item");
            }

            // Prepare everything so as to make it less likely that we remove and then fail to add
            byte[] bytes = item.Bytes;
            string hash = MakeHash(item);
            string fileName = MakeFileName(item.Blueprint.GivenName, hash);

            // There can be an identical item only if it's the one being replaced
            Entry previous = FindByFileName(fileName);
            if (previous != null && entries_.IndexOf(previous) != index)
            {
                throw new Exception($"Intended to replace {entries_[index].FileName} but actually would replace {previous.FileName}. Skipping!");
            }

            RemoveEntry(index);

            AddEntry(item, bytes, hash, ConflictBehavior.Overwrite);
        }

        public void RemoveEntry(int index)
        {
            if (index < 0 || index > entries_.Count)
            {
                throw new ArgumentOutOfRangeException($"Invalid index {index} for a collection of {entries_.Count} entries");
            }

            string path = MakeFilePath(entries_[index].FileName);
            if (System.IO.File.Exists(path)) // the alternative is odd but permissible
            {
                System.IO.File.Delete(path);
            }

            entries_.RemoveAt(index);
        }

        public void Export(IReadOnlyCollection<Entry> entries, string path)
        {
            if (entries.Count == 0)
            {
                throw new Exception("No items to export");
            }

            using (ZipArchive archive = ZipFile.Open(path, ZipArchiveMode.Create))
            {
                foreach (Entry entry in entries)
                {
                    archive.CreateEntryFromFile(System.IO.Path.Combine(Path, entry.FileName), entry.FileName);
                }
            }
        }

        public void Import(string path)
        {
            using (ZipArchive archive = ZipFile.Open(path, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry file in archive.Entries)
                {
                    using (Stream stream = file.Open())
                    {
                        AddEntry(ReadEntry(stream, file.Length, file.Name).Item, ConflictBehavior.Skip);
                    }
                }
            }
        }

        private void Load()
        {
            DirectoryInfo dir = new DirectoryInfo(Path);
            if (!dir.Exists)
            {
                Directory.CreateDirectory(Path);
            }

            foreach (FileInfo file in dir.GetFiles("*.jsi"))
            {
                try
                {
                    Entry entry = ReadEntry(file);

                    Entry previous = FindByBlueprint(entry?.Item?.Blueprint);
                    if (previous != null)
                    {
                        AddWarning($"Identical items \"{previous.Item.Name}\" and \"{entry.Item.Name}\" detected in the library");
                    }

                    entries_.Add(entry);
                }
                catch (Exception ex)
                {
                    AddFailure($"Error loading \"{file.FullName}\": {ex.Message}");
                }
            }
        }

        private bool AddEntry(LibraryMajorItem item, byte[] bytes, string hash, ConflictBehavior onConflict)
        {
            if (item == null || ContainsItem(item))
            {
                throw new ArgumentException("Invalid or duplicate item");
            }

            Entry entry = new Entry();
            entry.FileName = MakeFileName(item.Blueprint.GivenName, hash);
            entry.Item = item;

            if (WriteEntry(entry, bytes, onConflict))
            {
                entries_.Add(entry);
                return true;
            }

            return false;
        }

        private Entry ReadEntry(FileInfo fileInfo)
        {
            using (FileStream file = System.IO.File.Open(fileInfo.FullName, FileMode.Open, FileAccess.Read))
            {
                return ReadEntry(file, file.Length, fileInfo.Name);
            }
        }

        private Entry ReadEntry(Stream stream, long size, string fileName)
        {
            Entry entry = new Entry();
            entry.FileName = fileName;

            byte[] serialized;
            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                serialized = ms.ToArray();
            }

            byte[] bytes = DeserializeEntry(serialized);
            entry.Item = new LibraryMajorItem(bytes);

            return entry;
        }

        private bool WriteEntry(Entry entry, byte[] bytes, ConflictBehavior onConflict)
        {
            string path = MakeFilePath(entry.FileName);
            if (string.IsNullOrEmpty(path))
            {
                throw new Exception("Invalid entry path");
            }

            // Attempt to find a duplicate either by file name (hash) or by blueprint ID
            Entry previous = FindByFileName(entry.FileName) ?? FindByBlueprint(entry.Item?.Blueprint);
            if (previous != null)
            {
                if (onConflict == ConflictBehavior.Error)
                {
                    throw new Exception($"Would overwrite an existing item \"{previous.Item.Name}\" at \"{previous.FileName}\", skipping!");
                }
                else if (onConflict == ConflictBehavior.Skip)
                {
                    return false;
                }
                else // if (onConflict == ConflictBehavior.Overwrite)
                {
                    RemoveEntry(previous);
                }
            }

            byte[] serialized = SerializeEntry(bytes);

            using (FileStream file = System.IO.File.Open(path, FileMode.Create, FileAccess.Write))
            {
                file.Write(serialized, 0, serialized.Length);
            }

            return true;
        }

        private byte[] SerializeEntry(byte[] bytes)
        {
            byte[] versionBytes = BitConverter.GetBytes(Version);
            if (versionBytes.Length != VersionSize)
            {
                throw new Exception($"Expected new version object to be {VersionSize} bytes, came out as {versionBytes.Length}");
            }

            byte[] dataLengthBytes = BitConverter.GetBytes(bytes.Length);
            if (dataLengthBytes.Length != DataLengthSize)
            {
                throw new Exception($"Expected new data length object to be {DataLengthSize} bytes, came out as {dataLengthBytes.Length}");
            }

            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(versionBytes, 0, versionBytes.Length);
                stream.Write(dataLengthBytes, 0, dataLengthBytes.Length);
                stream.Write(bytes, 0, bytes.Length);
                return stream.ToArray();
            }
        }

        private byte[] DeserializeEntry(byte[] serialized)
        {
            using (MemoryStream stream = new MemoryStream(serialized))
            {
                if (serialized.Length <= HeaderSize)
                {
                    throw new Exception($"Library file too small to be valid at {serialized.Length} bytes");
                }

                byte[] header = new byte[HeaderSize];
                stream.Read(header, 0, header.Length);

                uint version = BitConverter.ToUInt32(header, 0);
                if (version > Version)
                {
                    throw new Exception($"Library file versioned as {version} but this software can only interpret versions up to {Version}");
                }

                uint dataLength = BitConverter.ToUInt32(header, VersionSize);
                if (dataLength != serialized.Length - HeaderSize)
                {
                    throw new Exception($"Corrupted library file claims to contain {dataLength} bytes of data, actually contains {serialized.Length - HeaderSize} bytes of data.");
                }

                byte[] data = new byte[dataLength];
                stream.Read(data, 0, data.Length);

                return data;
            }
        }

        private void RemoveEntry(Entry entry)
        {
            RemoveEntry(entries_.IndexOf(entry));
        }

        private bool ContainsItem(ArrayBasedObject item)
        {
            return entries_.Any(e => e.Item == item);
        }

        private Entry FindByFileName(string fileName)
        {
            return entries_.Where(e => e.FileName == fileName).FirstOrDefault();
        }

        private Entry FindByBlueprint(MajorItemBlueprint blueprint)
        {
            if (blueprint == null)
            {
                return null;
            }

            Entry found = null;

             if (!string.IsNullOrEmpty(blueprint.StoredID))
             {
                 found = entries_.FirstOrDefault(e => e.Item.Blueprint.StoredID == blueprint.StoredID);
                 if (found != null)
                 {
                     return found;
                 }
             }

            if (!string.IsNullOrEmpty(blueprint.UniqueID))
            {
                found = entries_.FirstOrDefault(e => e.Item.Blueprint.UniqueID == blueprint.UniqueID);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private void AddFailure(string msg)
        {
            failures_.Add(msg);
        }

        private void AddWarning(string msg)
        {
            warnings_.Add(msg);
        }

        private string MakeFileName(string name, string hash)
        {
            if (string.IsNullOrEmpty(hash))
            {
                throw new ArgumentNullException("Invalid hash");
            }

            string nameSuffix = name == null ? String.Empty : $" {Utils.MakeSafeName(name)}";
            return $"{hash}{nameSuffix}.jsi";
        }

        private string MakeFilePath(string fileName)
        {
            return System.IO.Path.Combine(Path, fileName);
        }

        private static string MakeHash(LibraryMajorItem item)
        {
            // Clone, and reset all volatile values
            LibraryMajorItem clone = item.Clone();
            clone.Timestamp = DateTime.MinValue;
            clone.HasEverBeenStored = false;
            clone.Blueprint.OwningPlayerID = string.Empty;
            clone.Blueprint.ResetActivePips();

            // Serialize, and compute the hash
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(clone.Bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
        }

        private static readonly int VersionSize = sizeof(uint);
        private static readonly int DataLengthSize = sizeof(uint);
        private static readonly int HeaderSize = VersionSize + DataLengthSize;
        private static readonly uint Version = 1; // version of the format of the library itself

        private List<Entry> entries_ = new List<Entry>();
        private List<string> failures_ = new List<string>();
        private List<string> warnings_ = new List<string>();
    }
}
