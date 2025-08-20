using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;

namespace QubitXSeleniumUIAutomationTest.Data
{
    public class TestDataUtility
    {
        public static object TestcaseInitializer(string tagName, string dataFile)
        {
            Dictionary<string, string> DataObjects = new Dictionary<string, string>();
            try
            {
                string resourceName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                //Path.GetDirectoryName(Assembly.GetAssembly().Location);
                XmlDocument document = new XmlDocument();
                document.Load(resourceName + dataFile);
                XmlNodeList nList = document.GetElementsByTagName(tagName);
                XmlNode dataNode = nList[0];
                foreach (XmlNode child in dataNode.ChildNodes)
                {
                    DataObjects.Add(child.Name, child.InnerText);
                }
            }
            catch (Exception e)
            {
            }

            return DataObjects;
        }
    }
}

