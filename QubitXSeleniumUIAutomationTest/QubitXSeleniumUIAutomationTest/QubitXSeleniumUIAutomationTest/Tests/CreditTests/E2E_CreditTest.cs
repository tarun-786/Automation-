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
    //internal class E2E_CreditTest : BaseClass
    //{
    //    public static Dictionary<string, string> DataObjects = null;
    //    public static string dataFile = "\\Tests\\CreditTests\\Data\\E2E_CreditTestData.xml";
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
    //    public void End2EndCreditWorkflowTest()
    //    {
    //        try
    //        {
    //            NetLogger.Log(NetLogger.Severity.Exception, "Started End2EndBusinessAccountTest");
    //            Thread.Sleep(20000);
    //            LoginPage loginPage = new LoginPage(driver);
    //            //loginPage.AdLogin();
    //            //loginPage.loginuser(DataObjects["useremail"]);

    //            loginPage.loginWithCredentials(DataObjects["useremail"], DataObjects["password"]);

    //            //CreditValuationSetUpTabPage creditValuationSetUpTabPage = new CreditValuationSetUpTabPage(driver);
    //            ////commenting below code as floating rate not exists in the testing example
    //            //string floatingBaseRateCurve1 = creditValuationSetUpTabPage.getFloatingBaseRateCurveValue();
    //            //string[] floatingBaseRateCurveText =floatingBaseRateCurve1.Split('-');

    //            #region HomePage

    //            HomePage homepage = new HomePage(driver);
    //            Thread.Sleep(15000);
    //            homepage.selectFund("Revamp");
    //            Thread.Sleep(15000);
    //            #endregion

    //            CreditPortfolioSummaryPage creditPortfolioSummaryPage = new CreditPortfolioSummaryPage(driver);
    //            creditPortfolioSummaryPage.clickPortfolioSummary();
    //            Thread.Sleep(15000);
    //            CreditInvestmentSummaryPage creditInvestmentSummaryPage =  new CreditInvestmentSummaryPage(driver);
    //            creditInvestmentSummaryPage.clickInvestmentSummary();
    //            Thread.Sleep(15000);

    //            CreditValuationPage creditValuationPage=new CreditValuationPage(driver);
    //            creditValuationPage.clickDiscountRateTab();

    //            Thread.Sleep(15000);

    //            CreditDiscountRatePage creditDiscountRatePage = new CreditDiscountRatePage(driver);
    //            creditDiscountRatePage.clickConcludedValueTab();
    //            Thread.Sleep(15000);

    //            CreditConcludedValuePage creditConcludedValuePage = new CreditConcludedValuePage(driver);
    //            creditConcludedValuePage.clickEditButton();
    //            Thread.Sleep(5000);
    //            creditConcludedValuePage.clickDiscountRateDropDown();
    //            Thread.Sleep(5000);
    //            creditConcludedValuePage.selectConstantDiscountRate();
    //            Thread.Sleep(5000);
    //            creditConcludedValuePage.clickSaveButton();
    //            Thread.Sleep(25000);
    //            creditDiscountRatePage = new CreditDiscountRatePage(driver);
    //            creditDiscountRatePage.clickCalibrationTab();
    //            Thread.Sleep(20000);
    //            CreditCalibrationPage creditCalibrationPage = new CreditCalibrationPage(driver);
    //            creditCalibrationPage.clickRefreshButton();
    //            Thread.Sleep(20000);
    //            //flow changed-Go and get the floating base rate curve value

    //            //creditCalibrationPage.clickLessApplicableBenchmarkRate();
    //            //Thread.Sleep(5000);
    //            //creditCalibrationPage.clickPlusApplicableBenchmark();
    //            //Thread.Sleep(5000);

    //            creditValuationPage = new CreditValuationPage(driver);
    //            creditValuationPage.clickValuationSetupTab();
    //            Thread.Sleep(15000);
    //            CreditValuationSetUpTabPage creditValuationSetUpTabPage = new CreditValuationSetUpTabPage(driver);
    //            //commenting below code as floating rate not exists in the testing example
    //            string floatingBaseRateCurve = creditValuationSetUpTabPage.getFloatingBaseRateCurveValue();
    //            string[] floatingBaseRateCurveText = floatingBaseRateCurve.Split('-');
    //            //Thread.Sleep(15000);
    //            creditValuationPage = new CreditValuationPage(driver);
    //            creditValuationPage.clickDiscountRateTab();
    //            Thread.Sleep(15000);

    //            //creditDiscountRatePage= new CreditDiscountRatePage(driver);
    //            //creditDiscountRatePage.clickCalibrationTab();
    //            //Thread.Sleep(15000);
    //            creditCalibrationPage = new CreditCalibrationPage(driver);
    //            creditCalibrationPage.clickLessApplicableBenchmarkRate();
    //            Thread.Sleep(5000);
    //            CreditCalibrationLessApplicableBenchmarkPopUp creditCalibrationLessApplicableBenchmarkPopUp =new CreditCalibrationLessApplicableBenchmarkPopUp(driver);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectMarketData();
    //            Thread.Sleep(5000);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectSwapRate();
    //            Thread.Sleep(5000);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectCurrency();
    //            Thread.Sleep(5000);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectName(floatingBaseRateCurveText[1]);
    //            Thread.Sleep(5000);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectRateType();
    //            Thread.Sleep(5000);
    //            creditCalibrationLessApplicableBenchmarkPopUp.selectSave();
    //            Thread.Sleep(5000);
    //            Thread.Sleep(10000);

    //            creditCalibrationPage = new CreditCalibrationPage(driver);
    //            creditCalibrationPage.clickLessApplicableBenchmarkRate();
    //            Thread.Sleep(5000);
    //            CreditCalibrationPlusApplicableBenchmarkPopUp creditCalibrationPlusApplicableBenchmarkPopUp = new CreditCalibrationPlusApplicableBenchmarkPopUp(driver);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectMarketData();
    //            Thread.Sleep(5000);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectSwapRate();
    //            Thread.Sleep(5000);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectCurrency();
    //            Thread.Sleep(5000);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectName();
    //            Thread.Sleep(5000);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectRateType();
    //            Thread.Sleep(5000);
    //            creditCalibrationPlusApplicableBenchmarkPopUp.selectSave();
    //            Thread.Sleep(5000);
    //            Thread.Sleep(10000);

    //            //check the stale element exception
    //            creditConcludedValuePage.clickSaveButton();
    //            Thread.Sleep(25000);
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
