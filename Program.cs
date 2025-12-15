// See https://aka.ms/new-console-template for more information
using ContactManager.Models;
using ContactManager.Services;
using ContactManager.Utils;

string filePath = @"Data/contacts.json";
FileService fileService = new(filePath);
    ContactService contactService = new();
    var contactsLoaded = fileService.Load();
    if(contactsLoaded.Count != 0)
        contactService.LoadContacts(contactsLoaded);
    else
        ConsoleHelper.PrintError($"The contact list seems empty : count ({contactsLoaded.Count})");
    var doesExit = false;
while(!doesExit)
{
    ConsoleHelper.PrintTitle("Gestion des contacts");
    Console.WriteLine("--------- Afficher la liste (1)");
    Console.WriteLine("-- Demander infos + ajouter (2)");
    Console.WriteLine("-------- Rechercher par nom (3)");
    Console.WriteLine("------- Modifier un contact (4)");
    Console.WriteLine("Supprimer avec confirmation (5)");
    Console.WriteLine("----------- Exporter en CSV (6)");
    Console.WriteLine("--- Sauvegarder les données (7)");
    switch(ConsoleHelper.ReadInt("Faites votre choix: "))
    {
        case 1:
            DisplayAllContacts();
        break;
        case 2:
            AddContact();
        break;
        case 3:
            SearchContact();
        break;
        case 4:
            UpdateContact();
        break;
        case 5:
            DeleteContact();
        break;
        case 6:
            ExportContacts();
        break;
        case 7:
            SaveAndExit();
            doesExit = true;
        break;
        default:
            continue;
    }
}

void SaveAndExit()
{
    ConsoleHelper.PrintTitle("FIN DU PROGRAMME");
    var contacts = contactService.GetAll();
    if(contacts.Count > 0)
        fileService.Save(contacts);
}

void ExportContacts()
{
    var contactsToExport = contactService.GetAll();
    if(contactsToExport.Count == 0)
    {
        ConsoleHelper.PrintError("No contact found. Add or Load some contacts first");
        return;
    }
    ConsoleHelper.PrintTitle("EXPORT DES CONTACTS");
    Console.Write("Entrer le chemin et le nom du fichier vers lequel éffectuer l'export : ");
    var csvFilePath = Console.ReadLine();
    if(!string.IsNullOrWhiteSpace(csvFilePath))
    {
        if(FileService.ExportToCsv(contactsToExport, csvFilePath))
        ConsoleHelper.PrintSuccess($"Export réussi vers {csvFilePath}");
    else
        ConsoleHelper.PrintError($"Failed to export to {csvFilePath}. Quelque chose ne va pas avec le chemin. Vérifier si le dossier parent existe.");
    }
    else
        ConsoleHelper.PrintError("Veuillez renseigner un chemin et nom de fichier valide");
    return;
}

void DeleteContact()
{
    ConsoleHelper.PrintTitle("SUPPRESSION DE CONTACT");
    var wantToExit = false;
    do
    {
        var contactId = ConsoleHelper.ReadInt("Entrer l'id du contact à supprimer");
        var contactToDelete = contactService.GetById(contactId);
        if(contactToDelete == null)
        {
            ConsoleHelper.PrintError($"No contact found with id {contactId}");
            Console.WriteLine("Souhaitez-vous sortir? (o/n)");
            var exit = Console.ReadLine();
            if(exit == "o")
                wantToExit = true;        
        }
        else
        {
            Console.WriteLine("Est-ce bien ce contact que vous souhaitez supprimer? (o/n)");
        ConsoleHelper.PrintSuccess(contactToDelete.ToString());
        var userWantToDelete = Console.ReadLine();
        if(userWantToDelete == "o")
        {
            var hasBeenDeleted = contactService.Delete(contactId);
            if(hasBeenDeleted)
                ConsoleHelper.PrintSuccess($"Contact {contactId} supprimé avec succès.");
            else
                ConsoleHelper.PrintError($"Something went wrong with the deletion operation");
        }
        else if(userWantToDelete == "n")
        {
            Console.WriteLine("Souhaitez-vous sortir? (o/n)");
            var exit = Console.ReadLine();
            if(exit == "o")
                wantToExit = true;
        }
        else
            ConsoleHelper.PrintError("Please enter a correct input");
        }
        
    } while (!wantToExit);
}

void UpdateContact()
{
    ConsoleHelper.PrintTitle("MODIFICATION DE CONTACT");
    var wantToExit = false;
    do
    {
        var contactId = ConsoleHelper.ReadInt("Entrer l'id du contact à modifier");
        var contactToModify = contactService.GetById(contactId);
        if(contactToModify == null)
        {
            ConsoleHelper.PrintError($"No contact found with id {contactId}");
            Console.WriteLine("Souhaitez-vous sortir? (o/n)");
            var exit = Console.ReadLine();
            if(exit == "o")
                wantToExit = true;        
        }
        else
        {
            Console.WriteLine("Est-ce bien ce contact que vous souhaitez modifier? (o/n)");
        ConsoleHelper.PrintSuccess(contactToModify.ToString());
        var userWantToModify = Console.ReadLine();
        if(userWantToModify == "o")
        {
            int userChoice = -1;
            while (userChoice != 0)
            {
                 Console.WriteLine("Quelles propriétés souhaitez vous modifier?");
            Console.WriteLine($"1) Firstname - {contactToModify.FirstName}");
            Console.WriteLine($"2) Lastname - {contactToModify.LastName}");
            Console.WriteLine($"3) Phone - {contactToModify.Phone}");
            Console.WriteLine($"4) Email - {contactToModify.Email}");
            Console.WriteLine($"0) Sortir de la modification de cette utlisateur");
            userChoice = ConsoleHelper.ReadInt("Faites votre choix:");
                switch (userChoice)
            {
                case 1:
                    contactToModify.FirstName = ConsoleHelper.ReadRequired("Entrer la nouvelle valeur:");
                    break;
                case 2:
                    contactToModify.LastName = ConsoleHelper.ReadRequired("Entrer la nouvelle valeur:");
                    break;
                case 3:
                    contactToModify.Phone = ConsoleHelper.ReadRequired("Entrer la nouvelle valeur:");
                    break;
                case 4:
                    contactToModify.Email = ConsoleHelper.ReadRequired("Entrer la nouvelle valeur:");
                    break;
            }
            var hasBeenUpdated = contactService.Update(contactToModify.Id, 
            contactToModify.FirstName, contactToModify.LastName,
            contactToModify.Phone, contactToModify.Email);
            if(hasBeenUpdated)
                ConsoleHelper.PrintSuccess($"Contact {contactId} mise à jour avec succès.");
            else
                ConsoleHelper.PrintError($"Something went wrong with the update operation");
            }
            
            
        }
        else if(userWantToModify == "n")
        {
            Console.WriteLine("Souhaitez-vous sortir? (o/n)");
            var exit = Console.ReadLine();
            if(exit == "o")
                wantToExit = true;
        }
        else
            ConsoleHelper.PrintError("Please enter a correct input");
        }
    } while (!wantToExit);
}

void DisplayAllContacts()
{
    var contacts = contactService.GetAll();
    if(contacts.Any())
    {
        foreach (var contact in contacts)
        {
            ConsoleHelper.PrintSuccess(contact.ToString());
        }
    }
}

void AddContact()
{
    var firstName = ConsoleHelper.ReadRequired("FirtName:");
    var lastName = ConsoleHelper.ReadRequired("LastName:");
    var email = ConsoleHelper.ReadRequired("Email:");
    var phone = ConsoleHelper.ReadRequired("Phone:");
    var newContact = contactService.Add(firstName, lastName, email, phone);
    if(newContact != null)
        ConsoleHelper.PrintSuccess($"New Contact created with Id : {newContact.Id}");
    else
        ConsoleHelper.PrintError($"Something went wrong with your input");
}

void SearchContact()
{
    var query = ConsoleHelper.ReadRequired("Search contact by name:");
    var contactsFound = contactService.Search(query);
    if(contactsFound.Any())
    {
        foreach (var contact in contactsFound)
        {
            ConsoleHelper.PrintSuccess(contact.ToString());
        }
    }
    else
        ConsoleHelper.PrintError("No contact found");
}

