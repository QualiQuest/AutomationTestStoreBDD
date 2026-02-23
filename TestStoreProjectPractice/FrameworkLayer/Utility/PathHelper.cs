using OpenQA.Selenium.BiDi.Script;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestStoreProjectPractice.FrameworkLayer.Utility
{
    public class PathHelper
    {
        public static string GetPathToFile(string fileName, string folderName = "") //to get the filename and if its in a folder, foldername. sometimes the environment.json might be in the root of the project like test 01 and not in a folder, in that case we initialize foldername to empty. you dont have to provide the foldername if you dont have it, provide filename only
        {
            var currentDirectory = Directory.GetCurrentDirectory(); //this is c# method and it will give you upto C:\Users\jenni\source\repos\TestStoreProjectPractice\TestStoreProjectPractice and if its clone to the desktop, it will give them the path relative to what we have previously
            //var fileLocation = Path.Combine(folderName, fileName); //this represent the nextline.
            // var fileLocation = $"\{folderName}\{fileName}"; string interpolation for the above line
            // C: \Users\jenni\source\repos\TestStoreProjectPractice\TestStoreProjectPractice\FrameworkLayer\Resource\EnvironmentVariables.json right click on the json file, go to properties to get the full path.
            // to get the path to environment.json, you will be providing this FrameworkLayer\Resource\ which is the foldername as second argument and EnvironmentVariables.json as first argument when its called.
            var fileLocation = "";
            if (string.IsNullOrEmpty(folderName)) //if the foldername is not supplied, it means the file location is at the root which is empty
            {
                fileLocation = fileName;
            }

            else fileLocation = Path.Combine(folderName, fileName);

            var fullPath = Path.Combine(currentDirectory, fileLocation);
            return fullPath;

        }
    }
}
