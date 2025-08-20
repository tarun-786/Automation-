using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using AventStack.ExtentReports.Gherkin.Model;
using static System.Net.Mime.MediaTypeNames;
using System.Numerics;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using AventStack.ExtentReports.Reporter;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http2;
using System.Security.Cryptography;
using OpenQA.Selenium;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;

namespace QubitXSeleniumUIAutomationTest.Tests.CDCFTests
{
    public class DCFAutomationTest2 : BaseClass
    {


        Verification validation = new Verification();
        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;

        public static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        public static string DataFile { get => dataFile; set => dataFile = value; }
        public string DataStore { get => dataStore; set => dataStore = value; }
        GxPortfolioPage portfolioPage;
        GxHomeTabPage homeTab;
        GxTemplatePage templatePage;
        CreateNewDCFPage createNewDCFPage;
        ValueConclusionPage valueConclusionPage;
        AttributesTablePage attributesTablePage;
        PhaseManagementPage phaseManagementPage;
        ConfigureCashflowPage configureCashflowPage;
        PhaseFormulaPage phaseFormulaPage;
        RangeAnalysisPage rangeAnalysisPage;

        RollOverPage rollOverPage;
        private string lineItemName = GenerateRandomString(10);
        //private string fundName = "Automation";
        //for us prod 2
        // private string companyName = "TestAutomation11518";
        //for eut prod
        // private string companyName = "TestAutomation12432";
        private string fundName = "Manthan 17";
        private string companyName = "TestAutomation976";


        private string particularsoneLabelText = "";
        private string particularsTwoLabelText = "";
        private string particularsThreeLabelText = "";
        private string enterpriseValue = "";
        private string phaseSetName = "";
        private string phaseName = "";
        private string rollOverVersionName = "";
        private string createDcfFiscalYearText = "";
        private string monthly = "";
        private string annual = "";

        private string rollOverNPVValue = "";
        private string rollOverIRRValue = "";
        private string attributeTableFirstYearHeader = "";
        private string attributeTableLastYearHeader = "";

        private double rollOverRevenueValue = 0.0;
        private double rollOverGrossProfitValue = 0.0;

        List<string> elementsToCheckMonthly = new List<string>();
        List<string> elementsToCheck2Monthly = new List<string>();
        List<string> attributeTableLineItems = new List<string>();

        List<string> attributeLineItemList = new List<string>();
        private string rolloverDate = "";
        string year = "2025";
        string date = "12";
        string month = "Sep";

        public static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return RandomNumberGenerator.GetString(chars, length);
        }
        //Added this function for generating a random string will use it in some test cases

        [Test]
        public void initApplication()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting initApplication");
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);
                var loginPage = new LoginPage(driver);

                Thread.Sleep(20000);

                loginPage.loginWithCredentials(config.UserName2, config.Password2);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                templatePage = new GxTemplatePage(driver);
                createNewDCFPage = new CreateNewDCFPage(driver);
                valueConclusionPage = new ValueConclusionPage(driver);
                attributesTablePage = new AttributesTablePage(driver);
                phaseManagementPage = new PhaseManagementPage(driver);
                configureCashflowPage = new ConfigureCashflowPage(driver);
                rollOverPage = new RollOverPage(driver);
                phaseFormulaPage = new PhaseFormulaPage(driver);
                rangeAnalysisPage = new RangeAnalysisPage(driver);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }
        //it needs to be changed every time
        [Test]
        public void Verify001_ValidateValuationDateDataPresentAfterRollover ()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify01_PathToCreateDcf method");
            try
            {
                createNewDCFPage.ClickOn73Equity();
                createNewDCFPage.ClickOnFund(fundName);
                createNewDCFPage.clickOnCompanyLabel(companyName);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);

                createNewDCFPage.clickOnRolloverButton();
                createNewDCFPage.chooseValuationDate(year,month.ToUpper(),date);//give year from 2016 to 2039 only

                createNewDCFPage.clickOnAreYouWillingToReplicateAPastValuationExperienceYesButton();
                createNewDCFPage.clickSpanLocatorByText("Submit");
                Thread.Sleep(13000);
                createNewDCFPage.clickButtonLocatorByText("Submit");
                Thread.Sleep(12000);
            
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(13000);
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                createNewDCFPage.clickOnBinocularsIcon1(year,month,date);
                Thread.Sleep(10000);
                createNewDCFPage.clickOnValuationLink();
                createNewDCFPage.clickOnLockIcon();
                valueConclusionPage.switchedToIframe();
                createNewDCFPage.clickOnPencilEditIcon();
                valueConclusionPage.switchedToWindowByIndex(1);
                rolloverDate = month + " " + date + ", " + year;
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText(rolloverDate),rolloverDate);
                //this text is according to our selected valuation date if you change that change this alos
              

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }
        [Test]
        public void Verify002_ValidateValuationDateAfterCopyRollover()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify002_ValidateValuationDateAfterCopyRollover");
            try
            {
                rollOverPage.clickOnInvestmentSummaryHeader();
                createNewDCFPage.clickSpanLocatorByText("Ok");
                Thread.Sleep(3000);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                Thread.Sleep(6000);
                rollOverPage.clickOnCopyIconForRolledOverDate(year,month,date);

                rollOverPage.enterVersionName("tarun");
                rollOverPage.clickOnCreateVersion();

                Thread.Sleep(8000);
                createNewDCFPage.clickButtonLocatorByText("Submit");

                Thread.Sleep(12000);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(13000);
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();

                createNewDCFPage.clickOnBinocularsIcon1OfCopyVersion(year, month, date);
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText(rolloverDate), rolloverDate);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateValuationDateAfterCopyRollover action" + e.Message);
                Assert.Fail("Exception occuered in ValidateValuationDateAfterCopyRollover action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateValuationDateAfterCopyRollover method");
        }
        [Test]
        public void Verify003_ValidateNPVAndIRRVValuesAfterROllOver()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify003_ValidateNPVAndIRRVValuesAfterROllOver()");
            try
            {
                rollOverPage.clickOnInvestmentSummaryHeader();
        
                Thread.Sleep(3000);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnRolloverButton();
                //as moving one peeiod ahead and our period is annual

                createNewDCFPage.chooseValuationDate((int.Parse(year)+1).ToString(),month.ToUpper(),date);//give year from 2016 to 2039 only

                createNewDCFPage.clickOnAreYouWillingToReplicateAPastValuationExperienceYesButton();
                createNewDCFPage.clickSpanLocatorByText("Submit");
                Thread.Sleep(13000);
                createNewDCFPage.clickButtonLocatorByText("Submit");
                Thread.Sleep(12000);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(13000);
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                createNewDCFPage.clickOnBinocularsIcon1((int.Parse(year) + 1).ToString(), month.ToUpper(), date);
                Thread.Sleep(4000);
                createNewDCFPage.clickOnValuationLink();
                createNewDCFPage.clickOnLockIcon();
                valueConclusionPage.switchedToIframe();
                createNewDCFPage.clickOnPencilEditIcon();
                valueConclusionPage.switchedToWindowByIndex(2);

                Thread.Sleep(500000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateNPVAndIRRVValuesAfterROllOver() action" + e.Message);
                Assert.Fail("Exception occuered in ValidateNPVAndIRRVValuesAfterROllOver() action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "EndingValidateNPVAndIRRVValuesAfterROllOver() method");
        }

    }
}