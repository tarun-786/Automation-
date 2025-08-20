#region 
/*  ----------------------------------------------------------------------------
 *  QubitX Automation : 73Strings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion


using AventStack.ExtentReports;
using QubitXSeleniumUIAutomationTest.PageObjects;

//using QubitXSeleniumUIAutomationTest.Tests.EquityTests.Data;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using Microsoft.Extensions.Configuration;
using QubitXSeleniumUIAutomationTest.Settings;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using RazorEngine.Templating;


namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    [TestFixture]
    [Parallelizable]
    public class GxPdfMapAndAdjustmentTest : BaseClass
    {

        private static Dictionary<string, string> dataObjects = null;

        private static string dataFile = "\\Tests\\Gx\\Data\\GxSanityTestData.xml";
        private string dataStore = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + DataFile;


        private static GxNavigateToDataImportTabPage gxNavigateToDataImportTabPage;

        private static GxFileImportAndExtractionPage gxFileImportAndExtractionPage;

        private static GxMapAndAdjustmentPage gxMapAndAdjustmentPage;

        private static GxSearchCompanyPage gxSearchCompanyPage;

        private static GxTemplatePage templatePage;

        private static int companyNumber;

        private static String companyName;

        private static Verification validation;

        private static GxHomeTabPage homeTab;

        private static GxPortfolioPage portfolioPage;

        private static GxProfilePage profilePage;

        private static String attibute_one, attibute_two;

        private static GxFormulaManagementPage formulaManagementPage;

        private static String templateName;

        private static string userName;
        private static string password;
        GxGeneralDetailsPage generalDetailsPage;

        static string configPath = Directory.GetParent(@"../../../").FullName + Path.DirectorySeparatorChar + "Configuration/configuration.json";


        private static Dictionary<string, string> DataObjects { get => dataObjects; set => dataObjects = value; }
        private static string DataFile { get => dataFile; set => dataFile = value; }
        private string DataStore { get => dataStore; set => dataStore = value; }

        [OneTimeSetUp]
        public void GxSanityTestCase()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting GxPdfMapAndAdjustmentTest.");

            try
            {
                config = new ConfigSettings();
                ConfigurationBuilder builder = new ConfigurationBuilder();
                builder.AddJsonFile(configPath, false, true);
                IConfigurationRoot configuration = builder.Build();

                configuration.Bind(config);

                userName = config.UserName2;
                password = config.Password2;

                gxNavigateToDataImportTabPage = new GxNavigateToDataImportTabPage(driver);

                gxFileImportAndExtractionPage = new GxFileImportAndExtractionPage(driver);

                gxMapAndAdjustmentPage = new GxMapAndAdjustmentPage(driver);

                gxSearchCompanyPage = new GxSearchCompanyPage(driver);

                templatePage = new GxTemplatePage(driver);

                validation = new Verification();

                homeTab = new GxHomeTabPage(driver);

                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                formulaManagementPage = new GxFormulaManagementPage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);

                companyNumber = random.Next(1, 100000);

                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);

                Thread.Sleep(20000);

                LoginPage loginPage = new LoginPage(driver);

                //loginPage.loginWithCredentials(DataObjects["useremail"], DataObjects["password"]);
                loginPage.loginWithCredentials(userName, password);
                //loginPage.loginWithCredentials("manthan.automation@mailinator.com", "WFFRYml4U0FN12");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
        }


        [Test]
        public void verify01_PdfCreateAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf verifyPdfCreateAttribute");
            try
            {

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();

                validation.validateTrue(driver, homeTab.getWelcomeText().Contains("Welcome back"));

                validation.validateTextEquals(driver, homeTab.getJumptoText(), "Jump to");

                validation.validateTextEquals(driver, homeTab.getShortcutsText(), "Shortcuts");

                validation.validateTextEquals(driver, homeTab.getAddCompanyShortcutText(), "Add Company");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("Monitoring"), "Monitoring");

                gxNavigateToDataImportTabPage.clickGxMonitoringTab();

                homeTab.enterFundNameInSearchBar("Automation");

                homeTab.ClickOnSelectedFund("Automation");

                

                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                attibute_one = profilePage.enterAttributeName();
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.enterDescription(attibute_one);
                formulaManagementPage.clickOnPeriodicDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregateDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                homeTab.clickOnButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(4000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateAttribute");
        }


        [Test]
        public void verify02_PdfCreateTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPdfCreateTemplate");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Template Management");
                homeTab.ClickButton("Create Template");
                templatePage.SelectAttributes();
                templatePage.clickOnCrossButton();
                templateName = templatePage.enterTemplateName("Test Template");
                Thread.Sleep(2000);
                templatePage.ClickButton("Save");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, templatePage.getCreatedTempate(), templateName);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCreateTemplete action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateTemplete action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateTemplete");
        }

        [Test]
        public void verify03_PdfEditAndExtraction()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyPdfEditAndExtraction Test case");

                Thread.Sleep(5000);

                portfolioPage.clickOnPortfolioTab();
                //
                Thread.Sleep(2000);

                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("Test Automation company");
                portfolioPage.clickOnFilterButton();

                gxNavigateToDataImportTabPage.clickSelectCompany("Test Automation company");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Data Import");

                Thread.Sleep(3000);

                driver.Navigate().Refresh();

                //
                Thread.Sleep(5000);
                if (templatePage.getCompletedLabel(3).Trim().Equals("Completed"))
                {
                    gxFileImportAndExtractionPage.clickEditPdfButton();
                    Thread.Sleep(5000);
                    gxNavigateToDataImportTabPage.getButtonLocatorByText("Edit");
                    Thread.Sleep(5000);
                    gxNavigateToDataImportTabPage.getButtonLocatorByText("Confirm");

                    Thread.Sleep(5000);

                }
                else
                {
                    gxFileImportAndExtractionPage.clickEditPdfButton();
                }
                /*
                                        gxSearchCompanyPage.clickSwitchCompanyDropdown();

                                        gxSearchCompanyPage.clickSearchCompany("Manthan Automation 1");

                                gxNavigateToDataImportTabPage.getSpanLocatorByText("Manthan Automation 1");*/


                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Back to Extraction");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Got it"), "Got it");

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Got it");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                Thread.Sleep(3000);

                gxFileImportAndExtractionPage.clickExtractButton();

                Thread.Sleep(20000);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        [Test]
        public void verify04_PdfSetHeaderProperties()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf SetHeaderProperties Test case");

                Thread.Sleep(5000);


                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Header type"), "Header type");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Upload Date"), "Upload Date");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Period Type"), "Period Type");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Version"), "Version");

                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getUnitHeaderText(), "Unit");

                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getCurrencyHeaderText(), "Currency");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Business Unit"), "Business Unit");

                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getHeaderTypeDateText(), "Date");

                gxMapAndAdjustmentPage.clickDropdown(3, 2, "Period");


                gxNavigateToDataImportTabPage.getSpanLocatorByText("Monthly");

                gxMapAndAdjustmentPage.clickDropdown(5, 3, "Unit");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("1000 (in Thousands)");

                gxMapAndAdjustmentPage.clickDropdown(6, 2, "Currency");
                gxNavigateToDataImportTabPage.getParagraphLocatorByText("NA - Not Applicable");
                gxMapAndAdjustmentPage.clickApplyPropertiesDropdown(2);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Apply to all columns"), "Apply to all columns");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Apply to left columns"), "Apply to left columns");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Apply to right columns"), "Apply to right columns");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Apply to left columns");

                gxMapAndAdjustmentPage.clickApplyButton();

                gxMapAndAdjustmentPage.clickHeaderPropertiesDropdown();


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        [Test]
        public void verify05_PdfSetTemplateAttribute()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf SetTemplateAttribute Test case");

                Thread.Sleep(6000);
                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText(templateName);

                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(11);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickOnCrossButton();
                Thread.Sleep(3000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(11);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.enterValueToTemplateAttribute(11, attibute_one);

                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText(attibute_one);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Confirm");

                NetLogger.Log(NetLogger.Severity.Information, "Clicked on Confirm button :: " + attibute_one);

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(attibute_one), attibute_one + " *");

                NetLogger.Log(NetLogger.Severity.Information, "Clicking on Template Dropdown");

                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(templateName), templateName);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.removeAttributesInView();
                gxMapAndAdjustmentPage.clickTemplateAttribute(5);
                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickOnSecondExtractedAttibute();
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(9);
                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickOnFirstExtractedAttibute();

                Thread.Sleep(2000);

                validation.validateTrue(driver, ((gxNavigateToDataImportTabPage.getSpanText("EBITDA").Contains("EBITDA"))));


                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Gross Profit*"), "Gross Profit* *");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Other Expenses*"), "Other Expenses* *");

                /*                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("EBITDA*"), "EBITDA* *");

                                gxMapAndAdjustmentPage.clickTemplateAttribute(9);

                                gxMapAndAdjustmentPage.clickRemoveTemplateAttribute(7);

                                gxMapAndAdjustmentPage.clickTemplateAttribute(9);

                                gxNavigateToDataImportTabPage.getSpanLocatorByText("EBITDA*");


                                Thread.Sleep(2000);

                                gxMapAndAdjustmentPage.clickTemplateAttribute(13);

                                gxNavigateToDataImportTabPage.getSpanLocatorByText("EBITDA*");*/

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify06_PdfSetRowLevelProperty()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf SetRowLevelProperty Test case");

                /*                driver.Navigate().Refresh();

                                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();*/

                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Operating expenses");

                gxMapAndAdjustmentPage.rightClickExtractedAttribute(5, 0);

                gxMapAndAdjustmentPage.clickSetRowLevelPropertyOption();

                gxMapAndAdjustmentPage.clickRowLevelPropertyDropdown("Unit");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Actual");

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickRowLevelPropertyDropdown("Currency");

                gxNavigateToDataImportTabPage.getParagraphLocatorByText("USD - United States Dollar");

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickRowLevelPropertyDropdown("Business Unit");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Consol");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Save"), "Save");


                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Saved Row Level Properties"), "Saved Row Level Properties");

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.moveToElementExtractedAttribute(5, 0);

                Thread.Sleep(5000);
                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getRowLevelPropertyAttributeText("Operating expenses"), "Operating expenses");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify07_PdfDeleteSetRowLevelProperty()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf DeleteSetRowLevelProperty Test case");

                /*                driver.Navigate().Refresh();

                                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();*/

                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Operating expenses");
                gxMapAndAdjustmentPage.rightClickExtractedAttribute(5, 0);

                // gxMapAndAdjustmentPage.rightClickAttribute();
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSetRowLevelPropertyOption();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Save"), "Save");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Delete"), "Delete");

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Delete");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Yes");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Deleted Row Level Properties"), "Deleted Row Level Properties");

                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(4000);

                validation.validateElementNotPresent(driver, gxMapAndAdjustmentPage.validateRowLevelPropertyAttribute("Operating expenses"), "validate row level property attribute text not present");

                NetLogger.Log(NetLogger.Severity.Information, "Complted DeleteSetRowLevelProperty Test case");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify08_PdfDownloadFunctionality()
        {
            try
            {

                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf DownloadPage Test case");

                gxMapAndAdjustmentPage.clickSideBarTooltip(2);

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify09_PdfSoftDeleteFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf SoftDelete Test case");

                //               driver.Navigate().Refresh();

                    //            gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(8000);

                gxMapAndAdjustmentPage.clickSideBarTooltip(3);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Row");

                gxMapAndAdjustmentPage.clickCheckUncheckOption(1, 1);
                Thread.Sleep(2000);
                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                //validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("atleast one row should be present"), "atleast one row should be present");

                gxMapAndAdjustmentPage.clickCheckUncheckOption(1, 1);

                gxMapAndAdjustmentPage.clickCheckUncheckOption(2, 1);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(1000);

               // validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Table(s) action updated"), "Table(s) action updated");

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickSideBarTooltip(3);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Row");

                gxMapAndAdjustmentPage.clickCheckUncheckOption(2, 1);

                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Row");
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Column");
                Thread.Sleep(3000);
                gxMapAndAdjustmentPage.clickCheckUncheckOption(1, 2);
                Thread.Sleep(5000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("atleast one column should be present"), "atleast one column should be present");
                
                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickCheckUncheckOption(1, 2);

                gxMapAndAdjustmentPage.clickCheckUncheckOption(5, 2);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.clickSideBarTooltip(3);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Column");

                gxMapAndAdjustmentPage.clickCheckUncheckOption(5, 2);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Column");
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Table");

                //gxMapAndAdjustmentPage.clickCheckUncheckOption(3, 3);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Table(s) action updated"), "Table(s) action updated");

                Thread.Sleep(3000);

                /*                gxMapAndAdjustmentPage.clickSideBarTooltip(3);

                                gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Table");

                                gxMapAndAdjustmentPage.clickCheckUncheckOption(3, 3);



                                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");*/

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify10_PdfEditCellAndAddCommentsToExtractedAttribute()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf EditCellAndAddCommentsToExtractedAttribute Test case");

                int randomNumber1 = random.Next(1, 999);

                int randomNumber2 = random.Next(1, 999);

                gxMapAndAdjustmentPage.clickExtractedAttribute(7, 1);

                gxMapAndAdjustmentPage.enterValueToExtractedAttribute(7, 1, randomNumber1.ToString());

                gxMapAndAdjustmentPage.clickSideBarTooltip(4);
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.enterValueToComments("Correction :: Changed value to " + randomNumber1.ToString());

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comments Saved Successfully"), "Comments Saved Successfully");

                Thread.Sleep(1000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(8, 2);

                gxMapAndAdjustmentPage.enterValueToExtractedAttribute(8, 2, randomNumber2.ToString());

                gxMapAndAdjustmentPage.clickSideBarTooltip(4);

                gxMapAndAdjustmentPage.enterValueToComments("Correction :: Changed value to " + randomNumber2.ToString());

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Comments Saved Successfully"), "Comments Saved Successfully");

                Thread.Sleep(5000);

                /*                gxMapAndAdjustmentPage.clickSideBarTooltip(5);

                                Thread.Sleep(5000);

                                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getChangeLogNewValue(randomNumber1.ToString() + ".0"), randomNumber1.ToString() + ".0");

                                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getChangeLogNewValue(randomNumber2.ToString() + ".0"), randomNumber2.ToString() + ".0");
                */


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify11_PdfAdjustmentsWithAddOption()
        {
            try
            {
                Thread.Sleep(3000);
                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf AdjustmentsWithAddOption Test case");
                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();
                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(11, 1);

                gxMapAndAdjustmentPage.clickadjustmentsTooltipIcon();

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(11, 1);

                Thread.Sleep(3000);

                //gxMapAndAdjustmentPage.clickAddAdjustment("");

                gxMapAndAdjustmentPage.enterAdjustmentName("Test Automation Add");

                gxMapAndAdjustmentPage.clickAdjustmentTypeDropdown();

                gxMapAndAdjustmentPage.selectAddAdjustmentType();

                gxMapAndAdjustmentPage.enterValueToAdjustmentValue("55");

                gxMapAndAdjustmentPage.enterValueToAdjustmentComment("Adding 55.0");


                gxNavigateToDataImportTabPage.getButtonLocatorByText("Add");

                Thread.Sleep(3000);

                double afterAdjustment = 17.45 + 55.0;

                NetLogger.Log(NetLogger.Severity.Information, "After Adjustment Amount :: " + afterAdjustment.ToString());

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("After Adjustments"), "After Adjustments");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(afterAdjustment.ToString()), afterAdjustment.ToString());

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Adjustment successfully saved."), "Adjustment successfully saved.");

                Thread.Sleep(5000);

                /*                NetLogger.Log(NetLogger.Severity.Information, "Extracted Value After Adjustment :: " + gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 1));


                                double extractedValue = Double.Parse(gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 1));

                                NetLogger.Log(NetLogger.Severity.Information, "Extracted Value in double :: " + extractedValue);

                                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 1), afterAdjustment.ToString());*/


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify12_PdfAdjustmentsWithLessOption()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf AdjustmentsWithLessOption Test case");

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(10, 2);

                gxMapAndAdjustmentPage.clickadjustmentsTooltipIcon();

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(10, 2);

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.enterAdjustmentName("Test Automation Less");

                gxMapAndAdjustmentPage.clickAdjustmentTypeDropdown();

                gxMapAndAdjustmentPage.selectLessAdjustmentType();

                gxMapAndAdjustmentPage.enterValueToAdjustmentValue("43");

                gxMapAndAdjustmentPage.enterValueToAdjustmentComment("Lessing 43.0");


                gxNavigateToDataImportTabPage.getButtonLocatorByText("Add");

                Thread.Sleep(3000);

                double afterAdjustment = 1178.0 - 43.0;

                NetLogger.Log(NetLogger.Severity.Information, "After Adjustment Amount :: " + afterAdjustment.ToString());

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("After Adjustments"), "After Adjustments");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText(afterAdjustment.ToString()), afterAdjustment.ToString());

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Adjustment successfully saved."), "Adjustment successfully saved.");

                Thread.Sleep(5000);

                /*                NetLogger.Log(NetLogger.Severity.Information, "Extracted Value After Adjustment :: " + gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 2));

                                double extractedValue = Double.Parse(gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 2));

                                NetLogger.Log(NetLogger.Severity.Information, "Extracted Value in double :: " + extractedValue);


                                validation.validateTextEquals(driver, gxMapAndAdjustmentPage.getExtractedAttributeValue(11, 2), afterAdjustment.ToString());*/


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify13_PdfSettingTag()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Setting Test case");

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickSideBarTooltip(6);

                gxMapAndAdjustmentPage.clickEnableDisableTemplateCheckbox(1);

                gxMapAndAdjustmentPage.clickSideBarTooltipCloseIcon();


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify14_PdfMultiTagFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf MultiTag Test case");

                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickmultiTagTooltipIcon();

                gxMapAndAdjustmentPage.clickSelectTemplateAttributesDropdown();

                Thread.Sleep(2000);

                //gxMapAndAdjustmentPage.selectTemplateAttribute("Other Expenses*");

                gxMapAndAdjustmentPage.clickSideBarTooltipCloseIcon();

                Thread.Sleep(3000);

                NetLogger.Log(NetLogger.Severity.Information, "Pdf Extraction Done");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }


        [Test]
        public void verify15_PdfPreviewButtonFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Preview Button Test case");

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Preview");

                Thread.Sleep(3000);

                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(1), "Validate DownloadThisPage ElementExists");

                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(2), "Validate ChangeLog ElementExists");

                //validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateSideBarTooltipIcon(3), "Validate Settings ElementExists");

                validation.validateElementExists(driver, gxMapAndAdjustmentPage.validateMultiTagTooltipIcon(), "Validate MultiTagTooltipIcon ElementExists");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }

        }

        [Test]
        public void verify16_PdfSubmitButtonFunctionality()
        {
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Submit Button Test case");

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Edit");

                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");

                Thread.Sleep(10000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }


        }

        [Test]
        public void verify17_PdfOverrideFileUploadAndExtraction()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf OverrideFileUploadAndExtraction Test case");
            try
            {

                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);
                if (templatePage.getCompletedLabel(1).Trim() != "Completed")
                {
                    gxFileImportAndExtractionPage.clickEditOverridePdfButton();
                    Thread.Sleep(5000);
                    homeTab.ClickButton("Submit");
                    Thread.Sleep(10000);
                }
                gxFileImportAndExtractionPage.clickEditOverridePdfButton();

                Thread.Sleep(3000);


                gxNavigateToDataImportTabPage.getButtonLocatorByText("Edit");

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Confirm");

                Thread.Sleep(3000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Back to Extraction");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getButtonText("Got it"), "Got it");

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Got it");

                validation.validateTextEquals(driver, gxFileImportAndExtractionPage.getExtractButtonText(), "Extract");

                Thread.Sleep(3000);

                gxFileImportAndExtractionPage.clickExtractButton();

                Thread.Sleep(20000);

                NetLogger.Log(NetLogger.Severity.Information, "Waiting for file extraction to complete");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        [Test]
        public void verify18_PdfOverrideFunctionality()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Override Functionality Test case");
            try
            {

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.clickLeftSectionAdjustIcon();

                gxMapAndAdjustmentPage.clickTemplateDropdown();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("automation_template2"), "automation_template2");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("automation_template2");

                Thread.Sleep(2000);
                Thread.Sleep(2000);
                gxFileImportAndExtractionPage.removeAttributesInView();
                gxMapAndAdjustmentPage.clickTemplateAttribute(5);
                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickOnSecondExtractedAttibute();
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickTemplateAttribute(9);
                Thread.Sleep(2000);

                gxMapAndAdjustmentPage.clickOnFirstExtractedAttibute();

                Thread.Sleep(2000);


                /* gxMapAndAdjustmentPage.clickSideBarTooltip(3);

                 gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Column");

                 gxMapAndAdjustmentPage.clickCheckUncheckOption(1, 2);

                 gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
                 Thread.Sleep(2000);
                 gxMapAndAdjustmentPage.clickCheckUncheckOption(2, 2);

                 gxMapAndAdjustmentPage.clickCheckUncheckOption(3, 2);

                 gxMapAndAdjustmentPage.clickCheckUncheckOption(4, 2);

                 gxMapAndAdjustmentPage.clickSoftDeleteDropdown("Column");

                 gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");


                 */
                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Save");
               
                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Preview");

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickViewAllMultiTagsCheckBox();

                Thread.Sleep(3000);

                gxMapAndAdjustmentPage.clickSideBarTooltip(1);

                gxMapAndAdjustmentPage.clickFieldLabelingDropdown();

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Override");

                Thread.Sleep(3000);

                //gxMapAndAdjustmentPage.clickSideBarTooltipCloseIcon();

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }


        [Test]
        public void verify19_PdfOverrideMatchCellFunctionality()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Override Match Cell Functionality Test case");
            try
            {
                Thread.Sleep(2000);
                gxMapAndAdjustmentPage.clickExtractedAttribute(0, 1);

                gxMapAndAdjustmentPage.rightClickExtractedAttribute(0, 1);
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit Cell"), "Edit Cell");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Ignore Cell"), "Ignore Cell");
                Thread.Sleep(1000);
                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Match Cell"), "Match Cell");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Match Cell");


            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify20_PdfOverrideIgnoreCellFunctionality()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Override Ignore Cell Functionality Test case");
            try
            {
                
                gxMapAndAdjustmentPage.clickExtractedAttribute(1, 1);

                gxMapAndAdjustmentPage.rightClickExtractedAttribute(1, 1);
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Ignore Cell"), "Ignore Cell");

                gxMapAndAdjustmentPage.moveElementToIgnoreGuideIcon();

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Ignore cell will not allow this value to get pushed to Data tab and override the existing value."),
                    "Ignore cell will not allow this value to get pushed to Data tab and override the existing value.");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Ignore Cell");

                Thread.Sleep(5000);
                /*
                                gxMapAndAdjustmentPage.moveToElementIgnoredExtractedAttribute(0, 2);

                                Thread.Sleep(2000);

                                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getDivText("This is an ignored cell. The cell value will not be carried to Data Tab. To revert this action, right click and select Undo ignore cell"),
                                    "This is an ignored cell. The cell value will not be carried to Data Tab. To revert this action, right click and select Undo ignore cell");

                                gxMapAndAdjustmentPage.clickExtractedAttribute(2, 2);

                                gxMapAndAdjustmentPage.rightClickIgnoredExtractedAttribute(2, 2);

                                gxNavigateToDataImportTabPage.getSpanLocatorByText("Undo Ignore Cell");

                                */

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify21_PdfOverrideEditCellFunctionality()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Pdf Override Edit Cell Functionality Test case");
            try
            {

                Thread.Sleep(5000);

                gxMapAndAdjustmentPage.clickExtractedAttribute(1, 2);

                gxMapAndAdjustmentPage.rightClickExtractedAttribute(1, 2);
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Edit Cell"), "Edit Cell");

                gxNavigateToDataImportTabPage.getSpanLocatorByText("Edit Cell");


                Thread.Sleep(2000);

                gxNavigateToDataImportTabPage.getButtonLocatorByText("Submit");

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getSpanText("Data Import"), "Data Import");

                validation.validateTextEquals(driver, gxNavigateToDataImportTabPage.getStatusText("Completed"), "Completed");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }
        [Test]
        public void verify22_DeleteCompanyLevelTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting DeleteCompanyLevelTemplate");
            try
            {

                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Overview");
                homeTab.ClickSpanButton("Template");

                Thread.Sleep(2000);
                portfolioPage.clickOnFilterOption("TEMPLATE NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("automation_template2_" + companyName);

                Thread.Sleep(5000);

                templatePage.clickOnDeleteButton();

                homeTab.ClickSpanButton("Yes");

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteCompanyLevelTemplate action" + e.Message);
                Assert.Fail("Exception occuered in DeleteCompanyLevelTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteTemplate");
        }

        [Test]
        public void verify23_ExcelDeleteAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttributeForExcel for Excel");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();

                Thread.Sleep(5000);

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
                Thread.Sleep(5000);
            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void verify24_DeleteTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteTemplate");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();

                Thread.Sleep(5000);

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

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception ex)
            {
                //log
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in execute action method" + ex.Message);
                Assert.Fail(ex.Message);
            }
        }



    }
}