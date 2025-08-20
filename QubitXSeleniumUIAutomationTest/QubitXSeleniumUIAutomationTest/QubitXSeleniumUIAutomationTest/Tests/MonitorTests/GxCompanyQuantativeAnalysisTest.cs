using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml.Packaging.Ionic.Zlib;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel.Design;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxCompanyQuantativeAnalysisTest : BaseClass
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
        // String attibute;
        string companyName;
        // String pinnedAttribute;
        GxTemplatePage templatePage;
        GxQualitativeAnalysis1 QualitativeAnalysis1Page;
        GxCompanyQuantativeAnalysisPage CompanyQuantativeAnalysisPage;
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
                QualitativeAnalysis1Page = new GxQualitativeAnalysis1(driver);
                CompanyQuantativeAnalysisPage = new GxCompanyQuantativeAnalysisPage(driver);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
        }

        [Test]
        public void verify01_ClickQualityAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyClickQualityAnalysis");
            try
            {
                Thread.Sleep(5000);

                //portfolioPage.clickOnProductName();
                // homeTab

                Thread.Sleep(3000);
                homeTab.clickOnButton("Monitor");
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(2000);
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");
                Thread.Sleep(2000);

                CompanyQuantativeAnalysisPage.SelectCompany();
                Thread.Sleep(2000);
                QualitativeAnalysis1Page.ClickOnAddCommentary();

                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadImgPresent());
                //  validation.validateTrue(driver, QualitativeAnalysis1Page.IsEnterEntityPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTagPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTitlePresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsCommentaryPresent());
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyClickQualityAnalysis " + e.Message);
                Assert.Fail("Exception occuered in verifyClickQualityAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyClickQualityAnalysis");
        }

        [Test]
        public void verify02_AddButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddButton");
            try
            {
                //Thread.Sleep(3000);
                //homeTab.clickOnButton(" Monitoring ");
                //homeTab.enterFundNameInSearchBar("Automation");
                //homeTab.ClickOnSelectedFund("Automation");
                //
                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.clickOnQualitativeAnalysis();
                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.ClickOnAddCommentary();

                Thread.Sleep(2000);

                QualitativeAnalysis1Page.ClickOnDate();

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());

                Thread.Sleep(3000);
                QualitativeAnalysis1Page.clickOnTag("A_1");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTagPresent());

                Thread.Sleep(3000);
                QualitativeAnalysis1Page.AddTitle("Cash");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTitlePresent());

                Thread.Sleep(3000);

                QualitativeAnalysis1Page.AddCommentary("Gratitude");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsCommentaryPresent());

                Thread.Sleep(2000);

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadedBtnPresent());

                QualitativeAnalysis1Page.AddImage(BASE_DIR + config.logoPath);

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadedImgPresent());

                Thread.Sleep(7000);
                QualitativeAnalysis1Page.AddData();

                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.checkForPopupToast("Qualitative data added successfully!"));

                Thread.Sleep(2000);

                // validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyAddButton " + e.Message);
                Assert.Fail("Exception occuered in verifyAddButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddButton");
        }

        [Test]
        public void verify03_AddCommenratyAgain()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting VerifyAddCommenratyAgain");
            try
            {
                //Thread.Sleep(3000);
                //homeTab.clickOnButton(" Monitoring ");
                //homeTab.enterFundNameInSearchBar("Automation");
                //homeTab.ClickOnSelectedFund("Automation");
                //
                //Thread.Sleep(2000);



                //QualitativeAnalysis1Page.clickOnQualitativeAnalysis();
                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.ClickOnAddCommentary();

                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.clickOnTxtBoxTitle();

                //Thread.Sleep(1000);

                //QualitativeAnalysis1Page.clickOnTag("A_1");

                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.ClickOnDate();

                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.AddTitle("Cash");

                //Thread.Sleep(3000);

                //QualitativeAnalysis1Page.AddCommentary("Gratitude");

                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.AddImage("C:\\Users\\JaySingh\\Pictures\\DrataCheck.png");

                //Thread.Sleep(5000);

                //QualitativeAnalysis1Page.AddData();

                //Thread.Sleep(5000);
                //QualitativeAnalysis1Page.EditDetails("cashless");

                //QualitativeAnalysis1Page.DeleteData();
                //validation.validateTrue(driver, QualitativeAnalysis1Page.IsNoDeleteOption());
                //validation.validateTrue(driver, QualitativeAnalysis1Page.IsYesDeleteOption());

                //Thread.Sleep(3000);
                //QualitativeAnalysis1Page.truncateData();
                //validation.validateTrue(driver, QualitativeAnalysis1Page.IsDeletePopup());

                QualitativeAnalysis1Page.ClickOnAddCommentary();
                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadImgPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEnterEntityPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTagPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTitlePresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsCommentaryPresent());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "VerifyAddCommenratyAgain " + e.Message);
                Assert.Fail("Exception occuered in VerifyAddCommenratyAgain action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyAddCommenratyAgain  ");
        }

        [Test]
        public void verify04_AddButtonAgain()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddButton");
            try
            {

                //Thread.Sleep(3000);
                //homeTab.clickOnButton(" Monitoring ");
                //homeTab.enterFundNameInSearchBar("Automation");
                //homeTab.ClickOnSelectedFund("Automation");
                //
                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.clickOnQualitativeAnalysis();
                //Thread.Sleep(2000);
                //// QualitativeAnalysis1Page.ClickOnAddCommentary();

                //QualitativeAnalysis1Page.AddAgain();

                //Thread.Sleep(2000);


                QualitativeAnalysis1Page.ClickOnDate();

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());

                Thread.Sleep(3000);
                QualitativeAnalysis1Page.clickOnTag("A_1");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTagPresent());


                Thread.Sleep(3000);



                QualitativeAnalysis1Page.AddTitle("Cash");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTitlePresent());

                Thread.Sleep(3000);

                QualitativeAnalysis1Page.AddCommentary("Gratitude");

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsCommentaryPresent());

                Thread.Sleep(2000);

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadedBtnPresent());

                QualitativeAnalysis1Page.AddImage(BASE_DIR + config.logoPath);

                validation.validateTrue(driver, QualitativeAnalysis1Page.IsUploadedImgPresent());

                Thread.Sleep(5000);
                QualitativeAnalysis1Page.AddData();

                //Thread.Sleep(5000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.checkForPopupToast("Qualitative data added successfully!"));

                Thread.Sleep(2000);

                // validation.validateTrue(driver, QualitativeAnalysis1Page.IsDatePresent());
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyAddButtonAgain " + e.Message);
                Assert.Fail("Exception occuered in verifyAddButtonAgain action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddButtonAgain");
        }

        [Test]
        public void verify05_EditButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditButton");
            try
            {
                //Thread.Sleep(5000);
                QualitativeAnalysis1Page.KebabOption();
                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEditBtn());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDeleteBtn());

                QualitativeAnalysis1Page.EditDetails();
                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEditedImgUploaded());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEnterEntityPresent());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsTagPresent());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyEditButton " + e.Message);
                Assert.Fail("Exception occuered in verifyEditButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddButton");
        }

        [Test]
        public void verify06_EditDetails()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditDetails");
            try
            {
                //Thread.Sleep(3000);
                //homeTab.clickOnButton(" Monitoring ");
                //homeTab.enterFundNameInSearchBar("Automation");
                //homeTab.ClickOnSelectedFund("Automation");
                //
                //Thread.Sleep(2000);


                //QualitativeAnalysis1Page.clickOnQualitativeAnalysis();
                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.ClickOnAddCommentary();

                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.clickOnTxtBoxTitle();

                //Thread.Sleep(1000);

                //QualitativeAnalysis1Page.clickOnTag("A_1");

                //Thread.Sleep(2000);

                //QualitativeAnalysis1Page.ClickOnDate();

                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.AddTitle("Cash");

                //Thread.Sleep(3000);

                //QualitativeAnalysis1Page.AddCommentary("Gratitude");

                //Thread.Sleep(2000);
                //QualitativeAnalysis1Page.AddImage("C:\\Users\\JaySingh\\Pictures\\DrataCheck.png");

                //Thread.Sleep(5000);

                //QualitativeAnalysis1Page.AddData();

                //Thread.Sleep(5000);
                // QualitativeAnalysis1Page.KebabOption();
                // QualitativeAnalysis1Page.EditDetails();

                //Thread.Sleep(2000);
                QualitativeAnalysis1Page.Editing("cashless");
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEditedDetailsSaved());

                Thread.Sleep(3000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyEditDetails " + e.Message);
                Assert.Fail("Exception occuered in verifyEditDetails action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddDetails");
        }

        [Test]
        public void verify07_DeleteDetails()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteDetails");
            try
            {
                QualitativeAnalysis1Page.KebabOption();
                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsEditBtn());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDeleteBtn());
                Thread.Sleep(2000);
                QualitativeAnalysis1Page.DeleteData();
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsNoDeleteOption());
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsYesDeleteOption());

                Thread.Sleep(2000);
                CompanyQuantativeAnalysisPage.truncateData();
                Thread.Sleep(2000);
                validation.validateTrue(driver, QualitativeAnalysis1Page.IsDeletePopup());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "verifyDeleteDetails " + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteDetails action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteDetails");
        }

        [Test]
        public void verify08_BetaBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyBetaBulkupload");
            try
            {

                string companyId = generalDetailsPage.getCompanyCode();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                string uploadedData = generalDetailsPage.addCompanyidInQualitativeAnalysis(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Qualitative Analysis Template.xlsx", companyId);
                Thread.Sleep(4000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Qualitative Analysis");

                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Qualitative Analysis Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnDivButton(" Upload ");

               // validation.validateTextEquals(driver, homeTab.getSpanToastMessage("Qualitative analysis updated to system successfully"), "Qualitative analysis updated to system successfully");

                Thread.Sleep(6000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                Thread.Sleep(5000);
                CompanyQuantativeAnalysisPage.SelectCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText(uploadedData), uploadedData);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTemplateBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyTemplateBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTemplateBulkupload");
        }

        [Test]
        public void verify09_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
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