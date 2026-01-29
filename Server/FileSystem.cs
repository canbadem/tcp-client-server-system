using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Server
{
    public class File
    {
        public string Filename { get; set; }
        public string Path { get; set; }
        public string Owner { get; set; }
    }

    public class FileSystem
    {
        private readonly string _directory;
        private readonly string _filesListPath;
        private List<File> _files;

        public FileSystem(string directory)
        {
            _directory = directory;
            _filesListPath = Path.Combine(_directory, "files_list.json");
            _files = new List<File>();

            if (!Directory.Exists(_directory))
                Directory.CreateDirectory(_directory);

            LoadFilesList();
        }

        public void Close()
        {
            SaveFilesList();
        }

        private void LoadFilesList()
        {
            if (System.IO.File.Exists(_filesListPath))
            {
                string json = System.IO.File.ReadAllText(_filesListPath);
                _files = System.Text.Json.JsonSerializer.Deserialize<List<File>>(json) ?? new List<File>();
            }
        }

        private void SaveFilesList()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(_files);
            System.IO.File.WriteAllText(_filesListPath, json);
        }

        public bool AddFile(string owner, string fileName, byte[] data, out string message)
        {
            try
            {
                // Create a unique subdirectory for the owner if it doesn't exist
                string ownerDirectory = Path.Combine(_directory, owner);
                if (!Directory.Exists(ownerDirectory))
                    Directory.CreateDirectory(ownerDirectory);

                string filePath = Path.Combine(ownerDirectory, fileName);

                // Check if the file already exists for this owner
                var existingFile = _files.FirstOrDefault(f => f.Owner == owner && f.Filename == fileName);
                if (existingFile != null)
                {
                    // Update the existing file
                    System.IO.File.WriteAllBytes(existingFile.Path, data);
                    message = "Overwritten existing file.";
                }
                else
                {
                    // Add a new file
                    System.IO.File.WriteAllBytes(filePath, data);
                    _files.Add(new File { Owner = owner, Filename = fileName, Path = filePath });
                    message = "Added a new file.";
                }

                SaveFilesList();
                return true;
            }
            catch
            {
                message = "Error occured.";
                return false;
            }
        }

        public bool DeleteFile(string owner, string fileName)
        {
            try
            {
                var file = _files.FirstOrDefault(f => f.Owner == owner && f.Filename == fileName);
                if (file == null)
                    return false;

                if (System.IO.File.Exists(file.Path))
                    System.IO.File.Delete(file.Path);

                _files.Remove(file);
                SaveFilesList();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public byte[] GetFile(string owner, string fileName)
        {
            var file = _files.FirstOrDefault(f => f.Owner == owner && f.Filename == fileName);
            if (file == null || !System.IO.File.Exists(file.Path))
                return null;

            return System.IO.File.ReadAllBytes(file.Path);
        }

        public List<File> GetFiles()
        {
            return new List<File>(_files);
        }
    }
}
