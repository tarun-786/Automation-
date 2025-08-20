using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.CommonUtilities
{
    public class JsonReader
    {
        public JsonReader() { }

        public string extractData(String tokenName)
        {
            String myJsonString = File.ReadAllText("Tests/CreditTests/Data/TestDataUrls.json");

            var jsonObject = JToken.Parse(myJsonString);
            return jsonObject.SelectToken(tokenName).Value<string>();
        }
    }
}
