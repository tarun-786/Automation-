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
using System.ComponentModel.Design;
using System.Linq.Expressions;

namespace QubitXSeleniumUIAutomationTest.Tests.GxCleanUp
{
    internal class PlateformCleanUp : BaseClass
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
        GxGeneralDetailsPage generalDetailsPage;
        String templateName;
        string firstAttribute;
        List<String> customAttr,templates;
        GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;
        GxMapAndAdjustmentPage gxMapAndAdjustmentPage;
        GxDataPage dataPage;
        GxFormulaManagementPage formulaManagementPage;
        GxEntitySwitcherPage entitySwitcherPage;
        [OneTimeSetUp]
        public void initApplication()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting initApplication");
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);
                //gotoBaseURL(BasePage.home);
                var loginPage = new LoginPage(driver);
               // driver.Navigate().GoToUrl("https://aiplatform-uat.73strings.com/");
                Thread.Sleep(20000);
                //loginPage.loginWithCredentials("sampath@mailinator.com", "Sam@1411");
                loginPage.loginWithCredentials(config.UserName1, config.Password1);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                 profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                dataPage = new GxDataPage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);
                gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);
                formulaManagementPage=new GxFormulaManagementPage(driver);
                entitySwitcherPage=new GxEntitySwitcherPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

       
        [Test, Order(1)]
        public void verify01_PortfolioTab()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPortfolioTab");
            try
            {

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                Thread.Sleep(5000);
              //  portfolioPage.clickOnCreatedCompany();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTempleteTab action" + e.Message);
                Assert.Fail("Exception occuered in verifyTempleteTab action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTempleteTab");
        }
       // [Test, Order(2)]
        public void verifyDeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {
                for (int i = 0; i < 50; i++)
                {
                    driver.Navigate().Refresh();
                    Thread.Sleep(5000);
                    portfolioPage.clickOnPortfolioTab();
                    homeTab.clickOnButton("Gx Settings");
                    Thread.Sleep(8000);
                    homeTab.ClickSpanButton("Template Management");
                    Thread.Sleep(4000);
                    portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter("Test Template");
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(2000);

                    validation.validateTrue(driver, templatePage.getCreatedTempate().Contains("Test Template"));
                    validation.validateFalse(driver, templatePage.getCreatedTempate().Contains("Eq Linkage"));
                    validation.validateFalse(driver, templatePage.getCreatedTempate().Contains("automation_template2"));

                    templatePage.clickOnDeleteButton();
                    try
                    {
                        homeTab.ClickSpanButton("Yes");
                    }
                    catch (Exception e) { }
                    Thread.Sleep(5000);
                    // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteTemplate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }
      //  [Test, Order(4)]
        public void verify13_DeleteFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteFormula");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                for (int i = 0; i < 50; i++)
                {
                    Thread.Sleep(8000);
                   
                   
                    templatePage.clickOnDeleteButton();
                    Thread.Sleep(3000);
                    homeTab.clickOnButton("Ok, Delete");
                    Thread.Sleep(4000);

                    //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteFormula");
        }
        //[Test, Order(5),Repeat(50)]
        public void verify05_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDisableTemplate");
            try
            {
                
                    
                   
                    Thread.Sleep(5000);
                    templatePage.clickEntitySwitcherButton();
                    Thread.Sleep(5000);
                    entitySwitcherPage.clickOnFilterNewToOld();
                    Thread.Sleep(5000);
                    templatePage.enterSearchEntityName("TestAutomation");
                    Thread.Sleep(3000);

                    validation.validateTrue(driver, homeTab.getSpanText("TestAutomation").Contains("TestAutomation"));

                    validation.validateFalse(driver, homeTab.getSpanText("TestAutomation").Contains("CompanyTestAutomation"));

                    entitySwitcherPage.clickOnCompanyLabel();
                    Thread.Sleep(3000);
                    NetLogger.Log(NetLogger.Severity.Exception, "Delete start");

                    homeTab.ClickSpanButton("Data Import");
                    Thread.Sleep(3000);
                  
                    templatePage.DeleteAllParsedFiles();
                    Thread.Sleep(2000);
                    templatePage.clickEntitySwitcherButton();
                    Thread.Sleep(3000);
                    entitySwitcherPage.clickOnFilterNewToOld();
                    Thread.Sleep(3000);
                    templatePage.enterSearchEntityName("TestAutomation");
                    Thread.Sleep(3000);

                    validation.validateTrue(driver, homeTab.getSpanText("TestAutomation").Contains("TestAutomation"));

                    validation.validateFalse(driver, homeTab.getSpanText("TestAutomation").Contains("CompanyTestAutomation"));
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
                Assert.Fail("Exception occuered in verifyDisableTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisableTemplate");
        }
    
    [Test, Order(6)]
        public void verifyDeleteAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                for (int i = 0; i < 100; i++)
                {

                   
                    Thread.Sleep(10000);
                    portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");
                    Thread.Sleep(2000);

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter("TestAutomationAttr");
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(3000);

                    validation.validateTrue(driver, generalDetailsPage.getAttributeDetails("TestAutomationAttr"));

                    formulaManagementPage.clickOnDeleteButton();
                    homeTab.ClickSpanButton("Yes, Delete");
                    Thread.Sleep(3000);
                    // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");
        }
        
    }
}
