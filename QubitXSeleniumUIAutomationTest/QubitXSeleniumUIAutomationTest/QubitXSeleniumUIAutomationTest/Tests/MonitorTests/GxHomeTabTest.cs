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
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;


namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    [TestFixture]
    public class GxHomeTabTest : BaseClass
    {

        Verification validation = new Verification();
        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;

        public static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        public static string DataFile { get => dataFile; set => dataFile = value; }
        public string DataStore { get => dataStore; set => dataStore = value; }
        GxHomeTabPage homeTab;
        String companyName;
        GxPortfolioPage portfolioPage;
        GxTemplatePage templatePage;
        GxFileImportAndExtractionPage gxFileImportAndExtractionPage;
        [OneTimeSetUp]
        public void initApplication()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting initApplication");
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);
                //gotoBaseURL(BasePage.home);
                var loginPage = new LoginPage(driver);
                //driver.Navigate().GoToUrl("https://aiplatform-uat.73strings.com/");
                Thread.Sleep(20000);
                //loginPage.loginWithCredentials("sampath@mailinator.com", "Sam@1411");
                loginPage.loginWithCredentials(config.UserName1, config.Password1);
                Thread.Sleep(5000);
                homeTab = new GxHomeTabPage(driver);
                portfolioPage=new GxPortfolioPage(driver);
                templatePage = new GxTemplatePage(driver);
                gxFileImportAndExtractionPage=new GxFileImportAndExtractionPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_CreateCompanyInShortcut()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateCompanyInShortcut");
            try
            {
                driver.Navigate().Refresh();
                homeTab.clickOnHomeTab();
                Thread.Sleep(2000);

                validation.validateTrue(driver, homeTab.getWelcomeText().Contains("Welcome back"));

                validation.validateTextEquals(driver, homeTab.getJumptoText(), "Jump to");

                validation.validateTextEquals(driver, homeTab.getShortcutsText(), "Shortcuts");

                validation.validateTextEquals(driver, homeTab.getAddCompanyShortcutText(), "Add Company");

                homeTab.clickOnAddCompanyShortcut();
                homeTab.selectFundFromDropdown("Automation");
                companyName = homeTab.enterCompanyName();
                homeTab.clickOnAddButton();

                validation.validateTextEquals(driver, homeTab.getCompanyCreatedSuccessToast(), "Add Company");
               
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateCompanyInShortcut");
        }

        [Test]
        public void verify02_DataImportInShortcut()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDataImportInShortcut");
            try
            {
                driver.Navigate().Refresh();
                homeTab.clickOnHomeTab();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getImportDocumentsText(), "Import Documents");

                homeTab.clickOnImportDocumentShortcut();

                validation.validateTextEquals(driver, homeTab.getSelectEntityText(), "Select Entity");

                homeTab.selectFundFromDropdown("Automation");
                Thread.Sleep(4000);
                homeTab.enterCompanyNameInSearch(companyName);
                Thread.Sleep(2000);
                homeTab.ClickOnSelectedCompanyText(companyName);
                Thread.Sleep(2000);
                homeTab.clickOnDivButton("Continue");

                validation.validateTextEquals(driver, homeTab.getImportDocumentHeaderText(), "Import Documents");

               // homeTab.clickOnButton("Upload");
                homeTab.uploadFile(BASE_DIR+ "\\Tests\\MonitorTests\\Data\\financialdata.xlsx");
                Thread.Sleep(5000);
                homeTab.clickOnButton("Parse");
                Thread.Sleep(10000);

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains("Extraction"), "GetExtractionHeaderText");

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains(companyName), "GetExtractionHeaderCompanyText");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("c3", "o8");
                Thread.Sleep(3000);

                validation.validateTrue(driver, homeTab.checkImportedSheetRange(), "checkImportedSheetRange");

                homeTab.clickOnExtract();

                Thread.Sleep(30000);

                validation.validateTrue(driver, homeTab.getMapAdjustHeaderText().Contains("Map & Adjust"), "getMapAdjustHeaderText");

                validation.validateTrue(driver, homeTab.getMapAdjustHeaderText().Contains(companyName), "getMapAdjustHeadercompanyText");

                homeTab.ClickOnClose();
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getImportedDocumentText(), "financialdata.xlsx", "getImportedDocumentText");

                 homeTab.clickOnHomeTab();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDataImportInShortcut");
        }

        [Test]
        public void verify03_RecentWorks()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyRecentWorks");
            try
            {
                homeTab.clickOnHomeTab();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getRecentWorkText(), "Recent Work");

                validation.validateTextEquals(driver, homeTab.getRecentworkDocumentText(), "financialdata.xlsx");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyRecentWorks");
        }

        [Test]
        public void verify04_ProtofolioRecentWorks()
        {
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
             Thread.Sleep(5000);
            portfolioPage.clickOnPortfolioTab();
            Thread.Sleep(4000);
            portfolioPage.clickOnRecentWorks();

            validation.validateTextEquals(driver, portfolioPage.getRecentWorksDocumentName(), "financialdata.xlsx");

            validation.validateTextEquals(driver, homeTab.getRecentworkCompanyText(), companyName);
        }

        [Test]
        public void verify05_AddAttributesInShortcuts()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddAttributesInShortcuts");
            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();

                //validation.validateTextEquals(driver, homeTab.getAddAttributeText(), "Add Attribute");

                homeTab.clickOnAddAttributeShortcut();

                validation.validateTextEquals(driver, homeTab.getFundsHeaderText(), "Funds");
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                

                validation.validateTextEquals(driver, homeTab.getAttibuteManagementText(), "Attribute Management");

                validation.validateTextEquals(driver, homeTab.getAddAttributeButtonText(), "Add Attribute");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddAttributesInShortcuts");
        }

        [Test]
        public void verify06_AddFormulaInShortcuts()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddFormulaInShortcuts");
            try
            {
                driver.Navigate().Refresh();
                homeTab.clickOnHomeTab();
                Thread.Sleep(5000);

               // validation.validateTextEquals(driver, homeTab.getAddFormulaText(), "Add Formula");

                homeTab.clickOnAddFormulaShortcut();

                validation.validateTextEquals(driver, homeTab.getFundsHeaderText(), "Funds");

                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                

                validation.validateTextEquals(driver, homeTab.getFormulaManagementText(), "Formula Management");

                validation.validateTextEquals(driver, homeTab.getAddFormulaButtonText(), "Add Formula");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddFormulaInShortcuts");
        }

        [Test]
        public void verify07_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");
                
                Thread.Sleep(3000);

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
