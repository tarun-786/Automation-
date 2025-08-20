using AventStack.ExtentReports.Configuration;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using QubitXSeleniumUIAutomationTest.PageObjects.GxPages;
using Microsoft.Extensions.Logging.Console.Internal;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxHandlingText : BaseClass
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
        GxDataPage dataPage;
        string companyName;
        string uploadedData;
        GxTemplatePage templatePage;
        string formattedDate;
        string businessUnit, customAttr;
        string companyId, companyCode, attibute_one;
        GxFormulaManagementPage formulaManagementPage;
        GxHighlightCellPage highlightCell;
        GxProfilePage profilePage;
        private static GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;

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
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                templatePage = new GxTemplatePage(driver);
                formulaManagementPage = new GxFormulaManagementPage(driver);
                dataPage = new GxDataPage(driver);
                highlightCell = new GxHighlightCellPage(driver);
                profilePage= new GxProfilePage(driver);
                gxNavigateToDataImportTabPage=new GxNavigateToDataImportTabPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_CreateTextAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateTextAttribute");
            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                Thread.Sleep(2000);
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
               Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.clickOnFieldTypeDropdown();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("TEXT");
                formulaManagementPage.enterDescription(attibute_one);
                Thread.Sleep(2000);
                homeTab.clickOnButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(10000);
                homeTab.clickOnButton("Back");
                Thread.Sleep(4000);
                // homeTab.ClickSpanButton("Yes, Discard");
                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateTextAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateTextAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateTextAttribute");
        }

        [Test]
        public void verify02_InvalidAttributesBetaBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyInvalidAttributesBetaBulkupload");
            try
            {
                portfolioPage.clickOnPortfolioTab();

                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                customAttr = generalDetailsPage.enterInvalidCustomAttributesInExcelForHandlingText(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for Handlingtext.xlsx");
                generalDetailsPage.clickOnUploadsItems("Attributes");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for Handlingtext.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Error"), "Error");

                validation.validateTrue(driver, homeTab.isDivButtonDisabled(" Upload "));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyInvalidAttributesBetaBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyInvalidAttributesBetaBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyInvalidAttributesBetaBulkupload");
        }

        [Test]
        public void verify03_BetaBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyBetaBulkupload");
            try
            {
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();

                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();
               
                homeTab.clickOnButton("Gx Settings");
                 Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(5000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                customAttr = generalDetailsPage.enterCustomAttributesInExcelForHandlingText(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for Handlingtext.xlsx");
                generalDetailsPage.clickOnUploadsItems("Attributes");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes for Handlingtext.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnButton(" Upload ");

                Thread.Sleep(4000);
                //validation.validateTextEquals(driver, homeTab.getSpanToastMessage("Attributes updated to system successfully"), "Attributes updated to system successfully");

                Thread.Sleep(3000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                uploadedData = generalDetailsPage.addCompanyidAttributesInHandlingtext(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import handlingtext.xlsx", companyId, customAttr);
                Thread.Sleep(4000); 
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Financials");

                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import handlingtext.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnDivButton(" Upload ");

                //validation.validateTextEquals(driver, homeTab.getSpanToastMessage("Data updated to system successfully"), "Data updated to system successfully");
                Thread.Sleep(2000);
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
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedData");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnPortfolioTab();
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
                Thread.Sleep(5000);

                validation.validateTrue(driver, highlightCell.getMappedAttributesList().Contains(customAttr));
                Thread.Sleep(2000);
                validation.validateTrue(driver, highlightCell.getUploadedDataList().Contains(uploadedData));

              
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedData action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedData action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedData");
        }

        [Test]
        public void verify05_WrapTextFunctionality()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verifyWrapTextFunctionality has been started");

                Thread.Sleep(2000);

                if(!highlightCell.iswrapTextIconSelected())
                highlightCell.clickOnwrapTextIcon();
                Thread.Sleep(2000);

                validation.validateTrue(driver, highlightCell.isTextExpanded());
                
                Thread.Sleep(3000);
                if (highlightCell.iswrapTextIconSelected())
                    highlightCell.clickOnwrapTextIcon();
                Thread.Sleep(2000);

                validation.validateFalse(driver, highlightCell.isTextExpanded());


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method verifyWrapTextFunctionality" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify06_CellHistory()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "verify settings icon has been started");

                Thread.Sleep(4000);

                highlightCell.clickOnCellHistoryCell();

                highlightCell.rightClickOnCellHistoryCell();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Cell History"), "Cell History");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit"), "Edit");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comment"), "Comment");

                validation.validateTextEquals(driver, highlightCell.getInsideCellDeleteText(), "Delete Cell");

                validation.validateTrue(driver, gxNavigateToDataImportTabPage.isSpanDisableText("Drilldown"));

                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Cell History");

                Thread.Sleep(8000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Cell History"), "Cell History");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getParaText(uploadedData), uploadedData);
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getParaText("see more").ToUpper(), "see more".ToUpper());

                validation.validateTextEquals(driver, homeTab.getParaText("Source :"), "Source : Bulk Upload");
                
               // validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Bulk Upload"), "Bulk Upload");
                
                validation.validateTextEquals(driver, homeTab.getParaText("Consol,Actual, Annual"), "Consol,Actual, Annual");

                validation.validateTextEquals(driver, homeTab.getParaText("As of Aug 26, 2024"), "As of Aug 26, 2024");

                highlightCell.clickOnDownloadCellHistory();

                validation.validateTextEquals(driver, dataPage.getSuccessPopupText(), "File downloaded successfully");

                dataPage.clickOnOkButton();

                highlightCell.clickOnViewCellHistory();

                highlightCell.clickOnViewCellHistory();

                highlightCell.validateCloseCellHistory();

                validation.validateTrue(driver, highlightCell.isRedirectCellHistoryDisable());

                homeTab.ClickParaButton("see more");

                validation.validateTrue(driver, homeTab.isTextExpanded(uploadedData));

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify07_CommentCellFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify Comment cell functionality has been started");

                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                highlightCell.clickOnCellHistoryCell();

                highlightCell.rightClickOnCellHistoryCell();

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Comment");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comments"), "Comments");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getH4Text(uploadedData), uploadedData);
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getParaText(" Consol, Actual, Annual "), "Consol, Actual, Annual");

                validation.validateTextEquals(driver, homeTab.getParaText("As of Aug 26, 2024"), "As of Aug 26, 2024");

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
        public void verify08_EditCellFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "verify edit cell functionality has been started");
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                highlightCell.clickOnCellHistoryCell();

                highlightCell.rightClickOnCellHistoryCell();

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Edit");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit Cell"), "Edit Cell");

                highlightCell.enterEditCellValue(uploadedData+"Updated Text");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Save"), "Save");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Save");

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Changes saved successfully!"), "Changes saved successfully!");

                Thread.Sleep(5000);

                validation.validateTrue(driver, highlightCell.getUploadedDataList().Contains(uploadedData + "Updated Text"));

                
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify09_DeleteCellFunctionality()
        {
            try
            {


                NetLogger.Log(NetLogger.Severity.Information, "verify delete cell functionality has been started");
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                highlightCell.clickOnCellHistoryCell();

                highlightCell.rightClickOnCellHistoryCell();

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

                validation.validateFalse(driver, highlightCell.verifyCellPresent());

                validation.validateTrue(driver, highlightCell.iswrapTextIconDisabled());

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify10_DeleteCompany()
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
                dataPage.clickSwitchCompanyDropdown();
                dataPage.clickSearchCompany(companyName);
                Thread.Sleep(3000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(2000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(2000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(2000);

               // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify53_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify53_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify53_DeleteCompany");
        }

        [Test]
        public void verify11_DeleteAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), attibute_one);

                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

               // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                
                    driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(customAttr);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), customAttr);
                Thread.Sleep(2000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

               // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

               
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
