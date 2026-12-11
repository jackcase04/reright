using ReRight.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReRight.Core.Services
{
    public class JSONHandler
    {
        /* Service Handles Serialization and Deserialization of FormattingInfo Model for Saving and Loading of Templates
         * Service also handles creation and deletion of JSON Files in file system
         * 
         * Each instance will own one formattingInfo object and one JSON object which will allow for a way to persistantly
         * load and save and modify files on the file system across windows forms without a headache, i think
         */

        private string JSONObj;
        private FormattingInfo formattingInfo;
        private string filePath;

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            WriteIndented = true,
        };

        public JSONHandler()
        {
            this.JSONObj = "{}";
            this.formattingInfo = new FormattingInfo();
            this.filePath = null;
        }

        private void Serialize() // uses formattingInfo attribute to serialize JSONObj
        {
            this.JSONObj = JsonSerializer.Serialize<FormattingInfo>(this.formattingInfo, options);
        }

        private void Deserialize() // uses JSONObj to deserialize to formattingInfo attribute
        {
            try
            {

                this.formattingInfo = JsonSerializer.Deserialize<FormattingInfo>(this.JSONObj, options);
            }
            catch(JsonException ex)
            {
                throw ex;
            }
        }

        public void Set(FormattingInfo f) // Overwrites formattingInfo and JSONObj attributes with new FormattingInfo parameter
        {
            this.formattingInfo = f;
            Serialize();
        }

        public FormattingInfo Get() // Returns formattingInfo attribute
        {
            return this.formattingInfo;
        }

        public FormattingInfo LoadFromPath(string filePath)
        {
            // load from path, then return
            this.JSONObj = File.ReadAllText(filePath);
            Deserialize();
            this.filePath = filePath;
            return this.formattingInfo;
        }

        public void SaveToPath(FormattingInfo f, string filePath)
        {
            // Set first, then serialize, then write to file
            this.formattingInfo = f;
            Serialize();
            File.WriteAllText(filePath, this.JSONObj);
        }
        
    }
}
