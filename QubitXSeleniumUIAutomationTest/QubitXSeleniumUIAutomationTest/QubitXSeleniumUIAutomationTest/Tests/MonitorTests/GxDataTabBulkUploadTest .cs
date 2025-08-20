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
    public class GxDataTabBulkUploadTest : BaseClass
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
        public void verify01_BetaBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyBetaBulkupload");
            try
            {
                Thread.Sleep(3000);
                homeTab.clickOnButton("Monitor");
                Thread.Sleep(5000);
                homeTab.enterFundNameInSearchBar("Automation");
                Thread.Sleep(5000);
                homeTab.ClickOnSelectedFund("Automation");
                
                
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();

                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");

                validation.validateTextEquals(driver, homeTab.getDivText(" Supporting Documents").Trim(), "Supporting Documents");

                validation.validateTextEquals(driver, homeTab.getDivText(" Get All Templates ").Trim(), "Get All Templates");

                validation.validateTextEquals(driver, homeTab.getDivText(" Upload ").Trim(), "Upload");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Supporting Documents");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Attributes").Trim(), "Attributes");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Company List ").Trim(), "Company List");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Contact List ").Trim(), "Contact List");

                validation.validateTextEquals(driver, homeTab.getSpanText(" General Details ").Trim(), "General Details");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Global Attributes ").Trim(), "Global Attributes");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Transactions ").Trim(), "Transactions");

                homeTab.clickOnButton(" Get All Templates ");

                validation.validateTrue(driver, ContainsAll(generalDetailsPage.getGetAllTemplateItems(), getPropertyList("Attributes,Contacts,Extended General Details,Financials,General Details,Global Attributes,Profile,Qualitative Analysis,Security Data,Template,Transactions")));

                homeTab.clickOnButton(" Upload ");

                validation.validateListEquals(driver, generalDetailsPage.getUploadsItems(), getPropertyList("Attributes,Contacts,Extended General Details,Financials,General Details,Global Attributes,Profile,Qualitative Analysis,Security Data,Template,Transactions"));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyBetaBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyBetaBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyBetaBulkupload");
        }
       
        [Test]
        public void verify02_DownloadDataBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDownloadTemplateBulkupload");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                homeTab.clickOnButton(" Get All Templates ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnGetAllTemplateItems("Financials");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDownloadTemplateBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyDownloadTemplateBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDownloadTemplateBulkupload");
        }
        [Test]
        public void verify03_DataBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTemplateBulkupload");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                customAttr = generalDetailsPage.enterCustomAttributesInExcelForData(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for data tab.xlsx");
                generalDetailsPage.clickOnUploadsItems("Attributes");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for data tab.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnButton(" Upload ");

                // validation.validateTextEquals(driver, homeTab.getSpanToastMessage("Attributes updated to system successfully"), "Attributes updated to system successfully");
                Thread.Sleep(10000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(3000);
                uploadedData = generalDetailsPage.addCompanyidAttributesInDataExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Data Template.xlsx", companyId, customAttr);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Financials");

                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Data Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnDivButton(" Upload ");
                Thread.Sleep(5000);
                //validation.validateTextEquals(driver, homeTab.getSpanToastMessage("Data updated to system successfully"), "Data updated to system successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTemplateBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyTemplateBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTemplateBulkupload");
        }
        [Test]
        public void verify04_UploadedData()
        {
            Thread.Sleep(5000);
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedData");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(2000);
                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                dataPage.selectPeriodType();
                dataPage.clickOnPeriodAnnualType();
                Thread.Sleep(2000);
                dataPage.selectCurrency();
                dataPage.selectHundredCurrency();
                Thread.Sleep(2000);
                dataPage.clickOnApplyButton();
                Thread.Sleep(2000);

                validation.validateTrue(driver, ContainsAll(customAttr, highlightCell.getMappedAttributesList()));

                validation.validateTrue(driver, ContainsAll(highlightCell.getUploadedDataList(), getPropertyList("Social Causes and Sustainability: Gen Z: Social causes and sustainability are paramount for Gen Z,Influencer Marketing: Gen Z: Influencers play a significant role in Gen Z's purchasing decisions,Sure! Imagine you have a favorite toy that you used to play with a lot when you were younger,Product Features and Innovation: Gen Z: This generation values innovation and uniqueness.,400.0%")));

                dataPage.selectPeriodType();
                dataPage.clickOnPeriodAnnualType();
                Thread.Sleep(2000);
                dataPage.selectVersion();
                dataPage.selectBudgetVersion();
                Thread.Sleep(2000);
                dataPage.selectCurrency();
                dataPage.selectHundredCurrency();
                Thread.Sleep(2000);
                dataPage.clickOnApplyButton();

                validation.validateTrue(driver, ContainsAll(customAttr, highlightCell.getMappedAttributesList()));

                validation.validateTrue(driver, ContainsAll(highlightCell.getUploadedDataList(), getPropertyList("35.0,26.0")));

                highlightCell.clickOnBalanceSheet();
                Thread.Sleep(2000);
                dataPage.selectPeriodType();
                Thread.Sleep(2000);
                dataPage.clickOnPeriodAnnualType();
                Thread.Sleep(2000);
                dataPage.selectVersion();
                Thread.Sleep(2000);
                dataPage.selectVersionOption();
                Thread.Sleep(2000);
                dataPage.selectCurrency();
                dataPage.selectHundredCurrency();
                dataPage.clickOnApplyButton();

                validation.validateTrue(driver, ContainsAll(customAttr, highlightCell.getMappedAttributesList()));

                validation.validateTrue(driver, ContainsAll(highlightCell.getUploadedDataList(), getPropertyList("60.0,95x")));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedData action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedData action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedData");
        }
        [Test]
        public void verify05_UploadedAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedAttribute");
            try
            {
                for (int i = 0; i < customAttr.Count; i++)
                {

                    Thread.Sleep(3000);
                    homeTab.clickOnButton("Gx Settings");
                    homeTab.ClickSpanButton("Attribute Management");
                    Thread.Sleep(10000);
                    portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                    Thread.Sleep(5000);

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter(customAttr[i]);
                    Thread.Sleep(6000);
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(5000);

                    validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), customAttr[i]);

                    formulaManagementPage.clickOnDeleteButton();
                    homeTab.ClickSpanButton("Yes, Delete");

                    //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedAttribute");
        }
        [Test]
        public void verify06_DeleteCompanyForBulkUpload()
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
                dataPage.clickSwitchCompanyDropdown();
                dataPage.clickSearchCompany(companyName);
                Thread.Sleep(3000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(2000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(2000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify_DeleteCompany");
        }
    }
}

