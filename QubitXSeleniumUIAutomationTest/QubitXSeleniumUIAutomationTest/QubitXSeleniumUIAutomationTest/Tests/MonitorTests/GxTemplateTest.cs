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
using System.Collections;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System.Runtime.Intrinsics.X86;
using SharpCompress.Common;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxTemplateTest : BaseClass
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
        string companyName;
        GxTemplatePage templatePage;
        string templateName;
        string firstAttribute;
        GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;
        GxMapAndAdjustmentPage gxMapAndAdjustmentPage;
        GxFileImportAndExtractionPage gxFileImportAndExtractionPage;
        GxDataPage dataPage;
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
                gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);
                gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);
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
                
                Thread.Sleep(5000);

                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("Template"), "Template");

                homeTab.ClickSpanButton("Template");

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


                homeTab.ClickSpanButton("Template");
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
                Thread.Sleep(2000);
                templatePage.ClickButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(3000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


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
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save as Draft");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved as draft"), "Saved as draft");

                Thread.Sleep(4000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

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
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");

                templatePage.clickCrossTemplateButton();

                validation.validateTextEquals(driver, templatePage.getDeleteText(), "Delete");

                validation.validateTextEquals(driver, templatePage.getSaveAsDraftText(), "Save as Draft");

                validation.validateTextEquals(driver, templatePage.getSaveText(), "Save");

                validation.validateTextEquals(driver, templatePage.getDiscardText(), "Discard");

                validation.validateTrue(driver, templatePage.isCrossButtonInDeleteVisibility());

                templatePage.clickOnSaveDraftButton();
                Thread.Sleep(5000);
                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved as draft"), "Saved as draft");

                validation.validateTextEquals(driver, templatePage.getCreatedTempateInDraft(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                Thread.Sleep(2000);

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
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveAsDraftTemplateInCancel");
            try
            {
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.clickCrossTemplateButton();
                templatePage.clickOnSaveButton();

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveAsDraftTemplateInCancel action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveAsDraftTemplateInCancel action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveAsDraftTemplateInCancel");
        }

        [Test]
        public void verify08_DiscardTemplateInCancel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDiscardTemplateInCancel");
            try
            {
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");

                templatePage.clickCrossTemplateButton();

                validation.validateTextEquals(driver, templatePage.getDeleteText(), "Delete");

                templatePage.clickOnDiscardButton();
                Thread.Sleep(2000);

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
                templatePage.ClickButton("Save");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(3000);
                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditTemplate");
        }

        [Test]
        public void verify10_CreatedTemplateInMA()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreatedTemplateInMA");
            try
            {
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                firstAttribute = templatePage.getSelectedFirstArrtibute();
                templatePage.clickOnCrossButton();
                Thread.Sleep(10000);
                templateName = templatePage.enterTemplateName("Test Template");
                templatePage.ClickButton("Save");
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Data Import");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\financialdata.xlsx");
                Thread.Sleep(5000);

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains("Extraction"));

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains(companyName));

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("c3", "o8");
                Thread.Sleep(3000);

                validation.validateTrue(driver, homeTab.checkImportedSheetRange());

                homeTab.clickOnExtract();

                Thread.Sleep(20000);

                validation.validateTrue(driver, homeTab.getMapAdjustHeaderText().Contains("Map & Adjust"));
                NetLogger.Log(NetLogger.Severity.Information, "template name**************************" + templatePage.selectedTemplatedInDropdown());
                //validation.validateTextEquals(driver, templatePage.selectedTemplatedInDropdown(),templateName);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + gxNavigateToDataImportTabPage.getSpanText(templateName));

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(3);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickOnFirstExtractedAttibute();
               
                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, templatePage.isDeleteButtonDisable());

                templatePage.mouseHoverOnDelete();

                validation.validateTrue(driver, homeTab.getDivText("This template is in use, cannot be deleted.").Contains("This template is in use, cannot be deleted."));

                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(5000);

                gxFileImportAndExtractionPage.clickDeleteImportedFileButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreatedTemplateInMA action" + e.Message);
                homeTab.ClickOnClose();
                Assert.Fail("Exception occuered in verifyCreatedTemplateInMA action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreatedTemplateInMA");
        }

        [Test]
        public void verify11_DownloadTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditTemplate");
            try
            {

                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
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
                Thread.Sleep(2000);
                templatePage.clickOnDownloadButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, templatePage.getFileDownloaded(), "File Downloaded Successfully");

                homeTab.ClickSpanButton("Ok");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditTemplate");
        }

        [Test]
        public void verify12_DisableTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDisableTemplate");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickEnableDisableButton();
                Thread.Sleep(10000);
                
                homeTab.ClickSpanButton("Data Import");
                homeTab.uploadFile(BASE_DIR + config.VersionComparisionFilePath);
                Thread.Sleep(5000);

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains("Extraction"));

                validation.validateTrue(driver, homeTab.getExtractionHeaderText().Contains(companyName));

                homeTab.ClickButton("Add Table");
                gxFileImportAndExtractionPage.setCellPoints("d5", "i10");

                validation.validateTrue(driver, homeTab.checkImportedSheetRange());

                homeTab.clickOnExtract();
                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();
                NetLogger.Log(NetLogger.Severity.Information, "template name in MA**************************" + templatePage.checkTemplateDisplayed(templateName));

                validation.validateFalse(driver, templatePage.checkTemplateDisplayed(templateName));

                homeTab.ClickOnClose();
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                portfolioPage.clickOnFilterButton();
                templatePage.clickEnableDisableButton();
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(templateName);
                templatePage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDisableTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisableTemplate");
        }

        [Test]
        public void verify13_DeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {

                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");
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
                templatePage.clickOnDeleteButton();

                validation.validateTextEquals(driver, templatePage.getDeleteText(), "Delete");

                validation.validateTextEquals(driver, homeTab.getSpanText("Yes"), "Yes");

                validation.validateTextEquals(driver, homeTab.getSpanText("No"), "No");

                validation.validateTextEquals(driver, homeTab.getDivText(" Are you sure you want to delete? "), "Are you sure you want to delete?");

                homeTab.ClickSpanButton("No");
                Thread.Sleep(2000);

                validation.validateFalse(driver, templatePage.isDeleteTextVisibility());

                templatePage.clickOnDeleteButton();

                validation.validateTextEquals(driver, templatePage.getDeleteText(), "Delete");

                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }

        [Test]
        public void verify14_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDisableTemplate");
            try
            {
                deleteCompany(templatePage, companyName);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDisableTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisableTemplate");
        }
    }
}
