using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using NUnit.Framework.Internal;
using NUnit.Framework.Constraints;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxProfileTest : BaseClass
    {
        Verification validation = new Verification();
        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;

        public static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        public static string DataFile { get => dataFile; set => dataFile = value; }
        public string DataStore { get => dataStore; set => dataStore = value; }
        GxPortfolioPage portfolioPage;
        GxGeneralDetailsPage generalDetailsPage;
        GxHomeTabPage homeTab;
        GxProfilePage profilePage;
        String attibute;
        String companyName;
        String pinnedAttribute;
        GxTemplatePage templatePage;
        [OneTimeSetUp]
        public void initApplication()
        {
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);
                //gotoBaseURL(BasePage.home);
                var loginPage = new LoginPage(driver);
                //driver.Navigate().GoToUrl("https://aiplatform-uat.73strings.com/");
                Thread.Sleep(20000);
                // loginPage.loginWithCredentials("sampath@mailinator.com", "Sam@1411");
                loginPage.loginWithCredentials(config.UserName1, config.Password1);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
        }

        [Test]
        public void verify01_ProfilePage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyProfilePage Test method");

            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);
                homeTab.ClickButton("Add Custom Attribute");
                attibute = profilePage.enterAttributeName();
                homeTab.ClickSpanButton("Select Attribute Tag");
                homeTab.ClickSpanButton("General Details");
                homeTab.ClickSpanButton("NUMERICAL");
                homeTab.ClickSpanButton(" TEXT ");
                profilePage.clickOnSaveButton();
                generalDetailsPage.clickOnPortfolioTab();
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("Profile"), "Profile");

                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Profile");
                generalDetailsPage.clickOnAddData();
                Thread.Sleep(5000);
                String text = profilePage.enterAttributeText("Test Attribute text");
                homeTab.clickOnButton("Save");
                
                
            }

            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyProfilePage action" + e.Message);
                Assert.Fail("Exception occuered in verifyProfilePage action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyProfilePage Test method");
        }

        [Test]
        public void verify02_EditProfile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditProfile Test method");

            try
            {
                Thread.Sleep(5000);
                generalDetailsPage.clickOnEdit();
                String text = profilePage.enterAttributeText("Test Updated Attribute text");
                homeTab.clickOnButton(" Save ");
            }

            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditProfile action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditProfile action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditProfile Test method");
        }

        [Test]
        public void verify03_PinnedAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPinnedAttribute Test method");

            try
            {
                Thread.Sleep(5000);
                profilePage.clickOnPinButton();
               pinnedAttribute = profilePage.getPinnedAttributeName();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("General details");

                validation.validateTextEquals(driver, profilePage.getPinnedAttributeInGDName(), pinnedAttribute);
            }

            catch (Exception e)
            {
                 NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyPinnedAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyPinnedAttribute action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPinnedAttribute Test method");
        }

        [Test]
        public void verify04_DeleteCompany()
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
