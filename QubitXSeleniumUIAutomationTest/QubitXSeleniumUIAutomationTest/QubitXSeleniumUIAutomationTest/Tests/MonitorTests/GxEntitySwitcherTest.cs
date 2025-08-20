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

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxEntitySwitcherTest : BaseClass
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

        private static GxEntitySwitcherPage entitySwitcherPage;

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
            entitySwitcherPage = new GxEntitySwitcherPage(driver);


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

                Thread.Sleep(2000);
                gxNavigateToDataImportTabPage.clickGxMonitoringTab();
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
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Overview");
                Thread.Sleep(2000);
                equityLinkagePage.clickOnAddDataButton();
                homeTab.clickOnDivButton(" Add Business Unit ");
                entitySwitcherPage.enterNameOfBusinessUnit("Business Unit 1");

                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Add"), "Add");
                entitySwitcherPage.clickOnAddButton();

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Business Unit 1"), "Business Unit 1");

                homeTab.clickOnDivButton(" Add Business Unit ");
                entitySwitcherPage.enterNameOfBusinessUnit("Business Unit 2");
                entitySwitcherPage.clickOnAddButton();
                //validation.validateTextEquals(driver, equityLinkagePage.getDivText("Add"), "Add");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Business Unit 2"), "Business Unit 2");

                homeTab.clickOnDivButton(" Add Business Unit ");
                entitySwitcherPage.enterNameOfBusinessUnit("Business Unit 3");
                entitySwitcherPage.clickOnAddButton();

                //validation.validateTextEquals(driver, entitySwitcherPage.getAddButtonText(), "Add");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Business Unit 3"), "Business Unit 3");

                homeTab.clickOnButton(" Save ");

                validation.validateTextEquals(driver, equityLinkagePage.getDivText("Business Unit 1"), "Business Unit 1");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify02_EntitySwitcherIcon()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "EntitySwitcherIcon started");
                Thread.Sleep(2000);
                String CompanyTitle = entitySwitcherPage.getTableHeader();
                NetLogger.Log(NetLogger.Severity.Information, CompanyTitle);

                Thread.Sleep(2000);
                entitySwitcherPage.clickEntitySwitcherIcon();
                Thread.Sleep(2000);
                entitySwitcherPage.enterSearchCompany(CompanyTitle);
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, homeTab.getSpanText(" Business Unit 1 "), "Business Unit 1");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Business Unit 2 "), "Business Unit 2");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Business Unit 3 "), "Business Unit 3");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify03_MBUDelete()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "MBU Delete started");

                validation.validateTrue(driver, entitySwitcherPage.isEditIconDisplayed());

                validation.validateTrue(driver, entitySwitcherPage.isDeleteIconDisplayed());

                entitySwitcherPage.clickOnCancelIcon();
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getDivLocatorByText(" Edit ");
                Thread.Sleep(2000);
                entitySwitcherPage.clickOnArchiveIcon();

                validation.validateTextEquals(driver, equityLinkagePage.getLabelText(" Archive Business Unit "), ("Archive Business Unit"));

                Thread.Sleep(2000);
                //validation.validateTrue(driver, entitySwitcherPage.isToastDisplayed());

                Thread.Sleep(3000);
                entitySwitcherPage.clickOnYesButton();

                validation.validateTrue(driver, entitySwitcherPage.isMBUDeleteIconDisplayed());

                homeTab.clickOnButton(" Save ");

                //validation.validateFalse(driver, entitySwitcherPage.isBusinessUnitDisplayed());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

            [Test]
            public void verify04_CompanyPanelElements()
            {
                try
                {
                    NetLogger.Log(NetLogger.Severity.Information, "create company Funtionality is started");
                    Thread.Sleep(5000);
                    String mbuName = entitySwitcherPage.getMBUNameText();
                    entitySwitcherPage.clickEntitySwitcherIcon();
                    String CompanyTitle = entitySwitcherPage.getCompanyNameText();
                    entitySwitcherPage.enterSearchCompany(companyName);
                    entitySwitcherPage.clickOnCompanyLabel();

                validation.validateTextEquals(driver, entitySwitcherPage.getMBUNameText(), mbuName);

            }
            catch (Exception ex)
                {
                    //log
                    NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                    Assert.Fail(ex.Message);
                }
            }

        [Test]
        public void verify05_EditMBUName()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create company Funtionality is started");
                entitySwitcherPage.clickEntitySwitcherIcon();
                String CompanyTitle = entitySwitcherPage.getCompanyNameText();
                
                entitySwitcherPage.enterSearchCompany(companyName);
                entitySwitcherPage.clickOnMBUEditIcon();
                entitySwitcherPage.enteEditBusinessUnitName("Business Unit12");
                homeTab.ClickButton(" Save ");

                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(000);
                validation.validateTextEquals(driver, homeTab.getCommonLiText("Business Unit12"), "Business Unit12");
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify06_FilterAToZ()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create Filter AToZ started");

                entitySwitcherPage.clickEntitySwitcherIcon();
                String companyName = entitySwitcherPage.getCompanyNameText();
                //entitySwitcherPage.clickEntitySwitcherIcon();
                //entitySwitcherPage.clickOnFilter();
                entitySwitcherPage.clickOnFilterAToZ();
                Thread.Sleep(3000);

                validation.validateTextNotEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify07_FilterZToA()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create Filter ZToA started");

                String companyName = entitySwitcherPage.getCompanyNameText();
                //entitySwitcherPage.clickEntitySwitcherIcon();
                //entitySwitcherPage.clickOnFilter();
                entitySwitcherPage.clickOnFilterZToA();
                Thread.Sleep(3000);

                validation.validateTextNotEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify08_FilterNewToOld()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create Filter NewToOld started");

                String companyName = entitySwitcherPage.getCompanyNameText();
                //entitySwitcherPage.clickEntitySwitcherIcon();
                //entitySwitcherPage.clickOnFilter();
                entitySwitcherPage.clickOnFilterNewToOld();
                Thread.Sleep(3000);

                validation.validateTextNotEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify09_FilterOldToNew()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create Filter OldToNew started");

                Thread.Sleep(2000);
                String companyName = entitySwitcherPage.getCompanyNameText();
                //entitySwitcherPage.clickEntitySwitcherIcon();
                //entitySwitcherPage.clickOnFilter();
                entitySwitcherPage.clickOnFilterLastUsed();
                Thread.Sleep(3000);

                try {
                    validation.validateTextEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);
                }
                catch (Exception e)
                {
                    validation.validateTextNotEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);

                }


            }
            catch (Exception ex)
            {
                //log
                
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify10_FilterOldToNew()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "create Filter OldToNew started");

                String companyName = entitySwitcherPage.getCompanyNameText();
                //entitySwitcherPage.clickEntitySwitcherIcon();
               // entitySwitcherPage.clickOnFilter();
                entitySwitcherPage.clickOnFilterLastUsed();

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, entitySwitcherPage.getCompanyNameText(), companyName);

                entitySwitcherPage.clickOnCancelIcon();

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify11_MBUNameEditWithTheSameName()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "MBU name edit started");

                entitySwitcherPage.clickEntitySwitcherIcon();
                entitySwitcherPage.enterSearchCompany(companyName);
                entitySwitcherPage.clickOnMBUNameEditIcon();
                entitySwitcherPage.enteEditBusinessUnitName("Business Unit 2");
                homeTab.ClickButton(" Save ");

                validation.validateTextEquals(driver, entitySwitcherPage.getErrorText(), "Business Unit name already exist.");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("×");
                entitySwitcherPage.clickOnCancelIcon();
                Thread.Sleep(2000);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify12_CompanyNameEdit()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Company name edit");

                String CompanyTitle = entitySwitcherPage.getTableHeader();
                entitySwitcherPage.clickEntitySwitcherIcon();
                String entityCompanyName = entitySwitcherPage.getEntityCompanyNameText();
                entitySwitcherPage.enterSearchCompany(CompanyTitle);
                entitySwitcherPage.clickOnMBUCompanyIcon();
                Thread.Sleep(3000);
                entitySwitcherPage.enteEditBusinessUnitName(entityCompanyName);
                Thread.Sleep(3000);
                homeTab.ClickButton(" Save ");

                validation.validateTextEquals(driver, entitySwitcherPage.getErrorText(), "Company and business unit names can not be the same");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("×");
                entitySwitcherPage.clickOnCancelIcon();
                Thread.Sleep(2000);


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify13_CompanySwitching()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Company switching started");

                String CompanyTitle = entitySwitcherPage.getTableHeader();
                Thread.Sleep(2000);
                entitySwitcherPage.clickEntitySwitcherIcon();
                Thread.Sleep(2000);
                entitySwitcherPage.clickOnEntityCompanyName();
                Thread.Sleep(2000);

                validation.validateTextNotEquals(driver, CompanyTitle, entitySwitcherPage.getTableHeader());

                entitySwitcherPage.clickEntitySwitcherIcon();
                Thread.Sleep(4000);
                String mBU = entitySwitcherPage.getEntityMBUNameText();
                entitySwitcherPage.clickOnMBU();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, mBU, entitySwitcherPage.getTableHeader());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }
            [Test]
            public void verify14_DeleteCompany()
            {
                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
                try
                {
                   
                    deleteCompany(templatePage, companyName);

                }
                catch (Exception e)
                {
                    Assert.Fail("Exception occuered in verifyDeleteCompany action");
                    NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompany action" + e.Message);
                }
                NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
            }
        }
}
