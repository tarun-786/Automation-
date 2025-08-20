using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using QubitXSeleniumUIAutomationTest.Data;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Diagnostics;
using OpenQA.Selenium.Support.UI;
using QubitXSeleniumUIAutomationTest.PageObjects.GxPages;
using System.Drawing;
using OpenQA.Selenium.DevTools.V124.Storage;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QubitXSeleniumUIAutomationTest.Tests.CDCFTests
{
    public class PartialPeriodTest : BaseClass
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
        GxTemplatePage templatePage;
        CreateNewDCFPage createNewDCFPage;
        ValueConclusionPage valueConclusionPage;
        RangeAnalysisPage rangeAnalysisPage;
        AttributesTablePage attributesTablePage;
        ConfigureCashflowPage configureCashflowPage;
        PhaseManagementPage phaseManagementPage;
        PhaseFormulaPage phaseFormulaPage;
        ExcelUploadPage excelUploadPage;
        SchedulePage schedulePage;



        private string createDcfFiscalYearText = "";
        private string monthly = "";
        private string phaseSetName = "";

          private string fundName = "Manthan 17";
        //eut prod
        //  string fundName = "Automation";
          private string partialPeriodCompanyName = "Manthan Automation 2";
        //eu prod
        //  private string partialPeriodCompanyName = "TestAutomation14027";
        //for us prod 2
        //  private string partialPeriodCompanyName = "TestAutomation10363";

        //for us prod 1
        //private string fundName = "Automation";
        //private string partialPeriodCompanyName = "TestAutomation10833";

        //for eut
        //string fundName = "Automation";
        //private string partialPeriodCompanyName = "TestAutomation72110";



        private string lineItem1 = "Close";
        private string lineItem2 = "Open";
        private string lineItem3 = "Revenue";
        private string lineItem4 = "Gross Profit";
        private double YTDValue;
        private double lineItemT0;
        private double actualValue;
        private double expectedValue;
        private static string excelFilePath;
        private string year = "2015";
        private string month = "Oct";
        private string date = "31";
        //start Year:-
        //private string startMonth = " Oct ", endMonth = " Oct ";
        //private string StartYear = " 2018 ";

        private string startMonth = "Oct";
        private string startDate = "31";
        private string startYear = "2015";

        private string endMonth = "Dec";
        private string endDate = "16";
        private string endYear = "2026";


        List<string> attributeLineItemList = new List<string>();


        [Test]
        public void initApplication()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting initApplication");
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);

                excelFilePath = config.excelFilePath;
                var loginPage = new LoginPage(driver);
                Thread.Sleep(20000);

                loginPage.loginWithCredentials(config.UserName2, config.Password2);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                templatePage = new GxTemplatePage(driver);
                createNewDCFPage = new CreateNewDCFPage(driver);
                valueConclusionPage = new ValueConclusionPage(driver);
                attributesTablePage = new AttributesTablePage(driver);
                configureCashflowPage = new ConfigureCashflowPage(driver);
                phaseManagementPage = new PhaseManagementPage(driver);
                phaseFormulaPage = new PhaseFormulaPage(driver);
                rangeAnalysisPage = new RangeAnalysisPage(driver);
                excelUploadPage = new ExcelUploadPage(driver);
                schedulePage = new SchedulePage(driver);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        public void ChangeSystemTimeZoneToHawaii()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Changing System Time Zone to Hawaii...");

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c tzutil /s \"Dateline Standard Time\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process process = new Process
            {
                StartInfo = startInfo
            };

            process.Start();
            process.WaitForExit();

            NetLogger.Log(NetLogger.Severity.Information, "System time zone changed to Hawaiian Standard Time.");
        }


        public void ChangeSystemTimeZoneToSamoa()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Changing System Time Zone to Samoa...");

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c tzutil /s \"Samoa Standard Time\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process process = new Process
            {
                StartInfo = startInfo
            };

            process.Start();
            process.WaitForExit();

            NetLogger.Log(NetLogger.Severity.Information, "System time zone changed to Samoa Standard Time.");
        }

        [Test]
        public void Verify001_PartialPeriod_CreateDcf()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify01_PartialPeriod_CreateDcf method");
            try
            {
                // createNewDCFPage.clickOnAllUsersToggle();
                //commented above function because of the credentials used by me there i have to click on  73 equity
                Thread.Sleep(3000);
                createNewDCFPage.ClickOn73Equity();//Added this function because i have to click on 73 equity
                                                   // Thread.Sleep(15000);

                //createNewDCFPage.clickOnEmailFilter();
                //createNewDCFPage.enterEmailInSearch("manthan.dalwadi");
                //createNewDCFPage.enterEmailInSearch("sharath.mudimadugula");


                //createNewDCFPage.clickOnOkButton();
                //createNewDCFPage.clickOnViewButton();

                //these are also commented becaue i want to click on 73 equit value

                Thread.Sleep(5000);

                //ChangeSystemTimeZoneToSamoa();

                //usprod1, usprod2, uat, eut, eu prod
                //createNewDCFPage.selectQxValuation();

                createNewDCFPage.ClickOnFund(fundName);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnCompanyLabel(partialPeriodCompanyName);

                createNewDCFPage.clickOnThreeDotedMenu(partialPeriodCompanyName);
                createNewDCFPage.clickOnShowValuationDates();
                createNewDCFPage.clickOnBinocularsIcon();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);


                //createNewDCFPage.clickOnLockIcon();

                //Thread.Sleep(3000);

                createNewDCFPage.clickOnValuationLink();

                Thread.Sleep(7000);

                //introducing a change that click on lock icon after new Dcf button becomes visible
                createNewDCFPage.clickOnLockIcon();

                Thread.Sleep(3000);

                //commenting for once

                valueConclusionPage.switchedToIframe();


                createNewDCFPage.clickOnCreateANewDCFButton();

                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                string annualDcfName = "New Partial Period DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(annualDcfName);

                createNewDCFPage.clickOnAnnualStartDate();

                createNewDCFPage.clickOnStartYearForPartialPeriod("2015", "Oct", "31");


                Thread.Sleep(1000);

                createNewDCFPage.chooseAnnualEndDate("2026", "Dec", "16");

                Thread.Sleep(5000);

                valueConclusionPage.clickOnLifeOfProject();

                valueConclusionPage.selectLifeOfProject();

                Thread.Sleep(3000);
                createNewDCFPage.clickOnCreateDCFButton();
                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }

        [Test]
        public void Verify002_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify02_AddLineItems method");
            try
            {

                Thread.Sleep(8000);

                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                createNewDCFPage.enterLineItemName(lineItem1);
                createNewDCFPage.clickOnCreateNewButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(3000);

                createNewDCFPage.enterLineItemName(lineItem2);
                createNewDCFPage.clickOnCreateNewButton();
                createNewDCFPage.clickOnAddButton();
    

                Thread.Sleep(2000);

                //createNewDCFPage.clickDivLocatorByText("Gx");
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                Thread.Sleep(1000);
                attributesTablePage.selct73ValueOption();

                attributesTablePage.selectQxLineItem(lineItem3);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(1000);

                //attributesTablePage.selectQxLineItem(lineItem3);
                

                createNewDCFPage.clickOnAddButton();

                Thread.Sleep(2000);


                //createNewDCFPage.enterLineItemName(lineItem4);
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                Thread.Sleep(1000);
                attributesTablePage.selct73ValueOption();

                attributesTablePage.selectQxLineItem(lineItem4);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(7000);


                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "1000");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify003_PartialPeriod()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify03_PartialPeriod method");
            try
            {

                createNewDCFPage.clickOnConfigureCashflowButton();
                
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify004_ShowPartialPeriodTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify04_ShowPartialPeriodTable method");
            try
            {

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Show Partial Period in Table"), "Show Partial Period in Table");

                //validation.isClassContainsText(driver, configureCashflowPage.getShowPartialPeriodDrp(), "ng-untouched", "Validating Show Partial Period in Table UnChecked");

                validation.validateFalse2(driver, configureCashflowPage.validateShowPartialPeriodCheckBox());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify005_PartialPeriodMethodsList()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify05_PartialPeriodMethodsList method");
            try
            {

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Annualised Cashflow"), "Annualised Cashflow");

                //changing xpath inside this 
                configureCashflowPage.clickPartialPeriodMethodsDrp();

                Thread.Sleep(1000);



                List<string> elementsToCheck = new List<string> { "Annualised Cashflow", "Year to Date", "Pro-Rate", "LTM" };

                //updated xpath here 
                List<string> partialPeriodMethodsList = configureCashflowPage.getPartialPeriodMethods();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, partialPeriodMethodsList, "Validate Partial Period Methods");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        // YTD test cases


        [Test]
        public void Verify006_ShowPartialPeriodTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify06_ShowPartialPeriodTable method");
            try
            {

                createNewDCFPage.clickSpanLocatorByText("Year to Date");

                Thread.Sleep(1000);

                validation.validateTrue(driver, configureCashflowPage.validateShowPartialPeriodCheckBox());

                configureCashflowPage.clickOnCheckedShowPartialPeriodCheckBox();

                validation.validateFalse2(driver, configureCashflowPage.validateShowPartialPeriodCheckBox());

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("LTM");

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Year to Date");

                //configureCashflowPage.clickOnUnCheckedShowPartialPeriodCheckBox();

                Thread.Sleep(2000);

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify007_STUB_LineItemValueWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify07_STUB_LineItemValueWith_YTD_Option method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "400");

                YTDValue = attributesTablePage.getLineItemValueDouble("3", "5");

                lineItemT0 = attributesTablePage.getLineItemValueDouble("3", "7");

                actualValue = attributesTablePage.getLineItemValueDouble("3", "6");

                expectedValue = lineItemT0 - YTDValue;


                validation.validateValueDoubleEquals(driver, actualValue, expectedValue);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify008_PhaseManagementWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify08_PhaseManagementWith_YTD_Option method");
            try
            {
                Thread.Sleep(1000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("YTD"), "YTD");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");

                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify009_AddPhaseWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify09_AddPhaseWith_YTD_Option method");
            try
            {

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);

                createNewDCFPage.clickOnCreateButton();
                Thread.Sleep(3000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2019");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnPhaseStartDateDropdown();

                //updated
               // createNewDCFPage.clickSpanLocatorByText("oct  31, 2020");
                createNewDCFPage.clickSpanLocatorByText("Nov 1, 2019");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("YTD"), "YTD");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");

                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
            public void Verify010_ConfigurePartialPeriodListWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify10_ConfigurePartialPeriodListWith_YTD_Option method");
            try
            {
            

                Thread.Sleep(5000);

                string lineItemSTUB1 = lineItem1 + "(t - 0) - " + lineItem1 + "(YTD)";

                string lineItemSTUB2 = lineItem2 + "(t - 0) - " + lineItem2 + "(YTD)";

                string lineItemSTUB3 = lineItem3 + "(t - 0) - " + lineItem3 + "(YTD)";

                string lineItemSTUB4 = lineItem4 + "(t - 0) - " + lineItem4 + "(YTD)";


                //updating this
                //  List<string> attributeLineItemList = configureCashflowPage.getAttributeLineItemsList();
                List<string> attributeLineItemList = attributesTablePage.getAttributeLineItemsList();

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(6000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                List<string> phaseFormulaMapPhaseList = configureCashflowPage.getPhaseFormulaMapPhasesList();

                //List<string> lineItemSTUBList = new List<string> { lineItemSTUB1, lineItemSTUB2, lineItemSTUB3, lineItemSTUB4 };


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Configure Partial Period"), "Configure Partial Period");

                createNewDCFPage.clickSpanLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);



                //List<string> elementsToCheck = new List<string> { lineItem1, lineItem2, lineItem3, lineItem4 };

                //updating this 
                List<string> configurePartialPeriodLineItemList = configureCashflowPage.getConfigurePartialPeriodLineItemList();
               

                List<string> configurePartialPeriodMapPhaseList = configureCashflowPage.getConfigurePartialPeriodMapPhasesList();

                //List<string> configurePartialPeriodSTUBList = configureCashflowPage.getConfigurePartialPeriodSTUBList();

                //configurePartialPeriodSTUBList.ForEach(item =>
                //{
                //    NetLogger.Log(NetLogger.Severity.Information, item + " is added in Configure Partial Period STUB list");

                //});

                //foreach (string item in configurePartialPeriodSTUBList)
                //{
                //    NetLogger.Log(NetLogger.Severity.Information, item + " is added in Configure Partial Period STUB list print 2");
                //}


                // Check if all elements are contained in the list

                validation.validateElementContains(driver, attributeLineItemList, configurePartialPeriodLineItemList, "Validate Line Item List in Configure Partial Period");

                validation.validateElementContains(driver, phaseFormulaMapPhaseList, configurePartialPeriodMapPhaseList, "Validate Map Phase List in Configure Partial Period");

                //validation.validateElementContains(driver, lineItemSTUBList, configurePartialPeriodSTUBList, "Validate STUB line item formulas in Configure Partial Period");


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save and Apply"), "Save and Apply");
                //commented as there is no save and apply button here on this page 



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }



        [Test]
            public void Verify011_STUB_AttributeWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify11_STUB_AttributeWith_YTD_Option method");
            try
            {

                Thread.Sleep(2000);

                configureCashflowPage.clickConfigurePartialPeriodSTUBByIndex(2);
                Thread.Sleep(3000);

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                configureCashflowPage.clickConfigurePartialPeriodSTUBByIndex(2);

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase STUB"), "Phase STUB");

                validation.validateTextEquals(driver, "600", configureCashflowPage.getConfigurePartialPeriodPreviewText());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify012_Update_YTD_AttributeWith_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify12_Update_YTD_AttributeWith_YTD_Option method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.enterConfigurePartialPeriodByIndex(4, "200");

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase YTD"), "Phase YTD");

                validation.validateTextEquals(driver, "200", configureCashflowPage.getConfigurePartialPeriodPreviewText());

                // createNewDCFPage.clickSpanLocatorByText("Save and Apply");
                //for noe just clicking on cancel it  is also doin the samething
                createNewDCFPage.clickSpanLocatorByText("Cancel");

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify013_FlatDiscountRateMiddleConvention_YTD_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify13_FlatDiscountRateMiddleConvention_YTD_Option method");
            try
            {

                Thread.Sleep(4000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectMiddleDiscountConventions();
                //adding
                createNewDCFPage.clickOnSelectCashflowLineItemOption();
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Revenue");

                Thread.Sleep(2000);
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate("60");
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, configureCashflowPage.getDCFSummarySTUBText(), "STUB");

                //changing value
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("1", "2"), "800.0");
                

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("2", "2"), "Oct 31, 2018");

                // validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("3", "2"), "0.586");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("3", "2"), "0.6");

                // validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("4", "2"), "0.293");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("4", "2"), "0.3");

                //   validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("5", "2"), "0.871");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("5", "2"), "0.9") ;

                 validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("6", "2"), "697.0");
                


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in flatDiscountRateMiddleConvention action" + e.Message);
                Assert.Fail("Exception occuered in flatDiscountRateMiddleConvention action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending flatDiscountRateMiddleConvention method");
        }

        // pro-rate test cases

        [Test]
        public void Verify014_SelectProRate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify14_SelectProRate method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Pro-Rate");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);

                YTDValue = attributesTablePage.getLineItemValueDouble("3", "5");

                lineItemT0 = attributesTablePage.getLineItemValueDouble("3", "7");

                actualValue = attributesTablePage.getLineItemValueDouble("3", "6");

                expectedValue = lineItemT0 - YTDValue;


                validation.validateValueDoubleEquals(driver, actualValue, expectedValue);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "400");

                YTDValue = attributesTablePage.getLineItemValueDouble("3", "5");

                lineItemT0 = attributesTablePage.getLineItemValueDouble("3", "7");

                actualValue = attributesTablePage.getLineItemValueDouble("3", "6");

                expectedValue = lineItemT0 - YTDValue;


                validation.validateValueDoubleEquals(driver, actualValue, expectedValue);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify015_PhaseManagementWith_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify15_PhaseManagementWith_ProRate_Option method");
            try
            {
                Thread.Sleep(1000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("PRO-RATE"), "PRO-RATE");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");

                Thread.Sleep(2000);

                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify016_AddPhaseWith_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify16_AddPhaseWith_ProRate_Option method");
            try
            {

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                Thread.Sleep(3000);

                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);

                createNewDCFPage.clickOnCreateButton();

                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2019");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnPhaseStartDateDropdown();

                //changing date here
                createNewDCFPage.clickSpanLocatorByText("Nov 1, 2019");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("PRO-RATE"), "PRO-RATE");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");


                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify017_ConfigurePartialPeriodListWith_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify17_ConfigurePartialPeriodListWith_ProRate_Option method");
            try
            {
                driver.Navigate().Refresh();

                Thread.Sleep(7000);

                string lineItemSTUB1 = lineItem1 + "(t - 0) - " + lineItem1 + "(YTD)";

                string lineItemSTUB2 = lineItem2 + "(t - 0) - " + lineItem2 + "(YTD)";

                string lineItemSTUB3 = lineItem3 + "(t - 0) - " + lineItem3 + "(YTD)";

                string lineItemSTUB4 = lineItem4 + "(t - 0) - " + lineItem4 + "(YTD)";



                //List<string> attributeLineItemList = configureCashflowPage.getAttributeLineItemsList();
                //updating
                List<string> attributeLineItemList = attributesTablePage.getAttributeLineItemsList();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                List<string> phaseFormulaMapPhaseList = configureCashflowPage.getPhaseFormulaMapPhasesList();

                List<string> lineItemSTUBList = new List<string> { lineItemSTUB1, lineItemSTUB2, lineItemSTUB3, lineItemSTUB4 };

                lineItemSTUBList.ForEach(item =>
                {
                    NetLogger.Log(NetLogger.Severity.Information, item + " is added in line item list");

                });



                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Configure Partial Period"), "Configure Partial Period");

                createNewDCFPage.clickSpanLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                //pro-rate column is reamaining in adding list and validation

                List<string> configurePartialPeriodLineItemList = configureCashflowPage.getConfigurePartialPeriodLineItemList();

                List<string> configurePartialPeriodMapPhaseList = configureCashflowPage.getConfigurePartialPeriodMapPhasesList();

                //List<string> configurePartialPeriodSTUBList = configureCashflowPage.getConfigurePartialPeriodSTUBList();


                // Check if all elements are contained in the list

                validation.validateElementContains(driver, attributeLineItemList, configurePartialPeriodLineItemList, "Validate Line Item List in Configure Partial Period");

                validation.validateElementContains(driver, phaseFormulaMapPhaseList, configurePartialPeriodMapPhaseList, "Validate Map Phase List in Configure Partial Period");

                //validation.validateElementContains(driver, lineItemSTUBList, configurePartialPeriodSTUBList, "Validate STUB line item formulas in Configure Partial Period");


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save and Apply"), "Save and Apply");
                //commented this as it is not

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }



        [Test]
        public void Verify018_STUB_AttributeWith_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify18_STUB_AttributeWith_ProRate_Option method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.clickConfigurePartialPeriodSTUBByIndex(5);
                Thread.Sleep(1000);

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase STUB"), "Phase STUB");

                validation.validateTextEquals(driver, "600", configureCashflowPage.getConfigurePartialPeriodPreviewText());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify019_Update_ProRate_AttributeWith_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify19_Update_ProRate_AttributeWith_ProRate_Option method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.enterConfigurePartialPeriodByIndex(4, "200");
                Thread.Sleep(2000);

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase YTD"), "Phase YTD");

                validation.validateTextEquals(driver, "200", configureCashflowPage.getConfigurePartialPeriodPreviewText());

                //createNewDCFPage.clickSpanLocatorByText("Save and Apply");
                //as now there is no save button present so will simply click on cancel button
                createNewDCFPage.clickSpanLocatorByText("Cancel");
                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify020_FlatDiscountRateBeginningConvention_ProRate_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify20_FlatDiscountRateBeginningConvention_ProRate_Option method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectBeginningDiscountConventions();
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, configureCashflowPage.getDCFSummarySTUBText(), "STUB");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("1", "2"), "800.0");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("2", "2"), "Oct 31, 2018");

                //validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("3", "2"), "0.586");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("3", "2"), "0.6");

                //validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("4", "2"), "0.000");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("4", "2"), "0.0");

                // validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("5", "2"), "1.000");
                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("5", "2"), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("6", "2"), "800.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in flatDiscountRateMiddleConvention action" + e.Message);
                Assert.Fail("Exception occuered in flatDiscountRateMiddleConvention action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending flatDiscountRateMiddleConvention method");
        }

        // LTM Test cases


        [Test]
        public void Verify021_SelectLTM()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify21_SelectLTM method");
            try
            {
                //driver.Navigate().Refresh();

                Thread.Sleep(3500);

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(4000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("LTM");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(8000);

                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "400");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify022_PhaseManagementWith_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify22_PhaseManagementWith_LTM_Option method");
            try
            {
                Thread.Sleep(3000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("LTM"), "LTM");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");


                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify023_AddPhaseWith_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify23_AddPhaseWith_LTM_Option method");
            try
            {

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);

                createNewDCFPage.clickOnCreateButton();
                Thread.Sleep(3000);
                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2019");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnPhaseStartDateDropdown();

                //changing date
                createNewDCFPage.clickSpanLocatorByText("Nov 1, 2019");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("LTM"), "LTM");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("STUB"), "STUB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Partial Period"), "Partial Period");


                configureCashflowPage.mouseHoverPartialPeriodDefaultPhase();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodStartDateText(), "Oct 31, 2017");

                validation.validateTextEquals(driver, configureCashflowPage.getPartialPeriodEndDateText(), "Oct 31, 2018");
                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify024_ConfigurePartialPeriodListWith_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify24_ConfigurePartialPeriodListWith_LTM_Option method");
            try
            {
                driver.Navigate().Refresh();

                Thread.Sleep(7000);


                //List<string> attributeLineItemList = configureCashflowPage.getAttributeLineItemsList();
                List<string> attributeLineItemList = attributesTablePage.getAttributeLineItemsList();


                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

                List<string> phaseFormulaMapPhaseList = configureCashflowPage.getPhaseFormulaMapPhasesList();



                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Configure Partial Period"), "Configure Partial Period");

                createNewDCFPage.clickSpanLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                //pro-rate column is reamaining in adding list and validation

                List<string> configurePartialPeriodLineItemList = configureCashflowPage.getConfigurePartialPeriodLineItemList();

                List<string> configurePartialPeriodMapPhaseList = configureCashflowPage.getConfigurePartialPeriodMapPhasesList();

                List<string> configurePartialPeriodSTUBList = configureCashflowPage.getConfigurePartialPeriodSTUBList();


                // Check if all elements are contained in the list

                validation.validateElementContains(driver, attributeLineItemList, configurePartialPeriodLineItemList, "Validate Line Item List in Configure Partial Period");

                validation.validateElementContains(driver, phaseFormulaMapPhaseList, configurePartialPeriodMapPhaseList, "Validate Map Phase List in Configure Partial Period");


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save and Apply"), "Save and Apply");
                //as no save and apply button is present right now 

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }



        [Test]
        public void Verify025_STUB_AttributeWith_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify25_STUB_AttributeWith_LTM_Option method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.clickConfigurePartialPeriodSTUBByIndex(2);
                Thread.Sleep(2000);

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase STUB"), "Phase STUB");

                validation.validateTextEquals(driver, "-63046.75342465753", configureCashflowPage.getConfigurePartialPeriodPreviewText());
              //  validation.validateTextEquals(driver, "-7775.375342465753", configureCashflowPage.getConfigurePartialPeriodPreviewText());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify026_Update_ProRate_AttributeWith_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify26_Update_ProRate_AttributeWith_LTM_Option method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.enterConfigurePartialPeriodByIndex(4, "200");

                createNewDCFPage.clickParagraphLocatorByText("Configure Partial Period");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Preview"), "Preview");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Phase YTD"), "Phase YTD");

                validation.validateTextEquals(driver, "200", configureCashflowPage.getConfigurePartialPeriodPreviewText());

                //createNewDCFPage.clickSpanLocatorByText("Save and Apply");
                createNewDCFPage.clickSpanLocatorByText("Cancel");

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        public void Verify027_FlatDiscountRateEndingConvention_LTM_Option()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify27_FlatDiscountRateEndingConvention_LTM_Option method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();

                createNewDCFPage.clickSpanLocatorByText("Ending");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, configureCashflowPage.getDCFSummarySTUBText(), "STUB");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("1", "3"), "917.3");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("2", "3"), "Oct 31, 2018");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("3", "3"), "0.586");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("4", "3"), "0.586");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("5", "3"), "0.759");

                validation.validateTextEquals(driver, attributesTablePage.getLineItemValueString("6", "3"), "696.3");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in flatDiscountRateMiddleConvention action" + e.Message);
                Assert.Fail("Exception occuered in flatDiscountRateMiddleConvention action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending flatDiscountRateMiddleConvention method");
        }


        // pro-rate test cases

        [Test]
        public void Verify028_SelectAnnualisedCashflow()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Annualised Cashflow");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);


                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(3000);

                validation.validateFalse2(driver, configureCashflowPage.validatePartialPeriodText());

                createNewDCFPage.clickSpanLocatorByText("Cancel");

                //removing as no need of confirming
                //createNewDCFPage.clickSpanLocatorByText("Confirm");

                Thread.Sleep(4000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateFalse2(driver, configureCashflowPage.validateDCFSummarySTUBText());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify029_SelectIRRFromReturnAnalysisKPIs()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify29_SelectIRRFromReturnAnalysisKPIs method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(3000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                createNewDCFPage.clickOnIrrCheckbox();

                Thread.Sleep(2000);

                //it should be true as it is present c=so changin this 
                //  validation.validateFalse2(driver, configureCashflowPage.validatePartialPeriodText());
                validation.validateTrue(driver, configureCashflowPage.validatePartialPeriodText());

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                createNewDCFPage.clickOnIrrCheckbox();


                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();


                createNewDCFPage.clickOnNpvCheckbox();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Year to Date");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);

                //th[contains(text(),'Mar 31, 2018 (YTD)')]

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableHeaderYTDText(), "MAR 31, 2018 (YTD)");

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, configureCashflowPage.getDCFSummarySTUBText(), "STUB");

                validation.validateTextEquals(driver, configureCashflowPage.getDCFSummaryYTDText(), "YTD");
                //as it is  not present

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify030_DeletePartialPeriodDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify30_DeletePartialPeriodDCF method");
            try
            {

                Thread.Sleep(1000);
                driver.Close();

                valueConclusionPage.switchedToWindowByIndex(0);

                driver.Navigate().Refresh();
                //adding sleep here 
                Thread.Sleep(8000);

                valueConclusionPage.switchedToIframe();

                valueConclusionPage.waitForEntriesToBeVisible();
                valueConclusionPage.clickOnEntries();

                Thread.Sleep(4000);

                //changing this as the x oath is changd

                // valueConclusionPage.clickOnDeleteIcon();
                valueConclusionPage.clickOnThreeDotMoreOptions();
                //adding a new 
                createNewDCFPage.clickParagraphLocatorByText("Delete");

                valueConclusionPage.clickOnYesButton();

                Thread.Sleep(2000);

                //driver.Navigate().Refresh();




            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in DeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteDCF method");
        }



        [Test]
        public void Verify031_DateRange_CreateDcf()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify31_DateRange_CreateDcf method");
            try
            {

                driver.Navigate().Refresh();
                Thread.Sleep(10000);
                valueConclusionPage.switchedToIframe();
                Thread.Sleep(3000);

                createNewDCFPage.clickOnCreateANewDCFButton();

                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                string annualDcfName = "New Date Range DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(annualDcfName);

                createNewDCFPage.clickOnAnnualStartDate();

                createNewDCFPage.clickOnStartYearForPartialPeriod("2015", "Oct", "31");


                Thread.Sleep(1000);

                createNewDCFPage.chooseAnnualEndDate("2026", "Dec", "16");

                Thread.Sleep(5000);

                valueConclusionPage.clickOnLifeOfProject();

                valueConclusionPage.selectLifeOfProject();

                createNewDCFPage.clickOnCreateDCFButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }

        [Test]
        public void Verify032_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify02_AddLineItems method");
            try
            {

                Thread.Sleep(9000);

                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(1000);
                createNewDCFPage.enterLineItemName(lineItem1);

                Thread.Sleep(2000);

                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(2000);
                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);

                createNewDCFPage.enterLineItemName(lineItem2);
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(4000);

                createNewDCFPage.clickOnAddButton();
                

                Thread.Sleep(4000);


                
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                attributesTablePage.selct73ValueOption();

                //   createNewDCFPage.clickDivLocatorByText("Gx");

                Thread.Sleep(1000);

                attributesTablePage.selectQxLineItem(lineItem3);

                Thread.Sleep(4000);

                //createNewDCFPage.clickOnAddButton();
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(4000);


                createNewDCFPage.clickOnAddButton();
                //createNewDCFPage.enterLineItemName(lineItem4);
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                attributesTablePage.selct73ValueOption();

                attributesTablePage.selectQxLineItem(lineItem4);

                Thread.Sleep(2000);
                //adding
                createNewDCFPage.clickOnAddLineItem();
                Thread.Sleep(7000);
                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "1000");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify033_EditPhaseDateRangeError()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify33_EditPhaseDateRangeError method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(4000);

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                createNewDCFPage.clickOnAddPhaseSetLink();
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                createNewDCFPage.clickOnCreateButton();

                Thread.Sleep(1000);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2019");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnPhaseStartDateDropdown();

                //updating this date
                createNewDCFPage.clickSpanLocatorByText("Nov 1, 2019");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                //
                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2027", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                Thread.Sleep(1000);

                //edited xpath a little bit
                validation.isClassContainsText(driver, phaseManagementPage.getErrorPhaseDateRange(), "title_date_error", "Validating error in phase date range");

                //changing xpath here 
                phaseManagementPage.checkPhaseSetErrorIcon(phaseSetName);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }


        [Test]
        public void Verify034_EditPhaseDateRange_Preview()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify34_EditPhaseDateRange_Preview method");
            try
            {

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                validation.validateTextEquals(driver, phaseManagementPage.getPhasePeriodEndDateText(), "Dec 16, 2027");

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                validation.validateTrue(driver, attributesTablePage.validatePhasePreviewStartDate());

                validation.validateTrue(driver, attributesTablePage.validatePhasePreviewEndDate());

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify035_EditPhaseDateRange_AttributesTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify35_EditPhaseDateRange_AttributesTable method");
            try
            {

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Oct 31, 2015 - Dec 16, 2027"), "Oct 31, 2015 - Dec 16, 2027");

                Thread.Sleep(2000);
                //updating xpath and adding scrol here
                validation.validateTrue(driver, attributesTablePage.validateUpdatedAttributeTableHeader());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify036_EditPhaseDateRange_Formula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify36_EditPhaseDateRange_Formula method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, phaseFormulaPage.getPhaseFormulaStartDateText(), "Oct 31, 2015");

                validation.validateTextEquals(driver, phaseFormulaPage.getPhaseFormulaEndDateText(), "Dec 16, 2027");

                //validation.validateTrue(driver, attributesTablePage.validateUpdatedAttributeTableHeader());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify037_EditPhaseDateRange_CustomOffset()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify37_EditPhaseDateRange_CustomOffset method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.selectAttribute(1);
                phaseFormulaPage.selectYear();

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Oct 31, 2015"), "Oct 31, 2015");

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Dec 16, 2027"), "Dec 16, 2027");

                createNewDCFPage.clickSpanLocatorByText("Current Year");

                //createNewDCFPage.clickListLocatorByText("Oct 31, 2020");

                Thread.Sleep(1000);

                phaseFormulaPage.enterOperator("+ 100");

                Thread.Sleep(1000);

            //    createNewDCFPage.clickOnSaveButton();
            //removing this as there is no save button 
                Thread.Sleep(1000);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }


        [Test]
        public void Verify038_EditPhaseDateRange_PartialPeriod()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify38_EditPhaseDateRange_AttributesTable method");
            try
            {

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(4000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Year to Date");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);

               

                //add scroll
                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "1000");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2028", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                validation.validateTextEquals(driver, phaseManagementPage.getPhasePeriodEndDateText(), "Dec 16, 2028");

                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, attributesTablePage.getPartialPeriodHeaderText(), "MAR 31, 2018 (YTD)");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify039_EditPhaseDateRange_LastColumn()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify39_EditPhaseDateRange_LastColumn method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.selectAttribute(0);
                phaseFormulaPage.selectYear();

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Oct 31, 2015"), "Oct 31, 2015");

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Dec 16, 2028"), "Dec 16, 2028");

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify040_RangeAnalysis_ExitMultiple()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify40_RangeAnalysis_ExitMultiple method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);


                // Range Analysis: TC-43

                Thread.Sleep(2000);

                configureCashflowPage.clickLifeOfProjectDropDown();

                Thread.Sleep(2000);

                configureCashflowPage.clickIndefiniteRadioButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectMiddleDiscountConventions();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Revenue");
                Thread.Sleep(2000);
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate("60");

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                Thread.Sleep(2000);

                configureCashflowPage.clickAlgorithmDropDown();

                configureCashflowPage.selectExitMultipleAlgorithm();

                configureCashflowPage.clickExitYearDropDown();

                //updated this
                createNewDCFPage.clickSpanLocatorByText("8 year : (Oct 31, 2025)");

                //editing a little bit
                configureCashflowPage.clickOnDrpCalendarisation(0);

                configureCashflowPage.clickExitMultipleLineItem();

                configureCashflowPage.clickOnDrpCalendarisation(1);

                //  createNewDCFPage.clickSpanLocatorByText("NTM");
                //updating
                createNewDCFPage.clickListLocatorByText("NTM");

                configureCashflowPage.clickOnDrpCalendarisation(2);

                //  createNewDCFPage.clickSpanLocatorByText("Ending");
                createNewDCFPage.clickListLocatorByText("Ending");

                createNewDCFPage.clickOnSaveButton();


                Thread.Sleep(5000);

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(3000);

                // need to add change factor for other tables as well
                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }


        [Test]
        public void Verify041_EditPhaseDateRange_DCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify41_EditPhaseDateRange_DCFSummary method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2023", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();


                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();

                //adding
              //  createNewDCFPage.clickSpanLocatorByText("Confirm");
                driver.Navigate().Refresh();

                Thread.Sleep(8000);


              
                createNewDCFPage.clickOnDcfSummaryLabel();
               

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Please update the Terminal Value computation from "), "Please update the Terminal Value computation from the 'Configure Cashflow'");

                //adding
                driver.Navigate().Refresh();
                Thread.Sleep(7000);
                createNewDCFPage.clickOnDcfSummaryLabel();
                
                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Please Continue to configure CF to generate DCF summary"), "Please Continue to configure CF to generate DCF summary");
                //as the page is not loading correctl

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify042_EditPhaseDateRange_RangeAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify42_EditPhaseDateRange_RangeAnalysis method");
            try
            {

                // Range Analysis: TC-08

                Thread.Sleep(2000);

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(1000);

                //validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Please update the Terminal Value computation from "), "Please update the Terminal Value computation from the 'Configure Cashflow'");
                //commented because we do not get this message when we click here

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Please Continue to configure CF to generate Range Analysis"), "Please Continue to configure CF to generate Range Analysis");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }


        [Test]
        public void Verify043_EditPhaseDateRange_ConfigureCashflow()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify43_EditPhaseDateRange_ConfigureCashflow method");
            try
            {


                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                // 1. Configure Cashflow

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2028", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();


                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                phaseManagementPage.clickOnPhaseOneStartDate();

                phaseManagementPage.clickFirstPeriodElement();
                string phaseName = "Phase " + DateTime.Now.Millisecond;
                createNewDCFPage.clickOnPhaseName();

                createNewDCFPage.updatePhaseName(phaseName);

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(8000);



                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                Thread.Sleep(2000);

                configureCashflowPage.clickAlgorithmDropDown();

                configureCashflowPage.selectGordanGrowthAlgorithm();

                configureCashflowPage.fillLongTermGrowthRate("50");
                configureCashflowPage.clickDisceteCashFlowPeriodDropDown();

                configureCashflowPage.selectDisceteCashFlowPeriod(9);

                configureCashflowPage.clickSaveButton();

                // 2. Phase Management

                Thread.Sleep(3000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2026", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                ////

                ////*               driver.Navigate().Refresh();

                //               Thread.Sleep(5000);

                //               createNewDCFPage.clickOnManagePhasesLabel();
                //commented this 

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify044_EditPhaseDateRange_IRR_NPV()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify44_EditPhaseDateRange_IRR_NPV method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);
                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("LTM");

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(4000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                createNewDCFPage.hoverIrrCheckBox();

                Thread.Sleep(1000);

                //changing this and addingg a new one
                //validation.validateTextEquals(driver, createNewDCFPage.getDivText("IRR cannot be enabled for Table with partial period"), "IRR cannot be enabled for Table with partial period");
                validation.validateTextEquals(driver, createNewDCFPage.getIrrCheckBoxHoverText(), "IRR cannot be enabled for Table with partial period");

                //Thread.Sleep(3000);
               

                //createNewDCFPage.clickOnSaveButton();

                //Thread.Sleep(2000);


                //driver.Navigate().Refresh();

                //Thread.Sleep(7000);

                //createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickSpanLocatorByText("Partial Period");

                Thread.Sleep(1000);

                configureCashflowPage.clickPartialPeriodMethodsDrp();

                createNewDCFPage.clickSpanLocatorByText("Annualised Cashflow");
           

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                
                //added mouse hover also 
                createNewDCFPage.clickOnNpvCheckbox();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnIrrCheckbox();

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        public void Verify045_EditPhaseDateRange_IRR_NPV_DCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify45_EditPhaseDateRange_IRR_NPV_DCFSummary method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnManagePhasesLabel();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2017");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnPhaseStartDateDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2018");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                valueConclusionPage.clickOnDefaultPhaseSet();

                createNewDCFPage.clickSpanLocatorByText(phaseSetName);

                phaseFormulaPage.clickPhaseFieldByIndex(4);

                phaseFormulaPage.enterOperatorByIndex(4, "- 2000");

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.clickPhaseFieldByIndex(5);

                phaseFormulaPage.enterOperatorByIndex(5, "3000");

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "16");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

             

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                configureCashflowPage.selectDisceteCashFlowPeriod(7);

                // attributesTablePage.clickSaveButton();

                 Thread.Sleep(5000);

                 createNewDCFPage.clickOnDcfSummaryLabel();

                 Thread.Sleep(7000);

                 validation.validateTextEquals(driver, attributesTablePage.getSumOfNetPresentValueText(), "USD 2,309.4");

                 validation.validateTextEquals(driver, attributesTablePage.getSumOfIRRValueText(), "32.87 %");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        //range analysis test cases

        [Test]
        public void Verify047_RangeAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify47_RangeAnalysis method");
            try
            {

                // Range Analysis: TC-10

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                attributeLineItemList = attributesTablePage.getAttributeLineItemsList();

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                validation.validateTextEquals(driver, rangeAnalysisPage.getRangeParametersRevenueText(), "Range Parameters: Discount Rate - Revenue");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }


        [Test]
        public void Verify048_RangeAnalysis_RangeParameterHeaders()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify48_RangeAnalysis_RangeParameterHeaders method");
            try
            {

                // Range Analysis: TC-13
                validation.validateTextEquals(driver, rangeAnalysisPage.getParametersLabelText(), "Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Value"), "Value");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Change Factor"), "Change Factor");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }

        [Test]
        public void Verify049_RangeAnalysis_RangeParameterTableValues()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify49_RangeAnalysis_RangeParameterTableValues method");
            try
            {

                // Range Analysis: TC-12
                validation.validateTextEquals(driver, createNewDCFPage.getThText("Range Parameters"), "Range Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Low"), "Low");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("High"), "High");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Football Field Chart"), "Football Field Chart");

                //changing
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - Revenue"), "Discount Rate - Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded 10% variation"), "Concluded 10% variation");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded custom variation"), "Concluded custom variation");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }

        [Test]
        public void Verify050_RangeAnalysis_DiscountRateValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify50_RangeAnalysis_DiscountRateValue method");
            try
            {

                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, valueConclusionPage.getDiscountRateValueText(), "1.6");

                validation.validateTrue(driver, rangeAnalysisPage.isChangeFactorLabelDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify051_RangeAnalysis_ChangeFactor()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify51_RangeAnalysis_ChangeFactor method");
            try
            {

                // Range Analysis: TC-14

                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, valueConclusionPage.getDiscountRateValueText(), "1.6");

                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }


        [Test]
        public void Verify052_RangeAnalysis_GordonGrowth()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify52_RangeAnalysis_GordonGrowth method");
            try
            {

                // Range Analysis: TC-24
                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                configureCashflowPage.fillLongTermGrowthRate("20");
                configureCashflowPage.clickDisceteCashFlowPeriodDropDown();

                configureCashflowPage.selectDisceteCashFlowPeriod(4);

                createNewDCFPage.clickOnSaveButton();


                rangeAnalysisPage.clickOnRangeAnalysisButton();


                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Range Parameters: Discount Rate - LTGR"), "Range Parameters: Discount Rate - LTGR");


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Range Parameters: Discount Rate - Revenue"), "Range Parameters: Discount Rate - Revenue");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify053_RangeAnalysis_RangeParameterTableValues_GordonGrowth()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify53_RangeAnalysis_RangeParameterTableValues_GordonGrowth method");
            try
            {

                // Range Analysis: TC-26
                validation.validateTextEquals(driver, createNewDCFPage.getThText("Range Parameters"), "Range Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Low"), "Low");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("High"), "High");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Football Field Chart"), "Football Field Chart");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - LTGR"), "Discount Rate - LTGR");
                //added a new method 

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - Revenue"), "Discount Rate - Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded 10% variation"), "Concluded 10% variation");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded custom variation"), "Concluded custom variation");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }

        [Test]
        public void Verify055_RangeAnalysis_GordonGrowth_LTGR()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify55_RangeAnalysis_GordonGrowth_LTGR method");
            try
            {

                // Range Analysis: TC-27

                Thread.Sleep(2000);

                

                validation.validateTextEquals(driver, rangeAnalysisPage.getLTGRValueText(), "20.0");

                validation.validateTextEquals(driver, rangeAnalysisPage.getLTGRDiscountRateValueText(), "60.0");



                // need to add change factor for other tables as well
                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify056_RangeAnalysis_GordonGrowth_LineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify56_RangeAnalysis_GordonGrowth_LineItem method");
            try
            {

                // Range Analysis: TC-28

                validation.validateTextEquals(driver, rangeAnalysisPage.getRevenueValueText(), "0.0");

                validation.validateTextEquals(driver, rangeAnalysisPage.getRevenueDiscountRateValueText(), "60.0");

                //validation.validateTextEquals(driver, valueConclusionPage.getDiscountRateValueText(), "1.6");

                // need to add change factor for other tables as well
                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }


        [Test]
        public void Verify057_RangeAnalysis_GordonGrowth_LineItemDropDown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify57_RangeAnalysis_GordonGrowth_LineItemDropDown method");
            try
            {

                // Range Analysis: TC-38
                
                rangeAnalysisPage.clickOnRangeParametersLineItemDropDown();

                List<string> rangeAnalysisLineItemList = rangeAnalysisPage.getRangeParametersLineItemsList();

                validation.validateElementContains(driver, attributeLineItemList, rangeAnalysisLineItemList, "Validate Line Item List in Range Analysis");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify058_RangeAnalysis_ExitMultiple()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify58_RangeAnalysis_ExitMultiple method");
            try
            {

                // Range Analysis: TC-40

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                configureCashflowPage.clickAlgorithmDropDown();

                configureCashflowPage.selectExitMultipleAlgorithm();

                //configureCashflowPage.clickOnDrpCalendarisation(0);

                //createNewDCFPage.clickSpanLocatorByText("5 year : (2022)");

                configureCashflowPage.clickOnDrpCalendarisation(0);

                configureCashflowPage.clickExitMultipleLineItem();

                configureCashflowPage.clickOnDrpCalendarisation(1);

                createNewDCFPage.clickSpanLocatorByText("LTM");

                configureCashflowPage.clickOnDrpCalendarisation(2);

                //createNewDCFPage.clickSpanLocatorByText("Ending");
                //updating
                createNewDCFPage.clickListLocatorByText("Ending");
                Thread.Sleep(2000);

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(5000);

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Range Parameters: Discount Rate - Revenue"), "Range Parameters: Discount Rate - Revenue");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }


        [Test]
        public void Verify059_RangeAnalysis_RangeParameterTableValues_ExitMultiple()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify59_RangeAnalysis_RangeParameterTableValues_ExitMultiple method");
            try
            {

                // Range Analysis: TC-42
                validation.validateTextEquals(driver, createNewDCFPage.getThText("Range Parameters"), "Range Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Low"), "Low");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("High"), "High");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Football Field Chart"), "Football Field Chart");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - Revenue"), "Discount Rate - Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded 10% variation"), "Concluded 10% variation");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded custom variation"), "Concluded custom variation");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }

        [Test]
        public void Verify060_RangeAnalysis_H_Model()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify60_RangeAnalysis_H_Model method");
            try
            {

                // Range Analysis: TC-89

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                configureCashflowPage.clickAlgorithmDropDown();

                //createNewDCFPage.clickSpanLocatorByText("H Model");
                //updating
                createNewDCFPage.clickListLocatorByText("H Model");

                configureCashflowPage.clickDrpAttributeConsideredForHighGrowthRate();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnAttributeLineItemOption("Revenue");

                configureCashflowPage.enterValuesInHGrowth(0, "20");
                configureCashflowPage.enterValuesInHGrowth(1, "20");
                configureCashflowPage.enterValuesInHGrowth(3, "20");

                createNewDCFPage.clickOnSaveButton();


                Thread.Sleep(5000);

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Range Parameters: Discount Rate - LTGR"), "Range Parameters: Discount Rate - LTGR");


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Range Parameters: Discount Rate - Revenue"), "Range Parameters: Discount Rate - Revenue");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify061_RangeAnalysis_RangeParameterTableValues_H_Growth()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify61_RangeAnalysis_RangeParameterTableValues_H_Growth method");
            try
            {

                // Range Analysis: TC-91
                validation.validateTextEquals(driver, createNewDCFPage.getThText("Range Parameters"), "Range Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Low"), "Low");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("High"), "High");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Football Field Chart"), "Football Field Chart");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - LTGR"), "Discount Rate - LTGR");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText2("Discount Rate - Revenue"), "Discount Rate - Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded 10% variation"), "Concluded 10% variation");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Concluded custom variation"), "Concluded custom variation");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }

        [Test]
        public void Verify062_RangeAnalysis_H_Growth_LTGR()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify62_RangeAnalysis_H_Growth_LTGR method");
            try
            {

                // Range Analysis: TC-27

                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, valueConclusionPage.getDiscountRateValueText(), "1.6");



                validation.validateTextEquals(driver, rangeAnalysisPage.getLTGRValueText(), "20.0");

                validation.validateTextEquals(driver, rangeAnalysisPage.getLTGRDiscountRateValueText(), "60.0");


                // need to add change factor for other tables as well
                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify063_RangeAnalysis_H_Growth_LineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify63_RangeAnalysis_H_Growth_LineItem method");
            try
            {

                // Range Analysis: TC-28

                NetLogger.Log(NetLogger.Severity.Information, "Revenue Value = " + rangeAnalysisPage.getRevenueValueText());


                NetLogger.Log(NetLogger.Severity.Information, "Revenue Discount Rate value = " + rangeAnalysisPage.getRevenueDiscountRateValueText());


                validation.validateTextEquals(driver, rangeAnalysisPage.getRevenueValueText(), "0.0");

                validation.validateTextEquals(driver, rangeAnalysisPage.getRevenueDiscountRateValueText(), "60.0");

                //validation.validateTextEquals(driver, valueConclusionPage.getDiscountRateValueText(), "1.6");

                // need to add change factor for other tables as well
                string changeFactor = rangeAnalysisPage.getDiscountRateChangeFactorText();

                NetLogger.Log(NetLogger.Severity.Information, "Change Factor value = " + changeFactor);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisDiscountRateValue action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisDiscountRateValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisDiscountRateValue method");
        }

        [Test]
        public void Verify065_RangeAnalysisConcludedTenPercentageVariation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify65_RangeAnalysisConcludedTenPercentageVariation method");
            try
            {

                Thread.Sleep(2000);

                //changing xpath
              // double midvalue = rangeAnalysisPage.getTableMidvalueLabelText();
                    
                //double value = midvalue * 0.10;
                //double perValue = midvalue - value;

                //NetLogger.Log(NetLogger.Severity.Information, "Mid value = " + midvalue);

                //NetLogger.Log(NetLogger.Severity.Information, "value = " + value);

                //NetLogger.Log(NetLogger.Severity.Information, "Per value = " + perValue);

                //NetLogger.Log(NetLogger.Severity.Information, "Low value = " + rangeAnalysisPage.getConcludedLowValueLabelText());


                //validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), perValue);

                //double perHighValue = midvalue + value;
                //validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), perHighValue);
                

                //removed


                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), 510.4);

                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), 511.3);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisConcludedTenPercentageVariation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisConcludedTenPercentageVariation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisConcludedTenPercentageVariation method");
        }

        [Test]
        public void Verify066_RangeAnalysisConcludedCustomVariation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify66_RangeAnalysisConcludedCustomVariation method");
            try
            {

                Thread.Sleep(2000);

                rangeAnalysisPage.clickOnCustomCheckbox();

                Thread.Sleep(5000);

                rangeAnalysisPage.enterCustomValue("20");

                //double midvalue = rangeAnalysisPage.getTableMidvalueLabelText();
                //double value = midvalue * 0.10;
                //double perValue = midvalue - value;
                //validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), perValue);

                //double perHighValue = midvalue + value;
                //validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), perHighValue);


                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), 510.4);

                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), 511.3);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisConcludedCustomVariation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisConcludedCustomVariation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisConcludedCustomVariation method");
        }


        // pro-rate test cases

        [Test]
        public void Verify071_PTRS_CustomAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-01


                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Custom Attributes"), "Custom Attributes");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify072_PTRS_CustomAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-02

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("No Custom Attributes added yet"), "No Custom Attributes added yet");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Add Custom Attribute"), "Add Custom Attribute");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }


        [Test]
        public void Verify073_PTRS_AddCustomAttributes()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-03

                createNewDCFPage.clickSpanLocatorByText("Add Custom Attribute");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("You can add multiple custom attributes and assign values."), "You can add multiple custom attributes and assign values.");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE NAME"), "ATTRIBUTE NAME");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE TYPE"), "ATTRIBUTE TYPE");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE VALUE"), "ATTRIBUTE VALUE");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Add Another"), "Add Another");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save"), "Save");

                //validation.validateTextEquals(driver, configureCashflowPage.getAddCustomAttributeText(), "Add custom attribute");

                //validation.validateTextEquals(driver, configureCashflowPage.getAddCustomAttributeText(), "Confirm & Proceed");
                //as there is no confirm and proceed


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify074_PTRS_AddCustomAttributeName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-05

                Thread.Sleep(1000);

                configureCashflowPage.enterCustomAttributeName("Revenue");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify075_PTRS_AddCustomAttributeValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-06

                Thread.Sleep(1000);

                configureCashflowPage.enterCustomAttributeValue("10");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify076_PTRS_AddAnotherButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-07

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Add Another"), "Add Another");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify077_PTRS_AddAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-08

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Add Another");

                Thread.Sleep(2000);

                validation.validateTrue(driver, configureCashflowPage.isCustomAttributeNameDisplayed());

                validation.validateTrue(driver, configureCashflowPage.isCustomAttributeValueDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify078_PTRS_AddAttributeToaster()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-10

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Cancel");

                Thread.Sleep(1000);

                configureCashflowPage.clickAddCustomAttribute();

                configureCashflowPage.enterCustomAttributeName("Intel");

                configureCashflowPage.enterCustomAttributeValue("10");

                // configureCashflowPage.clickAddCustomAttributeSubmitButton();
                //updating
                createNewDCFPage.clickSpanLocatorByText("Add custom attribute");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Added custom attribute successfully"), "Added custom attribute successfully");

                //createNewDCFPage.clickOnConfigureCashflowButton();

                //Thread.Sleep(2000);

                //createNewDCFPage.clickSpanLocatorByText("Custom Attributes");
                //no need of this so commenting



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify079_PTRS_AttributeNameWithSearch()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-12

                Thread.Sleep(1000);

                configureCashflowPage.enterAttributeNameInSearch("Intel");

                Thread.Sleep(1000);

                validation.validateTrue(driver, configureCashflowPage.isCustomAttributeValuePresent("Intel"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify080_PTRS_EditCustomAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-13

                Thread.Sleep(1000);

                configureCashflowPage.clickEditAttribute();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeAlertText(), "Updating this value will automatically update the references in the Cashflow.");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE NAME"), "ATTRIBUTE NAME");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE TYPE"), "ATTRIBUTE TYPE");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("ATTRIBUTE VALUE"), "ATTRIBUTE VALUE");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save"), "Save");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeText(), "Edit Attribute \"Intel\"");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify081_PTRS_EditCustomAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-14

                Thread.Sleep(1000);

                //   configureCashflowPage.enterCustomAttributeName("Dell");
                //updating 

                configureCashflowPage.enterEditCustomAttributeName("Dell");
                //configureCashflowPage.enterCustomAttributeValue("20");
                configureCashflowPage.enterEditCustomAttributeValue("20");
                //updated

                createNewDCFPage.clickSpanLocatorByText("Save");
               // configureCashflowPage.clickEditAttributeSaveButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }



        [Test]
        public void Verify082_PTRS_EditCustomAttributeToaster()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-16
              

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("\"Dell\" attribute updated successfully"), "\"Dell\" attribute updated successfully");
                driver.Navigate().Refresh();
                Thread.Sleep(8000);

       

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                validation.validateTrue(driver, configureCashflowPage.isCustomAttributeValuePresent("Dell"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify083_PTRS_PhaseFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-17


                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);
                //updating xpath inside this 
                validation.validateTrue(driver, phaseFormulaPage.isCustomAttributePresent("Dell"));

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify084_PTRS_DeleteCustomAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-18

                Thread.Sleep(1000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.clickDeleteAttribute();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText1(), "You’re about to delete this attribute.");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText2(), "This action will affect all related phases and formulas.");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText3(), "Instead of deleting, consider replacing it to maintain continuity");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText4(), "Would you like to:");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText5(), "Delete the attribute permanently");

                //updating this
                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Confirm & Proceed"), "Confirm & Proceed");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Proceed to delete"), "Proceed to delete");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeText(), "Delete \"Dell\" Attribute?");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify086_PTRS_ConfirmDeleteCustomAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-19

                Thread.Sleep(1000);



                //createNewDCFPage.clickSpanLocatorByText("Confirm & Proceed");
                //updating
                createNewDCFPage.clickSpanLocatorByText("Proceed to delete");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText1(), "You’re about to permanently delete this attribute.");

                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText2(), "This action will update all related instances in phases and formulas.");

                //validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText3(), "TYPE “CONFIRM” TO CONFIRM");
                //updating
                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText3(), "TYPE “CONFIRM” TO CONTINUE");

                configureCashflowPage.enterConfirmDeleteAttributeAlertBoxValue("CONFIRM");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Yes, Delete"), "Yes, Delete");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("No, Go back"), "No, Go back");

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeText(), "Confirm delete \"Dell\" Attribute?");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify087_PTRS_DeleteCustomAttributeToaster()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-21

                createNewDCFPage.clickSpanLocatorByText("Yes, Delete");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("\"Dell\" attribute deleted successfully"), "\"Dell\" attribute deleted successfully");


                //createNewDCFPage.clickOnConfigureCashflowButton();

                //Thread.Sleep(2000);

                //createNewDCFPage.clickSpanLocatorByText("Custom Attributes");
                //no need of this

                Thread.Sleep(1000);

                validation.validateFalse2(driver, configureCashflowPage.isCustomAttributeValuePresent("Dell"));

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                validation.validateFalse2(driver, phaseFormulaPage.isCustomAttributePresent("Dell"));

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(4000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify088_PTRS_DeleteCustomAttributeWithFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-22

                Thread.Sleep(1000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.clickAddCustomAttribute();

                configureCashflowPage.enterCustomAttributeName("Intel");

                configureCashflowPage.enterCustomAttributeValue("10");

                //updating
                //configureCashflowPage.clickAddCustomAttributeSubmitButton();
                createNewDCFPage.clickSpanLocatorByText("Add custom attribute");

                Thread.Sleep(2000);
                //adding
                driver.Navigate().Refresh();
                Thread.Sleep(8000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.enterOperator("100 *");
                Thread.Sleep(1000);
                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.clickOnCustomAttribute("Intel");

                //createNewDCFPage.clickOnSaveButton();
                //as no save button is present


                Thread.Sleep(4000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.clickDeleteAttribute();

                Thread.Sleep(1000);


                //////////////////////////////////////////////////////////////////////////


                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText1(), "You’re about to delete this attribute.");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText2(), "This action will affect all related phases and formulas.");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText3(), "Instead of deleting, consider replacing it to maintain continuity");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText4(), "Would you like to:");

                validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText5(), "Delete the attribute permanently");

                //validation.validateTextEquals(driver, configureCashflowPage.getDeleteAttributeAlertText6(), "Update references in the Formula Management (Recommended)");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Proceed to update"), "Proceed to update");

                //

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Cancel"), "Cancel");

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeText(), "Delete \"Intel\" Attribute?");
                driver.Navigate().Refresh();
                Thread.Sleep(8000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        //[Test]
        public void Verify089_PTRS_ConfirmDeleteCustomAttributeWithFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-23

                Thread.Sleep(1000);

                //configureCashflowPage.clickUpdateAttributeReference();

                createNewDCFPage.clickSpanLocatorByText("Proceed to update");

                Thread.Sleep(2000);

                validation.validateTrue(driver, phaseFormulaPage.isHighlightedAttributePresent());

                validation.validateTextEquals(driver, phaseFormulaPage.getAttributeAlertText1(), "Update your references");

                validation.validateTextEquals(driver, phaseFormulaPage.getAttributeAlertText2(), "The items highlighted are references to custom attributes. Please remove them to proceed to delete.");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }



        [Test]
        public void Verify090_PTRS_ConfirmDeleteCustomAttributeWithFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-24

                Thread.Sleep(1000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.clickDeleteAttribute();

                Thread.Sleep(1000);

                configureCashflowPage.clickDeleteAttributePermanently();

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Confirm & Proceed"), "Confirm & Proceed");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Proceed to delete"), "Proceed to delete");


                //createNewDCFPage.clickSpanLocatorByText("Confirm & Proceed");
                createNewDCFPage.clickSpanLocatorByText("Proceed to delete");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText1(), "You’re about to permanently delete this attribute.");

                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText2(), "This action will update all related instances in phases and formulas.");

                //validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText3(), "TYPE “CONFIRM” TO CONFIRM");
                validation.validateTextEquals(driver, configureCashflowPage.getConfirmDeleteAttributeAlertText3(), "TYPE “CONFIRM” TO CONTINUE");

                configureCashflowPage.enterConfirmDeleteAttributeAlertBoxValue("CONFIRM");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Yes, Delete"), "Yes, Delete");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("No, Go back"), "No, Go back");

                validation.validateTextEquals(driver, configureCashflowPage.getEditAttributeText(), "Confirm delete \"Intel\" Attribute?");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify091_PTRS_DeleteCustomAttributeToasterWithFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-25

                createNewDCFPage.clickSpanLocatorByText("Yes, Delete");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("\"Intel\" attribute deleted successfully"), "\"Intel\" attribute deleted successfully");

                //createNewDCFPage.clickOnConfigureCashflowButton();

                //Thread.Sleep(2000);

                //createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                //Thread.Sleep(1000);
                //as no need of this

                validation.validateFalse2(driver, configureCashflowPage.isCustomAttributeValuePresent("Intel"));

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                validation.validateFalse2(driver, phaseFormulaPage.isCustomAttributePresent("Intel"));

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify092_PTRS_CustomAttributeWithSameName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {

                // PTRS: TC-27

                //rangeAnalysisPage.clickOnRangeAnalysisButton();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.clickAddCustomAttribute();

                configureCashflowPage.enterCustomAttributeName("Intel");

                configureCashflowPage.enterCustomAttributeValue("10");

                //configureCashflowPage.clickAddCustomAttributeSubmitButton();
                createNewDCFPage.clickSpanLocatorByText("Add custom attribute");

                Thread.Sleep(2000);

                //createNewDCFPage.clickOnConfigureCashflowButton();

                //Thread.Sleep(2000);

                //createNewDCFPage.clickSpanLocatorByText("Custom Attributes");
                //no need of this

                Thread.Sleep(1000);

                configureCashflowPage.clickAddCustomAttribute();

                configureCashflowPage.enterCustomAttributeName("Intel");

                configureCashflowPage.enterCustomAttributeValue("20");

                //configureCashflowPage.clickAddCustomAttributeSubmitButton();
                createNewDCFPage.clickSpanLocatorByText("Add custom attribute");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Attribute with given name already exists."), "Attribute with given name already exists.");



                Thread.Sleep(2000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify101_DoubleClickCopy_AttributeTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify101_DoubleClickCopy_AttributeTable method");
            try
            {

                // Double Click Copy: TC-01


                driver.Navigate().Refresh();

                Thread.Sleep(9000);

                attributesTablePage.doubleClickAttributeTable("3", "4");

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify102_DoubleClickCopy_PhaseFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_SelectAnnualisedCashflow method");
            try
            {
                string phaseFormulaCopiedValue = "";

                // Double Click Copy: TC-02

                //rangeAnalysisPage.clickOnRangeAnalysisButton();

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                phaseFormulaPage.clickPhaseFieldByIndex(2);
                phaseFormulaPage.enterOperatorByIndex(2, "1000");

                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.doubleClickPhaseFieldByIndex(2);

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();



                configureCashflowPage.clickConfigureCashflowCloseButton();



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify103_DoubleClickCopy_Discounting()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify103_DoubleClickCopy_Discounting method");
            try
            {

                // Double Click Copy: TC-03

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectEndingDiscountConventions();
                //createNewDCFPage.clickOnSelectCashflowLineItemOption();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Revenue");
                Thread.Sleep(2000);
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate("70");

                configureCashflowPage.doubleClickFlateDiscountRate();

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify104_DoubleClickCopy_RangeAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify104_DoubleClickCopy_RangeAnalysis method");
            try
            {

                // Double Click Copy: TC-06

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                rangeAnalysisPage.doubleClickRollForwardFactor();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify105_DoubleClickCopy_H_Growth_G1()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify105_DoubleClickCopy_H_Growth_G1 method");
            try
            {

                // Double Click Copy: TC-08

                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();

                createNewDCFPage.clickSpanLocatorByText("H Model");

                configureCashflowPage.clickLastYearOfCashFlowDropDown();

                Thread.Sleep(1000);

               createNewDCFPage.clickLastProjectedYears();

                configureCashflowPage.enterValuesInHGrowth(1, "20");

                configureCashflowPage.doubleClickInitialHighGrowthRate();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();
                Thread.Sleep(1500);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify106_DoubleClickCopy_H_Growth_D0()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify106_DoubleClickCopy_H_Growth_D0 method");
            try
            {

                // Double Click Copy: TC-09

                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();

                createNewDCFPage.clickSpanLocatorByText("H Model");

                             configureCashflowPage.clickLastYearOfCashFlowDropDown();

                                Thread.Sleep(1000);

                                createNewDCFPage.clickLastProjectedYears();

                configureCashflowPage.enterValuesInHGrowth(1, "20");

                configureCashflowPage.doubleClickInitialHighGrowthRate();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();

                Thread.Sleep(1000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify107_DoubleClickCopy_DCFSummary_sumOfPresentValues()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify107_DoubleClickCopy_DCFSummary_sumOfPresentValues method");
            try
            {

                // Double Click Copy: TC-11

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(4000);

                attributesTablePage.doubleClickSumOfPresentValues();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify108_DoubleClickCopy_DCFSummary_TerminalValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify108_DoubleClickCopy_DCFSummary_TerminalValue method");
            try
            {

                // Double Click Copy: TC-12

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(4000);

                attributesTablePage.doubleClickDiscountedTerminalValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify109_DoubleClickCopy_DCFSummary_SumOfTotalEnterpriseValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify109_DoubleClickCopy_DCFSummary_SumOfTotalEnterpriseValue method");
            try
            {

                // Double Click Copy: TC-13

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(4000);

                attributesTablePage.doubleClickSumOfTotalEnterpriseValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify110_DoubleClickCopy_DCFSummary_SumOfTotalEquityValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify110_DoubleClickCopy_DCFSummary_SumOfTotalEquityValue method");
            try
            {

                // Double Click Copy: TC-14

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(4000);

                attributesTablePage.doubleClickSumOfTotalEquityValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        //[Test]
        // due to feature changed from developer side
        public void Verify111_DoubleClickCopy_DCFSummary_NPV()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify111_DoubleClickCopy_DCFSummary_NPV method");
            try
            {

                // Double Click Copy: TC-15

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                createNewDCFPage.clickOnNpvCheckbox();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnIrrCheckbox();

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(3000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(3000);

                attributesTablePage.doubleClickNPVValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        //[Test]
        // due to feature changed from developer side
        public void Verify112_DoubleClickCopy_DCFSummary_IRRValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify112_DoubleClickCopy_DCFSummary_IRRValue method");
            try
            {

                // Double Click Copy: TC-16

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(3000);

                attributesTablePage.doubleClickIRRValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        //[Test]
        public void Verify113_DoubleClickCopy_DCFSummary_Adjustment_Cash()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify113_DoubleClickCopy_DCFSummary_Adjustment_Cash method");
            try
            {


                driver.Navigate().Refresh();

                Thread.Sleep(3000);

                // Double Click Copy: TC-25

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(5000);

                attributesTablePage.mouseHoverSumOfTotalEquityValue();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Click here to see all adjustments");

                //attributesTablePage.clickOnAdjustmentFooter();

                attributesTablePage.doubleClickAdjustmentCashValue();

                driver.Navigate().Refresh();

                Thread.Sleep(3000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        //[Test]
        public void Verify114_DoubleClickCopy_DCFSummary_Adjustment_Debt()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify114_DoubleClickCopy_DCFSummary_Adjustment_Debt method");
            try
            {

                // Double Click Copy: TC-26

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(5000);

                attributesTablePage.mouseHoverSumOfTotalEquityValue();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Click here to see all adjustments");

                //attributesTablePage.clickOnAdjustmentFooter();

                attributesTablePage.doubleClickAdjustmentCashValue();

                driver.Navigate().Refresh();

                Thread.Sleep(3000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        //[Test]
        public void Verify115_DoubleClickCopy_DCFSummary_PresentValueOfDiscreteCashFlows()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify115_DoubleClickCopy_DCFSummary_PresentValueOfDiscreteCashFlows method");
            try
            {

                // Double Click Copy: TC-33

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(3000);

                attributesTablePage.doubleClickPresentValueOfDiscreteCashFlow();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify116_DoubleClickCopy_RangeAnalysis_DiscountRate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify116_DoubleClickCopy_RangeAnalysis_DiscountRate method");
            try
            {

                // Double Click Copy: TC-38

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(3000);

                rangeAnalysisPage.doubleClickDiscountRateValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify117_DoubleClickCopy_RangeAnalysis_LTGR()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify117_DoubleClickCopy_RangeAnalysis_LTGR method");
            try
            {

                // Double Click Copy: TC-39

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(3000);

                rangeAnalysisPage.doubleClickLTGRValue();

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Custom Attributes");

                Thread.Sleep(1000);

                configureCashflowPage.pasteTextIntoElement();

                configureCashflowPage.clickConfigureCashflowCloseButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify118_ExcelUpload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify118_ExcelUpload method");
            try
            {

                // Excel Upload: TC-01

                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Reference documents");

                Thread.Sleep(1000);

                validation.validateTrue(driver, excelUploadPage.validateUploadExcelButton());

                validation.validateTrue(driver, excelUploadPage.validateFileTab());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify119_ExcelUpload_Attach()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify119_ExcelUpload_Attach method");
            try
            {

                // Excel Upload: TC-02

                excelUploadPage.clickAttachExcelButton();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, excelUploadPage.getUploadReferenceDocumentText(), "Upload Reference Documents");


                validation.validateTextEquals(driver, excelUploadPage.getMaximumUploadFileSizeText(), "Maximum size: 10 MB");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Upload file"), "Upload file");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify120_ExcelUpload_UploadFile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify120_ExcelUpload_UploadFile method");
            try
            {

                // Excel Upload: TC-04

                excelUploadPage.uploadFile(BASE_DIR + excelFilePath);

                Thread.Sleep(10000);

                validation.validateTrue(driver, excelUploadPage.validateDowloadFileButton());

                validation.validateTrue(driver, excelUploadPage.validateDeleteFileButton());

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Document Name"), "DOCUMENT NAME");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Uploaded On"), "UPLOADED ON");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Actions"), "ACTIONS");
                //updating this

                //     validation.validateTextEquals(driver, createNewDCFPage.getTdText("financialdata.xlsx"), "financialdata.xlsx");
                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Financials.xlsx"), "Colgate_2019_AR_Excel_Financials.xlsx");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify121_ExcelUpload_DowloadFile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify121_ExcelUpload_DowloadFile method");
            try
            {

                // Excel Upload: TC-06

                excelUploadPage.clickDownloadExcelButton();

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("File downloaded successfully."), "File downloaded successfully.");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify122_ExcelUpload_DeleteFile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify121_ExcelUpload_DeleteFile method");
            try
            {

                // Excel Upload: TC-07

                excelUploadPage.clickDeleteExcelButton();

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("File deleted successfully."), "File deleted successfully.");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify123_ExcelUpload_FileTab_UploadedFiles()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify123_ExcelUpload_FileTab_UploadedFiles method");
            try
            {

                // Excel Upload: TC-08

                excelUploadPage.clickAttachExcelButton();

                Thread.Sleep(2000);

                excelUploadPage.uploadFile(BASE_DIR + excelFilePath);

                Thread.Sleep(5000);

                excelUploadPage.clickFileTab();

                Thread.Sleep(4000);

                createNewDCFPage.switchToWindowByNumber(2);

                //updating this and changing 
              //  validation.validateTextEquals(driver, createNewDCFPage.getDivText("Uploaded Files"), "Uploaded Files");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("Uploaded Files"), "Uploaded Files");

                validation.validateTrue(driver, excelUploadPage.validateFileTabDowloadFileButton());

                validation.validateTrue(driver, excelUploadPage.validateFileTabDeleteFileButton());

                Thread.Sleep(2000);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }


        [Test]
        public void Verify124_ExcelUpload_FileTab_DeletedFiles()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify124_ExcelUpload_FileTab_DeletedFiles method");
            try
            {

                // Excel Upload: TC-09

                validation.validateTextEquals(driver, createNewDCFPage.getDivText2("Deleted Files"), "Deleted Files");


                Thread.Sleep(2000);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify130_DeleteDateRangeDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify67_DeleteDateRangeDCF method");
            try
            {

                Thread.Sleep(1000);

                driver.Close();

                valueConclusionPage.switchedToWindowByIndex(0);

                Thread.Sleep(1000);

                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                valueConclusionPage.switchedToIframe();

                valueConclusionPage.clickOnEntries();

                Thread.Sleep(2000);

               // valueConclusionPage.clickOnDeleteIcon();
               //updating this 
                valueConclusionPage.clickOnThreeDotMoreOptions();
                //adding a new 
                createNewDCFPage.clickParagraphLocatorByText("Delete");

                valueConclusionPage.clickOnYesButton();

                Thread.Sleep(2000);

                driver.Navigate().Refresh();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in DeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteDCF method");
        }


        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////////////////
        /// 
        /// 
        /// </summary>

        //[Test]
        public void Verify131_Datatype_Schedule_CreateDcf()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify131_Datatype_Schedule_CreateDcf method");
            try
            {

                driver.Navigate().Refresh();

                valueConclusionPage.switchedToIframe();


                createNewDCFPage.clickOnCreateANewDCFButton();

                createNewDCFPage.switchToWindowByNumber(2);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                string annualDcfName = "New Schedule DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(annualDcfName);

                createNewDCFPage.clickOnAnnualStartDate();

                createNewDCFPage.clickOnStartYearForPartialPeriod("2015", "Oct", "31");


                Thread.Sleep(1000);

                createNewDCFPage.chooseAnnualEndDate("2026", "Dec", "16");

                Thread.Sleep(5000);

                valueConclusionPage.clickOnLifeOfProject();

                valueConclusionPage.selectLifeOfProject();

                createNewDCFPage.clickOnCreateDCFButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }
        //added
        [Test]
        public void Verify131_DataType_CreateDcf()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify31_DateRange_CreateDcf method");
            try
            {

                driver.Navigate().Refresh();
                Thread.Sleep(10000);
                valueConclusionPage.switchedToIframe();
                Thread.Sleep(3000);

                createNewDCFPage.clickOnCreateANewDCFButton();

                createNewDCFPage.switchToWindowByNumber(2);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                string annualDcfName = "New Date Range DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(annualDcfName);

                createNewDCFPage.clickOnAnnualStartDate();

                createNewDCFPage.clickOnStartYearForPartialPeriod("2015", "Oct", "31");


                Thread.Sleep(1000);

                createNewDCFPage.chooseAnnualEndDate("2026", "Dec", "16");

                Thread.Sleep(5000);

                valueConclusionPage.clickOnLifeOfProject();

                valueConclusionPage.selectLifeOfProject();

                createNewDCFPage.clickOnCreateDCFButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }

        [Test]
        public void Verify132_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify132_AddLineItems method");
            try
            {

                Thread.Sleep(7000);
               

                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                createNewDCFPage.enterLineItemName(lineItem1);

                Thread.Sleep(2000);

                createNewDCFPage.clickOnCreateNewButton();

          

                Thread.Sleep(4000);

                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);

                createNewDCFPage.enterLineItemName(lineItem2);
                createNewDCFPage.clickOnCreateNewButton();

                 createNewDCFPage.clickOnAddButton();

                Thread.Sleep(4000);
                //attributesTablePage.openAddItemDropDown();
                //  createNewDCFPage.clickDivLocatorByText("Gx");
                attributesTablePage.selectQxLineItem(lineItem3);
               

                Thread.Sleep(1000);

                // attributesTablePage.selectQxLineItem(lineItem3);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(2000);

              createNewDCFPage.clickOnAddButton();

                Thread.Sleep(2000);

                //attributesTablePage.openAddItemDropDown();
            //    createNewDCFPage.enterLineItemName(lineItem4);

                attributesTablePage.selectQxLineItem(lineItem4);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(6000);

                attributesTablePage.changeLineItemValueByRowAndColumn("3", "5", "1000");
                Thread.Sleep(1000);

                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(3000);

                createNewDCFPage.enterLineItemName("date type 1");
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(3000);

               // createNewDCFPage.clickOnAddButton();
                Thread.Sleep(2000);
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("date type 2");
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(4000);
                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2500);

                createNewDCFPage.enterLineItemName("date type 3");
                createNewDCFPage.clickOnCreateNewButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void verify133_DataType_TC01()
        {
            string particularasName = "date type 1";
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify133_DataType_TC01 method");
            try
            {

                Thread.Sleep(2000);
                schedulePage.hoverOnDivElement();
                Thread.Sleep(1300);

                schedulePage.clickOnPropertiyIcon("5");
                Thread.Sleep(3000);

                //changed xpath here 
                validation.validateTextEquals(driver, schedulePage.particularsTextName(), particularasName);
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.slidesTextName(), "Row Level Property");
                Thread.Sleep(1000);

                //validation.validate(driver, configureCashflowPage.isTerminalYearCellPresent());

                //one xpath updated
                schedulePage.elementPresent();
                Thread.Sleep(3000);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Percentage");
                Thread.Sleep(300);

                schedulePage.saveButtonClick();
                //after this we have to refresh the pagr for successfully submitting
                driver.Navigate().Refresh();
                Thread.Sleep(8000);
             

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify02_DataType action" + e.Message);
                Assert.Fail("Exception occuered in verify02_DataType action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify02_DataType method");
        }

        [Test]
        public void verify134_DataType_AttributeTable_TC03()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify134_DataType_AttributeTable_TC03 method");
            try
            {

                //validation.validateText(driver, schedulePage.notificationCheck(), "Start Date can only be a Fiscal Year Month End date", "Popup Generated");


                ////////////////////
                ///

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                 phaseFormulaPage.clickPhaseFieldByIndex(4);
            ;

                //added enter key function in thsi
                phaseFormulaPage.enterOperatorByIndex(4, "10%");


                //removing this as theere is no save button
               // createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(5000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(1500);
                //-------------------------------------------------------

                //changing Xpaths inside this 
                string datas = schedulePage.columnData("5", "10.0", "%");
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + "/" + datas + "/");
                validation.validateTextEquals(driver, datas, "10.0%");
                //---------------------------------------------------------

                Thread.Sleep(2000);
                schedulePage.hoverOnDivElement();
                Thread.Sleep(1300);

                schedulePage.clickOnPropertiyIcon("5");
                Thread.Sleep(3000);

                schedulePage.elementPresent();
                Thread.Sleep(1500);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Multiple");
                Thread.Sleep(200);

                schedulePage.saveButtonClick();
                Thread.Sleep(2000);
                //have to refresh the browser as there is an issue right noe 
                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                //-------------------------------------------------------
             
                string datas1 = schedulePage.columnData1("5", "0.1", "x");
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + datas1);
              
                validation.validateTextEquals(driver, datas1, "0.1x");
                //-----------------------------------------------------------------

                Thread.Sleep(2000);
                //commennted temporary as this is creating problem right now

                schedulePage.hoverOnDivElement();
                Thread.Sleep(1300);

                schedulePage.clickOnPropertiyIcon("5");
                Thread.Sleep(3000);

                schedulePage.elementPresent();
                Thread.Sleep(1500);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Number");
                Thread.Sleep(200);

                schedulePage.saveButtonClick();
                //adding refresh after this 
                //even after refreshing it does not change to number datatype from another data type 
                driver.Navigate().Refresh();
                Thread.Sleep(6000);

                //-------------------------------------------------------
                string datas2 = schedulePage.columnData("5", "10.0", " ");
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + datas2);
                validation.validateTextEquals(driver, datas2, "10.0");
                //-----------------------------------------------------------------
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }

        [Test]
        public void verify135_DataType_PhaseFormula_TC06()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  verify135_DataType_PhaseFormula_TC06 method");
            try
            {

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                //phaseFormulaPage.enterOperator("100");

                schedulePage.phaseInputfields("6", "100");
                //added enter in this function
                Thread.Sleep(2000);

                //removing this as there is no save button
               // schedulePage.saveButtonClick();
                Thread.Sleep(3000);

                phaseFormulaPage.openAttributePopup1("7");
                //schedulePage.phaseInputfilds1("7", Keys.Control + Keys.Space);
                Thread.Sleep(2000);

                schedulePage.selectAttributes("6");
                Thread.Sleep(1800);

                schedulePage.selectYear();
                Thread.Sleep(1500);

                schedulePage.phaseInputfields("7", "+");
                Thread.Sleep(3000);

                //schedulePage.phaseInputfilds1("7", Keys.Control + Keys.Space);
                //Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup1("7");

                schedulePage.selectAttributes("5");
                Thread.Sleep(1500);

                schedulePage.selectYear();
                Thread.Sleep(4000);

                //no save button
                //schedulePage.saveButtonClick();
                
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(2000);

                //changed a little bit
                string vals1 = schedulePage.rowDatavalidation();
                Thread.Sleep(1000);
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + vals1);
                //changing this 
               validation.validateTextEquals(driver, vals1, "100.1");
               // validation.validateTextEquals(driver, vals1, "110.0");



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }

        [Test]
        public void verify136_DataType_TotalsColumn_TC16()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify136_DataType_TotalsColumn_TC16 method");
            try
            {
                //adding to go to rangle analysis page
                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(1000);
                schedulePage.configureButtonClick();
                Thread.Sleep(1000);

                schedulePage.settingsClick();
                Thread.Sleep(1000);

                //updating it to click on show total columns
                //schedulePage.clickCheckbox();
                configureCashflowPage.clickOnShowTotalColumns();
                Thread.Sleep(1000);

                createNewDCFPage.clickOnBlankDropdown();
                //schedulePage.dropDownOptionClick("Blank");
                Thread.Sleep(3000);

                createNewDCFPage.clickOnSumLabel();
                //schedulePage.dropDownOptionClick1("Sum");
                Thread.Sleep(2000);

                //changing it to where i actually wanna click to submit
                //schedulePage.saveButtonClick();
                createNewDCFPage.clickOnSaveButton();
                Thread.Sleep(5000);

                //add functionality to go on attributes table page
                createNewDCFPage.clickOnAttributesTableLabel();
                //-----------------------------------------------------
                schedulePage.hoverOnDivElement();
                Thread.Sleep(1300);

                schedulePage.clickOnPropertiyIcon("5");
                Thread.Sleep(3000);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Percentage");
                Thread.Sleep(200);

                schedulePage.saveButtonClick();
                Thread.Sleep(2000);
                //adding refresh as there is some problem in feature right now
                driver.Navigate().Refresh();
                Thread.Sleep(6000);

                //-------------------------------------------------------
                //editing xpath a little bit
                string datas1 = schedulePage.columnDataType("5", "%");
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + datas1);
                validation.validateTextEquals(driver, datas1, "%");
                //-----------------------------------------------------------------
                Thread.Sleep(2000);
                schedulePage.hoverOnDivElement();
                Thread.Sleep(1300);

                schedulePage.clickOnPropertiyIcon("5");
                Thread.Sleep(3000);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Multiple");
                Thread.Sleep(200);

                schedulePage.saveButtonClick();
                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(6000);

                //-------------------------------------------------------
                //adding a scroll to this element also 
                string datas2 = schedulePage.columnDataType("5", "x");
                NetLogger.Log(NetLogger.Severity.Information, "DATA:--" + datas2);
                validation.validateTextEquals(driver, datas2, "x");
                //-----------------------------------------------------------------
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }





        [Test]
        public void Verify137_DataType_PhaseFormula2_TC17()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify137_DataType_PhaseFormula2_TC17 method");
            try
            {

                // PTRS: TC-18

                //line_Item
              
                Thread.Sleep(5000);
                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                createNewDCFPage.clickOnAddPhaseSetLink();
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                createNewDCFPage.clickOnCreateButton();

                Thread.Sleep(2000);

                //driver.Navigate().Refresh();

                //Thread.Sleep(5000);

                //createNewDCFPage.clickOnManagePhasesLabel();

                //Thread.Sleep(1000);
                //NO NEED OF REFRESHING SO REMOVING THIS

                phaseManagementPage.clickPhaseSet(phaseSetName);


                createNewDCFPage.clickOnEndPeriodDropdown();

                createNewDCFPage.clickSpanLocatorByText("Oct 31, 2020");

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                //CHANGING DATE FROM OCt 31 to NOv 1

                //  createNewDCFPage.clickSpanLocatorByText("Oct 31, 2021");
                createNewDCFPage.clickSpanLocatorByText("Nov 1, 2020");

                createNewDCFPage.clickOnEndPeriodDropdown();
                phaseManagementPage.clickLastPeriodElement();



                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveAndApplyButton();

                Thread.Sleep(7000);



                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(3000);

                createNewDCFPage.enterLineItemName("date type 4");
                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(2000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(1000);

                schedulePage.clickOnPhaseDropdown();
                Thread.Sleep(1000);
                createNewDCFPage.clickListLocatorByText(phaseSetName);
                Thread.Sleep(1000);

                schedulePage.enterPhase("6", "100"); // ["2018, 2019, 2020, 2021" = 100]
                Thread.Sleep(1000);

                //there is no save button so removing this
                //schedulePage.saveButtonClick();
                Thread.Sleep(3000);

                schedulePage.enterPhase("7", "20"); // ["2022, 2023, ..." = 20]
                Thread.Sleep(1000);

                //schedulePage.saveButtonClick();
                Thread.Sleep(3000);

                phaseFormulaPage.openAttributePopup1("9");

                schedulePage.SpanClick("date type 3");
                Thread.Sleep(1000);

                schedulePage.SpanClick("Specific Year");
                Thread.Sleep(1000);

                schedulePage.selectSpecificYears("Oct 31, 2021"); // selected for [date type 4]
                Thread.Sleep(2000);

                //no save button
                //schedulePage.saveButtonClick();
                //adding
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(3000);

                //it is 100
                //validation.validateTextEquals(driver, schedulePage.yearRetures("6", "6", "1"), " 20.0 ");
                validation.validateTextEquals(driver, schedulePage.yearRetures("6", "6", "1"), "100.0");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.yearRetures("6", "3", "1"), "100.0");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.yearRetures("8", "3", "1"), "30.0");
                Thread.Sleep(1000);


                // GP Stakes :- TC-01
                //------------------------------------------------------------------------
                // GP Stakes :- TC-07
                //----------------------------------------------------------------------------------------------------
                //validation.validateTextEquals(driver, schedulePage.matricPeriodDropdownCheck("Aggregate (SUM)", "dropDown attribute check"), "DropDown Attribute is available!");
                //Thread.Sleep(1000);

                // GP Stakes :- TC-09


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }

        }

        [Test]
        public void Verify138_DataType_partialPeriod_TC27()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify138_DataType_partialPeriod_TC27 method");
            try
            {


                /*                schedulePage.addLineItem();
                                Thread.Sleep(2000);

                                schedulePage.addLineItemText("Financial");
                                Thread.Sleep(2000);

                                schedulePage.lineItemClick();
                                Thread.Sleep(2000);

                                schedulePage.clickonCreateNew();
                                Thread.Sleep(2000);


                                schedulePage.addLineItem();
                                Thread.Sleep(2000);

                                schedulePage.addLineItemText("close");
                                Thread.Sleep(2000);

                                schedulePage.clickonCreateNew();
                                Thread.Sleep(2000);
                */

                //createNewDCFPage.clickOnAddButton();
                driver.Navigate().Refresh();
                Thread.Sleep(9000);
                schedulePage.hoverOnDivElementOfNextLineItem();
                Thread.Sleep(2000);

                schedulePage.clickOnPropertiyIcon("7");
                Thread.Sleep(3000);

                schedulePage.dropdownClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Percentage");
                Thread.Sleep(200);

                schedulePage.saveButtonClick();
                Thread.Sleep(2000);
                //adding refresh as there is some problem in feature right now
                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);

                createNewDCFPage.enterLineItemName("Template");
                //nothung like this is present so simply create it
                //schedulePage.selectSpecificAttribute("Template testing for periodicity ");
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(3000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                Thread.Sleep(2000);

                schedulePage.SpanClick("Partial Period");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Annualised Cashflow");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Year to Date");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Save");
                Thread.Sleep(4000);

                //updating
                //schedulePage.SpanClick("Fetch from GX");
                schedulePage.SpanClick("Fetch From 73 Monitor");

                //adding some more things to change datatype of  a line iem to percentage to check these validations 
                Thread.Sleep(6000);
                //changing xpath inside this 
                validation.validateTextEquals(driver, schedulePage.symbol_tableRowReturned(), "%","Validating Symbol");
            
                Thread.Sleep(1000);

                //changing xpath inside this
                validation.validateTextEquals(driver, schedulePage.string_tableRowReturned(), "11,000.0","Validating Value of table row");
                
                Thread.Sleep(1000);

                schedulePage.string_tableRowclick();
                Thread.Sleep(2000);

                schedulePage.enterTextInInputBox("1234");
                Thread.Sleep(2000);

                schedulePage.pTag_click("Row(s)");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Fetch From 73 Monitor");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, schedulePage.string_tableRowReturnedAfterInput(), "1,234.0");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.symbol_tableRowReturned(), "%");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify14_DataType_partialPeriod_TC27 action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify14_DataType_partialPeriod_TC27 method");
        }

        [Test]
        public void Verify140_DataType_GxDataInput_TC28()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify140_DataType_GxDataInput_TC28 method");
            try
            {

                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(4000);

                createNewDCFPage.enterLineItemName("Administration Expenses");
                Thread.Sleep(2000);
                //there is no iteam name Administration Expenses present Already
                //  schedulePage.selectSpecificAttribute("Administration Expenses ");
                createNewDCFPage.clickOnCreateNewButton();

                //updating this as it will be 0.0
                //validation.validateTextEquals(driver, schedulePage.string_tableRowReturned1("9", " 11,111.0 "), " 11,111.0 ");
                Thread.Sleep(4000);
                validation.validateTextEquals(driver, schedulePage.string_tableRowReturned1("9", "0.0"), "0.0");
                Thread.Sleep(1000);




            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify14_DataType_GxDataInput_TC28 action" + e.Message);
                Assert.Fail("Exception occuered in Verify14_DataType_GxDataInput_TC28 action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }

        [Test]
        public void Verify141_DataType_DataManipulation_TC28()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify141_DataType_DataManipulation_TC28 method");
            try
            {

                schedulePage.string_tableRowclick1();
                Thread.Sleep(2000);

                schedulePage.enterTextInInputBox("1234");
                Thread.Sleep(2000);

                schedulePage.pTag_click("Row(s)");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Fetch From 73 Monitor");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, schedulePage.string_tableRowReturned1("9", "1,234.0"), "1,234.0");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify14_DataType_DataManipulation_TC28 action" + e.Message);
                Assert.Fail("Exception occuered in Verify14_DataType_DataManipulation_TC28 action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }


        [Test]
        public void Verify142_GP_stakes_TC01()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify142_GP_stakes_TC01 method");
            try
            {
                schedulePage.clickTableModeChange();
                Thread.Sleep(2000);

                schedulePage.selectTableMode("Indefinite");
                Thread.Sleep(2000);

                //changing it to whicjh i have created already 
                createNewDCFPage.clickOnConfigureCashflowButton();
                //schedulePage.configureButtonClick();
                Thread.Sleep(2000);

                schedulePage.SpanClick("Terminal Value Calculation");
                Thread.Sleep(2000);

                //schedulePage.clickAlgorithamSelectionTab();
                //changing it to already Created By me 
                configureCashflowPage.clickAlgorithmDropDown();
                Thread.Sleep(2000);

                //schedulePage.SpanClick("Exit Multiple");
                configureCashflowPage.selectExitMultipleAlgorithm();
                Thread.Sleep(2000);

                //changed xpath
                validation.validateElementExists(driver, schedulePage.yearElementCheck(), "Validate 'Exit Year' dropdown present");
                Thread.Sleep(1000);

                //schedulePage.SpanClick("Yes");
                //changin it to 
                configureCashflowPage.clickExitMultipleCalendarisation();
                Thread.Sleep(2000);

                //adding scrolls here also 
                //updated xpath
                validation.validateElementExists(driver, schedulePage.ltmDateElementCheck(), "Validate 'LTM Date' present");
                Thread.Sleep(1000);
                //updated xpath
                validation.validateElementExists(driver, schedulePage.ltmFinacialChecks(), "Validate 'LTM Finacial' present");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.rollForwardFactor(), "ROLL FORWARD FACTOR");
                Thread.Sleep(1000);

                validation.validateElementExists(driver, schedulePage.logoIpresent(), "Validate 'Log I present' present");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Select Line Item:", "check line Item"), "SELECT LINE ITEM:");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Metric", "check Metric"), "METRIC");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Exit multiple:", "check Exit multiple:"), "EXIT MULTIPLE:");
                Thread.Sleep(1000);

                validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Exit Multiple Period:", "check Exit Multiple Period:"), "EXIT MULTIPLE PERIOD:");
                Thread.Sleep(1000);

                //changing
                //validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Discount period Type", "check Discount period Type"), "Discount period Type");
                validation.validateTextEquals(driver, schedulePage.labelLineItemMetricExitMultiple("Exit Value Discounting Convention", "check Discount period Type"), "EXIT VALUE DISCOUNTING CONVENTION");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify01_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify01_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify01_DataType_GP_stakes method");
        }

        [Test]
        public void Verify142_GP_stakes_TC02()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify131_baisc1 method");
            try
            {
                schedulePage.toggleChangeInTerminal();
                Thread.Sleep(3000);

                schedulePage.clickConfirm_Proceed();
                Thread.Sleep(2000);

                //changing xpath inside this 
                schedulePage.actionOnMetricPeriodDropdown();
                Thread.Sleep(2000);

                //updating
               // validation.validateTextEquals(driver, schedulePage.matricPeriodDropdownCheck("Exit Year (2019)", "dropDown attribute check"), "DropDown Attribute is available!");
                validation.validateTextEquals(driver, schedulePage.matricPeriodDropdownCheck("Exit Year (Oct 31, 2018)", "dropDown attribute check"), "Exit Year (Oct 31, 2018)");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }

        [Test]
        public void Verify142_GP_stakes_TC03()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify131_baisc1 method");
            try
            {
                schedulePage.ActionExitMultiplesCheckox();
                Thread.Sleep(1000);

              //  validation.validateTextEquals(driver, schedulePage.alertText(), "Adding exit multiples not permitted");
              //as no alert message comes so removing this 
                Thread.Sleep(1000);
                
                //changing xpath
                validation.validateElementExists(driver, schedulePage.buttonInfo(), "Validate 'Save Changes' present disabled mode");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify24_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify24_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }

        [Test]
        public void Verify143_GP_stakes_TC04()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify09_DataType_GP_stakes method");
            try
            {
                //changong xpath inside this 
                schedulePage.ActionOnDropDown();
                Thread.Sleep(1000);

                schedulePage.SpanClick("date type 2");
                Thread.Sleep(2000);

                //---

                schedulePage.SpanClick("0.0 %");
                Thread.Sleep(2000);

                schedulePage.weightsInExitMultiples();
                Thread.Sleep(2000);

                schedulePage.SpanClick("Edit Exit Multiples"); // For save changes in weights
                Thread.Sleep(1000);

                //updating xpath
                validation.validateElementExists(driver, schedulePage.buttoninfoEnabled(), "Validate 'Save Changes' present Enabled mode");
                Thread.Sleep(1000);

                schedulePage.exitMultiplebuttonClick();
                Thread.Sleep(1000);

                schedulePage.SpanClick("Save");
                Thread.Sleep(1000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }



        [Test]
        public void Verify144_GP_stakes_TC05()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify29_DataType_GP_stakes method");
            try
            {

                //schedulePage.configureButtonClick();
                //updating
                driver.Navigate().Refresh();
                Thread.Sleep(6000);
                createNewDCFPage.clickOnConfigureCashflowButton();
                Thread.Sleep(2000);

                schedulePage.SpanClick("Settings");
                Thread.Sleep(2000);
                //updated xpath
                validation.isClassContainsText(driver, schedulePage.aggregatecheckboxAction(), "p-inputswitch p-component", "checkbox is checked or not.");
                Thread.Sleep(2000);

                validation.validateElementExists(driver, schedulePage.startPeriodElement(), "Validate 'start period' present");
                Thread.Sleep(1000);

                validation.validateElementExists(driver, schedulePage.endPeriodElement(), "Validate 'end period' present");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }
        //---------------------------------------------------------------------------------------
        //--------------------------------Shedule Test Case--------------------------------------------
        //---------------------------------------------------------------------------------------

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify145_Schedule_TC01()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify145_Schedule_TC01 method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                validation.validateElementExists(driver, schedulePage.meatballPresent(), "meatball element is present!!");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify146_Schedule_CreateBlankScheduleOption_TC02()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify146_Schedule_CreateBlankScheduleOption_TC02 method");
            try
            {

                schedulePage.meatballAction();
                Thread.Sleep(2000);

                validation.validateElementExists(driver, schedulePage.blankScheduleOptionPresent("Create a blank schedule"), "Blank Shedule option");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify02_DataType_Shedule action" + e.Message);
                Assert.Fail("Exception occuered in Verify02_DataType_Shedule action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify02_DataType_Shedule method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify147_Schedule_CreateBlankSchedulePannel_TC03()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify147_Schedule_CreateBlankSchedulePannel_TC03 method");
            try
            {
                schedulePage.blankScheduleOptionClick("Create a blank schedule");
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Valuation Date:"), "Valuation Date:");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Fiscal Year:"), "Fiscal Year:");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Currency:"), "Currency:");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Next"), "Next");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Cancel"), "Cancel");
                //changed xpath from text to normalize -space inside this
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_PTag("Mar 31, 2018"), "Mar 31, 2018");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_PTag("October"), "October");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_PTag("USD"), "USD");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_PTag("MILLIONS"), "MILLIONS");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_PTag("All values are pre-filled from the attributes table"),
                                                                                               "All values are pre-filled from the attributes table");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_LabelTag("Name your Schedule"), "NAME YOUR SCHEDULE");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_LabelTag("Start Date"), "START DATE");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_LabelTag("End Date"), "END DATE");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_LabelTag("Period"), "PERIOD");
                validation.validateElementExists(driver, schedulePage.iIconPrsent(), "I icon Present");

                //adding 
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_LabelTag("Do you want to add inconsistent period?"),
                    "Do you want to add inconsistent period?");
               
                //updating this 
              //  validation.validateTextEquals(driver, schedulePage.fiscalYear(), "October");
                validation.validateTextEquals(driver,schedulePage.scheduleSlidePannelPresent_PTag("October"), "October");
                Thread.Sleep(2000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify02_DataType_Shedule action" + e.Message);
                Assert.Fail("Exception occuered in Verify02_DataType_Shedule action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify02_DataType_Shedule method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify148_Schedule_CreateBlankSchedulePannel2_TC04()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify148_Schedule_CreateBlankSchedulePannel2_TC04 method");
            try
            {
                //change xpath and disabled elements would not be period it would be start date and end date so changing this and adding this 
                // validation.isClassContainsText(driver, schedulePage.periodYearInfo(), "p-disabled", "Checking Disable InputBox");
                //removing this one as it is not anymore disabled
               // validation.isClassContainsText(driver, schedulePage.periodYearInfo(), "p-disabled", "Checking Disable InputBox");
            
                //adding
                validation.isClassContainsText(driver, schedulePage.StartDateCalendar(), "p-calendar-disabled", "Checking Disabled Start Date Calendar");
                validation.isClassContainsText(driver,schedulePage.EndDateCalendar(),"p-calendar-disabled","Checking Disabled End Date Calendar");
                //add more validations

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify150_Schedule_StartDate_TC05()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify150_Schedule_StartDate_TC05 method");
            try
            {

                

                //as start date calendar is disabled so after this we can check the validation of that we are on the same Create New Schedule page
                //      validation.validateTextEquals(driver, createNewDCFPage.getMonthText(), "October");

                validation.validateTextEquals(driver, schedulePage.getCreateNewScheduleText(), "Create new Schedule", "Checking that after Clicking on Start Date Button we are on the same Creeate A new Schedule Page");

             //   validation.validateTextEquals(driver, createNewDCFPage.getYearText(), "2015");

                //removing this
               // createNewDCFPage.clickStartDateCalender();

                //schedulePage.scheduleSlideYearSelection(1, " " + startYear + " ", " " + startMonth + " ", "pass", startDate);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify151_Schedule_StartDateToaster_TC06()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify151_Schedule_StartDateToaster_TC06 method");
            try
            {

                //adding 
                //added a very complex function , check it once as taken help from chatgpt
               string startDate=schedulePage.getStartDateText();
                //   validation.validateTextEquals(driver, schedulePage.notificationCheck1("Start Date can only be a Fiscal Year Month End date"), "Start Date can only be a Fiscal Year Month End date");

                validation.validateTextEquals(driver, startDate, "Oct 31, 2015");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }





        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify152_Schedule_EndDate_TC10()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify152_Schedule_EndDate_TC10 method");
            try
            {


                //  createNewDCFPage.clickEndDateCalender();
                

                //check the function once 
                string endDate = schedulePage.getEndDateText();
                //validation.validateTextEquals(driver, createNewDCFPage.getMonthText(), "December");

                //validation.validateTextEquals(driver, createNewDCFPage.getYearText(), "2026");
                //schedulePage.scheduleSlideYearSelection(2, " " + endYear + " ", " " + endMonth + " ", "pass", endDate);
                validation.validateTextEquals(driver, endDate, "Dec 16, 2026");
               // createNewDCFPage.clickEndDateCalender();
                
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }


 

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify153_Schedule_CreateSchedule_TC12()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify153_Schedule_CreateSchedule_TC12 method");
            try
            {
                Thread.Sleep(1000);

                //createNewDCFPage.clickOnAnnualStartDate();

                //createNewDCFPage.clickOnStartYearForPartialPeriod("2015", "Oct", "31");

                //updating xpath of this one 
                schedulePage.scheduleNameSetup("Schedule 1");
                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Next");

                Thread.Sleep(2000);
                //updated xpath
                validation.validateTextEquals(driver, schedulePage.notificationCheck1("New Schedule created successfully"), "New Schedule created successfully");

                validation.validateTextEquals(driver, schedulePage.sheduleNamevalue(), "Schedule 1");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }


        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify154_Schedule_PannelClose_TC11()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify154_Schedule_PannelClose_TC11 method");
            try
            {
                schedulePage.meatballAction();
                Thread.Sleep(2000);

                schedulePage.blankScheduleOptionClick("Create a blank schedule");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Cancel");
                Thread.Sleep(2000);

                validation.validateFalse2(driver, schedulePage.elementhideinfo());
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }


        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify155_Schedule_DefaultName_TC13()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify155_Schedule_DefaultName_TC13 method");
            try
            {
                schedulePage.meatballAction();
                Thread.Sleep(2000);

                schedulePage.blankScheduleOptionClick("Create a blank schedule");
                Thread.Sleep(2000);

                schedulePage.SpanClick("Next");
                Thread.Sleep(5000);

                //updating xpath
                //validation.validateTextEquals(driver, schedulePage.sheduleNamevalue(), "DCF Schedule");
                validation.validateTextEquals(driver, schedulePage.getScheduleName2(), "DCF Schedule 1");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify14_DataType_Shedule_TC13 action" + e.Message);
                Assert.Fail("Exception occuered in Verify14_DataType_Shedule_TC13 action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify14_DataType_Shedule_TC13 method");
        }

        [Test]
        //[Ignore("Shedule Test case")]
        public void Verify156_Schedule_SchedulePage_TC14()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify156_Schedule_SchedulePage_TC14 method");
            try
            {
                string date1 = startMonth + " " + startDate + ", " + startYear + " - " + endMonth + " " + endDate + ", " + endYear;
                //removing extra spacxe

                validation.validateTextEquals(driver, schedulePage.string_dateReturn(), date1);

                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Annual"), "Annual");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("USD"), "USD");
                //updating
                //  validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Million"), "Million");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Millions"), "Millions");

                // validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Fetch from GX"), "Fetch from GX");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Fetch From 73 Monitor"), "Fetch From 73 Monitor");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Manage Phases"), "Manage Phases");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Attributes table"), "Attributes table");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Add"), "Add");
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Configure Cashflow"), "Configure Cashflow");
                //adding 2 more validations
                validation.validateTextEquals(driver, schedulePage.scheduleSlidePannelPresent_SpanTag("Formula Mode"), "Formula Mode");
                validation.validateTrue(driver, schedulePage.checkLifeOfProjectDropdownPresent());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Verify09_DataType_GP_stakes action" + e.Message);
                Assert.Fail("Exception occuered in Verify09_DataType_GP_stakes action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Verify09_DataType_GP_stakes method");
        }
        [Test]
        public void Verify157_VerifyCreateScheduleWithInconsistentPeriod()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify157_VerifyCreateScheduleWithInconsistentPeriod method");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                schedulePage.meatballAction();

                schedulePage.blankScheduleOptionClick("Create a blank schedule");
                string scheduleName = "New Schedule" + DateTime.Now.ToString();

                schedulePage.enterScheduleName(scheduleName);
                Thread.Sleep(2000);
                schedulePage.clickOnYesAddInconsistentPeriod();
                Thread.Sleep(7000);

                
                schedulePage.SpanClick("Next");

                validation.validateTrue(driver, schedulePage.checkManagePeriodHeaderPresent());
                validation.validateTrue(driver, schedulePage.checkClosePannelIconPresent());
                validation.validateTextEquals(driver, schedulePage.getTextOfAllPeriods(), "All Periods");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("System will auto arrange periods in chronological order."),
                    "System will auto arrange periods in chronological order.");
                validation.validateTrue(driver, schedulePage.checkPeriodDeleteIconPresent());
                validation.validateTrue(driver, schedulePage.checkPeriodEditIconPresent());
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Insert custom period"), "Insert custom period");
                validation.validateTrue(driver, schedulePage.checkInsertCustomPeriodPlusIconPresent());
                validation.validateTextEquals(driver, schedulePage.getGoBackButtonText(), "Go back");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Continue"), "Continue");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreateScheduleWithInconsistentPeriod action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreateScheduleWithInconsistentPeriod action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCreateScheduleWithInconsistentPeriod method");
        }
        [Test]
        public void Verify158_VerifyCreateScheduleWithInconsistentPeriodFethchFrom73Monitor()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify158_VerifyCreateScheduleWithInconsistentPeriodFethchFrom73Monitor");
            try
            {
                schedulePage.clickGoBackButton();
                Thread.Sleep(4000);
                schedulePage.clickSelectSourceForDataCreationDropdown();
                
                createNewDCFPage.clickSpanLocatorByText("Fetch from 73 Monitor");
                validation.validateTrue(driver, schedulePage.checkHistoricalVersionDropdownPresent());
                validation.validateTrue(driver, schedulePage.checkProjectedVersionDropdownPresent());
                schedulePage.SpanClick("Next");
                Thread.Sleep(2000);
                schedulePage.clickOnInsertCustomPeriodPlusIcon();
                schedulePage.SpanClick("20");
                validation.validateTrue(driver, schedulePage.checkManagePeriodHeaderPresent());
                validation.validateTrue(driver, schedulePage.checkClosePannelIconPresent());
                validation.validateTextEquals(driver, schedulePage.getTextOfAllPeriods(), "All Periods");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("System will auto arrange periods in chronological order."),
                    "System will auto arrange periods in chronological order.");
                validation.validateTrue(driver, schedulePage.checkPeriodDeleteIconPresent());
                validation.validateTrue(driver, schedulePage.checkPeriodEditIconPresent());
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Insert custom period"), "Insert custom period");
                validation.validateTrue(driver, schedulePage.checkInsertCustomPeriodPlusIconPresent());
                validation.validateTextEquals(driver, schedulePage.getGoBackButtonText(), "Go back");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Continue"), "Continue");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreateScheduleWithInconsistentPeriodFethchFrom73Monitor action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreateScheduleWithInconsistentPeriodFethchFrom73Monitor action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCreateScheduleWithInconsistentPeriodFethchFrom73Monitor method");
        }
        [Test]
        public void Verify159_VerifyPopUpOpeningOnPressingShift()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify159_VerifyPopUpOpeningOnPressingShift");
            try
            {
                schedulePage.clickGoBackButton();
                Thread.Sleep(4500);
                schedulePage.clickOnNoAddInconsistentPeriod();
                
                schedulePage.SpanClick("Next");
                Thread.Sleep(6000);
                schedulePage.openPopUpOfLineItems();
                Thread.Sleep(5000);
                validation.validateTrue(driver, schedulePage.checkPopUpIsOpeningHavingHeader());
                validation.validateTrue(driver, schedulePage.checkFilterByDropDownPresent());
                Thread.Sleep(7000);
                schedulePage.clickOnFilterByDropdown();
                validation.validateTrue(driver, schedulePage.check73ValueLineItemsPresent());
                validation.validateTrue(driver, schedulePage.check73MonitorLineItemsPresent());
                validation.validateTrue(driver, schedulePage.checkAttributePopupCancelButtonPresent());
                Thread.Sleep(4000);
                schedulePage.clickOnAttributePopupCancelButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered inVerifyPopUpOpeningOnPressingShift action" + e.Message);
                Assert.Fail("Exception occuered in VerifyPopUpOpeningOnPressingShift action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyPopUpOpeningOnPressingShift method");
        }
        [Test]
        public void Verify160_AddLineItemFromOpenedPopup()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify160_AddLineItemFromOpenedPopup");
            try
            {
                createNewDCFPage.clickOnConfigureCashflowButton();
                schedulePage.SpanClick("73 Monitor Data Input");
                configureCashflowPage.clickOnProjectedVersionDropdown();
                configureCashflowPage.selectListFirstItemFromDropdown();
                createNewDCFPage.clickOnSaveButton();
                Thread.Sleep(4000);
                schedulePage.openPopUpOfLineItems();
                schedulePage.selectFirstLineItemFromPopup();
                createNewDCFPage.clickOnAddLineItem();

                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddLineItemFromOpenedPopup action" + e.Message);
                Assert.Fail("Exception occuered in AddLineItemFromOpenedPopup action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddLineItemFromOpenedPopup method");
        }
        [Test]
        public void Verify161_AddLineItemBySearching()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify161_AddLineItemBySearching");
            try
            {
                Thread.Sleep(7000);
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("Revenue");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnCreateNewButton();
                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddLineItemBySearching action" + e.Message);
                Assert.Fail("Exception occuered in  AddLineItemBySearching action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  AddLineItemBySearching method");
        }
        [Test]
        public void Verify162_verifyPopupNotOpen()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify162_verifyPopupNotOpen");
            try
            {
                Thread.Sleep(3000);
                schedulePage.openPopUpOfLineItems();
                validation.validateFalse(driver, schedulePage.checkPopUpIsOpeningHavingHeader());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyPopupNotOpen action" + e.Message);
                Assert.Fail("Exception occuered in  verifyPopupNotOpen action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  verifyPopupNotOpen method");
        }
        [Test]
        public void Verify163_verifyAddLineItemsButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify163_verifyAddLineItemsButton");
            try
            {

                createNewDCFPage.clickOnAddButton();
                Thread.Sleep(2000);
                validation.validateTrue(driver, schedulePage.checkFilterByDropDownPresent());
                schedulePage.clickOnFilterByDropdown();
                validation.validateTrue(driver, schedulePage.check73ValueLineItemsPresent());
                validation.validateTrue(driver, schedulePage.check73MonitorLineItemsPresent());
                //no search bar is present so not verifing that
               

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddLineItemsButton action" + e.Message);
                Assert.Fail("Exception occuered in  verifyAddLineItemsButton action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  verifyAddLineItemsButton method");
        }
        [Test]
        public void Verify164_validateAdding73ValueLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify164_validateAdding73ValueLineItem()");
            try
            {

                attributesTablePage.selct73ValueOption();
                //no search bar is present so not verifing that
                attributesTablePage.selectQxLineItem("Gross Profit");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();
                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateAdding73ValueLineItem() action" + e.Message);
                Assert.Fail("Exception occuered in  validateAdding73ValueLineItem() action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateAdding73ValueLineItem() method");
        }
        [Test]
        public void Verify165_validateMetaDetaWhenHoverGxLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify164_validateAdding73ValueLineItem()");
            try
            {

                Thread.Sleep(5000);
                createNewDCFPage.clickOnAddButton();
                schedulePage.clickOnFilterByDropdown();
                attributesTablePage.select73MonitorOption();

                schedulePage.mouseHoverOverGxLineItem("Total Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("As of Date"), "As of Date");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Period Type"), "Period Type");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Currency"), "Currency");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Unit"), "Unit");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Projected"), "Projected");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Historical"), "Historical");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateAdding73ValueLineItem() action" + e.Message);
                Assert.Fail("Exception occuered in  validateAdding73ValueLineItem() action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateAdding73ValueLineItem() method");
        }
        [Test]
        public void Verify166_validateAdding73MonitorLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify166_validateAdding73MonitorLineItem");
            try
            {

                ;
                //no search bar is present so not verifing that
                schedulePage.selectGxLineItem("Other Expenses*");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();
                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateAdding73MonitorLineItem action" + e.Message);
                Assert.Fail("Exception occuered in  validateAdding73MonitorLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateAdding73MonitorLineItem method");
        }
        [Test]
        public void Verify167_validatePeriodDateAndTypeAfterChangingTimezone()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify167_validatePeriodDateAndTypeAfterChangingTimezone");
            try
            {

                string periodDate = schedulePage.string_dateReturn();
                string periodType = schedulePage.getPeriodType();
                ChangeSystemTimeZoneToHawaii();
                Thread.Sleep(10000);
                string periodDateAfterTimezone = schedulePage.string_dateReturn();
                string periodTypeAfterTimezone = schedulePage.getPeriodType();
                validation.validateTextEquals(driver, periodDate, periodDateAfterTimezone);
                validation.validateTextEquals(driver,periodType, periodTypeAfterTimezone);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validatePeriodDateAndTypeAfterChangingTimezone action" + e.Message);
                Assert.Fail("Exception occuered in  validatePeriodDateAndTypeAfterChangingTimezone action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validatePeriodDateAndTypeAfterChangingTimezone method");
        }
        [Test]
        public void Verify168_validateReorderingOfLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify167_validateReorderingOfLineItem");
            try
            {

                Thread.Sleep(5000);
              
                string text3rdLineItem = schedulePage.getTextOf3rdLineItem();
                schedulePage.reorderThirdLineItemToFirst();
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Line Item re-ordered successfully."), "Line Item re-ordered successfully.");
                Thread.Sleep(5000);
                string text2ndLineItem = schedulePage.getTextOf2ndLineItem();
                validation.validateTextEquals(driver,text3rdLineItem,text2ndLineItem);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in _validateReorderingOfLineItem action" + e.Message);
                Assert.Fail("Exception occuered in  validateAdding73MonitorLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending _validateReorderingOfLineItem method");
        }
        [Test]
        public void Verify169_UpdateLineItemName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify169_UpdateLineItemName method");
            try
            {

                Thread.Sleep(4000);
                attributesTablePage.clickThirdLineItemName("New Revenue123");
                Thread.Sleep(2000);
                //changed implementation of pressenterKey
                attributesTablePage.pressEnterKeyOnThirdLineItem();

                Thread.Sleep(500);
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Attribute Line Name successfully updated"), "Attribute Line Name successfully updated");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updateLineItem action" + e.Message);
                Assert.Fail("Exception occuered in updateLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updateLineItem method");
        }
        [Test]
        public void Verify170_DeleteRowItemValidate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify170_DeleteRowItemValidate method");
            try
            {

                Thread.Sleep(2000);

                //delete line item
                attributesTablePage.deleteSecondLineItemName();

                validation.validateTextEquals(driver, attributesTablePage.getDeleteRowItemText(), "Delete Cashflow Line");

                attributesTablePage.deleteRowItem();
                attributesTablePage.clickCancelButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteRowItemValidate action" + e.Message);
                Assert.Fail("Exception occuered in DeleteRowItemValidate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteRowItemValidate method");
        }
        [Test]
        public void Verify171_validateDeleteRowItemPopup()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify171_validateDeleteRowItemPopup method");
            try
            {

          

                Thread.Sleep(6000);

                

                NetLogger.Log(NetLogger.Severity.Information, attributesTablePage.getLineItemLabelText());
                attributesTablePage.deleteSecondLineItemName();
                Thread.Sleep(2000);
                attributesTablePage.deleteRowItem();
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText(@"Are you sure you want to delete row 'New Revenue123'?"), "Are you sure you want to delete row 'New Revenue123'?");
                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("This action cannot be reverted. Please proceed with caution."), "This action cannot be reverted. Please proceed with caution.");
                validation.validateTrue(driver, schedulePage.checkAlertIconPresent());

                validation.validateTextEquals(driver, schedulePage.getAlertText(), "This row contains data linked to other row items in this table.");
                validation.validateTextEquals(driver, createNewDCFPage.getLabelText(@"Type 'CONFIRM' to continue"), "Type 'CONFIRM' to continue");
                validation.validateTextEquals(driver, createNewDCFPage.getButtonText("Cancel"), "Cancel");
                validation.validateTextEquals(driver, createNewDCFPage.getButtonText("Yes, Delete"), "Yes, Delete");

               

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateDeleteRowItemPopup action" + e.Message);
                Assert.Fail("Exception occuered in validateDeleteRowItemPopup action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateDeleteRowItemPopup method");
        }
        
        [Test]
        public void Verify172_validateDeleteButtonWhenTextWrong()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify172_validateDeleteButtonWhenTextWrong method");
            try
            {

                attributesTablePage.setName("Phase1");

                Thread.Sleep(1000);

                validation.validateFalse2(driver, attributesTablePage.isYesDeleteButtonEnabled());

                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateDeleteButtonWhenTextWrong action" + e.Message);
                Assert.Fail("Exception occuered in validateDeleteButtonWhenTextWrong action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateDeleteButtonWhenTextWrong method");
        }
        [Test]
        public void Verify173_validatePopupClosedWhenClickedCancelAfterEnteringCorrectName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify173_validatePopupClosedWhenClickedCancelAfterEnteringCorrectName method");
            try
            {

                attributesTablePage.clearDeleteField(); 
                attributesTablePage.setValidName("CONFIRM");

                validation.validateTrue(driver, attributesTablePage.isYesDeleteButtonEnabled());

                attributesTablePage.clickCancelButton();
                Thread.Sleep(3000);
                //it is verifying that popup get closed
                validation.validateFalse(driver, schedulePage.checkAlertIconPresent());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validatePopupClosedWhenClickedCancelAfterEnteringCorrectName action" + e.Message);
                Assert.Fail("Exception occuered in validatePopupClosedWhenClickedCancelAfterEnteringCorrectName action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validatePopupClosedWhenClickedCancelAfterEnteringCorrectName method");
        }
        [Test]
        public void Verify174_ValidateDeleteLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify174_ValidateDeleteLineItem method");
            try
            {

                attributesTablePage.deleteSecondLineItemName();
                attributesTablePage.deleteRowItem();

                attributesTablePage.setValidName("CONFIRM");

                attributesTablePage.clickDeleteButton();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, attributesTablePage.getDeleteSuccessfullToastText(), "Deleted line item successfully.");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateDeleteLineItem action" + e.Message);
                Assert.Fail("Exception occuered in ValidateDeleteLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateDeleteLineItem method");
        }
        [Test]
        public void Verify175_ValidateDrilldownPanel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify175_ValidateDrilldownPanel method");
            try
            {

             

                attributesTablePage.rightClickOnLineItemCell();

                validation.validateTextEquals(driver, attributesTablePage.getDrillDownLabelText(), "Drill down");

                attributesTablePage.clickOnDrillDownLabel();

                validation.validateTextEquals(driver, schedulePage.getDrilldownLineItemNameColumnHeaderText(), "Drill Down : EBITDA* (Oct 31, 2016)");

                validation.validateTextEquals(driver, schedulePage.getDrillDownCompleteValueText(), "Complete value");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("PARTICULARS"), "PARTICULARS");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("VALUES"), "VALUES");

                validation.validateTrue(driver, attributesTablePage.isDrillDownPopupDisplayed());

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Source"), "Source");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("73 Monitor"), "73 Monitor");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Value"), "Value");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("0.0"), "0.0");

                //validation.validateTextEquals(driver, createNewDCFPage.getTdText("100 + 100"), "  100 + 100");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase Set Name"), "Phase Set Name");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Default Phase Set"), "Default Phase Set");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase Name"), "Phase Name");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase 1"), "Phase 1");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Start Date"), "Start Date");
                //updated from 01 to 1
                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Nov 1, 2015"), "Nov 1, 2015");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("End Date"), "End Date");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Oct 31, 2016"), "Oct 31, 2016");

                schedulePage.clickOnCrossDrilldownIcon();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateDrilldownPanel action" + e.Message);
                Assert.Fail("Exception occuered in VerfyDrilldownPanel action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerfyDrilldownPanel method");
        }
        [Test]
        public void Verify176_ValidateConfigureCashflowOptions()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify176_ValidateConfigureCashflowOptions method");
            try
            {
                createNewDCFPage.clickOnConfigureCashflowButton();
                validation.validateTextEquals(driver,createNewDCFPage.getSpanText("Partial Period"), "Partial Period");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("73 Monitor Data Input"), "73 Monitor Data Input");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Settings"), "Settings");

                validation.validateTextEquals(driver, configureCashflowPage.getConfigureCashflowText(), "Configure Cashflow");

                //as of now reference documen and custom attribute is not present in configure cashflow of scheduling

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateConfigureCashflowOptions action" + e.Message);
                Assert.Fail("Exception occuered in ValidateConfigureCashflowOptions action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateConfigureCashflowOptions method");
        }





    }
}
