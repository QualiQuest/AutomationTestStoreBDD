using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestStoreProjectPractice.FrameworkLayer.Utility
{
    public class VariableValueReader // sole aim is to read a particular value, not just browser from the json file
    {
        public static string ReadVariableValue(string PathToVariableFile, string VariableAttributeName) //you need the pathtovariable where it stored and the name of the variable
        {
            //pathtovariablefile will return full path from the getpathtofile method in the pathhelper class and variable attributename will be any of the browsers from the json file.
            var fileContent = File.ReadAllText(PathToVariableFile); // this will read all text in the file even if its arabic.
            JObject jObjt = JObject.Parse(fileContent); 
            //to pull a particular value from the file content with so many chars, the file must be converted to an object to avoid any complication of reading the content
            // use JOject to convert (Jobject.Parse means to convert a string but not any kind of string but a json string
            //jobject.parse can only parse contents of type json into an object
            return jObjt[VariableAttributeName].ToString(); //return the jobt value with the variableattributename and convert it to string
            // if you dont convert it to string, it will be a j token object
            //most of the methods in utility are static beacuse they will be use alot, to enable call it using  the class name and having to create an instance
        }
    }
}
