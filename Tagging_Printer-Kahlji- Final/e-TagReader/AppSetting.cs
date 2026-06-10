using System;
using System.Configuration;
using System.Windows.Forms;
using System.Xml;

namespace _2CQR
{
    // For storing the Form values
    public static class AppSetting
    {
        // To get the key value stored
        public static string GetAppSetting(string key, int sNo)
        {
            //Download the AppSettings
            Configuration config = ConfigurationManager.OpenExeConfiguration(
                                    Application.ExecutablePath);
            //Check whether key exists
            if (config.AppSettings.Settings[key] != null)
            {
                //Return the value associated to the key
                return config.AppSettings.Settings[key].Value;
            }
            else
            {
                // If key does not exist, return the default value
                return (DC.dAValue[sNo]);
            }
        }

        // To set the key value if changed
        public static void SetAppSetting(string key, string value)
        {
            //Download the App settings
            //Configuration config = ConfigurationManager.
            //                        OpenExeConfiguration(
            //                        System.Reflection.Assembly.
            //                        GetExecutingAssembly().Location);
            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            //Check whether key exists
            if (config.AppSettings.Settings[key] != null)
            {
                //Deleting the Keys to override it
                config.AppSettings.Settings.Remove(key);
            }
            //Creating a new KeyValue pair
            config.AppSettings.Settings.Add(key, value);
            //Save the updated AppSettings
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");

            XmlDocument doc = new XmlDocument();
            doc.Load(DC.AppPath + @"\e-TagReader.exe.config");
            // DC.ErrorLogFile(DC.ERRFILELOC, "");
            XmlNode configuration = null;
            foreach (XmlNode node in doc.ChildNodes)
                if (node.Name == "configuration")
                    configuration = node;
            if (configuration != null)
            {
                //MessageBox.Show("configuration != null");  
                // Get the ‘appSettings’ node  
                XmlNode settingNode = null;
                foreach (XmlNode node in configuration.ChildNodes)
                {
                    if (node.Name == "appSettings")
                        settingNode = node;
                }

                if (settingNode != null)
                {
                    //MessageBox.Show("settingNode != null");  
                    //Reassign values in the config file  
                    bool isNodeFind = false;
                    foreach (XmlNode node in settingNode.ChildNodes)
                    {
                        ////MessageBox.Show("node.Value = " + node.Value);  
                        //if (node.Attributes == null)
                        //    continue;
                        //XmlAttribute attribute = node.Attributes[key];
                        ////MessageBox.Show("attribute != null ");  
                        ////MessageBox.Show("node.Attributes['value'] = " + node.Attributes["value"].Value);  
                        //if (node.Attributes[key] != null)
                        //{
                        //    //MessageBox.Show("node.Attributes['key'] != null ");  
                        //    //MessageBox.Show("node.Attributes['key'] = " + node.Attributes["key"].Value);  
                        //    //switch (node.Attributes["key"].Value)
                        //    //{
                        //    //    case "TestParameter":
                        //    //        attribute.Value = TESTPARAMETER;
                        //    //        break;
                        //    //}
                        //    attribute.Value = value;

                        //}
                        //else
                        //{
                        //    XmlNode node1 = doc.CreateNode(XmlNodeType.Element, key, value);
                        //    doc.DocumentElement.AppendChild(node1);

                        //}
                        if (node.Attributes["key"].Value == key)
                        {
                            node.Attributes["value"].Value = value;
                            isNodeFind = true;
                        }
                    }
                    if (!isNodeFind)
                    {
                        XmlElement rootele = doc.DocumentElement;
                        XmlNode root = rootele.SelectSingleNode("appSettings");
                        XmlElement xmlElement = doc.CreateElement("add");
                        XmlAttribute attr = doc.CreateAttribute("key");
                        attr.Value = key;
                        xmlElement.Attributes.Append(attr);
                        //Create a new attrtibute.  
                        XmlAttribute attr2 = doc.CreateAttribute("value");
                        attr2.Value = value;
                        xmlElement.Attributes.Append(attr2);
                        //Add the node to the document.  
                        root.InsertAfter(xmlElement, root.LastChild);
                        // doc.Save(Console.Out);
                    }
                }
                doc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            }
        }
    }
}