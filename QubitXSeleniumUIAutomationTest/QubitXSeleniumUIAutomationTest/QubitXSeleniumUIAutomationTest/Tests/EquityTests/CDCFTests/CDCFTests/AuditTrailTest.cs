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
using System.Collections;

namespace QubitXSeleniumUIAutomationTest.Tests.CDCFTests
{
    public class AuditTrailTest : BaseClass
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
        AuditTrailPage auditTrailPage;

        RollOverPage rollOverPage;
        private string lineItemName = GenerateRandomString(10);
        // private string fundName = "Automation";
        //for us prod 2
        //  private string companyName = "TestAutomation11518";
        //for eut prod
        //private string companyName = "TestAutomation12432";
        private string fundName = "Manthan 17";
        private string companyName = "Tarun Automation1";

        //for us prod 1

        //private string fundName = "Automation";
        //private string companyName = "TestAutomation10270";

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
                auditTrailPage =new AuditTrailPage(driver);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }
        [Test]
        public void Verify001_AuditTrailTabInRolloveredCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify001_AuditTrailTabInRolloveredCompany");
            try
            {

                createNewDCFPage.ClickOn73Equity();
                Thread.Sleep(2000);
                createNewDCFPage.ClickOnFund(fundName);
                createNewDCFPage.clickOnCompanyLabel(companyName);
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                createNewDCFPage.clickOn2ndBinocularsIcon();
                Thread.Sleep(5000);
                createNewDCFPage.clickOnValuationLink();
                createNewDCFPage.clickOnLockIconWithoutCheckingCreateDcf();

                auditTrailPage.clickOnAuditTrailTab();
                Thread.Sleep(3000);
                validation.validateTrue(driver, auditTrailPage.checkValuationSummaryTabOpened());
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Audit Trail"), "Audit Trail");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Captures the changes from the previous valuation date to current valuation date."),
                    "Captures the changes from the previous valuation date to current valuation date.");
                //validating valuation date
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Dec 31, 2018"), "Dec 31, 2018");
                validation.validateTrue(driver, auditTrailPage.checkFileIconPresent());
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Summary of the Valuation methods used, Concluded Enterprise Value and Concluded Equity Value."),
                    "Summary of the Valuation methods used, Concluded Enterprise Value and Concluded Equity Value.");
                validation.validateTrue(driver, auditTrailPage.checkSaveButtonPresent());
                validation.validateTrue(driver, auditTrailPage.checkQuestionMarkPresent());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AuditTrailTabInRolloveredCompany action" + e.Message);
                Assert.Fail("Exception occuered in AuditTrailTabInRolloveredCompany action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AuditTrailTabInRolloveredCompany method");

        }
        [Test]
        public void Verify002_ValidateFileIcon()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify002_ValidateFileIcon");
            try
            {
                auditTrailPage.clickOnFileIcon();
                Thread.Sleep(5000);
                string downloadDirectory = @"C:\Users\TarunGarg\Downloads\";
                string expectedFileName = "Tarun Company_Jun 6, 2025_Audit Trail.xlsx";
                string fullPath=Path.Combine(downloadDirectory, expectedFileName);

                Thread.Sleep(5000);
                validation.validateTrue(driver,auditTrailPage.checkFileDownloadedInLocalSystem(fullPath));
             }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateFileIcon action" + e.Message);
                Assert.Fail("Exception occuered in ValidateFileIcon action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateFileIcon method");

        }
        [Test]
        public void Verify003_ValidateQusMarkIconProperties()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify003_ValidateQusMarkIconProperties");
            try
            {
                Thread.Sleep(2000);
                auditTrailPage.clickOnQuestionMarkIcon();
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("CREATED"), "CREATED");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("DELETED"), "DELETED");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("MODIFIED"), "MODIFIED");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("ENABLED"), "ENABLED");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("DISABLED"), "DISABLED");

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action means a new assumption has been introduced into the system in the current valuation date"),
                    "This action means a new assumption has been introduced into the system in the current valuation date");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action means an existing assumption has been removed from the system in the current valuation date."),
                   "This action means an existing assumption has been removed from the system in the current valuation date.");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action means an existing assumption has been updated/changed in the current valuation date."),
               "This action means an existing assumption has been updated/changed in the current valuation date.");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action means new Transaction/Trading comps have been enabled in the current valuation date."),
              "This action means new Transaction/Trading comps have been enabled in the current valuation date.");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action means existing Transaction/Trading comps have been disabled in the current valuation date."),
            "This action means existing Transaction/Trading comps have been disabled in the current valuation date.");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered inValidateQusMarkIconProperties action" + e.Message);
                Assert.Fail("Exception occuered in ValidateQusMarkIconProperties action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateQusMarkIconProperties method");

        }
        [Test]
        public void Verify004_ValidateSaveButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify004_ValidateSaveButton");
            try
            {

                auditTrailPage.clickOnQuestionMarkIcon();
                auditTrailPage.clickOnSaveButton();
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Comments Saved Successfully"), "Comments Saved Successfully");
                createNewDCFPage.clickSpanLocatorByText("Ok");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateSaveButton action" + e.Message);
                Assert.Fail("Exception occuered in ValidateSaveButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateSaveButton method");

        }
        [Test]
        public void Verify005_VerifyValuationSummaryWithStandardIncomeApproach()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify005_VerifyValuationSummaryWithStandardIncomeApproach");
            try
            {
                auditTrailPage.clickOnPlusIconApproachWeights();
                List<string> hdrApproachWeights = new List<string>();
                hdrApproachWeights = ["Input", "Old Value (%)", "New Value (%)", "Action", "Comment"];
                validation.validateTextEquals(driver, auditTrailPage.getListOfApproachWeightsHeader(), hdrApproachWeights);
                List<string> row1ApproachWeights = ["Custom DCF", "100.0", "-", "DELETED"];
                validation.validateTextEquals(driver, auditTrailPage.getListOfApproachWeights1stRow(), row1ApproachWeights);
                List<string> row2ApproachWeights = ["Income Approach", "-", "100.0", "CREATED"];
                validation.validateTextEquals(driver,auditTrailPage.getListOfApproachWeights2ndRow(), row2ApproachWeights); 
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VVerifyValuationSummaryWithStandardIncomeApproach action" + e.Message);
                Assert.Fail("Exception occuered in VerifyValuationSummaryWithStandardIncomeApproach action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "EndingVerifyValuationSummaryWithStandardIncomeApproach method");

        }
        [Test]
        public void Verify006_VerifyValuationSummaryWithAdvancedIncomeApproach()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify006_VerifyValuationSummaryWithAdvancedIncomeApproach");
            try
            {
                rollOverPage.clickOnInvestmentSummaryHeader();
                Thread.Sleep(1000);
                createNewDCFPage.clickSpanLocatorByText("Ok");
                Thread.Sleep(8000);
                createNewDCFPage.clickOnThreeDotedMenu(companyName);
                createNewDCFPage.clickOnShowValuationDates();
                Thread.Sleep(2000);
                createNewDCFPage.clickOn1stBinocularsIcon();
              
                createNewDCFPage.clickOnLockIconWithoutCheckingCreateDcf();
                Thread.Sleep(4000);
                auditTrailPage.clickOnAuditTrailTab();
                auditTrailPage.clickOnPlusIconApproachWeights();
                List<string> hdrApproachWeights = new List<string>();
                hdrApproachWeights = ["Input", "Old Value (%)", "New Value (%)", "Action", "Comment"];
                validation.validateTextEquals(driver, auditTrailPage.getListOfApproachWeightsHeader(), hdrApproachWeights);
                List<string> row1ApproachWeights = ["Income Approach", "100.0", "-", "DELETED"];
                validation.validateTextEquals(driver, auditTrailPage.getListOfApproachWeights1stRow(), row1ApproachWeights);
                List<string> row2ApproachWeights = ["Custom DCF", "-", "100.0", "CREATED"];
                validation.validateTextEquals(driver, auditTrailPage.getListOfApproachWeights2ndRow(), row2ApproachWeights);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VVerifyValuationSummaryWithAdvancedIncomeApproach action" + e.Message);
                Assert.Fail("Exception occuered in VerifyValuationSummaryWithAdvancedIncomeApproach action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "EndingVerifyValuationSummaryWithAdvancedIncomeApproach method");

        }


    }
}
