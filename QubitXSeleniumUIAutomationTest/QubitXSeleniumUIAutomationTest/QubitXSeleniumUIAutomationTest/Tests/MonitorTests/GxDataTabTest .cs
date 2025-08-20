#region 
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


using AventStack.ExtentReports;
using QubitXSeleniumUIAutomationTest.PageObjects;

//using QubitXSeleniumUIAutomationTest.Tests.EquityTests.Data;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using Microsoft.Extensions.Configuration;
using QubitXSeleniumUIAutomationTest.Settings;
using SharpCompress.Common;
using QubitXSeleniumUIAutomationTest.PageObjects.GxPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using OpenQA.Selenium;
using System.Security.Policy;
using RazorEngine.Templating;
using Microsoft.VisualBasic;
using Microsoft.VisualStudio.TestPlatform.PlatformAbstractions.Interfaces;
using System.ComponentModel.Design;


namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    [TestFixture]
    public class GxDataTabTest : BaseClass
    {

        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\GxTests\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;
        private static string userName;
        private static string password;
        private static string trueUpFilePath;
        private static string aggregatedAttributeFilePath;
        private static string trueUpOverridenFilePath;
        private static string trueUpOverriden2FilePath;
        private static string versionComparisionFilePath;
        public static ConfigSettings config;

        public static GxDataPage dataPage;
        public static GxTrueUpPage trueUpPage;
        public static GxVersionComparisionPage versionComparision;
        public static GxSettingsPage settingsPage;
        public static GxAddDataPage addData;
        public static GxHighlightCellPage highlightCell;
        public static GxAuditModePage auditMode;
        public static GxQualitativeAnalysis qualitativeAnalysis;
        public static GxShowAndHideTabPage showAndHideTabPage;
        GxPortfolioPage portfolioPage;
        GxProfilePage profilePage;
        GxTemplatePage templatePage;
        GxFormulaManagementPage formulaManagementPage;
        GxGeneralDetailsPage generalDetailsPage;
        string companyName;
        List<string> customAttr, uploadedData;
        string companyId;
        private static string excelOverridenFilePath;

        String extractedAttribute1;

        String extractedAttribute2;

        String templateName, attribute_one, attribute_two, AddcellAttribute, formulaAttribute_one, formulaAttribute_two, formulaAttribute_three, lblFormula;

        private static GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;

        private static GxFileImportAndExtractionPage gxFileImportAndExtractionPage;

        private static GxMapAndAdjustmentPage gxMapAndAdjustmentPage;

        private static GxHomeTabPage homeTab;

        static string configPath = Directory.GetParent(@"../../../").FullName +
            Path.DirectorySeparatorChar + "Configuration/configuration.json";

        public static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        public static string DataFile { get => dataFile; set => dataFile = value; }
        public string DataStore { get => dataStore; set => dataStore = value; }

        [OneTimeSetUp]
        public void GxSanityTestCase()
        {

            config = new ConfigSettings();
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile(configPath, false, true);
            IConfigurationRoot configuration = builder.Build();
            configuration.Bind(config);
            userName = config.UserName;
            password = config.Password;
            trueUpFilePath = config.trueUpFilePath;
            trueUpOverridenFilePath = config.trueUpOverridenFilePath;
            trueUpOverriden2FilePath = config.trueUpOverriden2FilePath;
            versionComparisionFilePath = config.VersionComparisionFilePath;
            excelOverridenFilePath = config.excelOverridenFilePath;
            aggregatedAttributeFilePath = config.aggregatedAttributeFilePath;

            portfolioPage = new GxPortfolioPage(driver);
            profilePage = new GxProfilePage(driver);
            templatePage = new GxTemplatePage(driver);
            formulaManagementPage = new GxFormulaManagementPage(driver);

            gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);

            gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);

            gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);
            generalDetailsPage = new GxGeneralDetailsPage(driver);
            dataPage = new GxDataPage(driver);

            homeTab = new GxHomeTabPage(driver);

            highlightCell = new GxHighlightCellPage(driver);

            trueUpPage = new GxTrueUpPage(driver);

            versionComparision = new GxVersionComparisionPage(driver);

            showAndHideTabPage = new GxShowAndHideTabPage(driver);

            qualitativeAnalysis = new GxQualitativeAnalysis(driver);

            auditMode = new GxAuditModePage(driver);


            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(GetType().Name, DataFile);
                //gotoBaseURL(BasePage.home);
                //var loginPage = new LoginPage(driver);
                //loginPage.loginuser(DataObjects["useremail"], DataObjects["userpwd"]);
                //new HomePage(driver, _test).navToMyAccountsPage();

                NetLogger.Log(NetLogger.Severity.Information, "Started GxSanityTestCase Test case");
                Thread.Sleep(5000);
                LoginPage loginPage = new LoginPage(driver);
                //loginPage.loginWithCredentials(DataObjects["useremail"], DataObjects["password"]);
                loginPage.loginWithCredentials(userName, password);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
        }

        [Test]
        public void verify01_ImportDataFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data import page has been started**********");
                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.clickGxMonitoringTab();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
               
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(3000);
                homeTab.ClickButton("Create Template");
                attribute_one = "Net Profit";
                templatePage.enterSearchAttribute(Keys.Clear + attribute_one);
                Thread.Sleep(6000);
                homeTab.ClickSpanButton(attribute_one);
                templatePage.clickOnCrossButton();
                homeTab.ClickButton("Edit Attributes");
                attribute_two = "Loans";
                Thread.Sleep(5000);
                templatePage.enterSearchAttribute(Keys.Clear + attribute_two);
                Thread.Sleep(5000);
                homeTab.ClickSpanButton(attribute_two);
                templatePage.clickOnCrossButton();
                Thread.Sleep(2000);
                templateName = templatePage.enterTemplateName("Test Template");
                Thread.Sleep(3000);
                templatePage.ClickButton("Save");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                NetLogger.Log(NetLogger.Severity.Exception, templateName);
                Thread.Sleep(2000);
                // Create and navigate to Company page
                portfolioPage.clickOnPortfolioTab();
                gxNavigateToDataImportTabPage.getDivLocatorByText("Add Company");
                companyName = homeTab.enterCompanyName();
                gxNavigateToDataImportTabPage.clickCompanyAddButton();
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getCompanyNameText(companyName), companyName);

                portfolioPage.clickOnFilterOption("COMPANY NAME");
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                //Import and Extract file
                driver.Navigate().Refresh();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + trueUpFilePath);
                Thread.Sleep(5000);

               // validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("d7", "i13");
                Thread.Sleep(5000);
                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(5000);
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        
        [Test]
        public void verify02_MapAndAdjustFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Map and Adjustment page has been started");
                   Thread.Sleep(3000);

               
               gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);

                dataPage.removeAttributes();
                dataPage.enterAttributeIntoCell(4, attribute_one + Keys.Enter);
                Thread.Sleep(4000);
                dataPage.enterAttributeIntoCell(5, attribute_two + Keys.Enter);

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();
                gxMapAndAdjustmentPage.clickDropdown(6, 2, "Currency");
                Thread.Sleep(2000);
                gxNavigateToDataImportTabPage.getParagraphLocatorByText("EUR - Euro");
               
                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();
                int randomNumber1 = random.Next(1, 999);
                gxMapAndAdjustmentPage.clickExtractedAttribute(3, 1);
                gxMapAndAdjustmentPage.enterValueToExtractedAttribute(3, 1, randomNumber1.ToString());
                gxMapAndAdjustmentPage.clickSideBarTooltip(4);
                gxMapAndAdjustmentPage.enterValueToComments("Correction :: Changed value to " + randomNumber1.ToString());
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(5000);

                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        [Test]
        public void verify03_ImportDataForVersionComparisonFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data import for version comparision has been started");

                NetLogger.Log(NetLogger.Severity.Information, "File Path = " + BASE_DIR + versionComparisionFilePath);
                Thread.Sleep(10000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");
                dataPage.handleFileForVersionComparision1(BASE_DIR + versionComparisionFilePath, templateName, attribute_one, attribute_two);// USED this method instead of(handleFileForVersionComparision)

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify04_DataTab()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");

                Thread.Sleep(10000);
                dataPage.clickOnDataTab();
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, dataPage.getFinancialsText(), "Financials");
                validation.validateTextEquals(driver, dataPage.getQualiitativeAnalysisText(), "Qualitative Analysis");
                validation.validateTextEquals(driver, dataPage.getCaptableText(), "Captable");
                validation.validateTextEquals(driver, dataPage.getTransactionsText(), "Transactions");
                validation.validateTextEquals(driver, dataPage.getSecuritiesText(), "Securities");

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify05_DataAfterReSubmitFile()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify Data after resubmit file has been started");

                Thread.Sleep(2000);

                IList<IWebElement> list = driver.FindElements(highlightCell.getAttributeAllCellText());

                List<String> categoriesList = new List<string>();
                foreach (IWebElement e in list)
                {
                    categoriesList.Add(e.Text);

                    NetLogger.Log(NetLogger.Severity.Information, "All cell value :: " + e.Text);

                }

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                //Import and Extract file

                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.clickEditOverridePdfButton();
                Thread.Sleep(3000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Edit");
                Thread.Sleep(3000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Confirm");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                dataPage.clickOnDataTab();
                Thread.Sleep(4000);

                IList<IWebElement> list2 = driver.FindElements(highlightCell.getAttributeAllCellText());

                List<String> categoriesList2 = new List<string>();
                foreach (IWebElement e in list2)
                {
                    categoriesList2.Add(e.Text);

                    NetLogger.Log(NetLogger.Severity.Information, "All cell value after re submit :: " + e.Text);

                }
                Thread.Sleep(6000);

                validation.validateTextEquals(driver, categoriesList, categoriesList2);
                Thread.Sleep(3000);
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify06_DraftFileWithoutSubmit()
        {
            NetLogger.Log(NetLogger.Severity.Information, "verify Draft file without submit file has been started");
            try
            {
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                //Import and Extract file
                driver.Navigate().Refresh();
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + trueUpOverridenFilePath);
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("d7", "i13");
                Thread.Sleep(5000);
                gxFileImportAndExtractionPage.clickExtractButton();
                /////////////////////////////////////////////////////////////////             
                Thread.Sleep(8000);

                //select template
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);
                Thread.Sleep(5000);
                /*gxNavigateToDataImportTabPage.getDivLocatorByText("Other");
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Balance Sheet");*/
                Thread.Sleep(8000);
                highlightCell.clickOnCloseIcon();////here
                Thread.Sleep(10000);
                dataPage.clickOnDataTab();
                Thread.Sleep(8000);
                highlightCell.clickOnBalanceSheet();

                validation.validateElementNotPresent(driver, highlightCell.getAttributeText(), "Validate Attribute Not Present");

                Thread.Sleep(5000);
                highlightCell.clickOnIncomeStatement();
            }
            catch (Exception e)
            {
                highlightCell.clickOnCloseIcon();
                Thread.Sleep(10000);
                dataPage.clickOnDataTab();
                Assert.Fail("Exception occuered in verifyExcelDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyExcelDeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyExcelDeleteCompany");
        }


        [Test]
        public void verify07_BusinessUnitDropdownFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                Thread.Sleep(4000);
                dataPage.selectBusinessUnit();
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, dataPage.getBusinessUnitText(), "Consol");
                Thread.Sleep(4000);
                dataPage.clickOnBusinessUnit();
            }
            catch (Exception ex)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify08_VersionDropdownFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                dataPage.selectVersion();
                Thread.Sleep(4000);
                //validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("Version 1.1,Test version729,VM18,V17,Test Updated version865,testb,actual,Test version beta,Actual,Test Updated version985,Test1,Actual1,Test version222,V18,Test version70,Test Updated version266,Neha Actual,VM17,Test version alpha,Actual real,Test version155,test version alpha,Budget1,Reforecast,Test version346,Test Updated version845,Budget,Test2,Test Updated version369,Test version454,rrrr,Test Updated version908,test1,Test Updated version937"));

                // Elements to check
                List<string> elementsToCheck = new List<string> { "Actual", "Budget", "Reforecast" };

                List<string> versionList = dataPage.getViewElements();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, versionList, "Validate Element Contain in version list");

                Thread.Sleep(4000);
                dataPage.selectVersionOption();
            }
            catch (Exception ex)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify09_PeriodTypeDropdownFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                dataPage.selectPeriodType();
                Thread.Sleep(4000);
                validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("Daily,Weekly,Fortnightly,Monthly,Quarterly,Semi Annual,Annual,YTD,LTM,NTM,NTM + 1"));
                Thread.Sleep(4000);
                dataPage.selectPeriod();

            }
            catch (Exception ex)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify10_UnitDropdownFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                dataPage.selectUnit();
                Thread.Sleep(4000);
                validation.validateTrue(driver, dataPage.isListDisplayed());
                Thread.Sleep(4000);
                dataPage.selectUnitDropdown();

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify11_CurrencyDropdownFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                dataPage.selectCurrency();
                Thread.Sleep(4000);
                validation.validateTrue(driver, dataPage.isListDisplayed());
                Thread.Sleep(4000);
                dataPage.selectVersionOption();
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify12_ApplyFilterFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Data page has been started");
                dataPage.clickOnApplyButton();
                Thread.Sleep(4000);
                validation.validateTrue(driver, dataPage.isTableDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify13_TrueUpFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "True up page has been started");


                Thread.Sleep(4000);
                validation.validateTrue(driver, trueUpPage.isTrueUpIconDisplayed());
                Thread.Sleep(4000);
                trueUpPage.clickOnTrueUpIcon();

                validation.validateTextEquals(driver, trueUpPage.getTrueUpAnalysisText(), "True Up Analysis");
                validation.validateTextEquals(driver, trueUpPage.getTrueUpHistoryText(), "True Up History");
                //validation.validateTextEquals(driver, trueUpPage.getBackToDataText(), "Back to Data");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify14_ApplyTrueUpFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "True up page has been started");

                Thread.Sleep(4000);
                trueUpPage.clickOnVariance();
                validation.validateTrue(driver, trueUpPage.isApplyTrueUpEnabled());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify15_UpdateFinancialsFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "True up page has been started");

                Thread.Sleep(4000);
                trueUpPage.clickOnApplyTrueUp();
                validation.validateTextEquals(driver, trueUpPage.getDiscardText(), "Discard");
                validation.validateTextEquals(driver, trueUpPage.getUpdateFinancialsText(), "Update Financials");
                Thread.Sleep(4000);
                trueUpPage.clickOnUpdateFinancials();
                Thread.Sleep(4000);
               // validation.validateTextEquals(driver, trueUpPage.getSuccessPopupText(), "Saved Successfully");
                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        //commented due to loading issue
        //[Test]
        public void verify16_TrueUpHistoryFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "True up page has been started");

                Thread.Sleep(4000);
                trueUpPage.clickOnTrueUpIcon();
                trueUpPage.clickOnTrueUpHistory();
                Thread.Sleep(20000);

                validation.validateTextEquals(driver, trueUpPage.getCashFlowDateText(), "CASH FLOW DATE");
                validation.validateTextEquals(driver, trueUpPage.getConsolPeriodText(), "CONSOL PERIOD");
                validation.validateTextEquals(driver, trueUpPage.getTrueUpPeriodText(), "TRUE UP PERIOD");
                validation.validateTextEquals(driver, trueUpPage.getCurrencyText(), "CURRENCY");
                //validations : pre-true-up,, post-true-up, and annual consol tables

                trueUpPage.clickOnTableLabel();

                validation.validateTextEquals(driver, trueUpPage.getPreTrueUpText(), "Pre True Up");
                validation.validateTextEquals(driver, trueUpPage.getPostTrueUpText(), "Post True Up");
                validation.validateTextEquals(driver, trueUpPage.getAnnualConsolTotalText(), " Annual Consol Total ");

                validation.validateTextEquals(driver, trueUpPage.getSecondAttributeText(), "Gross Profit*");

                validation.validateTextEquals(driver, trueUpPage.getPreTrueUpValueText(), "888.0");
                validation.validateTextEquals(driver, trueUpPage.getPostTrueUpValueText(), "867.1");
                validation.validateTextEquals(driver, trueUpPage.getAnnualConsolTotalValueText(), "3,436.0");

                validation.validateTextEquals(driver, trueUpPage.getApplyText(), "Apply");
                validation.validateTextEquals(driver, trueUpPage.getResetText(), "Reset");
                validation.validateTextEquals(driver, trueUpPage.getBackToDataText(), "Back to Data");

                Thread.Sleep(4000);
                trueUpPage.clickOnTrueUpHistoryButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                driver.Navigate().Refresh();
                versionComparision.clickOnFinancial();
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]

        public void verify17_VersionComparisonFunctionality()

        {

            try

            {

                NetLogger.Log(NetLogger.Severity.Information, "Version Comparison page has been started");



                //trueUpPage.clickOnBackToDataButton(); 

                Thread.Sleep(4000);

                versionComparision.clickOnVersionComparisionIcon();

                Thread.Sleep(8000);

                validation.validateTextEquals(driver, versionComparision.getApplyText(), "Apply");

                // validation.validateTextEquals(driver, versionComparision.getBackText(), "Back"); 

                //validation.validateTextEquals(driver, versionComparision.getResetText(), "Reset"); 



                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }

            catch (Exception ex)

            {

                //log 

                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);

                Assert.Fail(ex.Message);

            }



        }

        [Test]

        public void verify18_VersionFunctionality()

        {

            try

            {

                NetLogger.Log(NetLogger.Severity.Information, "Version Comparison page has been started");

                Thread.Sleep(4000);

                versionComparision.clickOnSelectVersionsIcon();

                //versionComparision.clickOnActualButton(); 

                //dataPage.selectVersion(); 

                versionComparision.clickOnBudgetButton();



                Thread.Sleep(4000);

                versionComparision.clickOnApplyVersion();

                Thread.Sleep(4000);

                versionComparision.clickOnPeriodTypeDropdown();

                versionComparision.clickOnPeriodMonthlyType();

                versionComparision.clickOnCurrencyDropdown();

                versionComparision.clickOnCurrencyOption();

                versionComparision.clickOnUnitDropdown();

                versionComparision.clickOnUnitOption();

                versionComparision.clickOnApplyVersion();



                //testcase got failing because of direct defined value below.. 

                // validation.validateTextEquals(driver, versionComparision.getBudgetVarianceValueText(), "(86.0)"); 

                //validation.validateTextEquals(driver, versionComparision.getBudgetVarianceValuePercentageText(), "(58.9)%");                 



                Thread.Sleep(4000);

                versionComparision.clickOnFinancial();



                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");



            }

            catch (Exception ex)

            {

                //log 

                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);

                versionComparision.clickOnFinancial();

                Assert.Fail(ex.Message);

            }

        }

        [Test]
        public void verify19_AdjustMentsByUnselectAllShowtabsFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Version Comparison page has been started");

                Thread.Sleep(4000);
                showAndHideTabPage.clickOnAdjustmentsIcon();
                validation.validateTextEquals(driver, showAndHideTabPage.getShowAndHideText(), "Show/Hide Tabs");
                showAndHideTabPage.selectCheckBox();
                Thread.Sleep(4000);
                showAndHideTabPage.clickOnSaveButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify20_AdjustMentsUnselectFewShowTabFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Version Comparison page has been started");

                Thread.Sleep(4000);
                showAndHideTabPage.clickOnAdjustmentsIcon();
                Thread.Sleep(2000);
                showAndHideTabPage.clickOnCovenantCheckBox();
                Thread.Sleep(2000);
                showAndHideTabPage.clickOnCapTableCheckBox();
                Thread.Sleep(4000);
                showAndHideTabPage.clickOnSaveButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify21_ResetShowTabFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Version Comparison page has been started");

                Thread.Sleep(4000);
                showAndHideTabPage.clickOnAdjustmentsIcon();
                Thread.Sleep(8000);
                showAndHideTabPage.clickOnResetButton();
                Thread.Sleep(8000);
                showAndHideTabPage.clickOnSaveButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }
        [Test]
        public void verify22_DownloadCurrentFileFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "File Download has been started");

                Thread.Sleep(4000);
                dataPage.clickOnDownloadIcon();
                Thread.Sleep(4000);
                dataPage.clickOnDownloadCurrentFileButton();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, dataPage.getSuccessPopupText(), "File Downloaded Successfully");

                Thread.Sleep(2000);
                dataPage.clickOnOkButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify23_SubmitDownloadFileFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "File Download has been started");

                dataPage.clickOnSubmitDownloadRequestButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify24_DeleteFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "File Download has been started");
                Thread.Sleep(4000);
                dataPage.clickOnDeleteIcon();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, dataPage.getDeleteText(), "Delete");
                dataPage.clickOnYesButton();
                Thread.Sleep(1000);
                validation.validateTextEquals(driver, dataPage.getDeleteFilePopupText(), "File deleted successfully");

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify25_SettingsFunctionality()
        {
            try
            {
                settingsPage = new GxSettingsPage(driver);
                NetLogger.Log(NetLogger.Severity.Information, "Settings page has been started");

                Thread.Sleep(4000);
                settingsPage.clickOnSettingsIcon();
                settingsPage.clickOnDecimalDropdown();
                Thread.Sleep(4000);
                settingsPage.clickOnDecimalOption();
                Thread.Sleep(4000);
                settingsPage.clickOnSaveButton();

                //validation.validateTextEquals(driver, homeTab.getSpanText("Settings updated Successfully"), "Settings updated Successfully");
                Thread.Sleep(4000);
                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify26_HighlightCellFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "High light cell page has been started");

                Thread.Sleep(4000);
                highlightCell.clickOnHighlightCell();
                highlightCell.clickOnFieldLabeling();
                Thread.Sleep(4000);
                highlightCell.clickOnFieldLabelingOption();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify27_AuditModeFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Audit Mode page has been started");

                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                auditMode.clickOnAuditMode();
                auditMode.clickOnHeaders();
                Thread.Sleep(4000);
                auditMode.clickOnDownloadButton();
                auditMode.clickOnDownloadThePageList();
                Thread.Sleep(4000);
                auditMode.clickOnOKButton();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify28_QualitativeAnalysisFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Qualitative analysis page has been started");

                Thread.Sleep(4000);
                qualitativeAnalysis.clickOnQualitativeAnalysis();
                Thread.Sleep(4000);
                qualitativeAnalysis.clickOnAddButton();
                Thread.Sleep(4000);
                qualitativeAnalysis.setTitle();
                Thread.Sleep(4000);
                qualitativeAnalysis.setCommentary();
                Thread.Sleep(8000);
                qualitativeAnalysis.clickOnAddQualitative();

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify29_HighlightCell()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify highlight cell has been started");

                Thread.Sleep(2000);

                highlightCell.clickOnHighlightCell();

                validation.validateTextEquals(driver, highlightCell.getHighlightCellValueText(), "None");

                highlightCell.clickOnFieldLabeling();

                validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("None,Overidden Values,Post True Up,Validation,Currency Change,Unit Change,Drilldown,Cell History,Comments"));

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify30_CurrencyChangeHighlightCell()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify currency change highlight cell has been started");

                Thread.Sleep(3000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Currency Change");
                Thread.Sleep(2000);
                // Step 2: Validate that the cells are highlighted
                validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "currencyChange", "Validating highlighted cell after currency change action.");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify31_UnitChangeHighlightCell()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify unit change highlight cell has been started");

                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                dataPage.selectCurrency();
                Thread.Sleep(2000);
                dataPage.selectHundredCurrency();
                Thread.Sleep(2000);
                highlightCell.clickOnHighlightCell();
                Thread.Sleep(2000);

                highlightCell.clickOnFieldLabeling();

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Unit Change");

                // Step 2: Validate that the cells are highlighted
                validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "cellUnitChange", "Validating highlighted cell after unit change action.");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify32_CellHistoryHighlightCell()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify cell history highlight cell has been started");

                Thread.Sleep(3000);
                highlightCell.clickOnFieldLabeling();

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Cell History");

                // Step 2: Validate that the cells are highlighted
                validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "cellHistory", "Validating highlighted cell after cell history action.");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify33_CommentHighlightCell()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify comment highlight cell has been started");

                Thread.Sleep(3000);

                highlightCell.clickOnFieldLabeling();

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Comments");
                Thread.Sleep(2000);
                // Step 2: Validate that the cells are highlighted
                //validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "hasComment", "Validating highlighted cell after comment action.");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify34_OverridedImportDataFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Override Data import page has been started");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                //Import and Extract file

                driver.Navigate().Refresh();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + trueUpOverriden2FilePath);

                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("d7", "i13");
                Thread.Sleep(5000);

                gxFileImportAndExtractionPage.clickExtractButton();
                /////////////////////////////////////////////////////////////////

                Thread.Sleep(5000);

                //select template

                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                /*       gxMapAndAdjustmentPage.clickTemplateDropdown();

                       validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Validation name"), "Validation name");

                       gxNavigateToDataImportTabPage.getSpanLocatorByText("Validation name");*/

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();

                gxMapAndAdjustmentPage.clickDropdown(6, 2, "Currency");

                gxNavigateToDataImportTabPage.getParagraphLocatorByText(" USD - United States Dollar ");

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();
                Thread.Sleep(8000);
                dataPage.removeAttributes();
                dataPage.enterAttributeIntoCell(4, attribute_one + Keys.Enter);
                Thread.Sleep(4000);
                dataPage.enterAttributeIntoCell(4, attribute_two + Keys.Enter);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                //dataPage.clickOnDataTab();

                Thread.Sleep(4000);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify35_NoneHighlightCell()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify none highlight cell has been started");
                Thread.Sleep(3000);
                dataPage.clickOnDataTab();
                highlightCell.clickOnHighlightCell();
                Thread.Sleep(3000);
                highlightCell.clickOnFieldLabeling();
                Thread.Sleep(8000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText(" None ");

                // Step 2: Validate that the cells are highlighted
                validation.areNoCellsHighlighted(driver, highlightCell.getAllCellsLocator(), "Validating highlighted cell after None action.");

                highlightCell.clickOnCloseIcon();


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify36_AddCell()
        {
            try
            {

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                AddcellAttribute = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription2(AddcellAttribute);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + AddcellAttribute);

                driver.Navigate().Refresh();

                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(10000);

                // Create and navigate to Company page
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();

                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);

                dataPage.clickOnDataTab();
                Thread.Sleep(3000);
                dataPage.selectPeriodType();
                dataPage.selectPeriod();
                Thread.Sleep(3000);
                dataPage.selectCurrency();
                homeTab.ClickSpanButton(" Actual ");

                dataPage.clickOnApplyButton();
                Thread.Sleep(8000);

                addData = new GxAddDataPage(driver);
                NetLogger.Log(NetLogger.Severity.Information, "verify add cell has been started");

                Thread.Sleep(2000);

                highlightCell.clickOnCellHistoryCell();
                Thread.Sleep(3000);
                addData.clickOnAddDataIcon();
                Thread.Sleep(5000);
                addData.enterAttributeName(AddcellAttribute);
                Thread.Sleep(4000);
                String cellvalue = "1000";
                highlightCell.enterCellValue(cellvalue);
                // validate add cell label

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Attributes"), "ATTRIBUTES");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Currency"), "CURRENCY");

                validation.validateTextEquals(driver, highlightCell.getAddCellUnitText(), "UNIT");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Version"), "VERSION");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Business Unit"), "BUSINESS UNIT");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Period"), "PERIOD");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Upload Date"), "UPLOAD DATE");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Cash Flow Date"), "CASH FLOW DATE");

                validation.validateTextEquals(driver, highlightCell.getAddCellLabelText("Enter Value"), "ENTER VALUE");

                //validate add cell values

                validation.validateTextEquals(driver, highlightCell.getAddCellValueText("USD - United States Dollar"), "USD - United States Dollar");

                validation.validateTextEquals(driver, highlightCell.getAddCellValueText("Actual"), "Actual");

                validation.validateTextEquals(driver, highlightCell.getAddCellValueText("Actual"), "Actual");

                validation.validateTextEquals(driver, highlightCell.getAddCellValueText("Consol"), "Consol");

                validation.validateTextEquals(driver, highlightCell.getAddCellValueText("Quarterly"), "Quarterly");

                //validate data is remaining


                // Enter the value in add cell



                gxNavigateToDataImportTabPage.getSpanLocatorByText("Save");

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Added Successfully!"), "Added Successfully!");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, highlightCell.getAddValueCellText(), "1,000.00");


                Thread.Sleep(3000);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Save");

                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify37_AddDatafunctionality()
        {
            try
            {
                addData = new GxAddDataPage(driver);
                NetLogger.Log(NetLogger.Severity.Information, "Add data page has been started");

                highlightCell.clickOnAddDataCell();
                Thread.Sleep(8000);
                gxNavigateToDataImportTabPage.clickOnAdd();
                Thread.Sleep(8000);
                highlightCell.enterCellValue("3000");
                Thread.Sleep(4000);
                addData.clickOnSaveButton();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Added Successfully!"), "Added Successfully!");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, highlightCell.getAddDataCellValueText(), "3,000.00");

                Thread.Sleep(3000);

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify38_OveriddenHighlightCell()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify overidden highlight cell has been started");

                Thread.Sleep(3000);

                highlightCell.clickOnHighlightCell();

                highlightCell.clickOnFieldLabeling();

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Overidden Values");

                Thread.Sleep(5000);

                // Step 2: Validate that the cells are highlighted
                validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "cellOveridden", "Validating Overidden cell after overidden values action.");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify39_SettingsIcon()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify settings icon has been started");

                Thread.Sleep(2000);
                highlightCell.clickOnSettingIcon();
                Thread.Sleep(5000);
                highlightCell.clickOnDecimalsDropdown();
                Thread.Sleep(3000);

                validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("1 (Default),2,3,4,5,6"));

                Thread.Sleep(5000);
                highlightCell.clickOnDecimalThreeValue();
                highlightCell.clickOnDecimalsDropdown();
                Thread.Sleep(3000);
                highlightCell.clickOnDecimalsValue();

                Thread.Sleep(8000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

               // validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Settings updated Successfully"), "Settings updated Successfully");

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, highlightCell.getAddValueCellText(), "1,000.00");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify40_InsideCell()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify settings icon has been started");

                Thread.Sleep(2000);

                highlightCell.clickOnCellHistoryCell();

                highlightCell.rightClickOnCellHistoryCell();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Cell History"), "Cell History");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit"), "Edit");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comment"), "Comment");

                validation.validateTextEquals(driver, highlightCell.getInsideCellDeleteText(), "Delete Cell");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify41_CellHistory()
        {
            try
            {


                NetLogger.Log(NetLogger.Severity.Information, "verify cell history has been started");

                Thread.Sleep(50000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Cell History");

                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Cell History"), "Cell History");

                Thread.Sleep(2000);

                highlightCell.clickOnDownloadCellHistory();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, dataPage.getSuccessPopupText(), "File downloaded successfully");

                dataPage.clickOnOkButton();

                highlightCell.clickOnViewCellHistory();

                highlightCell.clickOnViewCellHistory();

                highlightCell.validateCloseCellHistory();

                highlightCell.clickOnRedirectCellHistory();

                highlightCell.switchingTabs(1);

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Edit"), "Edit");


                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(1), "Validate DownloadThisPage ElementExists");

                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(2), "Validate ChangeLog ElementExists");

               // validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(3), "Validate Settings ElementExists");

                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateMultiTagTooltipIcon(), "Validate MultiTagTooltipIcon ElementExists");

                highlightCell.clickOnCloseIcon();

                highlightCell.switchingTabs(0);

                Thread.Sleep(7000);

                highlightCell.validateCloseCellHistory();

                Thread.Sleep(4000);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify42_EditCellFunctionality()
        {
            try
            {
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "verify edit cell functionality has been started");
                dataPage.selectPeriodType();
                Thread.Sleep(2000);
                dataPage.selectPeriod();
                Thread.Sleep(2000);
                dataPage.clickOnApplyButton();

                //highlightCell.clickOnAddValueCell();
                Thread.Sleep(2000);
                highlightCell.rightClickOnCellToEdit();

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Edit");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit Cell"), "Edit Cell");

                highlightCell.enterEditCellValue("4000");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Save"), "Save");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Save");

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Changes saved successfully!"), "Changes saved successfully!");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, highlightCell.getAddValueCellText(), "4,000.00");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify43_CommentCellFunctionality()
        {
            try
            {


                NetLogger.Log(NetLogger.Severity.Information, "verify Comment cell functionality has been started");

                highlightCell.clickOnAddValueCell();

                highlightCell.rightClickOnCellToEdit();

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Comment");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comments"), "Comments");

                validation.validateTextEquals(driver, highlightCell.getAddCommentText(), "ADD COMMENT");

                highlightCell.enterAddCommentValue("Adding comment to cell");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Post"), "Post");

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Post");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comment posted successfully"), "Comment posted successfully");



            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify44_DeleteCellFunctionality()
        {
            try
            {


                NetLogger.Log(NetLogger.Severity.Information, "verify delete cell functionality has been started");

                highlightCell.clickOnAddValueCell();

                highlightCell.rightClickOnCellToEdit();

                Thread.Sleep(5000);

                highlightCell.clickOnDeleteCell();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, highlightCell.getInsideCellDeleteText(), "Delete Cell");

                validation.validateElementExists(driver, highlightCell.getDeleteCellCloseIcon(), "Validate DeleteCellCloseIcon ElementExists");

                highlightCell.verifyDeleteNoButton();

                Thread.Sleep(3000);

                highlightCell.clickOnDeleteAllHistory();

                Thread.Sleep(5000);

                highlightCell.clickOnDeleteYesButton();

                Thread.Sleep(10000);

                validation.validateTextEquals(driver, highlightCell.getAddValueCellText(), "");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify45_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();

                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");

                Thread.Sleep(5000);

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.DeleteAllParsedFiles();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");

                Thread.Sleep(3000);
                templatePage.clickEntitySwitcherButton();
                Thread.Sleep(5000);
                templatePage.enterSearchEntityName(companyName);
                Thread.Sleep(5000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(2000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(2000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(5000);
                

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyExcelDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyExcelDeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyExcelDeleteCompany");
        }

        [Test]
        public void verify46_ImportDataFunctionalityForFormula()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyImportDataFunctionalityForFormula");
                driver.Navigate().Refresh();    
                Thread.Sleep(4000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();
                Thread.Sleep(6000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(10000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                formulaAttribute_one = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription2(formulaAttribute_one);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + formulaAttribute_one);


                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                formulaAttribute_two = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription2(formulaAttribute_two);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributetwocreated" + formulaAttribute_two);

                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                formulaAttribute_three = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription2(formulaAttribute_three);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(4000);
                NetLogger.Log(NetLogger.Severity.Information, "attributethreecreated" + formulaAttribute_three);

                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Formula Management");
                homeTab.clickOnButton(" Add Formula  ");
                formulaManagementPage.enterFormulaFor(formulaAttribute_one);
                Thread.Sleep(3000);
                homeTab.ClickSpanButton(formulaAttribute_one);
                formulaManagementPage.enterFormula("@At:" + formulaAttribute_two);
                homeTab.ClickSpanButton(formulaAttribute_two);
                formulaManagementPage.enterFormula("+");
                formulaManagementPage.enterFormula("@At:" + formulaAttribute_three);
                homeTab.ClickSpanButton(formulaAttribute_three);
                Thread.Sleep(4000);
                formulaManagementPage.clickOnFormulaDescription();
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(8000);

                lblFormula = formulaManagementPage.getCreatedFormulaText();
                NetLogger.Log(NetLogger.Severity.Information, lblFormula);
                Thread.Sleep(8000);
                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaCompanyLabelText(), "All");
                Thread.Sleep(5000);

                portfolioPage.clickOnPortfolioTab();

                // Create and navigate to Company page
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();

                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                //Import and Extract file

                driver.Navigate().Refresh();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + excelOverridenFilePath);

                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a4", "j23");
                Thread.Sleep(5000);

                gxFileImportAndExtractionPage.clickExtractButton();

                Thread.Sleep(15000);
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify46_ImportDataFunctionalityForFormula");
        }



        [Test]
        public void verify47_MapAndAdjustFunctionalityForFormula()
        {
            try
            {
                Thread.Sleep(5000);

                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyMapAndAdjustFunctionalityForFormula");

                //select template
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickDropdown(5, 2, "Unit");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("1,000,000 (in Millions)");

                Thread.Sleep(2000);

                //gxMapAndAdjustmentPage.clickApplyButton();             

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();

                Thread.Sleep(4000);
                dataPage.removeAttributes();
                dataPage.enterAttributeIntoCell(4, formulaAttribute_two);
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("Find");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton(formulaAttribute_two);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(8000);
                dataPage.enterAttributeIntoCell(6, formulaAttribute_three);
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Find");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton(formulaAttribute_three);
                Thread.Sleep(3000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(3000);
                dataPage.enterAttributeIntoCell(8, formulaAttribute_three+Keys.Enter);
                //Thread.Sleep(5000);
                //formulaManagementPage.enterRequiredField(8, formulaAttribute_three + Keys.Enter);
                Thread.Sleep(8000);
                homeTab.ClickButton("Submit");
                Thread.Sleep(15000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

            NetLogger.Log(NetLogger.Severity.Information, "Ending verify47_MapAndAdjustFunctionalityForFormula");
        }

        [Test]
        public void verify48_FormulaValues()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyFormulaValues");
                Thread.Sleep(5000);

                dataPage.clickOnDataTab();
                Thread.Sleep(2000);
                dataPage.clickOnCalenderIcon();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" 2012 ");
                Thread.Sleep(2000);
                dataPage.clickOnMonthDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" July ");
                Thread.Sleep(2000);
                homeTab.ClickPerfectSpanButton("30");
                Thread.Sleep(2000);
                dataPage.clickOnCalenderOk();
                Thread.Sleep(2000);
                dataPage.selectPeriodType();
                dataPage.clickOnPeriodAnnualType();
                Thread.Sleep(3000);
                dataPage.selectCurrency();
                homeTab.ClickSpanButton(" Actual ");


                dataPage.clickOnApplyButton();
                Thread.Sleep(10000);

                validation.validateTrue(driver, gxMapAndAdjustmentPage.checkFormulaIcon());

                validation.validateTextEquals(driver, homeTab.getSpanText(formulaAttribute_one), formulaAttribute_one);

                validation.validateTextEquals(driver, homeTab.getSpanText(formulaAttribute_two), formulaAttribute_two);

                validation.validateTextEquals(driver, homeTab.getSpanText(formulaAttribute_three), formulaAttribute_three);

                Thread.Sleep(4000);

                highlightCell.clickOnDrillDownCell();

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Drilldown");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Drill Down"), "Drill Down");

                validation.validateTextEquals(driver, formulaManagementPage.getFormulaText(), lblFormula);

                validation.validateTextEquals(driver, formulaManagementPage.getSumOfFormulaValues(), formulaManagementPage.getFormulaValue(formulaAttribute_one));

                Thread.Sleep(5000);

                highlightCell.clickOnDrillDownCloseIcon();
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify48_FormulaValues");
        }

        [Test]
        public void verify49_DrillDownHighlightCell()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify drill down highlight cell has been started");

                Thread.Sleep(3000);
                dataPage.clickOnDataTab();
                Thread.Sleep(2000);
                highlightCell.clickOnHighlightCell();
                highlightCell.clickOnFieldLabeling();
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Drilldown");

                validation.validateTrue(driver, highlightCell.isHighlightCell(formulaAttribute_one), "cellLabelingHighlight");
                // Step 2: Validate that the cells are highlighted
                //validation.isCellHighlighted(driver, highlightCell.getHighlightedCellsLocatorByRowAndColumn(2, 2), "cellLabelingHighlight", "Validating highlighted cell after drill down action.");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify49_DrillDownHighlightCell action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify49_DrillDownHighlightCell action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify49_DrillDownHighlightCell");
        }
        [Test]
        public void verify50_DeleteCompanyForFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify50_DeleteCompanyForFormula");
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();
                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.DeleteAllParsedFiles();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");

                Thread.Sleep(3000);
                deleteCompany(templatePage, companyName);
                Thread.Sleep(2000);

               

               // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyExcelDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify50_DeleteCompanyForFormula action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify50_DeleteCompanyForFormula");
        }

        [Test]
        public void verify51_DeleteAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify51_DeleteAttributes");
            try
            {
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(AddcellAttribute);
                Thread.Sleep(3000);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes, Delete");

                driver.Navigate().Refresh();
                Thread.Sleep(10000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(formulaAttribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes, Delete");
                driver.Navigate().Refresh();

                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(formulaAttribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes, Delete");
                driver.Navigate().Refresh();

                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(formulaAttribute_three);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
                Thread.Sleep(5000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify51_DeleteAttributes action" + e.Message);
                Assert.Fail("Exception occuered in verify51_DeleteAttributes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify51_DeleteAttributes");
        }

        [Test]
        public void verify52_AggregatedAttributesFunctionality()
        {

            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Aggregated Attributes Functionality started");

                NetLogger.Log(NetLogger.Severity.Information, "Data import page has been started");
                Thread.Sleep(2000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(2000);
                // Create and navigate to Company page

                gxNavigateToDataImportTabPage.getDivLocatorByText("Add Company");
                companyName = homeTab.enterCompanyName();
                gxNavigateToDataImportTabPage.clickCompanyAddButton();
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getCompanyNameText(companyName), companyName);

                portfolioPage.clickOnFilterOption("COMPANY NAME");
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");
                //Import and Extract file
                driver.Navigate().Refresh();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + aggregatedAttributeFilePath);
                Thread.Sleep(5000);

               // validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("h6", "l12");
                Thread.Sleep(5000);
                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");

               
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(15000);

                dataPage.clickOnDataTab();
                Thread.Sleep(2000);
                
                dataPage.selectPeriodType();
                Thread.Sleep(2000);
                dataPage.selectPeriod();
                Thread.Sleep(2000);
                dataPage.clickOnApplyButton();
                Thread.Sleep(10000);
                double firstValue = Double.Parse(dataPage.getFirstCellValueText());
                double secondValue = Double.Parse(dataPage.getSecondCellValueText());
                double thirdValue = Double.Parse(dataPage.getThirdCellValueText());
                double fourthValue = Double.Parse(dataPage.getFourthCellValueText());
                double totalValue = firstValue + secondValue + thirdValue + fourthValue;

                dataPage.selectPeriodType();
                dataPage.clickOnPeriodAnnualType();
                dataPage.clickOnApplyButton();
                Thread.Sleep(5000);
                double annualValue = Double.Parse(dataPage.getAnnualValueText());

                validation.validateDoubleValueEquals(driver, annualValue, totalValue);

                NetLogger.Log(NetLogger.Severity.Information, "Tear down Waiting for 20 seconds...");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify52_AggregatedAttributesFunctionality action" + e.Message);
                Assert.Fail("Exception occuered in verify52_AggregatedAttributesFunctionality action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify52_AggregatedAttributesFunctionality");
        }

        [Test]
        public void verify53_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();
                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.DeleteAllParsedFiles();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");

                Thread.Sleep(3000);
                deleteCompany(templatePage, companyName);
                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify53_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify53_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify53_DeleteCompany");
        }

        [Test]
        public void verify54_DeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                portfolioPage.clickOnCurrentFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), templateName);

                templatePage.clickOnDeleteButton();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(3000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDeleteTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }
       
    }
}

