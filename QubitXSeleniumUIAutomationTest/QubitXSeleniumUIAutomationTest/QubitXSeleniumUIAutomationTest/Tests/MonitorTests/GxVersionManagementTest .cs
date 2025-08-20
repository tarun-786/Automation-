using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using RazorEngine.Templating;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxVersionManagementTest:BaseClass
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
         GxProfilePage profilePage;
        String companyName;
        GxTemplatePage templatePage;
        String versionName;
        public static GxDataPage dataPage;
        GxVersionManagementPage versionManagementPage;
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
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                 profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                dataPage=new GxDataPage(driver);
                versionManagementPage= new GxVersionManagementPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_AdminTabs()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateVersion");
            try
            {

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Attribute Management"), "Attribute Management");

                validation.validateTextEquals(driver, homeTab.getSpanText("Template Management"), "Template Management");

                validation.validateTextEquals(driver, homeTab.getSpanText("Version Management"), "Version Management");

                validation.validateTextEquals(driver, homeTab.getSpanText("Formula Management"), "Formula Management");

                validation.validateTextEquals(driver, homeTab.getSpanText("Bulk Upload"), "Bulk Upload");

                validation.validateTextEquals(driver, homeTab.getSpanText("Bulk Upload(Beta)"), "Bulk Upload(Beta)");

                validation.validateTextEquals(driver, homeTab.getSpanText("Contact Management"), "Contact Management");

                validation.validateTextEquals(driver, homeTab.getSpanText("Email Centre"), "Email Centre");

                validation.validateTextEquals(driver, homeTab.getSpanText("Transactions"), "Transactions");

                validation.validateTextEquals(driver, homeTab.getSpanText("File Manager"), "File Manager");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCreateVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateVersion");
        }

        [Test]
        public void verify02_VersionManagementTab()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyVersionManagementTab");
            try
            {

                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Version Management");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Add Version"), "Add Version");

                validation.validateTextEquals(driver, homeTab.getDivText(" Version Name ").Trim(), "VERSION NAME");

                validation.validateTextEquals(driver, homeTab.getDivText(" Description ").Trim(), "DESCRIPTION");

                validation.validateTextEquals(driver, homeTab.getDivText(" Type ").Trim(), "TYPE");

                validation.validateTextEquals(driver, homeTab.getDivText("Enable").Trim(), "ENABLE");

                validation.validateTextEquals(driver, homeTab.getDivText("Action"), "ACTION");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyVersionManagementTab action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyVersionManagementTab action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyVersionManagementTab");
        }

        [Test]
        public void verify03_CreateVersion()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateVersion");
            try
            {

                versionManagementPage.clickOnAddVersion();

                validation.validateTextEquals(driver, homeTab.getLabelText(" VERSION NAME "), "VERSION NAME *");

                validation.validateTextEquals(driver, homeTab.getLabelText(" Description "), "DESCRIPTION *");

                validation.validateTextEquals(driver, homeTab.getParaText("Type "), "TYPE *");

                validation.validateTextEquals(driver, homeTab.getLabelText("Tag"), "TAG"); 

                validation.validateTextEquals(driver, homeTab.getDivText("Save"), "Save");

                versionName = versionManagementPage.enterVersionName("Test version");
                String versionDescription = versionManagementPage.enterVersionDescription("Test version Description");
                versionManagementPage.clickOnForwardRadioButton();
                homeTab.clickOnButton("Save");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, versionManagementPage.getCreatedVersionName(), versionName);

                validation.validateTrue(driver, templatePage.isEnable());

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("CompanyTestAutomation");
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(7000);
                if (templatePage.getCompletedLabel().Trim() != "Completed")
                {
                    templatePage.clickOnEditImportedFileButton();
                    Thread.Sleep(8000);
                    homeTab.ClickButton("Submit");
                    Thread.Sleep(5000);
                }
                validation.validateTextEquals(driver, templatePage.getCompletedLabel().Trim(), "Completed");

                Thread.Sleep(2000);
                templatePage.clickOnEditImportedFileButton();
                homeTab.ClickButton("Edit");
                homeTab.ClickButton("Confirm");
                Thread.Sleep(4000);
                versionManagementPage.clickOnExpand();
                versionManagementPage.clickOnVersionDropdown();

                validation.validateTrue(driver, templatePage.checkTemplateDisplayed(versionName));
                
                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                dataPage.selectVersion();

                validation.validateTrue(driver, templatePage.checkTemplateDisplayed(versionName));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCreateVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateVersion");
        }

        [Test]
        public void verify04_VersionFilteration()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditVersion");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Version Management");
                Thread.Sleep(5000);
                versionManagementPage.clickOnVersionNameFilter();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
               
                portfolioPage.clickOnSelectAllOption();
                String selectedOption = portfolioPage.clickOnSelectedFilterOption();

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, versionManagementPage.checkVersionNames(selectedOption));
                
                versionManagementPage.clickOnVersionNameFilter();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                validation.validateTrue(driver, portfolioPage.isFilterSearchVisibility());

                validation.validateTextEquals(driver, portfolioPage.getFilterButtonText(), "Filter");

                validation.validateTextEquals(driver, homeTab.getDivText("Clear"), "Clear");

                portfolioPage.enterSearchNameInFilter(versionName);
                portfolioPage.clickOnFilterButton(); 

                validation.validateTrue(driver, versionManagementPage.checkVersionNames(versionName));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditVersion action");
                
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }


        [Test]
        public void verify05_EditVersion()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditVersion");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(2000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Version Management");
                Thread.Sleep(5000);
                versionManagementPage.clickOnVersionNameFilter();
                portfolioPage.enterSearchNameInFilter(versionName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnEditButton();

                validation.validateTextEquals(driver, homeTab.getLabelText(" VERSION NAME "), "VERSION NAME *");

                validation.validateTextEquals(driver, homeTab.getLabelText(" Description "), "DESCRIPTION *");

                validation.validateTextEquals(driver, homeTab.getParaText("Type "), "TYPE *");

                validation.validateTextEquals(driver, homeTab.getLabelText("Tag"), "TAG");

                validation.validateTextEquals(driver, homeTab.getDivText("Save"), "Save");

                versionName = versionManagementPage.enterVersionName("Test Updated version");
                homeTab.clickOnButton("Save");
                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, versionManagementPage.getCreatedVersionName(), versionName);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditVersion action");
                
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }


        [Test]
        public void verify06_DisableVersion()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDisableTemplate");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(2000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Version Management");
                Thread.Sleep(5000);
                versionManagementPage.clickOnVersionNameFilter();
                portfolioPage.enterSearchNameInFilter(versionName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickDisableTemplateButton();
                Thread.Sleep(5000);

                validation.validateFalse(driver, templatePage.isEnable());

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("CompanyTestAutomation");
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(7000);
                templatePage.clickOnEditImportedFileButton();
                versionManagementPage.clickOnExpand();
                versionManagementPage.clickOnVersionDropdown();

                validation.validateFalse(driver, templatePage.checkTemplateDisplayed(versionName));

                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                dataPage.selectVersion();

                validation.validateFalse(driver, templatePage.checkTemplateDisplayed(versionName));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplate action" + e);
                Assert.Fail("Exception occuered in verifyDisableTemplate action");
                
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisableTemplate");
        }
        
    }
}
