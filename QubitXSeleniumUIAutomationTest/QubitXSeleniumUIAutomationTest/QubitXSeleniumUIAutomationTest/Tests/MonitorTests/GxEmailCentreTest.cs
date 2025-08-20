using AventStack.ExtentReports.Configuration;

using QubitXSeleniumUIAutomationTest.Data;

using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;

using QubitXSeleniumUIAutomationTest.PageObjects;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Reflection;

using System.Text;

using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx

{

    internal class GxEmailCentreTest : BaseClass

    {

        Verification validation = new Verification();

        private static Dictionary<string, string> dataObjects = null;

        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";

        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;

        public static Dictionary<string, string> DataObjects
        {
            get => dataObjects;
            set => dataObjects = value;
        }

        public static string DataFile
        {
            get => dataFile;
            set => dataFile = value;
        }

        public string DataStore
        {
            get => dataStore;
            set => dataStore = value;
        }

        GxPortfolioPage portfolioPage;

        GxHomeTabPage homeTab;

        GxProfilePage profilePage;

        String companyName;

        GxTemplatePage templatePage;

        String templateName;

        String attibute_one, attibute_two;

        GxEmailCentrePage emailCentre;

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

                emailCentre = new GxEmailCentrePage(driver);

                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_CreateEmail()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateEmail");
            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnButton("Monitor");
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(2000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.clickOnRightArrow();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Email Centre");
                Thread.Sleep(2000);
                emailCentre.clickOnCreateEmailFormatButton();
                Thread.Sleep(2000);

                validation.validateTrue(driver, emailCentre.isEmailFormatNamePresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatSubjectPresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatBodyPresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatStringSearchPresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatCompanyStringPresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatNameExpiryStringPresent());
                validation.validateTrue(driver, emailCentre.isEmailFormatNameRecipientStringPresent());

                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateEmail action" + e.Message);

                Assert.Fail("Exception occuered in verifyCreateEmail action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateEmail");
        }

        [Test]
        public void verify02_EmailFormatName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEmailFormatName");
            try
            {
                Thread.Sleep(2000);
                emailCentre.enterEmailFormatName("Test-20");
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatNameSame("Test-20"));
                Thread.Sleep(2000);
                emailCentre.enterEmailFormatSubject("test subject");
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatSubjectSame("test subject"));

                Thread.Sleep(2000);
                emailCentre.enterEmailFormatBody("requesting data");
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatBodySame("requesting data"));

                Thread.Sleep(5000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEmailFormatName action" + e.Message);

                Assert.Fail("Exception occuered in verifyEmailFormatName action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEmailFormatName");
        }

        [Test]
        public void verify03_PreviewButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPreviewButton");
            try
            {
                Thread.Sleep(2000);
                emailCentre.clickOnPreviewEmailFormat();
                Thread.Sleep(1000);
                validation.validateTrue(driver, emailCentre.isPreviewEmailSubjectSame("test subject"));
                validation.validateTrue(driver, emailCentre.isPreviewEmailBodySame("requesting data"));
                Thread.Sleep(2000);
                emailCentre.emailPreviewClose();
                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyPreviewButton action" + e.Message);

                Assert.Fail("Exception occuered in verifyPreviewButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPreviewButton");
        }

        [Test]
        public void verify04_SaveAsDraftButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveAsDraftButton");
            try
            {
                Thread.Sleep(2000);

                emailCentre.clickOnSaveAsDraft();

               
                //validation.validateTrue(driver, emailCentre.checkForPopupToast("The draft is saved successfully"));
                Thread.Sleep(3000);
                validation.validateTrue(driver, emailCentre.isEmailFormatDraftSaved("Test-20"));
                validation.validateTrue(driver, emailCentre.checkDraftTag());

                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveAsDraftButton action" + e.Message);

                Assert.Fail("Exception occuered in verifySaveAsDraftButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveAsDraftButton");
        }

        [Test]
        public void verify05_EmailEditButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEmailEditButton");
            try
            {
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatDraftPresent("Test-20"));
                Thread.Sleep(1000);
                emailCentre.clickEmailEditBtn("Test-20");
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isOnEmailFormatPage());
                Thread.Sleep(1000);
                validation.validateTrue(driver, emailCentre.isEmailFormatNameSame("Test-20"));
                validation.validateTrue(driver, emailCentre.isEmailFormatSubjectSame("test subject"));
                validation.validateTrue(driver, emailCentre.isEmailFormatBodySame("requesting data"));

                Thread.Sleep(2000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEmailEditButton action" + e.Message);

                Assert.Fail("Exception occuered in verifyEmailEditButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEmailEditButton");
        }

        [Test]
        public void verify06_SaveEmailButton()

        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveEmailButton");
            try
            {
                Thread.Sleep(2000);
                emailCentre.clickSaveEmailButton();
                Thread.Sleep(1000);
                validation.validateTrue(driver, emailCentre.checkForPopupToast("The format is edited successfully"));
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatSaved("Test-20"));

                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveEmailButton action" + e.Message);

                Assert.Fail("Exception occuered in verifySaveEmailButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveEmailButton");
        }

        [Test]
        public void verify07_OuterPreviewButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyOuterPreviewButton");

            try
            {
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.isEmailFormatSaved("Test-20"));
                Thread.Sleep(2000);
                emailCentre.clickPreviewButton("Test-20");
                Thread.Sleep(1000);
                validation.validateTrue(driver, emailCentre.isPreviewEmailSubjectSame("test subject"));
                validation.validateTrue(driver, emailCentre.isPreviewEmailBodySame("requesting data"));
                validation.validateTrue(driver, emailCentre.isCloseIconPresent());
                Thread.Sleep(1000);
                emailCentre.emailPreviewClose();
                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyOuterPreviewButton action" + e.Message);

                Assert.Fail("Exception occuered in verifyOuterPreviewButton action");
            }

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyOuterPreviewButton");
        }

        [Test]
        public void verify08_DeleteButton()

        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteButton");
            try
            {
                Thread.Sleep(4000);
                validation.validateTrue(driver, emailCentre.isEmailFormatSaved("Test-20"));
                Thread.Sleep(2000);
                emailCentre.clickDeleteEmailFormat("Test-20");
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.checkYesBtnPresentWhileDeleting());
                validation.validateTrue(driver, emailCentre.checkNoBtnPresentWhileDeleting());
                validation.validateTrue(driver, emailCentre.checkCloseBtnPresentWhileDeleting());
                Thread.Sleep(2000);
                emailCentre.clickConfirmDeleteModal();
                Thread.Sleep(2000);
                validation.validateTrue(driver, emailCentre.checkForPopupToast("Email Template deleted successfully!"));
                Thread.Sleep(3000);
                validation.validateTrue(driver, emailCentre.isEmailFormatDeleted("Test-20"));
                Thread.Sleep(10000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteButton action" + e.Message);

                Assert.Fail("Exception occuered in verifyDeleteButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteButton");
        }
    }
}