using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class PracFileDataHandler
{
    private string pracDataDirPath = "";
    private string pracDataFileName = "";

    private bool useEncryption = false;
    private readonly string encryptionCodeWord = "word";

    public PracFileDataHandler(string pracDataDirPath, string pracDataFileName, bool useEncryption)
    {
        this.pracDataDirPath = pracDataDirPath;
        this.pracDataFileName = pracDataFileName;
        this.useEncryption = useEncryption;
    }


    public PracGameData Load()
    {
        string fullpath = Path.Combine(pracDataDirPath, pracDataFileName);
        PracGameData loadedData = null;

        if(File.Exists(fullpath))
        {
            try
            {
                string dataToLoad = "";
                using(FileStream stream = new FileStream(fullpath, FileMode.Open))
                {
                    using(StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                // optionally decrypt the data.
                if (useEncryption)
                {
                    dataToLoad = EncryptDecrypt(dataToLoad);
                }

                loadedData = JsonUtility.FromJson<PracGameData>(dataToLoad);
            }
            catch(Exception e)
            {
                Debug.LogError("Error occured when trying to load data from file: " + fullpath + "\n" + e);
            }


        }

        return loadedData;
    }

    public void Save(PracGameData data)
    {
        string fullpath = Path.Combine(pracDataDirPath, pracDataFileName);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));

            string dataToStore = JsonUtility.ToJson(data, true);

            // optionally encrypt the data.
            if (useEncryption)
            {
                dataToStore = EncryptDecrypt(dataToStore);
            }


            using (FileStream stream = new FileStream(fullpath, FileMode.Create))
            {
                using(StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
        }
        catch(Exception e)
        {
            Debug.LogError("Error occured when trying to save data to file: " + fullpath + "\n" + e);
        }
    }

    private string EncryptDecrypt(string data)
    {
        string modifiedData = "";
        for(int i = 0; i < data.Length; i++)
        {
            modifiedData += (char)(data[i] ^ encryptionCodeWord[i % encryptionCodeWord.Length]);
        }
        return modifiedData;

    }

}
