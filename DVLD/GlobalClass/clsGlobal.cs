using DVLD_Business;
using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DVLD.GlobalClass
{
    internal class clsGlobal
    {
        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            try
            {
                //this will get the current project directory folder.
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();


                // Define the path to the text file where you want to save the data
                string filePath = currentDirectory + "\\data.txt";

                //incase the username is empty, delete the file
                if (Username == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;

                }

                // concatonate username and passwrod withe seperator.
                string dataToSave = Username + "#//#" + Password;

                // Create a StreamWriter to write to the file
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Write the data to the file
                    writer.WriteLine(dataToSave);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                //gets the current project's directory
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                // Path for the file that contains the credential.
                string filePath = currentDirectory + "\\data.txt";

                // Check if the file exists before attempting to read it
                if (File.Exists(filePath))
                {
                    // Create a StreamReader to read from the file
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        // Read data line by line until the end of the file
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            Console.WriteLine(line); // Output each line of data to the console
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                            Username = result[0];
                            Password = result[1];
                        }
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool RememberUserAndPassInWinRegistery(string Username, string Password)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string valueName = "Username";
            string valueData = Username;
            string valueName2 = "Password";
            string valueData2 = Password;

            try
            {
                Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
                Registry.SetValue(keyPath, valueName2, valueData2, RegistryValueKind.String);


                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool GetStoredCredentialFromWinRegistery(ref string Username, ref string Password)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string valueName = "Username";
            string usernameValue = "";
            string valueName2 = "Password";
            string passwordValue = "";

            try
            {
                usernameValue = Registry.GetValue(keyPath, valueName, null) as string;
                passwordValue = Registry.GetValue(keyPath, valueName2, null) as string;

                if (usernameValue != null && passwordValue != null)
                {
                    Username = usernameValue;
                    Password = passwordValue;
                    return true;
                }
                else return false;
            }
            catch
            {
                return false;
            }
        }
    }
}