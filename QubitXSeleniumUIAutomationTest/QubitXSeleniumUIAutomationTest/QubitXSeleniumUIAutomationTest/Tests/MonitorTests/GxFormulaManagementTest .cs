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
using AventStack.ExtentReports.Model;
using SharpCompress.Common;
using OpenQA.Selenium;
using Microsoft.VisualBasic;
using MongoDB.Driver;
using AventStack.ExtentReports.Gherkin.Model;
using QubitXSeleniumUIAutomationTest;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxFormulaManagementTest : BaseClass
    {
        Verification validation = new Verification();
        private static Dictionary<string, string> dataObjects = null;
        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;
        private static string filePath;

        public static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        public static string DataFile { get => dataFile; set => dataFile = value; }
        public string DataStore { get => dataStore; set => dataStore = value; }
        GxPortfolioPage portfolioPage;
        GxHomeTabPage homeTab;
        GxProfilePage profilePage;
        GxDataPage dataPage;
        String companyName, companyOne_Name, companyTwo_Name, companyThree_Name, companyFour_Name;
        GxTemplatePage templatePage;
        GxFormulaManagementPage formulaManagementPage;
        GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;
        GxFileImportAndExtractionPage gxFileImportAndExtractionPage;
        GxMapAndAdjustmentPage gxMapAndAdjustmentPage;

        String templateName, attribute_tag;
        String attribute_one, attribute_two, attribute_three, lblFormula;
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
                formulaManagementPage = new GxFormulaManagementPage(driver);
                gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);
                gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);
                gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);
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
        public void verify01_AdminSettingsTab()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAdminSettingsTab");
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

                validation.validateTrue(driver, ContainsAll(formulaManagementPage.getAdminSettingsTabList(), getPropertyList("Attribute Management,Template Management,Version Management,Formula Management,Validation,Bulk Upload,Bulk Upload(Beta),Qualitative Analysis,Contact Management,Email Centre,Parsing Settings,Transactions,File Manager,Data Collection,IDP,Configurations,Data - Sync")));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAdminSettingsTab action" + e.Message);
                Assert.Fail("Exception occuered in verifyAdminSettingsTab action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAdminSettingsTab");
        }

        [Test]
        public void verify02_FormulaManagementTab()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyFormulaManagementTab");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Formula Management");

                validation.validateTextEquals(driver, homeTab.getDivText("Add Formula"), "Add Formula");

                validation.validateTrue(driver, ContainsAll(formulaManagementPage.getTableHeadersList(), getPropertyList("NAME,FORMULA,ATTRIBUTE TAG,COMPANIES,DESCRIPTION")));

                homeTab.clickOnButton("Add Formula");

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

                homeTab.clickOnButton("Cancel");
                Thread.Sleep(5000);

                validation.validateFalse(driver, formulaManagementPage.checkAddFormulaLabelText("Add Formula"));

                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton(" Add Formula  ");

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

                validation.validateTextEquals(driver, homeTab.getLabelText("FORMULA FOR"), "FORMULA FOR *");

                validation.validateTextEquals(driver, homeTab.getDivText("FORMULA"), "FORMULA*");

                validation.validateTextEquals(driver, homeTab.getLabelText(" Mark as Default"), "MARK AS DEFAULT");

                validation.validateTextEquals(driver, homeTab.getLabelText("APPLICABLE COMPANIES"), "APPLICABLE COMPANIES");

                validation.validateTextEquals(driver, homeTab.getLabelText("Description"), "DESCRIPTION");

                validation.validateTextEquals(driver, homeTab.getDivText("FORMULA CALCULATOR"), "FORMULA CALCULATOR\r\nEvaluate");

                validation.validateTextEquals(driver, homeTab.getDivText("Cancel"), "Cancel");

                validation.validateTextEquals(driver, homeTab.getDivText("Save"), "Save");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyFormulaManagementTab action" + e.Message);
                Assert.Fail("Exception occuered in verifyFormulaManagementTab action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyFormulaManagementTab");
        }

        [Test]
        public void verify03_AddFormulaWithoutDescriptionField()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddFormulaWithoutDescriptionField");

            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_one = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_one);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(20000);
                NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + attribute_one);
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(15000);
                attribute_two = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_two);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributetwocreated" + attribute_two);
                Thread.Sleep(4000);

                driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Add Formula  ");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

                formulaManagementPage.enterFormulaFor(attribute_one);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(attribute_one);
                formulaManagementPage.enterFormula("@At:" + attribute_one);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(attribute_one);
                formulaManagementPage.enterFormula("+");
                formulaManagementPage.enterFormula("@At:" + attribute_two);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(attribute_two);
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(2000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");

                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddFormulaWithoutDescriptionField action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddFormulaWithoutDescriptionField action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddFormulaWithoutDescriptionField");


        }

        [Test]
        public void verify04_createFormulaForSingleCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting createFormulaForSingleCompany");
            try
            {
                Thread.Sleep(20000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(15000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                //validation.validateTextEquals(driver, portfolioPage.getCompanyCreatedSuccessToast(), "Company Created Successfully");

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                /*formulaManagementPage.clickOnAddAttribute();
                 Thread.Sleep(5000);
                 formulaManagementPage.clickOnCustom();
                 attribute_one = formulaManagementPage.enterAttributeName();
                 homeTab.clickOnButton("Select Attribute Tag");
                 Thread.Sleep(2000);
                 homeTab.ClickSpanButton(" Income Statement ");
                 formulaManagementPage.enterDescription(attribute_one);
                 formulaManagementPage.clickOnPeriodicityDropdown();
                 Thread.Sleep(2000);
                 formulaManagementPage.clickOnPeriodicOption();
                 formulaManagementPage.clickOnAggregationDropdown();
                 Thread.Sleep(2000);
                 homeTab.ClickSpanButton(" Yes ");
                 Thread.Sleep(5000);
                 formulaManagementPage.clickOnAttributeSave();
                 Thread.Sleep(2000);
                 NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + attribute_one);


                 driver.Navigate().Refresh();
                 Thread.Sleep(5000);
                 formulaManagementPage.clickOnAddAttribute();
                 Thread.Sleep(5000);
                 formulaManagementPage.clickOnCustom();
                 attribute_two = formulaManagementPage.enterAttributeName();
                 homeTab.clickOnButton("Select Attribute Tag");
                 Thread.Sleep(2000);
                 homeTab.ClickSpanButton(" Income Statement ");
                 formulaManagementPage.enterDescription(attribute_two);
                 formulaManagementPage.clickOnPeriodicityDropdown();
                 Thread.Sleep(2000);
                 formulaManagementPage.clickOnPeriodicOption();
                 formulaManagementPage.clickOnAggregationDropdown();
                 Thread.Sleep(2000);
                 homeTab.ClickSpanButton(" Yes ");
                 Thread.Sleep(2000);
                 formulaManagementPage.clickOnAttributeSave();
                 Thread.Sleep(2000);
                 NetLogger.Log(NetLogger.Severity.Information, "attributetwocreated" + attribute_two);
                 Thread.Sleep(4000);

                 driver.Navigate().Refresh();*/

                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(4000);
                homeTab.clickOnButton(" Add Formula  ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");
                Thread.Sleep(3000);
                formulaManagementPage.enterFormulaFor(attribute_two);
                homeTab.ClickSpanButton(attribute_two);
                formulaManagementPage.enterFormula("@At:" + attribute_one);
                homeTab.ClickSpanButton(attribute_one);
                formulaManagementPage.enterFormula("+");
                formulaManagementPage.enterFormula("@At:" + attribute_two);
                homeTab.ClickSpanButton(attribute_two);
                Thread.Sleep(4000);
                formulaManagementPage.clickOnApplicableCompaniesDropdown();
                Thread.Sleep(2000);
                portfolioPage.clickOnSelectAllOption();
                formulaManagementPage.enterApplicableCompanyName(companyName);
                homeTab.clickOnLabelText(companyName);
                Thread.Sleep(4000);
                //homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(2000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");

                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaCompanyLabelText(), companyName);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in createFormulaForSingleCompany action" + e.Message);
                Assert.Fail("Exception occuered in createFormulaForSingleCompany action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending createFormulaForSingleCompany");
        }
        [Test]
        public void verify05_DeleteCompanyCreatedForSingleCompanyFormula()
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
                Thread.Sleep(5000);
                portfolioPage.enterSearchNameInFilter(companyName);
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterButton();
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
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

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify53_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify53_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify53_DeleteCompany");
        }
        [Test]
        public void verify06_DeleteFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteFormulas");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("NAME");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                Thread.Sleep(5000);
                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Confirm");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Confirm");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteFormulas");
        }

        [Test]
        public void verify07_DeleteAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(10000);
                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateValueBasedFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateValueBasedFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");
        }

        [Test]
        public void verify08_CreateFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateFormula");
            try
            {
               
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_one = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_one);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(10000);
                NetLogger.Log(NetLogger.Severity.Information, "Attributeonecreated " + attribute_one);

                Thread.Sleep(5000);
                homeTab.clickOnButton("Back");
                Thread.Sleep(10000);
                formulaManagementPage.clickOnCustom();
                attribute_two = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_two);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(10000);
                NetLogger.Log(NetLogger.Severity.Information, "Attributetwocreated " + attribute_two);

                homeTab.clickOnButton("Back");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_three = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_three);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                NetLogger.Log(NetLogger.Severity.Information, "Attributethreecreated " + attribute_three);
                Thread.Sleep(10000);

                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Add Formula  ");
                Thread.Sleep(2000);
                formulaManagementPage.enterFormulaFor(attribute_one);
                Thread.Sleep(3000);
                homeTab.ClickSpanButton(attribute_one);
                Thread.Sleep(2000);
                formulaManagementPage.enterFormula("@At:" + attribute_two);
                homeTab.ClickSpanButton(attribute_two);
                formulaManagementPage.enterFormula("+");
                formulaManagementPage.enterFormula("@At:" + attribute_three);
                homeTab.ClickSpanButton(attribute_three);
                Thread.Sleep(4000);
                formulaManagementPage.enterDescriptionForFormula(attribute_one + " Description");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnFormulaDescription();
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(3000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");


                lblFormula = formulaManagementPage.getCreatedFormulaText();
                NetLogger.Log(NetLogger.Severity.Information, lblFormula);
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaCompanyLabelText(), "All");

                Thread.Sleep(5000);

                portfolioPage.clickOnPortfolioTab();

                portfolioPage.clickOnCreatedCompany();
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Import"), "Import");

                gxFileImportAndExtractionPage.handleFileImport(BASE_DIR + config.excelOverridenFilePath);

                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Auto Detect Table"), "Auto Detect Table");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Add Table"), "Add Table");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                homeTab.clickOnButton("Add Table");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.setCellPoints("a4", "j23");
                Thread.Sleep(5000);
                gxFileImportAndExtractionPage.clickExtractButton();
                Thread.Sleep(15000);

                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.clickTemplateDropdown();
                Thread.Sleep(2000);
                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");

                Thread.Sleep(8000);

                dataPage.removeAttributes();
                homeTab.ClickButton("Save");
                Thread.Sleep(8000);
                dataPage.enterAttributeIntoCell(9, attribute_two);
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("Find");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton(attribute_two);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(8000);
                dataPage.enterAttributeIntoCell(10, attribute_three);
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Find");
                Thread.Sleep(10000);
                homeTab.ClickSpanButton(attribute_three); ;
                Thread.Sleep(3000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(5000);
                dataPage.enterAttributeIntoCell(8, attribute_three + Keys.Enter);
                Thread.Sleep(5000);
                homeTab.ClickButton("Save");
                Thread.Sleep(8000);
                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();
                gxMapAndAdjustmentPage.clickDropdown(3, 2, "Period");
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Quarterly");
                gxMapAndAdjustmentPage.clickDropdown(5, 2, "Unit");
                gxNavigateToDataImportTabPage.getSpanLocatorByText("Actual");
                gxMapAndAdjustmentPage.clickDropdown(6, 2, "Currency");
                gxNavigateToDataImportTabPage.getParagraphLocatorByText("United States Dollar");
                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();
                homeTab.ClickButton("Submit");
                Thread.Sleep(20000);

                validation.validateTextEquals(driver, formulaManagementPage.getDataImportStatusText(), "Completed");

                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                dataPage.clickOnCalenderIcon();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" 2012 ");
                Thread.Sleep(2000);
                dataPage.clickOnMonthDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" July ");
                Thread.Sleep(2000);
                homeTab.ClickPerfectSpanButton("30");
                Thread.Sleep(2000);
                dataPage.clickOnCalenderOk();
                Thread.Sleep(2000);
                dataPage.selectPeriodType();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton(" Quarterly ");
                Thread.Sleep(3000);
                dataPage.selectCurrency();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Actual ");
                dataPage.clickOnApplyButton();
                Thread.Sleep(10000);

                validation.validateTrue(driver, gxMapAndAdjustmentPage.checkFormulaIcon());

                validation.validateTextEquals(driver, homeTab.getSpanText(attribute_one), attribute_one);


                NetLogger.Log(NetLogger.Severity.Information, "Waiting for file extraction to complete");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateFormula");
        }

        [Test]
        public void verify09_DrillDown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDrillDown");
            try
            {
                Thread.Sleep(15000);
                dataPage.clickOnDataTab();
                Thread.Sleep(5000);
                validation.validateTrue(driver, gxMapAndAdjustmentPage.checkFormulaIcon());
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getSpanText(attribute_one), attribute_one);
                Thread.Sleep(5000);
                formulaManagementPage.clickOnFormulaValue(attribute_one);
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getSpanText("Cell History"), "Cell History");

                validation.validateTextEquals(driver, homeTab.getSpanText("Drilldown"), "Drilldown");

                validation.validateTextEquals(driver, homeTab.getSpanText("Comment"), "Comment");

                homeTab.ClickSpanButton("Drilldown");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Drill Down"), "Drill Down");

                validation.validateTextEquals(driver, homeTab.getSpanText(attribute_one), attribute_one);

                validation.validateTextEquals(driver, formulaManagementPage.getFormulaText(), lblFormula);

                validation.validateTextEquals(driver, formulaManagementPage.getSumOfFormulaValues(), formulaManagementPage.getFormulaValue(attribute_one));

                validation.validateTrue(driver, formulaManagementPage.checkEditCellHistoryIcon());

                validation.validateTrue(driver, formulaManagementPage.checkDownloadCellHistoryIcon());

                validation.validateTrue(driver, formulaManagementPage.checkViewCellHistoryIcon());
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDrillDown action" + e.Message);
                Assert.Fail("Exception occuered in verifyDrillDown action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDrillDown");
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
                homeTab.ClickSpanButton("Data Import");
                Thread.Sleep(1000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                templatePage.DeleteAllParsedFiles();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                
                Thread.Sleep(3000);
                dataPage.clickSwitchCompanyDropdown();
                dataPage.clickSearchCompany(companyName);

                Thread.Sleep(3000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(2000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(2000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify_DeleteCompany");
        }


        [Test]
        public void verify11_CreateSUMBasedFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateSUMBasedFormula");
            try
            {
                driver.Navigate().Refresh();
                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");
                Thread.Sleep(5000);

                Thread.Sleep(10000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(10000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                /*formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_one = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_one);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + attribute_one);


                driver.Navigate().Refresh();*/

                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                homeTab.clickOnButton(" Add Formula  ");
                Thread.Sleep(3000);
                formulaManagementPage.enterFormulaFor(attribute_two);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(attribute_two);
                formulaManagementPage.enterFormula("@Fn:sum");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" SUM ");
                formulaManagementPage.enterFormulaBased("@At:" + attribute_two);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(attribute_two);
                formulaManagementPage.enterFormulaBasedValue("+20");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnFormulaDescription();
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(2000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");

                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_two);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateSUMBasedFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateSUMBasedFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateSUMBasedFormula");
        }
        [Test]
        public void verify12_EditFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditFormula");
            try
            {
                Thread.Sleep(10000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(10000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnEditButton();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Edit Formula"), "Edit Formula");

                formulaManagementPage.enterFormula("+20");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnFormulaDescription();
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(2000);
                homeTab.ClickButton("Confirm");
                Thread.Sleep(2000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditFormula");
        }
        [Test]
        public void verify13_DeleteFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteFormula");
            try
            {
                Thread.Sleep(10000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(10000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Confirm");
                Thread.Sleep(4000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteFormula");
        }
        [Test]
        public void verify14_DeleteAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {

                Thread.Sleep(10000);
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_three);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");
                Thread.Sleep(5000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");
        }

        [Test]
        public void verify15_CreateFormulaForAllEntitiesWithoutDefault()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");

            try
            {
                Thread.Sleep(20000);
                homeTab.clickOnHomeTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(4000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_one = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_one);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated " + attribute_one);


                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnAddAttribute();
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                attribute_two = formulaManagementPage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attribute_two);
                formulaManagementPage.clickOnPeriodicityDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregationDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                Thread.Sleep(2000);
                formulaManagementPage.clickOnAttributeSave();
                Thread.Sleep(2000);
                NetLogger.Log(NetLogger.Severity.Information, "attributetwocreated " + attribute_two);
                Thread.Sleep(4000);

                driver.Navigate().Refresh();

                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(4000);
                homeTab.clickOnButton(" Add Formula  ");

                validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

                formulaManagementPage.enterFormulaFor(attribute_one);
                Thread.Sleep(4000);
                homeTab.ClickSpanButton(attribute_one);
                formulaManagementPage.enterFormula("@At:" + attribute_one);
                homeTab.ClickSpanButton(attribute_one);
                formulaManagementPage.enterFormula("+");
                formulaManagementPage.enterFormula("@At:" + attribute_two);
                homeTab.ClickSpanButton(attribute_two);
                Thread.Sleep(4000);
                homeTab.clickOnButton("Save");
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaCompanyLabelText(), "All");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");

        }

        [Test]
        public void verify16_CreateSecondFormulaForAllEntitiesWithOverride()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateSecondFormulaForAllEntitiesWithOverride");

            driver.Navigate().Refresh();
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            homeTab.clickOnButton(" Add Formula  ");

            validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

            formulaManagementPage.enterFormulaFor(attribute_one);
            Thread.Sleep(2000);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("@At:" + attribute_two);
            homeTab.ClickSpanButton(attribute_two);
            formulaManagementPage.enterFormula("+");
            formulaManagementPage.enterFormula("@At:" + attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            Thread.Sleep(6000);
            formulaManagementPage.clickOnMarkAsDefaultCheckbox();
            Thread.Sleep(4000);
            formulaManagementPage.enterDescriptionForFormula("Override Description");
            Thread.Sleep(4000);
            homeTab.clickOnButton("Save");

            validation.validateTextEquals(driver, homeTab.getSpanText("Override Existing Formulas"), "Override Existing Formulas");

            validation.validateTextEquals(driver, homeTab.getDivText(" Continue Without Override "), "Continue Without Override");

            validation.validateTextEquals(driver, formulaManagementPage.getOverrideText(), "Override");

            Thread.Sleep(4000);
            homeTab.ClickSpanButton("All");
            Thread.Sleep(5000);
            homeTab.clickOnDivButton("Override");
            Thread.Sleep(5000);

            validation.validateTextEquals(driver, homeTab.getSpanText("Override for the selected entities ?"), "Override for the selected entities ?");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Go back "), "No, Go back");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Confirm"), "Yes, Confirm");

            homeTab.clickOnDivButton("Yes, Confirm");
            Thread.Sleep(4000);

            //validation.validateTextEquals(driver, homeTab.getSpanText("Formula saved successfully"), "Formula saved successfully");

            validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one + "\r\nDefault");

            validation.validateTextEquals(driver, formulaManagementPage.getDefaultFormulaCompanyText(), "All");

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateSecondFormulaForAllEntitiesWithOverride");

        }

        [Test]
        public void verify17_CreateFormulaForAllEntitiesWithoutOverride()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateFormulaForAllEntitiesWithoutOverride");

            driver.Navigate().Refresh();
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            homeTab.clickOnButton(" Add Formula  ");

            validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

            formulaManagementPage.enterFormulaFor(attribute_one);
            Thread.Sleep(2000);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("@At:" + attribute_two);
            homeTab.ClickSpanButton(attribute_two);
            formulaManagementPage.enterFormula("+");
            formulaManagementPage.enterFormula("@At:" + attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            Thread.Sleep(6000);
            formulaManagementPage.clickOnMarkAsDefaultCheckbox();
            Thread.Sleep(4000);
            validation.validateTextEquals(driver, homeTab.getSpanText("Mark as Default"), "Mark as Default");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Cancel "), "No, Cancel");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Mark"), "Yes, Mark");

            homeTab.clickOnDivButton("Yes, Mark");
            Thread.Sleep(4000);
            formulaManagementPage.enterDescriptionForFormula("Continue without override Description");
            Thread.Sleep(4000);
            formulaManagementPage.clickOnFormulaDescription();
            Thread.Sleep(4000);
            homeTab.clickOnButton("Save");

            validation.validateTextEquals(driver, homeTab.getSpanText("Override Existing Formulas"), "Override Existing Formulas");

            validation.validateTextEquals(driver, homeTab.getDivText(" Continue Without Override "), "Continue Without Override");

            validation.validateTextEquals(driver, formulaManagementPage.getOverrideText(), "Override");

            Thread.Sleep(5000);

            homeTab.clickOnDivButton(" Continue Without Override ");
            Thread.Sleep(5000);

            validation.validateTextEquals(driver, homeTab.getSpanText("Continue without override ?"), "Continue without override ?");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Go back "), "No, Go back");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Confirm"), "Yes, Confirm");

            homeTab.clickOnDivButton("Yes, Confirm");
            Thread.Sleep(6000);

            validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one + "\r\nDefault");

            validation.validateTextEquals(driver, formulaManagementPage.getDefaultFormulaCompanyText(), "");

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateFormulaForAllEntitiesWithoutOverride");

        }

        [Test]
        public void verify18_DeleteFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteFormula");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteFormula");
        }


        [Test]
        public void verify19_DeleteAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateValueBasedFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateValueBasedFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");
        }

        [Test]
        public void verify20_CreateDefaultFormulaForAllEntities()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateDefaultFormulaForAllEntities");

            Thread.Sleep(8000);
            driver.Navigate().Refresh();
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            formulaManagementPage.clickOnAddAttribute();
            Thread.Sleep(5000);
            formulaManagementPage.clickOnCustom();
            attribute_one = formulaManagementPage.enterAttributeName();
            homeTab.clickOnButton("Select Attribute Tag");
            Thread.Sleep(2000);
            homeTab.ClickSpanButton(" Income Statement ");
            formulaManagementPage.enterDescription(attribute_one);
            formulaManagementPage.clickOnPeriodicityDropdown();
            Thread.Sleep(2000);
            formulaManagementPage.clickOnPeriodicOption();
            formulaManagementPage.clickOnAggregationDropdown();
            Thread.Sleep(2000);
            homeTab.ClickSpanButton(" Yes ");
            Thread.Sleep(5000);
            formulaManagementPage.clickOnAttributeSave();
            Thread.Sleep(2000);
            NetLogger.Log(NetLogger.Severity.Information, "attributeonecreated" + attribute_one);


            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            formulaManagementPage.clickOnAddAttribute();
            Thread.Sleep(5000);
            formulaManagementPage.clickOnCustom();
            attribute_two = formulaManagementPage.enterAttributeName();
            homeTab.clickOnButton("Select Attribute Tag");
            Thread.Sleep(2000);
            attribute_tag = " Income Statement ";
            homeTab.ClickSpanButton(attribute_tag);
            formulaManagementPage.enterDescription(attribute_two);
            formulaManagementPage.clickOnPeriodicityDropdown();
            Thread.Sleep(2000);
            formulaManagementPage.clickOnPeriodicOption();
            formulaManagementPage.clickOnAggregationDropdown();
            Thread.Sleep(2000);
            homeTab.ClickSpanButton(" Yes ");
            Thread.Sleep(2000);
            formulaManagementPage.clickOnAttributeSave();
            Thread.Sleep(2000);
            NetLogger.Log(NetLogger.Severity.Information, "attributetwocreated" + attribute_two);

            driver.Navigate().Refresh();
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            homeTab.clickOnButton(" Add Formula  ");

            formulaManagementPage.enterFormulaFor(attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("@At:" + attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("+");
            formulaManagementPage.enterFormula("@At:" + attribute_two);
            homeTab.ClickSpanButton(attribute_two);
            Thread.Sleep(4000);
            formulaManagementPage.clickOnMarkAsDefaultCheckbox();
            Thread.Sleep(4000);
            homeTab.clickOnButton("Save");
            Thread.Sleep(4000);

            validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one + "\r\nDefault");

            validation.validateTextEquals(driver, formulaManagementPage.getDefaultFormulaCompanyText(), "All");

            Thread.Sleep(4000);
            portfolioPage.clickOnPortfolioTab();
            Thread.Sleep(2000);
            portfolioPage.clickOnAddCompany();
            companyName = portfolioPage.enterCompanyName();
            portfolioPage.clickOnAddButton();
            NetLogger.Log(NetLogger.Severity.Information, "companycreated" + companyName);

            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            portfolioPage.clickOnCurrentFilterOption("NAME");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            portfolioPage.enterSearchNameInFilter(attribute_one);
            portfolioPage.clickOnFilterButton();
            Thread.Sleep(3000);
            templatePage.clickOnEditButton();
            Thread.Sleep(6000);
            formulaManagementPage.clickOnApplicableCompaniesDropdown();
            Thread.Sleep(2000);
            formulaManagementPage.enterApplicableCompanyName(companyName);
            Thread.Sleep(2000);
            validation.validateTextEquals(driver, homeTab.getLabelText(companyName), companyName);

            driver.Navigate().Refresh();
            Thread.Sleep(4000);

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateDefaultFormulaForAllEntities");

        }
        [Test]
        public void verify21_CreateOverrideDefaultFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateOverrideDefaultFormula");

            driver.Navigate().Refresh();
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            homeTab.clickOnButton(" Add Formula  ");

            validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

            formulaManagementPage.enterFormulaFor(attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("@At:" + attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("+");
            formulaManagementPage.enterFormula("@At:" + attribute_two);
            homeTab.ClickSpanButton(attribute_two);
            Thread.Sleep(4000);
            formulaManagementPage.clickOnMarkAsDefaultCheckbox();
            Thread.Sleep(4000);
            validation.validateTextEquals(driver, homeTab.getSpanText("Mark as Default"), "Mark as Default");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Cancel "), "No, Cancel");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Mark"), "Yes, Mark");
            Thread.Sleep(4000);
            homeTab.clickOnDivButton("Yes, Mark");
            Thread.Sleep(4000);
            formulaManagementPage.enterDescriptionForFormula(attribute_one + "New Description");
            Thread.Sleep(4000);
            formulaManagementPage.clickOnFormulaDescription();
            Thread.Sleep(4000);
            homeTab.clickOnButton("Save");

            validation.validateTextEquals(driver, homeTab.getSpanText("Override Existing Formulas"), "Override Existing Formulas");

            validation.validateTextEquals(driver, homeTab.getDivText(" Continue Without Override "), "Continue Without Override");

            validation.validateTextEquals(driver, formulaManagementPage.getOverrideText(), "Override");

            homeTab.ClickSpanButton(" All ");

            Thread.Sleep(5000);

            homeTab.clickOnDivButton("Override");

            Thread.Sleep(5000);

            validation.validateTextEquals(driver, homeTab.getSpanText("Override for the selected entities ?"), "Override for the selected entities ?");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Go back "), "No, Go back");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Confirm"), "Yes, Confirm");

            homeTab.clickOnDivButton("Yes, Confirm");
            Thread.Sleep(4000);

            validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one + "\r\nDefault");

            validation.validateTextEquals(driver, formulaManagementPage.getDefaultFormulaCompanyText(), "All");


            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateOverrideDefaultFormula");

        }

        [Test]
        public void verify22_CreateFormulaWithoutOverride()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateFormulaWithoutOverride");

            driver.Navigate().Refresh();
            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);
            homeTab.clickOnButton(" Add Formula  ");

            validation.validateTextEquals(driver, formulaManagementPage.getAddFormulaLabelText("Add Formula"), "Add Formula");

            formulaManagementPage.enterFormulaFor(attribute_one);
            Thread.Sleep(4000);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("@At:" + attribute_one);
            homeTab.ClickSpanButton(attribute_one);
            formulaManagementPage.enterFormula("+");
            formulaManagementPage.enterFormula("@At:" + attribute_two);
            homeTab.ClickSpanButton(attribute_two);
            Thread.Sleep(6000);
            formulaManagementPage.clickOnMarkAsDefaultCheckbox();
            Thread.Sleep(4000);
            validation.validateTextEquals(driver, homeTab.getSpanText("Mark as Default"), "Mark as Default");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Cancel "), "No, Cancel");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Mark"), "Yes, Mark");

            homeTab.clickOnDivButton("Yes, Mark");
            Thread.Sleep(4000);
            formulaManagementPage.enterDescriptionForFormula(attribute_one + "New2 Description");
            Thread.Sleep(4000);
            formulaManagementPage.clickOnFormulaDescription();
            Thread.Sleep(4000);
            homeTab.clickOnButton("Save");

            validation.validateTextEquals(driver, homeTab.getSpanText("Override Existing Formulas"), "Override Existing Formulas");

            validation.validateTextEquals(driver, homeTab.getDivText(" Continue Without Override "), "Continue Without Override");

            validation.validateTextEquals(driver, formulaManagementPage.getOverrideText(), "Override");

            Thread.Sleep(5000);

            homeTab.clickOnDivButton(" Continue Without Override ");
            Thread.Sleep(5000);

            validation.validateTextEquals(driver, homeTab.getSpanText("Continue without override ?"), "Continue without override ?");

            validation.validateTextEquals(driver, homeTab.getDivText(" No, Go back "), "No, Go back");

            validation.validateTextEquals(driver, homeTab.getDivText("Yes, Confirm"), "Yes, Confirm");

            homeTab.clickOnDivButton("Yes, Confirm");
            Thread.Sleep(4000);

            validation.validateTextEquals(driver, formulaManagementPage.getCreatedFormulaForLabelText(), attribute_one + "\r\nDefault");

            validation.validateTextEquals(driver, formulaManagementPage.getDefaultFormulaCompanyText(), "");

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateFormulaWithoutOverride");

        }


        [Test]
        public void verify23_ColumnLevelNameFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyColumnLevelNameFilter");

            Thread.Sleep(5000);
            driver.Navigate().Refresh();
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);

            validation.validateListEquals(driver, formulaManagementPage.getTableHeadersList(), getPropertyList("NAME,FORMULA,ATTRIBUTE TAG,DESCRIPTION"));

            portfolioPage.clickOnCurrentFilterOption("NAME");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            // validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption();


            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(1, selectedOption));

            portfolioPage.clickOnCurrentFilterOption("NAME");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            selectedOption = portfolioPage.clickOnSelectedFilterOption();
            portfolioPage.clickOnSelectAllOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount - 1);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyColumnLevelNameFilter");
        }

        [Test]
        public void verify24_NameSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyNameSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("NAME");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(1, attribute_one));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyNameSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyTypeSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyNameSearchFilter");
        }

        [Test]
        public void verify25_ColumnLevelFormulaFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyColumnLevelFormulaFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);

            validation.validateListEquals(driver, formulaManagementPage.getTableHeadersList(), getPropertyList("NAME,FORMULA,ATTRIBUTE TAG,DESCRIPTION"));

            portfolioPage.clickOnCurrentFilterOption("FORMULA");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            // validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption();


            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(2, selectedOption));

            portfolioPage.clickOnCurrentFilterOption("FORMULA");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            selectedOption = portfolioPage.clickOnSelectedFilterOption();
            portfolioPage.clickOnSelectAllOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount - 1);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyColumnLevelFormulaFilter");
        }

        [Test]
        public void verify26_FormulaSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyFormulaSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("FORMULA");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(2, attribute_one));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTypeSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyTypeSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyFormulaSearchFilter");
        }

        [Test]
        public void verify27_ColumnLevelAttributeTagFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyColumnLevelAttributeTagFilter");

            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            homeTab.ClickSpanButton("Formula Management");
            Thread.Sleep(4000);

            validation.validateListEquals(driver, formulaManagementPage.getTableHeadersList(), getPropertyList("NAME,FORMULA,ATTRIBUTE TAG,DESCRIPTION"));

            portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            // validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(3, selectedOption));

            portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            selectedOption = portfolioPage.clickOnSelectedFilterOption();
            portfolioPage.clickOnSelectAllOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount - 1);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyColumnLevelAttributeTagFilter");
        }

        [Test]
        public void verify28_AttributeTagSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTagSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                attribute_tag = "Income Statement";
                portfolioPage.enterSearchNameInFilter(attribute_tag);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.CheckFilteredListElements(3, attribute_tag));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTagSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTagSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTagSearchFilter");
        }

        [Test]
        public void verify29_DeleteFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteFormula");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                homeTab.ClickSpanButton("Formula Management");
                Thread.Sleep(5000);
                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");

                portfolioPage.clickOnCurrentFilterOption("NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                templatePage.clickOnDeleteButton();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Ok, Delete");
                Thread.Sleep(4000);

                // validation.validateTextEquals(driver, homeTab.getSpanText("Formula Deleted Successfully"), "Formula Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteFormula");
        }


        [Test]
        public void verify30_DeleteAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(attribute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                Thread.Sleep(3000);
                portfolioPage.enterSearchNameInFilter(attribute_two);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateValueBasedFormula action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateValueBasedFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteAttribute");
        }

        [Test]
        public void verify31_DeleteCompany()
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
                gxNavigateToDataImportTabPage.clickSelectCompany(companyName);
                Thread.Sleep(5000);
                dataPage.clickSwitchCompanyDropdown();
                dataPage.clickSearchCompany(companyName);
                Thread.Sleep(3000);
                templatePage.clickOnDeleteEntity();
                templatePage.SelectDeleteCheckboxes();
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verify_DeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify_DeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify_DeleteCompany");
        }


        [Test]
        public void verify31_FormulaManagementTabWithoutFormulas()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);
            homeTab.ClickSpanButton("Formula Management");

            formulaManagementPage.deleteAllFormulas();

            validation.validateFalse(driver, formulaManagementPage.checkCompaniesDropdown());

            validation.validateTextEquals(driver, homeTab.getDivText("Add Formula"), "Add Formula");

        }



    }
}
