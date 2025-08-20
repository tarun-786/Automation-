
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
using static System.Runtime.InteropServices.JavaScript.JSType;
using QubitXSeleniumUIAutomationTest.Settings;
using AventStack.ExtentReports;
using QubitXSeleniumUIAutomationTest.Tests.Gx;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxValidationTest : BaseClass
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
        string versionName;
        GxFormulaManagementPage formulaManagementPage;
        string templateName;
        string attibute_one, attibute_two;
        GxVersionManagementPage versionManagementPage;
        GxValidationPage validationPage;
        private static GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;
        private static GxFileImportAndExtractionPage gxFileImportAndExtractionPage;
        private static GxMapAndAdjustmentPage gxMapAndAdjustmentPage;
        GxFormulaManagementPage gxAttributeManagementPage;
        GxDataPage dataPage;
        string attributeName = "";


        private static string colgateArExcelFinancials;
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
                // loginPage.loginWithCredentials("sampath@mailinator.com", "Sam@1411");
                loginPage.loginWithCredentials(config.UserName1, config.Password1);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                versionManagementPage = new GxVersionManagementPage(driver);
                formulaManagementPage = new GxFormulaManagementPage(driver);
                validationPage = new GxValidationPage(driver);
                gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);
                gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);
                gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);
                gxAttributeManagementPage = new GxFormulaManagementPage(driver);
                dataPage = new GxDataPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }


        [Test]
        public void verify01_CreateValuebasedValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateVersion");
            try
            {

                Thread.Sleep(15000);
                homeTab.clickOnHomeTab();
                Thread.Sleep(15000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(10000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);
                // homeTab.ClickButton("Add Custom Attribute");
                gxAttributeManagementPage.clickOnCustom();
                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                gxAttributeManagementPage.enterDescription(attibute_one);
                gxAttributeManagementPage.clickOnPeriodicDropdown();
                Thread.Sleep(2000);
                gxAttributeManagementPage.clickOnPeriodicOption();
                gxAttributeManagementPage.clickOnAggregateDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(3000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(10000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
               
                Thread.Sleep(10000);
                gxAttributeManagementPage.clickOnCustom();
                attibute_two = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_two);

                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                gxAttributeManagementPage.enterDescription(attibute_two);
                gxAttributeManagementPage.clickOnPeriodicDropdown();
                Thread.Sleep(2000);
                gxAttributeManagementPage.clickOnPeriodicOption();
                gxAttributeManagementPage.clickOnAggregateDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes");
                validationPage.clickOnSaveButton();
                Thread.Sleep(15000);
                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                
                homeTab.ClickSpanButton("Validation");
                Thread.Sleep(7000);
                validationPage.clickOnAttributesFilterButton();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                validationPage.clickOnAddValidationButton();
                homeTab.clickOnButton("Select");
                homeTab.ClickParaButton(" Greater Than ");
                validationPage.enterValidationFormula("40");
                validationPage.clickOnSaveButton();
                Thread.Sleep(4000);
                Thread.Sleep(3000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateVersion action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateVersion action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateVersion");
        }

        [Test]
        public void verify02_CreateFormulaBasedvalidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateValueBasedFormula");
            try
            {
                homeTab.ClickSpanButton("Validation");
                Thread.Sleep(5000);
                validationPage.clickOnAttributesFilterButton();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                validationPage.clickOnAddValidationButton();
                homeTab.clickOnButton("Select");
                homeTab.ClickParaButton(" Greater Than ");
                validationPage.clickOnFormulaRadioButton();
                validationPage.enterFormula("@Fn:sum");
                homeTab.ClickSpanButton(" SUM ");
                Thread.Sleep(5000);
                validationPage.enterFormulaBased("@At:" + attibute_two);
                Thread.Sleep(15000);
                homeTab.ClickSpanButton(attibute_two);
                Thread.Sleep(10000);
                validationPage.enterFormulaBasedValue("+20");
                homeTab.clickOnButton("Save");
                Thread.Sleep(4000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateValueBasedFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateValueBasedFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateValueBasedFormula");
        }

        [Test]
        public void verify03_EditValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditVersion");
            try
            {
                Thread.Sleep(15000);
                homeTab.ClickSpanButton("Validation");
                Thread.Sleep(8000);
                validationPage.clickOnAttributesFilterButton();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();

                validationPage.clickOnExpandButton();
                Thread.Sleep(2000);
                validationPage.clickOnEditButton();
                validationPage.enterFormulaBasedValue("+20");
                homeTab.clickOnButton("Save");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }

        [Test]
        public void verify04_AddCondition()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting AddCondition");
            try
            {
                Thread.Sleep(2000);
                attributeName = validationPage.getAttributeText();
                Thread.Sleep(5000);
                validationPage.clickOnAddValidationButton();
                Thread.Sleep(8000);
                homeTab.clickOnButton("Select");
                homeTab.ClickParaButton(" Equal To ");
                validationPage.enterValidationFormula("500");
                validationPage.clickOnSaveButton();
                Thread.Sleep(4000);
                

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddCondition");
        }

        [Test]
        public void verify05_AddConditionGreaterThanValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting AddCondition");
            try
            {
                attributeName = validationPage.getAttributeText();
                Thread.Sleep(5000);
                validationPage.clickOnAddValidationButton();
                homeTab.clickOnButton("Select");
                homeTab.ClickParaButton(" Greater Than ");
                validationPage.enterValidationFormula("500");
                validationPage.clickOnSaveButton();
                Thread.Sleep(4000);
                

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddCondition");
        }

        [Test]
        public void verify06_UploadFile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditVersion");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                gxNavigateToDataImportTabPage.getDivLocatorByText("Add Company");

                companyName = homeTab.enterCompanyName();
                Thread.Sleep(3000);
                gxNavigateToDataImportTabPage.clickCompanyAddButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getCompanyNameText(companyName), companyName);

                portfolioPage.clickOnFilterOption("COMPANY NAME");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();

                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + config.excelFilePath);

                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.ClickButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a4", "j23");

                Thread.Sleep(5000);

                gxFileImportAndExtractionPage.clickExtractButton();

                Thread.Sleep(20000);
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");
                Thread.Sleep(3000);
                dataPage.removeAttributes();
                Thread.Sleep(3000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(13);

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.enterValueToTemplateAttribute(13, attibute_one);

                Thread.Sleep(8000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(attibute_one);

                Thread.Sleep(7000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Confirm");

                NetLogger.Log(NetLogger.Severity.Information, "Clicked on Confirm button :: " + attibute_one);

                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                Thread.Sleep(3000);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }
        [Test]
        public void verify07_ViewAllMultiTags()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting ViewAllMultiTags");
            try
            {

                homeTab.ClickButton("Preview");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("View all multi-tags "), "View all multi-tags");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("View all multi-tags ");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }

        public void verify08_HighlightCells()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting HighlightCells");
            try
            {
                validation.validateTextEquals(driver, homeTab.getSpanText("Highlight Cells"), "Highlight Cells");
                gxMapAndAdjustmentPage.clickSideBarTooltip(1);
                validationPage.clickOnFiledLablingDropdown();

                gxNavigateToDataImportTabPage.getSpanLocatorByText(" Validation ");
                validationPage.clickOnCloseImage();
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditVersion action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }

        [Test]
        public void verify09_CellValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting CellValidation");
            try
            {
                Thread.Sleep(3000);
                gxMapAndAdjustmentPage.clickSideBarTooltip(1);
                validationPage.clickOnFiledLablingDropdown();
                gxNavigateToDataImportTabPage.getSpanLocatorByText(" Validation ");
                Thread.Sleep(5000);
                gxMapAndAdjustmentPage.clickExtractedAttribute(1, 1);
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Greater than"), "Greater than");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CellValidation action" + e.Message);
                Assert.Fail("Exception occuered in CellValidation action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditVersion");
        }

        [Test]
        public void verify10_CellValidationValues()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting CellValidationValues");
            try
            {
                gxMapAndAdjustmentPage.clickExtractedAttribute(1, 1);
                Thread.Sleep(2000);

                validation.validateTrue(driver, homeTab.getSpanText("USD").Contains("USD"));

                homeTab.ClickOnClose();
                Thread.Sleep(5000);
            }
            catch (Exception e)
            {
                homeTab.ClickOnClose();
                Thread.Sleep(5000);
                Assert.Fail("Exception occuered in CellValidationValues action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CellValidationValues action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CellValidationValues");
        }
        [Test]
        public void verify11_DeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {
                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.DeleteAllParsedFiles();
                
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");

                Thread.Sleep(2000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);

                Thread.Sleep(5000);

                templatePage.clickOnDeleteButton();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Yes");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }
        [Test]
        public void verify12_DeleteCompany()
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
                Thread.Sleep(5000);


            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyExcelDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyExcelDeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyExcelDeleteCompany");
        }



        [Test]
        public void verify13_deleteValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting deleteValidation");
            try
            {
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Validation");
                Thread.Sleep(5000);
                validationPage.clickOnAttributesFilterButton();

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();

                validationPage.clickOnExpandButton();
                Thread.Sleep(3000);
                validationPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(4000);
                validationPage.clickOnExpandButton();
                Thread.Sleep(3000);
                validationPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(4000);
                validationPage.clickOnExpandButton();
                Thread.Sleep(3000);
                validationPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(4000);
                validationPage.clickOnExpandButton();
                Thread.Sleep(3000);
                validationPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes");

               // validation.validateTextEquals(driver, homeTab.getSpanText("Condition Deleted Successfully"), "Condition Deleted Successfully");

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyEditVersion action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in deleteValidation action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending deleteValidation");
        }
        [Test]
        public void verify14_DeleteAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting DeleteAttributes");
            try
            {
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
                Thread.Sleep(5000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(8000);
                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
            }

            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteAttributes action" + e.Message);
                Assert.Fail("Exception occuered in DeleteAttributes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteAttributes");
        }


    }
}