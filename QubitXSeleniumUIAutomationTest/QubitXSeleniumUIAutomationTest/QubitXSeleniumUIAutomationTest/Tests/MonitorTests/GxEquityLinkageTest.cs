using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using QubitXSeleniumUIAutomationTest.PageObjects.GxPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using QubitXSeleniumUIAutomationTest.Settings;
using System.Diagnostics;
using MongoDB.Driver;
using AventStack.ExtentReports;
using System.Security.Cryptography;
using OpenQA.Selenium.DevTools.V125.DOM;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxEquityLinkageTest : BaseClass
    {
        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\GxTests\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;
        private static string userName;
        private static string password;
        private static string trueUpFilePath;
        private static string annualReportHistoric;
        private static string annualReportProjected;
        private static string quarterlyReportQ1;
        private static string quarterlyReportQ2;
        private static string quarterlyReportQ3;
        private static string quarterlyReportQ4;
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
        GxTemplatePage templatePage;
        string companyName;

        private static string excelOverridenFilePath;

        String extractedAttribute1;

        String extractedAttribute2;

        private static GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;

        private static GxFileImportAndExtractionPage gxFileImportAndExtractionPage;

        private static GxMapAndAdjustmentPage gxMapAndAdjustmentPage;

        private static GxHomeTabPage homeTab;

        private static GxEquityLinkagePage equityLinkagePage;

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
            annualReportHistoric = config.annualReportHistoric;
            annualReportProjected = config.annualReportProjected;
            quarterlyReportQ1 = config.quarterlyReportQ1;
            quarterlyReportQ2 = config.quarterlyReportQ2;
            quarterlyReportQ3 = config.quarterlyReportQ3;
            quarterlyReportQ4 = config.quarterlyReportQ4;


            portfolioPage = new GxPortfolioPage(driver);
            templatePage = new GxTemplatePage(driver);

            gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);

            gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);

            gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);

            dataPage = new GxDataPage(driver);

            homeTab = new GxHomeTabPage(driver);

            highlightCell = new GxHighlightCellPage(driver);

            trueUpPage = new GxTrueUpPage(driver);

            versionComparision = new GxVersionComparisionPage(driver);

            showAndHideTabPage = new GxShowAndHideTabPage(driver);

            qualitativeAnalysis = new GxQualitativeAnalysis(driver);

            auditMode = new GxAuditModePage(driver);
            equityLinkagePage = new GxEquityLinkagePage(driver);


            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(GetType().Name, DataFile);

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
        public void verify01_CompanyPanelElements()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "create company Funtionality is started");
                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.clickGxMonitoringTab();
                Thread.Sleep(3000);
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(2000);

                // Create and navigate to Company page

                gxNavigateToDataImportTabPage.getDivLocatorByText("Add Company");

                companyName = homeTab.enterCompanyName();

                gxNavigateToDataImportTabPage.clickCompanyAddButton();
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getCompanyNameText(companyName), companyName);

                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(2000);
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(2000);
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

                validation.validateTextEquals(driver, homeTab.getSpanText("Profile"), "Profile");

                validation.validateTextEquals(driver, homeTab.getSpanText("Contacts"), "Contacts");

                validation.validateTextEquals(driver, homeTab.getSpanText("Template"), "Template");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                validation.validateTextEquals(driver, homeTab.getSpanText("Data Import"), "Data Import");

                //Import and Extract file

                driver.Navigate().Refresh();

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + annualReportHistoric);

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a1", "f20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);

                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                gxMapAndAdjustmentPage.clickTemplateDropdown();

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Validation name"), "Validation name");

                // gxNavigateToDataImportTabPage.getSpanLocatorByText("Validation name");

                Thread.Sleep(5000);

                // gxMapAndAdjustmentPage.clickTemplateDropdown();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");

                Thread.Sleep(5000);
                //gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);

                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");

                Thread.Sleep(10000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                validation.validateTextEquals(driver, homeTab.getSpanText("Data Import"), "Data Import");

                //Import and Extract file
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + annualReportProjected);
                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a1", "f20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);
                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(12000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                //Import and Extract file
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + quarterlyReportQ1);
                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a1", "f20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);
                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");
/*
                //Import and Extract file
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + quarterlyReportQ2);
                Thread.Sleep(5000);
                homeTab.ClickButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("b1", "e20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);
                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                //Import and Extract file
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + quarterlyReportQ3);
                Thread.Sleep(5000);
                homeTab.ClickButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a1", "d20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);
                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

                //Import and Extract file
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + quarterlyReportQ4);
                Thread.Sleep(5000);
                homeTab.ClickButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a1", "d20");

                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Eq Linkage"), "Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Eq Linkage");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);
                //submit file
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");*/

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify02_DataImportTab()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Data import page has been started");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" File Name ").ToLower(), (("File Name").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Source ").ToLower(), (("Source").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Condition Used ").ToLower(), (("Condition Used").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Created By ").ToLower(), (("Created By").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Time Stamp ").ToLower(), (("Time Stamp").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Current Step ").ToLower(), (("Current Step").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Approval Status ").ToLower(), (("Approval Status").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" actions ").ToLower(), (("actions").ToLower()));

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify03_PdfFileImport()
        {
            try
            {
                dataPage.clickOnDataTab();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, dataPage.getFinancialsText(), "Financials");

                validation.validateTextEquals(driver, dataPage.getQualiitativeAnalysisText(), "Qualitative Analysis");

                validation.validateTextEquals(driver, dataPage.getCaptableText(), "Captable");

                validation.validateTextEquals(driver, dataPage.getTransactionsText(), "Transactions");

                validation.validateTextEquals(driver, dataPage.getSecuritiesText(), "Securities");

                validation.validateTrue(driver, gxNavigateToDataImportTabPage.getButtonText("Apply ").Contains("Apply"));

                validation.validateTrue(driver, equityLinkagePage.isDownloadIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isZoomIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isEyeIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isHighlightIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isPlusIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isSettingsIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isTrueUpIconDisplayed());

                validation.validateTrue(driver, equityLinkagePage.isVersionsComaparisionIconDisplayed());

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Start Date ").ToLower(), (("Start Date").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" End Date ").ToLower(), (("End Date").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Business Unit ").ToLower(), (("Business Unit").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Version ").ToLower(), (("Version").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Period Type ").ToLower(), (("Period Type").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Upload Date ").ToLower(), (("Upload Date").ToLower()));

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify04_DataTabIncomeStatement()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying the Business Units dropdown field started");

                dataPage.selectBusinessUnit();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, dataPage.getBusinessUnitText(), "Consol");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Consol ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, dataPage.getBusinessUnitText(), "Consol");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify05_DataTabVersion()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Version dropdown field started");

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

                validation.validateTextEquals(driver, homeTab.getSpanText("Actual"), "Actual");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify06_DataTabPeriodTypeDropdownField()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Period type dropdown field started");

                dataPage.selectPeriodType();
                Thread.Sleep(4000);

                //validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("Daily,Weekly,Fortnightly,Monthly,Quarterly,Semi Annual,Annual,YTD,MTD,NTM,NTM + 1"));

                Thread.Sleep(4000);
                dataPage.clickOnPeriodAnnualType();

                validation.validateTextEquals(driver, homeTab.getSpanText("Annual"), "Annual");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify07_DataTabUnitDropdownField()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Unit dropdown field started");

                dataPage.selectPeriodType();
                Thread.Sleep(4000);

                //validation.validateListEquals(driver, dataPage.getViewElements(), getPropertyList("Daily,Weekly,Fortnightly,Monthly,Quarterly,Semi Annual,Annual,YTD,MTD,LTM,NTM,NTM + 1"));

                Thread.Sleep(4000);
                dataPage.clickOnPeriodAnnualType();

                validation.validateTextEquals(driver, homeTab.getSpanText("Annual"), "Annual");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify08_DataTabApplyFilterButton()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying  Apply Filter Button started");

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
        public void verify09_OverviewGeneralDetails()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying overview general details page started");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Overview");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnAddDataButton();
                Thread.Sleep(2000);
                string companyCode = "Amazon" + DateTime.Now.Millisecond;
                equityLinkagePage.enterCompanyCode(companyCode);
                Thread.Sleep(2000);
                equityLinkagePage.enterShortDecripition("Amazon.com, Inc., doing business as Amazon, is an American multinational technology company, engaged in e-commerce, cloud computing, online advertising, digital streaming, and artificial intelligence.");
                Thread.Sleep(2000);
                equityLinkagePage.enterDecripition("Amazon.com, Inc., doing business as Amazon, is an American multinational technology company, engaged in e-commerce, cloud computing, online advertising, digital streaming, and artificial intelligence.Amazon.com, Inc., doing business as Amazon, is an American multinational technology company, engaged in e-commerce, cloud computing, online advertising, digital streaming, and artificial intelligence.Amazon.com, Inc., doing business as Amazon, is an American multinational technology company, engaged in e-commerce, cloud computing, online advertising, digital streaming, and artificial intelligence.");
                Thread.Sleep(2000);
                equityLinkagePage.enterWebsite("www.amazon.com");
                Thread.Sleep(2000);
               /* equityLinkagePage.clickOnCalenderIcon();
                Thread.Sleep(4000);
                homeTab.ClickSpanButton(" 2019 ");
                //equityLinkagePage.clickOnMonthDropdown();
                Thread.Sleep(4000);
                //equityLinkagePage.selectInvestmentMonth();
                // homeTab.ClickSpanButton(" December ");
                homeTab.ClickSpanButton("17");
                Thread.Sleep(3000);
                //homeTab.ClickButton("OK");
                equityLinkagePage.clickOnOkButton();*/
                Thread.Sleep(2000);
                equityLinkagePage.enterIndustry("aer");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Aerospace & Defense, Aerospace & Defense, Capital Goods, Industrials");
                Thread.Sleep(2000);
                equityLinkagePage.enterGeography("United States");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("United States");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnFiscalYearEndDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" December ");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnCurrencyDropdown();
                Thread.Sleep(4000);
                homeTab.ClickSpanButton(" United States Dollar (USD) ");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnUnitsDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" 1,000,000 (in Millions) ");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Save ");
                //homeTab.ClickSpanButton(" Save ");

                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Saved Successfully"), "Saved Successfully");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]//test case 16,17 and 18 covered
        public void verify10_PortfolioSummary()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Portfolio Summary page started");

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Equity"), "Qx");

                homeTab.clickOnButton("Equity");
                Thread.Sleep(5000);
                equityLinkagePage.clickOnFundName();

                validation.validateTextEquals(driver, homeTab.getSpanText("Equity Portfolio"), "Equity Portfolio");

                equityLinkagePage.clickOnFiltersIcon();
                equityLinkagePage.enterSearchName(companyName);
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getSpanText(companyName), companyName);
                Thread.Sleep(4000);

                //homeTab.ClickButton("OK");
                equityLinkagePage.clickOnPortfolioOkButton();
                homeTab.ClickSpanButton(companyName);

                validation.validateTextEquals(driver, homeTab.getSpanText(" Investment Summary "), "Investment Summary");

                validation.validateTextEquals(driver, homeTab.getSpanText(companyName), companyName);

                validation.validateTrue(driver, equityLinkagePage.isEllipsisIconDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify11_InvestmentSummaryEllipsisIcon()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Investment Summary page started");
                Thread.Sleep(15000);
                equityLinkagePage.clickOnEllipsisIcon();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Show valuation dates "), "Show valuation dates");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Add valuation dates (Custom) "), "Add valuation dates (Custom)");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Add Build-Ups "), "Add Build-Ups");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Roll Over "), "Roll Over");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify12_InvestmentSummaryShowValuationsDates()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Investment Summary page Show valuations dates started");

                homeTab.ClickButton(" Show valuation dates ");

                validation.validateTrue(driver, equityLinkagePage.isEditIconDisplayed());

                equityLinkagePage.clickOnEditIcon();

                validation.validateTextEquals(driver, homeTab.getSpanText(" Fetch from Gx "), "Fetch from Gx");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Map Preview "), "Map Preview");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify13_FetchFromGxButtonInGeneralDetailsPage()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Fetch from Gx button in General details Page started");

                validation.validateFalse(driver, equityLinkagePage.isNextButtonEnabled());

                Thread.Sleep(5000);
                equityLinkagePage.clickOnFetchFromGxButton();
                Thread.Sleep(5000);

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getSpanText("USD - United States Dollar"), "USD - United States Dollar");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getSpanText(" Fetch from Gx "), "Fetch from Gx");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Map Preview "), "Map Preview");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                //validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify14_FetchFromGxButtonInGeneralDetailsPageHistoricalFinancials()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Fetch from Gx button in General details Page Historical Financials started");
                equityLinkagePage.clickOnNextButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials"), "Historical Financials");

                equityLinkagePage.clickOnFetchFromGxButton();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText(" Fetch from Gx "), "Fetch from Gx");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Map Preview "), "Map Preview");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify15_FetchFromGxButtonInGeneralDetailsPageProjectedFinancials()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Fetch from Gx button in General details Page Projected  Financials started");
                Thread.Sleep(10000);
                equityLinkagePage.clickOnNextButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials"), "Projected Financials");

                equityLinkagePage.clickOnFetchFromGxButton();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText(" Fetch from Gx "), "Fetch from Gx");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Map Preview "), "Map Preview");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

                equityLinkagePage.clickOnNextButton();

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Surplus Assets"), "Surplus Assets");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify16_NextButtonInSurplusAssetsPage()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Next button in Surplus Assets Page started");
                Thread.Sleep(8000);
                equityLinkagePage.clickOnNextButton();
                Thread.Sleep(6000);

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Valuation Methods"), "Valuation Methods");

                validation.validateFalse(driver, equityLinkagePage.isValuationNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify17_ValuationMethodsSelections()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Valuation Methods Selections started");
                Thread.Sleep(6000);
                validation.validateFalse(driver, equityLinkagePage.isValuationNextButtonDisabled());
                Thread.Sleep(5000);
                homeTab.ClickSpanButton(" Transaction Comps ");
                homeTab.ClickSpanButton(" Trading Comps ");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify18_WithoutSelctingTheValuationMethodsSelections()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying without selcting the Valuation Methods Selections  started");
                Thread.Sleep(6000);
                homeTab.ClickSpanButton(" Transaction Comps ");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton(" Trading Comps ");

                validation.validateFalse(driver, equityLinkagePage.isValuationNextButtonDisabled());

                homeTab.ClickSpanButton(" Transaction Comps ");
                homeTab.ClickSpanButton(" Trading Comps ");

                validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                equityLinkagePage.clickOnNextButton();

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Bid Details"), "Bid Details");

                //validation.validateTrue(driver, equityLinkagePage.isValuationNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify19_NextButtonInBidDetailsPage()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Next button in Bid details Page started");
                Thread.Sleep(6000);
                equityLinkagePage.clickOnNextButton();
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Secondaries"), "Secondaries");

                //validation.validateTrue(driver, equityLinkagePage.isEnabledNextButtonEnabled());

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Preview ").ToLower(), (("Preview").ToLower()));


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify20_PreviewButtonInSecondariesPage()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Preview button in Secondaries Page started");

                // equityLinkagePage.clickOnNextButton();
                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());
                Thread.Sleep(5000);
                homeTab.ClickButton(" Preview ");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Submit ").ToLower(), (("Submit").ToLower()));

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Edit ").ToLower(), (("Edit").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" General Details "), "General Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials "), "Historical Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials "), "Projected Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Surplus Assets "), "Surplus Assets");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Valuation Methods "), "Valuation Methods");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Bid Details "), "Bid Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Secondaries "), "Secondaries");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify21_PreviewButtonInSecondariesPageWithoutAnyData()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Preview button in Secondaries Page without any data started");
                Thread.Sleep(5000);
                homeTab.ClickButton(" Edit ");
                Thread.Sleep(4000);

                validation.validateTrue(driver, equityLinkagePage.isPreviousButtonDisplayed());

                homeTab.ClickButton(" Preview ");
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Submit ").ToLower(), (("Submit").ToLower()));

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Edit ").ToLower(), (("Edit").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" General Details "), "General Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials "), "Historical Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials "), "Projected Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Surplus Assets "), "Surplus Assets");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Valuation Methods "), "Valuation Methods");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Bid Details "), "Bid Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Secondaries "), "Secondaries");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify22_NextButtonInBidDetailsPage()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Next button in Bid details Page started");
                Thread.Sleep(5000);
                homeTab.ClickButton(" Submit ");
                Thread.Sleep(10000);

                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Click the bell icon here to know the form submission status"), "Click the bell icon here to know the form submission status");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Investment Summary "), "Investment Summary");

                Thread.Sleep(7000);
                equityLinkagePage.clickOnEllipsisIcon();
                Thread.Sleep(5000);
                homeTab.ClickButton(" Show valuation dates ");
                Thread.Sleep(5000);
                Thread.Sleep(25000);
                equityLinkagePage.clickOnBellIcon();

                validation.validateTextEquals(driver, homeTab.getSpanText("Form Submission Completed"), "Form Submission Completed");

                Thread.Sleep(20000);
                validation.validateTrue(driver, equityLinkagePage.isNavigationBarDisplayed());
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify23_EllipsisIconInApplicationFormPage()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Ellipsis icon in application form page started");
                Thread.Sleep(5000);
                equityLinkagePage.clickOnEllipsisIcon();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Show valuation dates "), "Show valuation dates");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Add valuation dates (Custom) "), "Add valuation dates (Custom)");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Add Build-Ups "), "Add Build-Ups");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Roll Over "), "Roll Over");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify24_RolloverOption()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Rollover option started");
                Thread.Sleep(10000);
                homeTab.ClickButton(" Roll Over ");

                validation.validateTrue(driver, equityLinkagePage.isAddingValuationDateDisplayed());

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Select Date"), "Select Date");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Version Name"), "Version Name");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Submit "), "Submit");

                equityLinkagePage.enterVersion("First Version");
                equityLinkagePage.clickOnCalender();
                homeTab.clickOnButton("2022");
                homeTab.clickOnButton("DEC");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnDec31Label();
                gxNavigateToDataImportTabPage.getSpanLocatorByText(" Submit ");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Submit ").ToLower(), (("Submit").ToLower()));

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Edit ").ToLower(), (("Edit").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" General Details "), "General Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials "), "Historical Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials "), "Projected Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Surplus Assets "), "Surplus Assets");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Valuation Methods "), "Valuation Methods");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Bid Details "), "Bid Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Secondaries "), "Secondaries");

                homeTab.ClickButton(" Submit ");
                Thread.Sleep(18000);
                // validation.validateTextEquals(driver, equityLinkagePage.getDivText("Click the bell icon here to know the form submission status"), "Click the bell icon here to know the form submission status");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Investment Summary "), "Investment Summary");

                equityLinkagePage.clickOnEllipsisIcon();
                homeTab.ClickButton(" Show valuation dates ");
                Thread.Sleep(5000);
                Thread.Sleep(22000);
                equityLinkagePage.clickOnBellIcon();
                
                validation.validateTextEquals(driver, homeTab.getSpanText("Form Submission Completed"), "Form Submission Completed");
               
                Thread.Sleep(4000);

                validation.validateTrue(driver, equityLinkagePage.isNavigationBarDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        //[Test]
        public void verify25_RolloverInvalidDateFormSubmisson()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Rollover invalid date Form Submisson started");

                equityLinkagePage.clickOnEllipsisIcon();
                homeTab.ClickButton(" Roll Over ");

                validation.validateTrue(driver, equityLinkagePage.isAddingValuationDateDisplayed());
                Thread.Sleep(2000);
                equityLinkagePage.enterRolloverVersion("Second Version");
                Thread.Sleep(3000);
                equityLinkagePage.clickOnCalender();
                Thread.Sleep(3000);
                equityLinkagePage.clickOnLeftIconCalender();
                Thread.Sleep(3000);
                homeTab.clickOnButton("2013");
                Thread.Sleep(5000);
                equityLinkagePage.clickOnDecLabel();
                Thread.Sleep(3000);
                try
                {
                    homeTab.clickOnButton("30");
                }
                catch (Exception ex)
                {
                    homeTab.clickOnButton("31");
                }
                Thread.Sleep(3000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText(" Submit ");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Submit ").ToLower(), (("Submit").ToLower()));

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText(" Edit ").ToLower(), (("Edit").ToLower()));

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" General Details "), "General Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials "), "Historical Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials "), "Projected Financials");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Surplus Assets "), "Surplus Assets");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Valuation Methods "), "Valuation Methods");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Bid Details "), "Bid Details");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Secondaries "), "Secondaries");

                homeTab.ClickButton(" Submit ");
                Thread.Sleep(8000);

                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Click the bell icon here to know the form submission status"), "Click the bell icon here to know the form submission status");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Investment Summary "), "Investment Summary");

                equityLinkagePage.clickOnEllipsisIcon();
                homeTab.ClickButton(" Show valuation dates ");
                Thread.Sleep(5000);
                equityLinkagePage.clickOnBellIcon();
                Thread.Sleep(12000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Form Submission Failed"), "Form Submission Failed");

                validation.validateTrue(driver, equityLinkagePage.isNavigationBarDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify25_ValuationsFormTab()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Valuations form tab started");
                Thread.Sleep(5000);
                equityLinkagePage.clickOnRolloverNavBar();

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Valuation Summary "), "Valuation Summary");

                //validation.validateTextEquals(driver, equityLinkagePage.getAText(" Valuation "), "Valuation");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Data "), "Data");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Form "), "Form");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Benchmarking "), "Benchmarking");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" KPI "), "KPI");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Additional Analysis "), "Additional Analysis");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Cap Table + Waterfall Analysis "), "Cap Table + Waterfall Analysis");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Files "), "Files");

                validation.validateTextEquals(driver, equityLinkagePage.getAText(" Audit Trail "), "Audit Trail");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify26_FormTab()
        {
            try
            {
                Thread.Sleep(10000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Form tab started");
                Thread.Sleep(15000);
                equityLinkagePage.clickOnLockImage();
                equityLinkagePage.clickOnFormTab();

                validation.validateTextEquals(driver, homeTab.getSpanText("General"), "General");

                validation.validateTextEquals(driver, homeTab.getSpanText("Financials"), "Financials");

                // validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Historical Financials download "), "Historical Financials download");

                //  validation.validateTextEquals(driver, equityLinkagePage.getDivText(" Projected Financials "), "Projected Financials");

                validation.validateTextEquals(driver, homeTab.getSpanText("Valuation Methods"), "Valuation Methods");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify27_PortfolioSummaryPageEquity()
        {
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Verifying Portfolio Summary Page Equity started");
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText(" - Automation");
                Thread.Sleep(3000);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Ok");
                Thread.Sleep(3000);
                equityLinkagePage.clickOnMenu();

                validation.validateTextEquals(driver, equityLinkagePage.getPText("Graviton X "), "Graviton X");

                validation.validateTextEquals(driver, equityLinkagePage.getPText("Equity "), "Equity");

                validation.validateTextEquals(driver, equityLinkagePage.getPText("Credit "), "Credit");

                // validation.validateTextEquals(driver, equityLinkagePage.getPText("Org Admin "), "Org Admin");

                equityLinkagePage.clickOnEquityLabel();

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Analysis"), "Analysis");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Currency Dashboard"), "Currency Dashboard");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Global Comps"), "Global Comps");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Investments"), "Investments");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Mandate Level"), "Mandate Level");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Reporting"), "Reporting");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Scheduler"), "Scheduler");

                validation.validateTextEquals(driver, equityLinkagePage.getPText(" Transactions "), "Transactions");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify28_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);
                homeTab.ClickParaButton("Graviton X ");
                Thread.Sleep(10000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                Thread.Sleep(5000);
                dataPage.clickSwitchCompanyDropdown();
                dataPage.clickSearchCompany(companyName);
                Thread.Sleep(3000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(3000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(3000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompany action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteCompany action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }


    }
}

