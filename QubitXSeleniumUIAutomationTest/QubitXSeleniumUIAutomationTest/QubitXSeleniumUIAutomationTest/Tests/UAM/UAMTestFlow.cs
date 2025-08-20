#region File Header
/*  ----------------------------------------------------------------------------
 *  QubitX Automation : 73Strings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion

using QubitXSeleniumUIAutomationTest.PageObjects;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Threading;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using QubitXSeleniumUIAutomationTest.Tests.CreditTests;
using OpenQA.Selenium;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using QubitXSeleniumUIAutomationTest.Data;
using OpenQA.Selenium.Chrome;
using static System.Net.WebRequestMethods;

//[assembly: LevelOfParallelism(1)]
namespace QubitXSeleniumUIAutomationTest.Tests.UAM

{
    [TestFixture]
    
    internal class UAMTestFlow : BaseClass
    {
        public static Dictionary<string, string> DataObjects = null;
      
        public static string dataFile = "\\Tests\\CreditTests\\Data\\BxAutomatedChangesTestData.xml";
        
        public string dataStore1 = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + dataFile;
       

        [SetUp]
        public void setup()
        {
            try
            {

                //DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, dataFile);

                NetLogger.Log(NetLogger.Severity.Exception, "Started UAM Test case");
                Thread.Sleep(5000);
                LoginPage loginPage = new LoginPage(driver);
                //loginPage.loginWithCredentials(DataObjects["useremail"], DataObjects["password"]);
                //loginPage.loginWithCredentials("nagabhushana.a@mailinator.com", "zA$31KKmzA$31KKm");

                //loginPage.loginWithCredentials("chakravarthi.ganta@73strings.com", "Woha1652@123");
                //loginPage.loginWithCredentials("nagabhushana.a@73testorg.com", "dW$4A2ZcdW$4A2Zc"); 

                loginPage.loginWithCredentials("pravardhini.bonthala@73testorg.com", "Pravu@123");
            }
            catch (Exception e)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in setup action method" + e.Message);
            }
        }

        [Test, TestCaseSource("AddUrls")]
        [Parallelizable(ParallelScope.All)]

        public void UAMTestFlow1(string url)
        {
            try
            {

                String newUrl = "https://aiplatform-preprod.73strings.com/v2-home/products";

                driver.Navigate().GoToUrl(newUrl);
                Thread.Sleep(10000);
                UAMHomePage uAMHomePage = new UAMHomePage(driver);
                uAMHomePage.selectQxValuation();

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        //public static IEnumerable<TestCaseData> AddUrls()
        //{
        //    yield return new TestCaseData(getDataParser().extractData("url1"));            
        //    yield return new TestCaseData(getDataParser().extractData("url2"));
        //    //yield return new TestCaseData(getDataParser().extractData("url3"));
        //    //yield return new TestCaseData(getDataParser().extractData("url4"));
        //    //yield return new TestCaseData(getDataParser().extractData("url5"));
        //    //yield return new TestCaseData(getDataParser().extractData("url6"));
        //    //yield return new TestCaseData(getDataParser().extractData("url7"));
        //    //yield return new TestCaseData(getDataParser().extractData("url8"));
        //    //yield return new TestCaseData(getDataParser().extractData("url9"));
        //    //yield return new TestCaseData(getDataParser().extractData("url10"));

        //    // yield return new TestCaseData(getDataParser().extractData("url"));

        //}

        // [TearDown]
        public void endTest()
        {

            try
            {
                var homepage = new HomePage(driver);
                //homepage.navToHome();
            }
            catch (Exception ex)
            {
              //log

            }
        }

    }
}

#region Revision History

/*  ----------------------------------------------------------------------------

 *  ----------------------------------------------------------------------------
 */

#endregion Revision History
