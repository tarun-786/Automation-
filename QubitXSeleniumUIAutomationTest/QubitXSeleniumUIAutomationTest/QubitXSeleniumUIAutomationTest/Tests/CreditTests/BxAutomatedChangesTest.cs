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

namespace QubitXSeleniumUIAutomationTest.Tests.CreditTests
{
    //[TestFixture]
    //internal class BxAutomatedChangesTest : BaseClass
    //{
    //    public static Dictionary<string, string> DataObjects = null;
    //    public static string dataFile = "\\Tests\\CreditTests\\Data\\BxAutomatedChangesTestData.xml";
    //    public string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + dataFile;

    //    [SetUp]
    //    public void setup()
    //    {
    //        try
    //        {

    //            DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, dataFile);
                

    //            //gotoBaseURL(BasePage.home);
    //            //var loginPage = new LoginPage(driver);
    //            //loginPage.loginuser(DataObjects["useremail"], DataObjects["userpwd"]);
    //        }
    //        catch (Exception e)
    //        {
    //            //log
    //            NetLogger.Log(NetLogger.Severity.Exception, "Exception in setup action method" + e.Message);
    //        }
    //    }

    //    [Test]
    //    public void BxAutomatedChangesTestCase()
    //    {
    //        try
    //        {
    //            NetLogger.Log(NetLogger.Severity.Exception, "Started BxAutomatedChanges Test case");
    //            Thread.Sleep(5000);
    //            LoginPage loginPage = new LoginPage(driver);  
    //            loginPage.loginWithCredentials(DataObjects["useremail"], DataObjects["password"]);
    //            int urlsCount = DataObjects.Count;
    //            urlsCount = urlsCount - 2;

    //            for (int i = 0; i < urlsCount; i++)
    //            {
    //                string goToSubUrl = DataObjects["url" + i + ""];
    //                driver.Navigate().GoToUrl(goToSubUrl);
    //                Thread.Sleep(15000);
    //                CreditValuationPage creditValuationPage = new CreditValuationPage(driver);
    //                creditValuationPage.clickValuationSetupTab();
    //                Thread.Sleep(15000);
    //                CreditValuationSetUpTabPage creditValuationSetUpTabPage = new CreditValuationSetUpTabPage(driver);
    //                creditValuationSetUpTabPage.clickEditButtonInValuationSetUpTab();
    //                Thread.Sleep(15000);
    //                GeneralDetailsPage generalDetailsPage = new GeneralDetailsPage(driver);
    //                generalDetailsPage.clickPreviewButtonInGeneralDetailsPage();
    //                Thread.Sleep(10000);
    //                generalDetailsPage.clickSubmitButtonInGeneralDetailsPage();
    //                Thread.Sleep(25000);
    //                creditValuationPage = new CreditValuationPage(driver);
    //                creditValuationPage.clickDiscountRateTab();
    //                Thread.Sleep(20000);
    //                CreditDiscountRatePage creditDiscountRatePage = new CreditDiscountRatePage(driver);
    //                creditDiscountRatePage.clickConcludedValueTab();
    //                Thread.Sleep(10000);
    //                creditDiscountRatePage.clickCalibrationTab();
    //                Thread.Sleep(20000);
    //                CreditCalibrationPage creditCalibrationPage = new CreditCalibrationPage(driver);
    //                creditCalibrationPage.clickRefreshButton();
    //                Thread.Sleep(20000);
    //                //check the stale element exception
    //                CreditConcludedValuePage creditConcludedValuePage = new CreditConcludedValuePage(driver);
    //                creditConcludedValuePage.clickSaveButton();
    //                Thread.Sleep(15000);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            //log
    //            NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
    //            Assert.Fail(ex.Message);
    //        }
    //    }

    //    [TearDown]
    //    public void endTest()
    //    {

    //        try
    //        {
    //            var homepage = new HomePage(driver);
    //            //homepage.navToHome();
    //        }
    //        catch (Exception ex)
    //        {
    //          //log

    //        }
    //    }

    //}
}

#region Revision History

/*  ----------------------------------------------------------------------------

 *  ----------------------------------------------------------------------------
 */

#endregion Revision History
