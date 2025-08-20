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
using OpenQA.Selenium;
using AventStack.ExtentReports.Model;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxTemplateManagementTest : BaseClass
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
        List<String> customAttr, templates;
        GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;
        GxMapAndAdjustmentPage gxMapAndAdjustmentPage;
        GxDataPage dataPage;
        GxFormulaManagementPage formulaManagementPage;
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
                formulaManagementPage = new GxFormulaManagementPage(driver);
                gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_TempleteTab()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTempleteTab");
            try
            {

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");

                validation.validateTextEquals(driver, homeTab.getButtonText("Create Template"), "Create Template");

                validation.validateListEquals(driver, portfolioPage.getTableHeaders(), getPropertyList("TEMPLATE NAME,INDUSTRY TAG,CREATED BY,TIME STAMP"));

                validation.validateTextEquals(driver, homeTab.getDivText("Edit"), "EDIT");

                validation.validateTextEquals(driver, homeTab.getDivText("Delete"), "DELETE");

                validation.validateTextEquals(driver, homeTab.getDivText(" Download "), "DOWNLOAD");

                validation.validateTextEquals(driver, homeTab.getDivText("Enable/Disable"), "ENABLE/DISABLE");

                validation.validateTextEquals(driver, homeTab.getDivText("Action"), "ACTION");

                validation.validateTrue(driver, templatePage.getCreatedTempatevisibility());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTempleteTab action" + e.Message);
                Assert.Fail("Exception occuered in verifyTempleteTab action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTempleteTab");
        }

        [Test]
        public void verify02_EditAttributePane()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditAttributePane");
            try
            {

                homeTab.ClickButton("Create Template");

                validation.validateTextEquals(driver, homeTab.getDivText("Edit Attribute List"), "Edit Attribute List");

                validation.validateTextEquals(driver, homeTab.getDivText("List of Attributes"), "List of Attributes");

                validation.validateTextEquals(driver, homeTab.getDivText("Selected Attributes"), "Selected Attributes");

                validation.validateTextEquals(driver, homeTab.getDivText("No attributes selected. Click on an attribute from the list to add here."), "No attributes selected. Click on an attribute from the list to add here.");

                validation.validateTrue(driver, templatePage.isAttributeSearch());

                validation.validateTrue(driver, templatePage.isAttributevisibility());

                validation.validateTrue(driver, templatePage.isCrossButtonVisibility());

                templatePage.SelectAttributes();

                validation.validateTrue(driver, templatePage.isSelectedArrtibute());

                firstAttribute = templatePage.getSelectedFirstArrtibute();
                templatePage.moveSelectedAttribute();

                Thread.Sleep(5000);

                validation.validateTextNotEquals(driver, templatePage.getSelectedFirstArrtibute(), firstAttribute);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditAttributePane action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditAttributePane action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditAttributePane");
        }

        [Test]
        public void verify03_AddSynonyms()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddSynonyms");
            try
            {

                templatePage.clickOnCrossButton();
                Thread.Sleep(2000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.enterSynonymsName("Test Automation Synonyms");
                templatePage.clickAddSynonymsButton();

                validation.validateTextEquals(driver, homeTab.getLabelText("Test Automation Synonyms"), "Test Automation Synonyms");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddSynonyms action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddSynonyms action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddSynonyms");
        }

        [Test]
        public void verify04_CreateTemplete()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateTemplete");
            try
            {
                Thread.Sleep(3000);
                templatePage.ClickButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                Thread.Sleep(4000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(2000);

                validation.validateTrue(driver, templatePage.isDeleteButtonDisable());

                templatePage.mouseHoverOnDelete();
                Thread.Sleep(2000);
                validation.validateTrue(driver, homeTab.getDivText("This template is created by admin, cannot be deleted.").Contains("This template is created by admin, cannot be deleted."));

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateTemplete action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateTemplete action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateTemplete");
        }

        [Test]
        public void verify05_SaveAsDraftTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveAsDraftTemplate");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save as Draft");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Saved as draft"), "Saved as draft");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveAsDraftTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveAsDraftTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveAsDraftTemplate");
        }

        [Test]
        public void verify06_SaveAsDraftTemplateInCancel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveAsDraftTemplateInCancel");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");

                templatePage.clickCrossTemplateButton();
                homeTab.ClickSpanButton("Save as Draft");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved as draft"), "Saved as draft");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveAsDraftTemplateInCancel action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveAsDraftTemplateInCancel action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveAsDraftTemplateInCancel");
        }

        [Test]
        public void verify07_SaveTemplateInCancel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveTemplateInCancel");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.clickCrossTemplateButton();
                templatePage.clickOnSaveButton();

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveTemplateInCancel action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveTemplateInCancel action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveTemplateInCancel");
        }

        [Test]
        public void verify08_DiscardTemplateInCancel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDiscardTemplateInCancel");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");

                templatePage.clickCrossTemplateButton();

                validation.validateTextEquals(driver, templatePage.getDeleteText(), "Delete");

                templatePage.clickOnDiscardButton();

                validation.validateTextEquals(driver, homeTab.getButtonText("Create Template"), "Create Template");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDiscardTemplateInCancel action" + e.Message);
                Assert.Fail("Exception occuered in verifyDiscardTemplateInCancel action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDiscardTemplateInCancel");
        }

        [Test]
        public void verify09_EditTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditTemplate");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnEditButton();
                Thread.Sleep(10000);
                templateName = templatePage.editTemplateName("Test Updated Template");

                validation.validateTextEquals(driver, homeTab.getSpanText("Click on any synonym to view its metadata"), "Click on any synonym to view its metadata");

                Thread.Sleep(2000);

                templatePage.ClickButton("Save");

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");   

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditTemplate");
        }

        [Test]
        public void verify10_CreatedTemplateInMA()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreatedTemplateInMA");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                firstAttribute = templatePage.getSelectedFirstArrtibute();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(4000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(4000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                Thread.Sleep(2000);
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(5000);
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\financialdata.xlsx");
                Thread.Sleep(5000);

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains("Extraction"));

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains(companyName));

                homeTab.clickOnButton("Add Table");
                gxFileImportAndExtractionPage.setCellPoints("c3", "o8");

                validation.validateTrue(driver, homeTab.checkImportedSheetRange());

                homeTab.clickOnExtract();

                Thread.Sleep(30000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                gxMapAndAdjustmentPage.clickTemplateAttribute(4);
                NetLogger.Log(NetLogger.Severity.Information, "before1*******************" + gxNavigateToDataImportTabPage.getSpanText(firstAttribute));
                NetLogger.Log(NetLogger.Severity.Information, "before1 Attributes*******************" + firstAttribute);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(firstAttribute);
                NetLogger.Log(NetLogger.Severity.Information, "before2*******************" + gxNavigateToDataImportTabPage.getSpanText(firstAttribute));
                validation.validateTrue(driver, gxNavigateToDataImportTabPage.getSpanText(firstAttribute).Contains(firstAttribute));
                NetLogger.Log(NetLogger.Severity.Information, "After*******************" + gxNavigateToDataImportTabPage.getSpanText(firstAttribute));

                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                gxFileImportAndExtractionPage.clickDeleteImportedFileButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(10000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreatedTemplateInMA action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreatedTemplateInMA action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreatedTemplateInMA");
        }

        [Test]
        public void verify11_DownloadTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDownloadTemplate");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);
                templatePage.clickOnDownloadButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, templatePage.getFileDownloaded(), "File Downloaded Successfully");

                homeTab.ClickSpanButton("Ok");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDownloadTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDownloadTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDownloadTemplate");
        }

        [Test]
        public void verify12_EnableAndDisableTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEnableAndDisableTemplate");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickDisableTemplateButton();
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateFalse(driver, templatePage.isEnable());

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(5000);
                homeTab.uploadFile(BASE_DIR + config.VersionComparisionFilePath);
                Thread.Sleep(5000);

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains("Extraction"));

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains(companyName));

                homeTab.clickOnButton("Add Table");
                gxFileImportAndExtractionPage.setCellPoints("d4", "i10");

                validation.validateTrue(driver, homeTab.checkImportedSheetRange());

                homeTab.clickOnExtract();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + templatePage.checkTemplateDisplayed(templateName));
                Thread.Sleep(3000);
                validation.validateFalse(driver, templatePage.checkTemplateDisplayed(templateName));

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickSideBarTooltip(6);

                validation.validateFalse(driver, templatePage.isDisableTemplatesInSetting());

                templatePage.clickEnableDisableAllTemplateButtonOn();
                gxMapAndAdjustmentPage.clickSideBarTooltipCloseIcon();
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + templatePage.checkTemplateDisplayed(templateName));

                validation.validateTrue(driver, templatePage.checkTemplateDisplayed(templateName));

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                homeTab.ClickOnClose();
                Thread.Sleep(2000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Template Management");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                Thread.Sleep(2000);
                portfolioPage.clickOnFilterButton();
                templatePage.clickEnableTemplateButton();
                Thread.Sleep(8000);
                
                validation.validateTrue(driver, templatePage.isEnable());

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.clickOnEditImportedFileButton();
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + templatePage.checkTemplateDisplayed(templateName));

                validation.validateTrue(driver, templatePage.checkTemplateDisplayed(templateName));

                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                templatePage.clickOnDeleteImportedFileButton();
                homeTab.ClickSpanButton("Yes");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                Thread.Sleep(2000);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEnableAndDisableTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEnableAndDisableTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEnableAndDisableTemplate");
        }

        [Test]
        public void verify13_DisableTemplateForCompletedExcel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDisableTemplateForCompletedExcel");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                homeTab.ClickButton("Create Template");
                firstAttribute = "Net Profit";
                templatePage.enterSearchAttribute(Keys.Clear + firstAttribute);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(firstAttribute);
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(4000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(2000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("CompanyTestAutomation");
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                homeTab.ClickSpanButton("Data Import");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                if (templatePage.getCompletedLabel().Trim() != "Completed")
                {
                    templatePage.clickOnEditImportedFileButton();
                    Thread.Sleep(5000);
                    homeTab.ClickButton("Submit");
                    Thread.Sleep(5000);
                }
                validation.validateTextEquals(driver, templatePage.getCompletedLabel().Trim(), "Completed");

                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                templatePage.clickOnEditImportedFileButton();
                homeTab.ClickButton("Edit");
                homeTab.ClickButton("Confirm");
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + templatePage.checkTemplateDisplayed(templateName));
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);
                Thread.Sleep(8000);
                //gxMapAndAdjustmentPage.clickTemplateDropdown();

                // Thread.Sleep(5000);
                //  gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);

                dataPage.enterAttributeIntoCell(5, firstAttribute + Keys.Enter);
                Thread.Sleep(5000);
                // gxNavigateToDataImportTabPage.clickOnMappedLocatorByText(firstAttribute);
                NetLogger.Log(NetLogger.Severity.Information, "before2*******************" + dataPage.getMappedAttribute(firstAttribute));
                validation.validateTrue(driver, dataPage.getMappedAttribute(firstAttribute).Contains(firstAttribute));
                // NetLogger.Log(NetLogger.Severity.Information, "After*******************" + gxNavigateToDataImportTabPage.getSpanText(firstAttribute));

                homeTab.ClickButton("Submit");
                Thread.Sleep(15000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                dataPage.selectPeriodType();
                homeTab.ClickSpanButton(" Monthly ");
                Thread.Sleep(2000);

                dataPage.clickOnApplyButton();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText(firstAttribute).Trim(), firstAttribute);
                homeTab.ClickSpanButton("Data Import");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.clickOnEditImportedFileButton();
                homeTab.ClickButton("Edit");
                homeTab.ClickButton("Confirm");
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");

                Thread.Sleep(2000);
                dataPage.removeAttributes();
                Thread.Sleep(2000);
                dataPage.enterAttributeIntoCell(4, "Gross Profit" + Keys.Enter);
                Thread.Sleep(3000);
                homeTab.ClickButton("Submit");
                Thread.Sleep(15000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickEnableTemplateButton();
                Thread.Sleep(8000);
                
                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(3000);
                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDisableTemplateForCompletedExcel action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplateForCompletedExcel action" + e.Message);
                homeTab.ClickButton("Submit");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisableTemplateForCompletedExcel");
        }

        [Test]
        public void verify14_DeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(2000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDeleteTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }

        [Test]
        public void verify15_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                deleteCompany(templatePage, companyName);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }

        [Test]
        public void verify16_BetaBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyBetaBulkupload");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");

                validation.validateTextEquals(driver, homeTab.getDivText(" Supporting Documents").Trim(), "Supporting Documents");

                validation.validateTextEquals(driver, homeTab.getDivText(" Get All Templates ").Trim(), "Get All Templates");

                validation.validateTextEquals(driver, homeTab.getDivText(" Upload ").Trim(), "Upload");

                homeTab.clickOnButton(" Supporting Documents");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Attributes").Trim(), "Attributes");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Company List ").Trim(), "Company List");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Contact List ").Trim(), "Contact List");

                validation.validateTextEquals(driver, homeTab.getSpanText(" General Details ").Trim(), "General Details");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Global Attributes ").Trim(), "Global Attributes");

                validation.validateTextEquals(driver, homeTab.getSpanText(" Transactions ").Trim(), "Transactions");

                homeTab.clickOnButton(" Get All Templates ");

                validation.validateTrue(driver,ContainsAll( generalDetailsPage.getGetAllTemplateItems(), getPropertyList("Attributes,Contacts,Extended General Details,Financials,General Details,Global Attributes,Profile,Qualitative Analysis,Security Data,Template,Transactions")));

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
        public void verify17_DownloadTemplateBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDownloadTemplateBulkupload");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Get All Templates ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnGetAllTemplateItems("Template");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDownloadTemplateBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyDownloadTemplateBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDownloadTemplateBulkupload");
        }

        [Test]
        public void verify18_TemplateBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTemplateBulkupload");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                customAttr = generalDetailsPage.enterCustomAttributesInExcelForTemplate(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes Template.xlsx");
                generalDetailsPage.clickOnUploadsItems("Attributes");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Bulk Import Attributes Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnButton(" Upload ");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Attributes updated to system successfully"), "Attributes updated to system successfully");
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(2000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                templates = generalDetailsPage.addAttributesInTemplateExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Template Bulk Import Template.xlsx", customAttr);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Template");

                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Template Bulk Import Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                //validation.validateTextEquals(driver, homeTab.getSpanText("Template Updated Successfully"), "Template Updated Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTemplateBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyTemplateBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTemplateBulkupload");
        }

        [Test]
        public void verify19_UploadedTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedTemplate");
            try
            {
                for (int i = 0; i < templates.Count; i++)
                {
                    portfolioPage.clickOnPortfolioTab();
                    homeTab.clickOnButton("Gx Settings");
                    Thread.Sleep(5000);
                    homeTab.ClickSpanButton("Template Management");
                    Thread.Sleep(2000);
                    portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter(templates[i]);
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(2000);

                    validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templates[i]);

                    templatePage.clickOnDeleteButton();
                    homeTab.ClickSpanButton("Yes");

                    //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedTemplate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedTemplate");
        }

        [Test]
        public void verify20_UploadedAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedAttribute");
            try
            {
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Attribute Management");

                for (int i = 0; i < customAttr.Count; i++)
                {

                    Thread.Sleep(5000);
                    portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                    Thread.Sleep(5000);

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter(customAttr[i]);
                    Thread.Sleep(5000);
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(5000);

                    validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), customAttr[i]);

                    formulaManagementPage.clickOnDeleteButton();
                    homeTab.ClickSpanButton("Yes, Delete");

                    // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedAttribute");
        }

    }
}
