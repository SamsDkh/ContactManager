using ContactManager.Models;
using System.Text;
using System.Text.Json;
namespace ContactManager.Services
{
    public class FileService
    {
        private readonly string _filePath = @"Data/contacts.json";

        public FileService(string filePath)
        {
            if(!Directory.Exists(Path.GetDirectoryName(filePath)))
                if(Path.GetDirectoryName(filePath) != null)
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            _filePath = filePath;
        }

        public bool Save(List<Contact> contacts)
        {
            try
            {
                if(!contacts.Any())
                    return false;
                var contactsJson = JsonSerializer.Serialize(contacts, 
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                using StreamWriter streamWriter = new(new FileStream(_filePath, FileMode.Append, FileAccess.ReadWrite));
                streamWriter.Write(contactsJson);
                return true;
            }
            catch(FileNotFoundException fex)
            {
                Console.WriteLine(fex.Message);
            }
            catch(DirectoryNotFoundException dex)
            {
                Console.WriteLine(dex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }

        public  List<Contact> Load()
        {
            try
            {
                if(File.Exists(_filePath))
                {
                    using StreamReader streamReader = new(new FileStream(_filePath, FileMode.Open, FileAccess.Read));
                    if(streamReader != null)
                        return JsonSerializer.Deserialize<List<Contact>>(streamReader.ReadToEnd()) ?? [];
                }
                Console.WriteLine($"{_filePath} does not exist");
            }
            catch(FileNotFoundException fex)
            {
                Console.WriteLine(fex.Message);
            }
            catch(DirectoryNotFoundException dex)
            {
                Console.WriteLine(dex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return [];
        }

        public static bool ExportToCsv(List<Contact> contacts, string path)
        {
            try
            {
                if(Directory.Exists(Path.GetDirectoryName(path)))
                {
                    using StreamWriter streamWriter = new(new FileStream(path,FileMode.OpenOrCreate));
                    streamWriter.WriteLine("Id,FirstName,LastName,Email,Phone,CreatedAt,FullName,BirthDate,Age");
                    foreach (var ct in contacts)
                    {
                        streamWriter.WriteLine($"{ct.Id},{ct.FirstName},{ct.LastName},{ct.Email},{ct.Phone},{ct.CreatedAt:yyyy-MM-dd},{ct.FullName},{ct.BirthDate:yyyy-MM-dd},{ct.Age}");
                    }
                    return true;
                }
                else
                {
                    Console.WriteLine($"Chemin du dossier introuvalble");
                }
            }
            catch(DirectoryNotFoundException dex)
            {
                Console.WriteLine(dex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }
    }
}