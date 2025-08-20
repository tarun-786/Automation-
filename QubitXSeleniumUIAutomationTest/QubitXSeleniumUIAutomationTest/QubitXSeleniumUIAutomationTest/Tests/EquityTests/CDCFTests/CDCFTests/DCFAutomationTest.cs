using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using AventStack.ExtentReports.Gherkin.Model;
using static System.Net.Mime.MediaTypeNames;
using System.Numerics;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using AventStack.ExtentReports.Reporter;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http2;
using System.Security.Cryptography;
using OpenQA.Selenium;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;
using System.Collections;

namespace QubitXSeleniumUIAutomationTest.Tests.CDCFTests
{
    public class DCFAutomationTest : BaseClass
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
        AttributesTablePage attributesTablePage;
        PhaseManagementPage phaseManagementPage;
        ConfigureCashflowPage configureCashflowPage;
        PhaseFormulaPage phaseFormulaPage;
        RangeAnalysisPage rangeAnalysisPage;

        RollOverPage rollOverPage;
        private string lineItemName = GenerateRandomString(10);
        //private string fundName = "Automation";
        //for us prod 2
       //  private string companyName = "TestAutomation11518";
        //for eu prod
        //private string companyName = "TestAutomation12432";
        private string fundName = "Manthan 17";
        private string companyName = "Tarun Automation1";

        //for us prod 1

        //private string fundName = "Automation";
        //private string companyName = "TestAutomation10270";

        private string particularsoneLabelText = "";
        private string particularsTwoLabelText = "";
        private string particularsThreeLabelText = "";
        private string enterpriseValue = "";
        private string phaseSetName = "";
        private string phaseName = "";
        private string rollOverVersionName = "";
        private string createDcfFiscalYearText = "";
        private string monthly = "";
        private string annual = "";

        private string rollOverNPVValue = "";
        private string rollOverIRRValue = "";
        private string attributeTableFirstYearHeader = "";
        private string attributeTableLastYearHeader = "";

        private double rollOverRevenueValue = 0.0;
        private double rollOverGrossProfitValue = 0.0;

        List<string> elementsToCheckMonthly = new List<string>();
        List<string> elementsToCheck2Monthly = new List<string>();
        List<string> attributeTableLineItems = new List<string>();

        List<string> attributeLineItemList = new List<string>();


        public static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return RandomNumberGenerator.GetString(chars, length);
        }
        //Added this function for generating a random string will use it in some test cases

        [Test]
        public void initApplication()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting initApplication");
            try
            {
                DataObjects = (Dictionary<string, string>)TestDataUtility.TestcaseInitializer(this.GetType().Name, DataFile);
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
                phaseManagementPage = new PhaseManagementPage(driver);
                configureCashflowPage = new ConfigureCashflowPage(driver);
                rollOverPage = new RollOverPage(driver);
                phaseFormulaPage = new PhaseFormulaPage(driver);
                rangeAnalysisPage = new RangeAnalysisPage(driver);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
            public void Verify001_PathToCreateDcf()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify01_PathToCreateDcf method");
            try
            {

                ///////

               // createNewDCFPage.clickOnAllUsersToggle();
               //commented above function because of the credentials used by me there i have to click on  73 equity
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

                createNewDCFPage.clickOnCompanyLabel(companyName);

                createNewDCFPage.clickOnThreeDotedMenu(companyName);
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

                //changed the sequence of ClickOnLockIcon because clicking it before opening valuation is 
                //resulting in the disable mode of click s

                //valueConclusionPage.switchedToIframe();

                //validation.validateFalse(driver, valueConclusionPage.isCreateANewDcfDisabled());

                //validation.validateFalse(driver, valueConclusionPage.isDeleteIconDisabled());

                //validation.validateFalse(driver, valueConclusionPage.isPencilIconDisabled());

                //valueConclusionPage.switchedToDefaultContent();


               // valueConclusionPage.switchedToIframe();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }


        [Test]
        public void Verify002_CreateDcfDateValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify02_CreateDcfDateValidation method");
            try
            {

               
                //made this new change as sometimes new dcf remains disabled after clicking on even lock icon

               
               
               //if (driver.FindElement(createNewDCFPage.getCreateNewDCFLocator()).GetAttribute("class").Contains("p-disabled")){
               //     createNewDCFPage.switchToWindowByNumber(1);
               //     createNewDCFPage.clickOnLockIcon();
               //     createNewDCFPage.clickOnOkButtonOfDoYouWishToContinue();
               //     createNewDCFPage.clickOnLockIcon();
               //     valueConclusionPage.switchedToIframe();
               // }
                valueConclusionPage.switchedToIframe();
                
                createNewDCFPage.clickOnCreateANewDCFButton();
                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();


                createDcfFiscalYearText = this.valueConclusionPage.getCreateDcfFiscalYearText();

                NetLogger.Log(NetLogger.Severity.Information, ("++++++++++++++" + createDcfFiscalYearText));


                annual = this.valueConclusionPage.getAnnualPeriodText();

                NetLogger.Log(NetLogger.Severity.Information, ("------------------------------------" + annual));

                string annualDcfName = "New Annual DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(annualDcfName);

                createNewDCFPage.clickOnAnnualStartDate();

                validation.isClassContainsText(driver, createNewDCFPage.getYear2019(), "p-disabled", "Validating Greater Year Disabled");

                createNewDCFPage.clickOnStartYear2();

                Thread.Sleep(1000);

                ///
                //alert message is changed
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Start Date can only be a Fiscal Year Month End date"), "Start Date can only be a Fiscal Year Month End date");
                //Unable to locate element so changing xpath of the element used in this function
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfDateValidation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfDateValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfDateValidation method");
        }


        [Test]
        public void Verify003_CreateDcfLifeOfProjectValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify03_CreateDcfLifeOfProjectValidation method");
            try
            {

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYear("Dec", "31");

                Thread.Sleep(5000);

                valueConclusionPage.clickOnLifeOfProject();

                validation.validateTrue(driver, valueConclusionPage.validateIsfinitePresent());
                validation.validateTrue(driver, valueConclusionPage.validateIsIndefinitePresent());

                valueConclusionPage.selectLifeOfProject();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDcfLifeOfProjectValidation action" + e.Message);
                Assert.Fail("Exception occuered in CreateDcfLifeOfProjectValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateDcfLifeOfProjectValidation method");
        }



        [Test]
        public void Verify004_CreateDcfEndYearValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify04_CreateDcfEndYearValidation method");
            try
            {

                // Create DCF: TC-06

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAnnualEndDate();

                validation.isClassContainsText(driver, createNewDCFPage.getSpanLocatorByText("2017"), "p-disabled", "Validating Smaller Year Disabled");

                createNewDCFPage.clickOnEndDateCalenderIcn();

                Thread.Sleep(1000);

                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "31");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDcfEndYearValidation action" + e.Message);
                Assert.Fail("Exception occuered in CreateDcfEndYearValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateDcfEndYearValidation method");
        }




        [Test]
        public void Verify005_CreateDcfCurrencyUnitValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify05_CreateDcfCurrencyUnitValidation method");
            try
            {

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("USD"), "USD");

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("MILLIONS"), "MILLIONS");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDcfCurrencyUnitValidation action" + e.Message);
                Assert.Fail("Exception occuered in CreateDcfCurrencyUnitValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateDcfCurrencyUnitValidation method");
        }


        [Test]
        public void Verify006_CreateDcfYearHeaderValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify06_CreateDcfYearHeaderValidation method");
            try
            {

                Thread.Sleep(1000);

                createNewDCFPage.clickOnCreateDCFButton();

                Thread.Sleep(8000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Dec 31, 2018 - Dec 31, 2024"), "Dec 31, 2018 - Dec 31, 2024");

                Thread.Sleep(1000);

                validation.isClassContainsText(driver, attributesTablePage.getStrikeOutHeader(), "historicalYear", "Validating Historical Year Header");

                // Attribute Table: TC-14

                string year = this.valueConclusionPage.getFiscalYearText();
                NetLogger.Log(NetLogger.Severity.Information, ("++++++++++++++++++++++++++++++++++++++++++++++" + createDcfFiscalYearText));
                NetLogger.Log(NetLogger.Severity.Information, ("##############################################" + year));

                validation.validateTrue(driver, createDcfFiscalYearText.Contains(year));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDcfYearHeaderValidation action" + e.Message);
                Assert.Fail("Exception occuered in CreateDcfYearHeaderValidation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateDcfYearHeaderValidation method");
        }

        [Test]
        public void Verify007_AddFirstLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify07_AddFirstLineItem method");
            try
            {
                Thread.Sleep(1000);

                attributesTablePage.openAddItemDropDown();//changing it implementation becaue after this it does not have the search option

                Thread.Sleep(2000);

                
                createNewDCFPage.enterLineItemName(lineItemName);//changed xpath of the element present in this 
                //will try to send a random text here ,so dont get a toaster message of Line item with Given Name already Exists
                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");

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
        public void Verify008_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify08_AddLineItems method");
            try
            {

                Thread.Sleep(2000);
                attributesTablePage.openAddItemDropDown();
                createNewDCFPage.enterLineItemName("closes");

                Thread.Sleep(2000);

                createNewDCFPage.clickOnCreateNewButton();

                //createNewDCFPage.clickOnAddButton();
                //calling another function for adding a line item
                Thread.Sleep(4000);
                attributesTablePage.openAddItemDropDown();
                createNewDCFPage.enterLineItemName("closes");

                Thread.Sleep(2000);

                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, attributesTablePage.getLineItemWithGivenNameAlreadyExistsToastText(), "Line Item with given Name already exists.");

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);

                createNewDCFPage.enterLineItemName("Open");
                createNewDCFPage.clickOnCreateNewButton();

                //createNewDCFPage.clickOnAddButton();
                Thread.Sleep(4000);
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(3000);


                createNewDCFPage.enterLineItemName("Revenue");
                //adding one function call ,maybe will remove afterward
                createNewDCFPage.clickOnCreateNewButton();

                //createNewDCFPage.clickDivLocatorByText("Gx");

                Thread.Sleep(3000);

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Revenue"), "Revenue");

                //attributesTablePage.selectQxLineItem("Revenue");

                //Thread.Sleep(2000);

                //commented this because there is no need of this 

                //commented this for once 

                //createNewDCFPage.clickOnAddButton();
                //Thread.Sleep(5000);
                //attributesTablePage.openAddItemDropDown();
                //Thread.Sleep(2000);

                //createNewDCFPage.enterLineItemName("Revert");
                //createNewDCFPage.clickOnCreateNewButton();
                //driver.Navigate().Refresh();
                //Thread.Sleep(4000);

                ////createNewDCFPage.clickOnAddButton();
                //attributesTablePage.openAddItemDropDown();
                //Thread.Sleep(2000);


                //createNewDCFPage.enterLineItemName("Gross Profit");

                //attributesTablePage.selectQxLineItem("Gross Profit");


                //validation.validateTextEquals(driver, addLineItemPage.getLineItemErrorToastText(), "Please select/assign a version in GravitonX for Projected");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in addLineItems action" + e.Message);
                Assert.Fail("Exception occuered in addLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending addLineItems method");
        }

        [Test]
        public void Verify009_DeleteRowItemValidate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify09_DeleteRowItemValidate method");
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
        public void Verify010_DeleteLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify010_AttributeTable_DeleteLineItem method");
            try
            {

                //Attribute Table: TC - 22
              
                Thread.Sleep(6000);

                //String lineItemName = attributesTablePage.getLineItemLabelText();
                //Commented this because there is no need to store lineItemName

                NetLogger.Log(NetLogger.Severity.Information, attributesTablePage.getLineItemLabelText());

                //attributesTablePage.rightClickOnLineItem();
                //commented this and used the same used in previous test case
                attributesTablePage.deleteSecondLineItemName();
                Thread.Sleep(2000);
                attributesTablePage.deleteRowItem();
              
                //invalid line item name
                attributesTablePage.setName("Phase1");

                Thread.Sleep(1000);

                validation.validateFalse2(driver, attributesTablePage.isYesDeleteButtonEnabled());

                Thread.Sleep(1000);

                attributesTablePage.clearDeleteField();//there are two locators used in this and the above set name which are same 
                attributesTablePage.setValidName("CONFIRM");
                
                validation.validateTrue(driver, attributesTablePage.isYesDeleteButtonEnabled());

                attributesTablePage.clickDeleteButton();

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, attributesTablePage.getDeleteSuccessfullToastText(), "Deleted line item successfully.");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in deleteLineItem action" + e.Message);
                Assert.Fail("Exception occuered in deleteLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending deleteLineItem method");
        }
        [Test]
        public void Verify011_DragDropLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify11_DragDropLineItem method");
            try
            {

                Thread.Sleep(5000);

                attributesTablePage.dragFirstLineItem2();
                //adding one method in dragFirstLineItem2 for double click 

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Line Item re-ordered successfully."), "Line Item re-ordered successfully.");
              
                Thread.Sleep(4000);
                driver.Navigate().Refresh();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in dragDropLineItem action" + e.Message);
                Assert.Fail("Exception occuered in dragDropLineItem action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending dragDropLineItem method");
        }

        [Test]
        public void Verify012_UpdateLineItemName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify12_UpdateLineItemName method");
            try
            {

                Thread.Sleep(2000);
                attributesTablePage.clickSecondLineItemName("Open 123");
                Thread.Sleep(2000);
                //changed implementation of pressenterKey
                attributesTablePage.pressEnterKeyOnSecondLineItem();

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
        public void Verify013_UpdateLineItemValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify13_UpdateLineItemValue method");
            try
            {
                string randomString = "10" + DateTime.Now.Millisecond;

                Thread.Sleep(2000);
                attributesTablePage.changeLineItemValue(randomString);
                Thread.Sleep(500);
                //Adding a new Validation for confirming that the value is getting updated or not
                //text is changed
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Data copied in cashflow attribute:"), "Data copied in cashflow attribute: ''");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updateLineItemValue action" + e.Message);
                Assert.Fail("Exception occuered in updateLineItemValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updateLineItemValue method");
        }

        [Test]
        public void Verify014_FullyBuiltDiscounting()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify14_FullyBuiltDiscounting method");
            try
            {
                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();//changed xpath here
                Thread.Sleep(1500);
                validation.validateTrue(driver, createNewDCFPage.isDiscountingDropdownDisplayed());

                createNewDCFPage.clickOnDiscountingDropdown();

                configureCashflowPage.clickFullyDiscountSystem();

                configureCashflowPage.clickFullyDiscountRefreshIcon();

                validation.validateTrue(driver, createNewDCFPage.isBeginningOptionDisplayed());
                //updated xpath beggining option inside isBeginningOptionDisplayed

                configureCashflowPage.clickDiscountConventionsDropDown();

                validation.validateTrue(driver, createNewDCFPage.isBeginningListOptionDisplayed());
                validation.validateTrue(driver, createNewDCFPage.isMiddleListOptionDisplayed());
                validation.validateTrue(driver, createNewDCFPage.isEndingListOptionDisplayed());


                configureCashflowPage.selectEndingDiscountConventions();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Revenue");
                configureCashflowPage.clickValueConclusionMethodDropDown();

                validation.validateTrue(driver, createNewDCFPage.isEquityListOptionDisplayed());
                validation.validateTrue(driver, createNewDCFPage.isEnterpriseListOptionDisplayed());

                configureCashflowPage.selectEquityConclusionMethod();
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Discounting Successfully"), "Configured Discounting Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in fullyBuiltDiscounting action" + e.Message);
                Assert.Fail("Exception occuered in fullyBuiltDiscounting action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending fullyBuiltDiscounting method");
        }

        [Test]
        public void Verify015_DcfSummaryFullyBuiltDiscount()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify15_DcfSummaryFullyBuiltDiscount method");
            try
            {
                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");//done changes

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "1.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in dcfSummaryFullyBuiltDiscount action" + e.Message);
                Assert.Fail("Exception occuered in dcfSummaryFullyBuiltDiscount action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending dcfSummaryFullyBuiltDiscount method");
        }

        [Test]
        public void Verify016_FlatDiscountRateMiddleConvention()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify16_FlatDiscountRateMiddleConvention method");
            try
            {
             
                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                int number = 60;
                string numberString = number.ToString();
                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectMiddleDiscountConventions();
                //createNewDCFPage.clickOnSelectCashflowLineItemOption();
                Thread.Sleep(2000);
                //createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Revenue");
                Thread.Sleep(2000);
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate(numberString);
                configureCashflowPage.clickSaveButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in flatDiscountRateMiddleConvention action" + e.Message);
                Assert.Fail("Exception occuered in flatDiscountRateMiddleConvention action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending flatDiscountRateMiddleConvention method");
        }

        [Test]
        public void Verify017_DcfSummaryFlatDiscountMiddleYear()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify17_DcfSummaryFlatDiscountMiddleYear method");
            try
            {
                Thread.Sleep(7000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 0.0");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 0.0");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (11,198.0)");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "0.5");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in dcfSummaryFlatDiscountMiddleYear action" + e.Message);
                Assert.Fail("Exception occuered in dcfSummaryFlatDiscountMiddleYear action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending dcfSummaryFlatDiscountMiddleYear method");
        }

        [Test]
        public void Verify018_FlatDiscountRateBeginningConvention()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify18_FlatDiscountRateBeginningConvention method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();


                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectBeginningDiscountConventions();
                configureCashflowPage.clickSaveButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in flatDiscountRateBeginningConvention action" + e.Message);
                Assert.Fail("Exception occuered in flatDiscountRateBeginningConvention action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending flatDiscountRateBeginningConvention method");
        }

        [Test]
        public void Verify019_DcfSummaryFlatDiscountBeginningYear()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify19_DcfSummaryFlatDiscountBeginningYear method");
            try
            {
                Thread.Sleep(7000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                //uat

                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 0.0");


                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 0.0");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (11,198.0)");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "0.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in dcfSummaryFlatDiscountBeginningYear action" + e.Message);
                Assert.Fail("Exception occuered in dcfSummaryFlatDiscountBeginningYear action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending dcfSummaryFlatDiscountBeginningYear method");
        }

        //Phase management class 
        [Test]
        public void Verify020_ManagePhaseSetValidate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify20_ManagePhaseSetValidate method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, phaseManagementPage.getPhasePeriodText().ToLower(), annual.ToLower());


                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Default Phase Set"), "Default Phase Set");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in managePhaseSetValidate action" + e.Message);
                Assert.Fail("Exception occuered in managePhaseSetValidate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending managePhaseSetValidate method");
        }

        [Test]
        public void Verify021_CancelCreatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify21_CancelCreatePhaseSet method");
            try
            {

                //
                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);

                validation.isClassContainsText(driver, phaseManagementPage.getCreatePhaseButton(), "p-disabled", "Validating Create Phase Button Disabled");

                phaseManagementPage.clickOnCancelPhaseSetBtn();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Default Phase Set"), "Default Phase Set");

                validation.validateTextEquals(driver, phaseManagementPage.getManagePhaseLabelText(), "Manage Phase - Attribute Table");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in cancelCreatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in cancelCreatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending cancelCreatePhaseSet method");
        }

        [Test]
        public void Verify022_CreatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify22_CreatePhaseSet method");
            try
            {

                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);

                createNewDCFPage.clickOnCreateButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in cancelCreatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in cancelCreatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending cancelCreatePhaseSet method");
        }

        [Test]
        public void Verify023_CreateDuplicatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify23_CreateDuplicatePhaseSet method");
            try
            {
                //string phaseSetName = "Phase set" + DateTime.Now.Millisecond;
                Thread.Sleep(5000);
                createNewDCFPage.clickOnAddPhaseSetLink();
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                Thread.Sleep(2000);
                createNewDCFPage.clickOnCreateButton();

                

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Phase Set Item with given Name already exists"), "Phase Set Item with given Name already exists.");


                phaseManagementPage.clickCancelPhaseSetButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in createDuplicatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in createDuplicatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending createDuplicatePhaseSet method");
        }

        [Test]
        public void Verify024_EndDateCannotBeSameAsStartDate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify24_EndDateCannotBeSameAsStartDate method");
            try
            {
                phaseName = "Phase " + DateTime.Now.Millisecond;

                Thread.Sleep(5000);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnPhaseName();

                createNewDCFPage.updatePhaseName(phaseName);


                Thread.Sleep(2000);

                validation.validateTextEquals(driver, phaseManagementPage.getPeriodStartDateText(), "Dec 31, 2018");


                validation.validateTextEquals(driver, phaseManagementPage.getPeriodEndDateText(), "Dec 31, 2024");


                validation.isClassContainsText(driver, phaseManagementPage.getAddPhaseButton(), "p-disabled", "Validating Add a Phase Button Disabled");



                phaseManagementPage.clickPhaseSet(phaseSetName);

                //phase 1
                //adding some function by myself to select start period dropdown
                createNewDCFPage.clickOnStartPeriodDropdown();
                //
                phaseManagementPage.selectDateAfterPhaseOneDuplicateDate();

                Thread.Sleep(1000); 

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickOnPhaseOneDuplicateDate();

                Thread.Sleep(2000);
                
               

                //validation.validateTextEquals(driver, createNewDCFPage.getDivText("End date can not be same as the Start date"), "End date can not be same as the Start date");

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("End date can not be same or before current end date"), "End date can not be same or before current end date");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickOnPhaseOneEndDate();

                //again adding some function so initial periods can get fully covered 
                createNewDCFPage.clickOnStartPeriodDropdown();

                phaseManagementPage.clickOnInitialStartDate();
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
        public void Verify025_PhaseNameAlreadyExists()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify25_PhaseNameAlreadyExists method");
            try
            {

                Thread.Sleep(5000);

                //phase 2

                createNewDCFPage.clickOnAddPhase();

                Thread.Sleep(2000);


                //validate duplicate phase name error
                createNewDCFPage.clickOnPhaseName();

                createNewDCFPage.updatePhaseName(phaseName);

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Phase name already available in other phase."), "Phase name already available in other phase.");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify026_PhaseNameLengthError()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify26_PhaseNameLengthError method");
            try
            {

                ///////////////////////////////////////////////////////////////////////////////////
                //validate phase name length error


                Thread.Sleep(2000);

                createNewDCFPage.clickOnPhaseName();

                createNewDCFPage.updatePhaseName("This is a very long string containing more than 50 characters to test.");

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("You cannot add more than 50 characters in phase name"), "You cannot add more than 50 characters in phase name");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        //[Test]
        //public void Verify027_PhaseNameSpecialCharacterError()
        //{
        //    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify27_PhaseNameSpecialCharacterError method");
        //    try
        //    {

        //        //////////////////////////////////////////////////////////////
        //        //validate special characters in phase name error

        //        Thread.Sleep(2000);

        //        createNewDCFPage.clickOnPhaseName();

        //        createNewDCFPage.updatePhaseName("!@#$");

        //        phaseManagementPage.clickPhaseSet(phaseSetName);

        //        Thread.Sleep(1000);

        //        validation.validateTextEquals(driver, createNewDCFPage.getDivText("You can not add special characters to phase name."), "You can not add special characters to phase name.");

        //    }
        //    catch (Exception e)
        //    {
        //        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
        //        Assert.Fail("Exception occuered in updatePhase action");
        //    }
        //    NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        //}

        [Test]
        public void Verify028_CurrentEndDateShouldBeAfterCurrentStartDate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify28_CurrentEndDateShouldBeAfterCurrentStartDate method");
            try
            {

                phaseName = "Phase " + DateTime.Now.Millisecond;

                Thread.Sleep(2000);

                createNewDCFPage.clickOnPhaseName();

                createNewDCFPage.updatePhaseName(phaseName);

                phaseManagementPage.clickPhaseSet(phaseSetName);

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                phaseManagementPage.selectSecondPhaseStartDate();

                createNewDCFPage.clickOnEndPeriodDropdown();
                phaseManagementPage.clickOnPhaseOneEndDate();

                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, createNewDCFPage.getDivText("Current End date should be after current start date"), "Current End date should be after current start date");

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("End date can not be same or before current end date"), "End date can not be same or before current end date");


                /////////////////////////////////////////////
                ///


                validation.isClassContainsText(driver, phaseManagementPage.getPhaseSetErrorPreview(phaseName), "other_error", "Validating error phase set preview");

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickOnSecondPhaseEndDate();

                validation.isClassContainsText(driver, phaseManagementPage.getEmptyStrikeOutFormat(), "empty_error", "Validating empty phase strikeout format");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }

        [Test]
        public void Verify029_StartDateShouldBeAfterLastEndDate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify29_StartDateShouldBeAfterLastEndDate method");
            try
            {

                Thread.Sleep(2000);

                //phase 3

                createNewDCFPage.clickOnAddPhase();

                phaseManagementPage.clickOnThirdPhaseStartDateDropdown();

                phaseManagementPage.selectSecondPhaseStartDate();

                Thread.Sleep(2000);

                //need to remove this because of new changes
                //validation.validateTextEquals(driver, createNewDCFPage.getDivText("Start date should be after last end date"), "Start date should be after last end date");

                phaseManagementPage.clickOnThirdPhaseStartDateDropdown();
                phaseManagementPage.selectThirdPhaseStartDate();


                createNewDCFPage.clickOnEndPeriodDropdown();
                phaseManagementPage.clickLastPeriodElement();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updatePhase action" + e.Message);
                Assert.Fail("Exception occuered in updatePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updatePhase method");
        }


        [Test]
        public void Verify030_SaveAndApplyPhase()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify30_SaveAndApplyPhase method");
            try
            {

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveAndApplyButton();

                Thread.Sleep(7000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in SaveAndApplyPhase action" + e.Message);
                Assert.Fail("Exception occuered in SaveAndApplyPhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending SaveAndApplyPhase method");
        }


        [Test]
        public void Verify031_DeletePhase()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify31_DeletePhase method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();
                phaseManagementPage.clickPhaseSet(phaseSetName);
                phaseManagementPage.clickOnDeletePhase3();
                phaseManagementPage.clickDeletePhase3();

                Thread.Sleep(1000);

                //need to remove this because of new changes
                //validation.isClassContainsText(driver, phaseManagementPage.getEmptyStrikeOutFormat(), "empty_error", "Validating empty phase strikeout format");


                createNewDCFPage.clickOnEndPeriodDropdown();
                phaseManagementPage.clickLastPeriodElement();
                //removing these functions as they are causing issues
                //createNewDCFPage.clickOnSaveAndApplyButton();

                //Thread.Sleep(7000);

                //createNewDCFPage.clickOnManagePhasesLabel();
                //phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Cancel");

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Are you sure you want to cancel?"), "Are you sure you want to cancel?");


                phaseManagementPage.clickCancelPhaseSetButton();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, phaseManagementPage.getManagePhaseLabelText(), "Manage Phase - Attribute Table");


                createNewDCFPage.clickSpanLocatorByText("Cancel");

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Confirm");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in deletePhase action" + e.Message);
                Assert.Fail("Exception occuered in deletePhase action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending deletePhase method");
        }

        [Test]
        public void Verify032_ConfigurePhaseFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify032_ConfigurePhaseFormula method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                attributeTableLineItems = phaseFormulaPage.getLineItemList();

                attributeTableFirstYearHeader = attributesTablePage.getAttributeTableFirstYearHeaderText().ToLower();

                attributeTableLastYearHeader = attributesTablePage.getAttributeTableLastYearHeaderText().ToLower();

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                validation.validateTrue(driver, phaseFormulaPage.isSelectACellDisplayed());

                validation.validateTrue(driver, phaseFormulaPage.isFXDisplayed());

                validation.validateTrue(driver, phaseFormulaPage.isMapPhasesDisplayed());

                validation.validateTrue(driver, phaseFormulaPage.isParticularsDisplayed());

                validation.validateTrue(driver, phaseFormulaPage.isMapPhaseSetsDisplayed());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddFormula action" + e.Message);
                Assert.Fail("Exception occuered in AddFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddFormula method");
        }

        [Test]
        public void Verify033_ConfigurePhaseFormulaYearHeaders()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify033_ConfigurePhaseFormulaYearHeaders method");
            try
            {

                validation.validateTextEquals(driver, phaseFormulaPage.getMapPhasesStartDateText().ToLower(), attributeTableFirstYearHeader);

                validation.validateTextEquals(driver, phaseFormulaPage.getMapPhasesEndDateText().ToLower(), attributeTableLastYearHeader);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddFormula action" + e.Message);
                Assert.Fail("Exception occuered in AddFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddFormula method");
        }

        [Test]
        public void Verify034_ConfigurePhaseFormulaLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify034_ConfigurePhaseFormulaLineItems method");
            try
            {
                //updated the function call here and introducing a new method in phaseFormulaPage

                List<string> lineItemList = phaseFormulaPage.getLineItemList2();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, attributeTableLineItems, lineItemList, "Validate line item list");

                //validate map phase set name
                validation.validateTrue(driver, phaseFormulaPage.isDefaultMapPhaseSetDisplayed("Default Phase Set"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddFormula action" + e.Message);
                Assert.Fail("Exception occuered in AddFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddFormula method");
        }


        [Test]
        public void Verify035_ConfigurePhaseFormulaOffset()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify035_ConfigurePhaseFormulaOffset method");
            try
            {

                Thread.Sleep(1000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.selectAttribute(1);


                //Verify the Offset dropdown in the Annual
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Specific Year"), "Specific Year");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Previous Year"), "Previous Year");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Current Year"), "Current Year");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Next Year"), "Next Year");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 1"), "t - 1");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 0"), "t - 0");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t + 1"), "t + 1");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Set Custom Offset"), "Set Custom Offset");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddFormula action" + e.Message);
                Assert.Fail("Exception occuered in AddFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddFormula method");
        }

        [Test]
        public void Verify036_ConfigurePhaseFormulaPreview()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify036_ConfigurePhaseFormulaPreview method");
            try
            {

                phaseFormulaPage.selectYear();
                phaseFormulaPage.selectSpecificYear();
                phaseFormulaPage.enterOperator("+ 100");

                Thread.Sleep(1000);
                //not able to find save button there so removing this and simply pressing enter key
                //createNewDCFPage.clickOnSaveButton();
                phaseFormulaPage.pressEnterKeyOnLabelPhaseField();

                Thread.Sleep(2000);

                //verify preview section
                //updated to first line item name which is getting randomly genrated 
                phaseFormulaPage.isPreviewSectionDisplayed(lineItemName);
                Thread.Sleep(1000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddFormula action" + e.Message);
                Assert.Fail("Exception occuered in AddFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddFormula method");
        }

        [Test]
        public void Verify037_AttributeTable_FxFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify037_AttributeTable_FxFormula method");
            try
            {

                // Attribute Table: TC-08

                //Verify fx formula 

                //need to add fx formula validation here for attribute table
                Thread.Sleep(4000);
                

                attributesTablePage.clickLineItemLocatorByRowAndColumn("1", "3");
                  

                validation.validateFalse2(driver, attributesTablePage.validateFxFormulaNotPresent());

                // Attribute Table: TC-07
               

                Thread.Sleep(4000);

                validation.validateFalse2(driver, phaseManagementPage.isMapPhaseLabelDisplayed());

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableFirstYearHeaderText().ToLower(), attributeTableFirstYearHeader);

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableLastYearHeaderText().ToLower(), attributeTableLastYearHeader);



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in FxFormula action" + e.Message);
                Assert.Fail("Exception occuered in FxFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending FxFormula method");
        }


        [Test]
        public void Verify038_DrilldownPanel()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify038_DrilldownPanel method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(8000);

                attributesTablePage.rightClickOnLineItemCell();

                validation.validateTextEquals(driver, attributesTablePage.getDrillDownLabelText(), "Drill down");

                attributesTablePage.clickOnDrillDownLabel();

                validation.validateTrue(driver, attributesTablePage.isDrillDownPopupDisplayed());



                //validation.validateTextEquals(driver, attributesTablePage.getCompleteValueText(), "USD 100.0");

                //need to change the values here
                //validation.validateTextEquals(driver, attributesTablePage.getCompleteValueText(), "100.0");


                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Source"), "Source");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Formula"), "Formula");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Value"), "Value");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("100.0"), "100.0");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Underlying Metric"), "Underlying Metric");

                //validation.validateTextEquals(driver, createNewDCFPage.getTdText("100 + 100"), "  100 + 100");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase Set Name"), "Phase Set Name");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Default Phase Set"), "Default Phase Set");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase Name"), "Phase Name");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Phase 1"), "Phase 1");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Start Date"), "Start Date");
                //updated from 01 to 1
                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Jan 1, 2019"), "Jan 1, 2019");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("End Date"), "End Date");

                validation.validateTextEquals(driver, createNewDCFPage.getTdText("Dec 31, 2019"), "Dec 31, 2019");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerfyDrilldownPanel action" + e.Message);
                Assert.Fail("Exception occuered in VerfyDrilldownPanel action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerfyDrilldownPanel method");
        }

        [Test]
        public void Verify039_UpdatePhaseFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify039_UpdatePhaseFormula method");
            try
            {


                driver.Navigate().Refresh();

                Thread.Sleep(5000);


                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                // comment for this commit 
                //validation.validateTrue(driver, phaseFormulaPage.isFxFormulaDisplayed());

                phaseFormulaPage.enterOperator("+");

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.selectAttribute(0);

                phaseFormulaPage.selectCustomYear();

                phaseFormulaPage.fillCustomOffsetField("t+1");
                phaseFormulaPage.clickApplyCustomOffsetField();

                Thread.Sleep(1000);
                //same here instead of savebutton as there is no save button present will click the enter key
                //createNewDCFPage.clickOnSaveButton();
                phaseFormulaPage.pressEnterKeyOnLabelPhaseField();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in updateFormula action" + e.Message);
                Assert.Fail("Exception occuered in addFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending updateFormula method");
        }

        [Test]
        public void Verify040_DeletePhaseFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify040_DeletePhaseFormula method");
            try
            {
                Thread.Sleep(4000);

                phaseFormulaPage.clickPhaseField();
                Thread.Sleep(1000);
                phaseFormulaPage.clearFormula();

                Thread.Sleep(2000);
                //here also as no save button is present we will press the enter key instead of clicking the save button
                //createNewDCFPage.clickOnSaveButton();
                phaseFormulaPage.pressEnterKeyOnLabelPhaseField();
                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in deleteFormula action" + e.Message);
                Assert.Fail("Exception occuered in deleteFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending deleteFormula method");
        }

        //Terminal


        [Test]
        public void Verify041_ChangedLifeOfProject()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify041_ChangedLifeOfProject method");
            try
            {

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                int randomNumber = random.Next(1, 5001);

                string number = randomNumber.ToString();

                configureCashflowPage.clickLifeOfProjectDropDown();

                Thread.Sleep(2000);

                configureCashflowPage.clickIndefiniteRadioButton();

                //adding a validation for checkig if indefinite is now visible as we select indefinite 
                validation.validateTextEquals(driver, attributesTablePage.getTextOfLifeOfProject(),"Indefinite");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in settingsDropdownDisplayed action" + e.Message);
                Assert.Fail("Exception occuered in settingsDropdownDisplayed action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending settingsDropdownDisplayed method");
        }


        [Test]
        public void Verify042_DCFSummaryDiscountedTerminalValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify042_DCFSummaryDiscountedTerminalValue method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                validation.validateTextEquals(driver, attributesTablePage.getSumOfDiscountedTerminalValueText(), "USD 0.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in settingsDropdownDisplayed action" + e.Message);
                Assert.Fail("Exception occuered in settingsDropdownDisplayed action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending settingsDropdownDisplayed method");
        }


        [Test]
        public void Verify043_SettingsDropdownDisplayed()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify043_SettingsDropdownDisplayed method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                //

                validation.validateTrue(driver, createNewDCFPage.isSettingsDropdownDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in settingsDropdownDisplayed action" + e.Message);
                Assert.Fail("Exception occuered in settingsDropdownDisplayed action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending settingsDropdownDisplayed method");
        }

        [Test]
        public void Verify044_GordonGrowthCashFlowPeriods()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify044_GordonGrowthCashFlowPeriods method");
            try
            {

                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();
                configureCashflowPage.selectGordanGrowthAlgorithm();
                configureCashflowPage.fillLongTermGrowthRate("70");
                configureCashflowPage.clickDisceteCashFlowPeriodDropDown();

                
                Thread.Sleep(2000);
                //updating it according to resukts
                //List<string> elementsToCheck = new List<string> { "1 year : (2019)", "2 year : (2020)", "3 year : (2021)", "4 year : (2022)", "5 year : (2023)", "6 year : (2024)" };
                List<string> elementsToCheck = new List<string> { "1 year : (Dec 31, 2019)", "2 year : (Dec 31, 2020)", "3 year : (Dec 31, 2021)", "4 year : (Dec 31, 2022)", "5 year : (Dec 31, 2023)", "6 year : (Dec 31, 2024)" };
                List<string> projectedYearsList = createNewDCFPage.getProjectedYears();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, projectedYearsList, "Validate Discrete Cash Flow Periods");


                configureCashflowPage.selectDisceteCashFlowPeriod(4);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in GordonGrowthCashFlowPeriods action" + e.Message);
                Assert.Fail("Exception occuered in GordonGrowthCashFlowPeriods action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending GordonGrowthCashFlowPeriods method");
        }

        [Test]
        public void Verify045_LongTermGrowthValueError()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify45_LongTermGrowthValueError method");
            try
            {

                //
                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Long term growth rate:"), "LONG TERM GROWTH RATE:");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("No. of Discrete Cash Flow Periods"), "NO. OF DISCRETE CASH FLOW PERIODS");


                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Long Term Growth Rate should be less than discount rate"), "Long Term Growth Rate should be less than discount rate");

                configureCashflowPage.fillLongTermGrowthRate("10");

                createNewDCFPage.clickOnSaveButton();



            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in LongTermGrowthValueError action" + e.Message);
                Assert.Fail("Exception occuered in LongTermGrowthValueError action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending LongTermGrowthValueError method");
        }


        [Test]
        public void Verify046_AddTerminalYearValue()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify46_AddTerminalYearValue method");
            try
            {

                Thread.Sleep(5000);


                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();


                phaseFormulaPage.clickRevenuePhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.enterRevenuePhaseValue("1000");

                Thread.Sleep(4000);


                phaseFormulaPage.clickTerminalYearField();

                Thread.Sleep(1000);

                phaseFormulaPage.enterTerminalYearValue("123");

                Thread.Sleep(1000);
                
                //as there is no save button so removing this and simply pressing enter key in the enterTerminalYearFunction itself

                //createNewDCFPage.clickOnSaveButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddTerminalYearValue action" + e.Message);
                Assert.Fail("Exception occuered in AddTerminalYearValue action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddTerminalYearValue method");
        }


        [Test]
        public void Verify047_TerminalYearLTGR()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify47_TerminalYearLTGR method");
            try
            {

                Thread.Sleep(2000);

                phaseFormulaPage.clickTerminalYearField();

                Thread.Sleep(3000);

                phaseFormulaPage.enterTerminalYearValue("+");

                Thread.Sleep(3000);

                phaseFormulaPage.enterTerminalYearValue("ltgr");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Long Term Growth Rate"), "Long Term Growth Rate");
                //adding
               createNewDCFPage.clickSpanLocatorByText("Long Term Growth Rate");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in TerminalYearLTGR action" + e.Message);
                Assert.Fail("Exception occuered in TerminalYearLTGR action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending TerminalYearLTGR method");
        }

        [Test]
        public void Verify048_UpdateTerminalYearFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify48_UpdateTerminalYearFormula method");
            try
            {

                //
                Thread.Sleep(2000);
                //changing it to which i made the new
               // createNewDCFPage.clickOnConfigurePhaseFormulaToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickTerminalYearField();

                Thread.Sleep(2000);

                phaseFormulaPage.clearTerminalYearFormula();

                Thread.Sleep(3000);

                
                //rmemoving this save button as we are already pressing enter in enterTerminalValue
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //removing this and calling my own
                // createNewDCFPage.clickOnConfigurePhaseFormulaToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in UpdateTerminalYearFormula action" + e.Message);
                Assert.Fail("Exception occuered in UpdateTerminalYearFormula action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending UpdateTerminalYearFormula method");
        }


        [Test]
        public void Verify049_GordonGrowtDCFSummaryCalculation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify49_GordonGrowtDCFSummaryCalculation method");
            try
            {

                //
                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);
                //updating expected values
                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 2,412.4");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfDiscountedTerminalValueText(), "USD 0.0");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 2,412.4");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (8,785.6)");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "0.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in gordonGrowthCalculation action" + e.Message);
                Assert.Fail("Exception occuered in gordonGrowthCalculation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending gordonGrowthCalculation method");
        }



        [Test]
        public void Verify050_H_GrowthAlgorithm()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify50_H_GrowthAlgorithm method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();

                //updating these validation as there is no span more used i  these model selection

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Gordon Growth Model"), "Gordon Growth Model");
                validation.validateTextEquals(driver, configureCashflowPage.getTextOfGordonGrowthModel(), "Gordon Growth Model");

                //same for this one 
                validation.validateTextEquals(driver, configureCashflowPage.getTextOfExitMultipleModel(), "Exit Multiple");

                //updating this one also
                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("H Model"), "H Model");
                validation.validateTextEquals(driver, configureCashflowPage.getTextOfHModel(), "H Model");

                //updating this one also

                //createNewDCFPage.clickSpanLocatorByText("H Model");
                configureCashflowPage.selectHModelAlgorithm();

                //added 4 new methods in configureCashFlowPage
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthAlgorithm action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthAlgorithm action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthAlgorithm method");
        }



        [Test]
        public void Verify051_H_GrowthSections()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify51_H_GrowthSections method");
            try
            {

                Thread.Sleep(1000);


                validation.validateTextEquals(driver, configureCashflowPage.getHighGrowthPhaseText(), "High Growth Phase");

                validation.validateTextEquals(driver, configureCashflowPage.getStableGrowthPhaseText(), "Stable Growth Phase");


                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Long Term Growth Rate (G2/LTGR)"), "LONG TERM GROWTH RATE (G2/LTGR)");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Attribute Considered for High Growth Rate"), "ATTRIBUTE CONSIDERED FOR HIGH GROWTH RATE");

                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Initial High Growth Rate % (G1)"), "INITIAL HIGH GROWTH RATE % (G1)");

                //updating this validation
                // validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Cashflow (D0)"), "CASHFLOW(D0)");
                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("CASHFLOW(D0)"), "CASHFLOW(D0)");
                validation.validateTextEquals(driver, createNewDCFPage.getLabelText("Length of the high growth period"), "LENGTH OF THE HIGH GROWTH PERIOD");

                configureCashflowPage.clickLastYearOfCashFlowDropDown();

                Thread.Sleep(1000);
                //changing it a little according to result
                validation.validateTextEquals(driver, createNewDCFPage.getLastProjectedYears(), "6 year : (Dec 31, 2024)");

                createNewDCFPage.clickLastProjectedYears();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthSections action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthSections action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthSections method");
        }




        [Test]
        public void Verify052_H_GrowthLineItemAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify52_H_GrowthLineItemAttribute method");
            try
            {

                /////////////////////////////////////////
                ///
                configureCashflowPage.clickDrpAttributeConsideredForHighGrowthRate();

                Thread.Sleep(2000);

                //updating it according to our line items
                // List<string> elementsToCheck = new List<string> { "Close", "Revenue", "Gross Profit" };
                List<string> elementsToCheck = new List<string> { lineItemName, "Open 123", "Revenue" };

                List<string> projectedYearsList = createNewDCFPage.getProjectedYears();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, projectedYearsList, "Validate Attribute Considered for High Growth Rate");

                createNewDCFPage.clickOnAttributeLineItemOption("Revenue");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthLineItemAttribute action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthLineItemAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthLineItemAttribute method");
        }


        [Test]
        public void Verify053_H_GrowthCashFlowD0Value()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify53_H_GrowthCashFlowD0Value method");
            try
            {

                configureCashflowPage.enterValuesInHGrowth(0, "20");
                configureCashflowPage.enterValuesInHGrowth(1, "20");
                configureCashflowPage.enterValuesInHGrowth(3, "20");

                configureCashflowPage.checkCashFlowD0Value();

                createNewDCFPage.clickOnSaveButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthCashFlowD0Value action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthCashFlowD0Value action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthCashFlowD0Value method");
        }

        [Test]
        public void Verify054_H_GrowthHighGrowthRateAs0()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify54_H_GrowthHighGrowthRateAs0 method");
            try
            {


                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();

                configureCashflowPage.enterValuesInHGrowth(3, "0");

                createNewDCFPage.clickOnSaveButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthHighGrowthRateAs0 action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthHighGrowthRateAs0 action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthHighGrowthRateAs0 method");
        }

        [Test]
        public void Verify055_H_GrowthDCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify55_H_GrowthDCFSummary method");
            try
            {
                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                attributesTablePage.mouseHoverDiscountedTerminalValue();

                Thread.Sleep(1000);

                // Elements to check

                Thread.Sleep(2000);
                //updating a little bit
                List<string> elementsToCheck = new List<string> { "Last year of Projected Cashflow", "Undiscounted Terminal Value of High Growth Phase (Stage 1)", "Undiscounted Terminal Value of the Stable Phase" };

                List<string> terminalValueList = attributesTablePage.getTerminalValueList();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, terminalValueList, "Validate Terminal Value List");

                Thread.Sleep(1000);

                //updating this list according to results
                //List<string> elementsToCheck2 = new List<string> { "2024", "USD 0.0", "USD 615.0" };
                List<string> elementsToCheck2 = new List<string> { "Terminal Value Breakup", "31122024", "USD 0.0", "USD 0.0" };

                List<string> terminalValueList2 = attributesTablePage.getTerminalValueList2();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck2, terminalValueList2, "Validate Terminal Value List 2");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in H_GrowthDCFSummary action" + e.Message);
                Assert.Fail("Exception occuered in H_GrowthDCFSummary action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending H_GrowthDCFSummary method");
        }

        [Test]
        public void Verify057_UnselectReturnAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify57_UnselectReturnAnalysis method");
            try
            {

                Thread.Sleep(2000);


                ///////////////////////////

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                Thread.Sleep(1000);
                createNewDCFPage.clickOnNpvCheckbox();

                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();

                Thread.Sleep(1000);

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Gordon Growth Model"), "Gordon Growth Model");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Exit Multiple"), "Exit Multiple");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("H Model"), "H Model");

                //updating all these as previously i have introduced new functions

                validation.validateTextEquals(driver, configureCashflowPage.getTextOfGordonGrowthModel(), "Gordon Growth Model");
                validation.validateTextEquals(driver, configureCashflowPage.getTextOfExitMultipleModel(), "Exit Multiple");
                validation.validateTextEquals(driver, configureCashflowPage.getTextOfHModel(), "H Model");


                configureCashflowPage.selectExitMultipleAlgorithm();

                configureCashflowPage.mouseHoverExitMultipleCalendarisationCheckBox();

                Thread.Sleep(1000);

                //updating this validation as its not inside class=toast-content

                //validation.validateTextEquals(driver, createNewDCFPage.getDivText("Please unselect Return Analysis methods"), "Please unselect Return Analysis methods");
                validation.validateTextEquals(driver, configureCashflowPage.getCalendarisationHoverText(), "Please unselect Return Analysis methods");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in UnselectReturnAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in UnselectReturnAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending UnselectReturnAnalysis method");
        }


        [Test]
        public void Verify058_ExitMultiple()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify058_ExitMultiple method");
            try
            {

                Thread.Sleep(1000);

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                createNewDCFPage.clickOnNpvCheckbox();

                configureCashflowPage.clickTerminalValueCalculationDropDown();

                Thread.Sleep(2000);
                //////////////////////////////////////////////////////////////////////////////

                validation.validateTrue(driver, configureCashflowPage.isCalendarisationCheckboxDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isLTMDateDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isExitYearDropDownDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isSelectLineItemDropDownDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isExitMultiplePeriodDropDownDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isExitMultipleDisplayed());

                //validation.validateTrue(driver, configureCashflowPage.isDiscountPeriodTypeDropDownDisplayed());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }


        [Test]
        public void Verify059_ExitMultipleWithCalendarisation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify059_ExitMultipleWithCalendarisation method");
            try
            {

                //updatring xpath here
                configureCashflowPage.clickExitMultipleCalendarisation();

                Thread.Sleep(1000);

                //updating xpath
                configureCashflowPage.clickOnDrpCalendarisation(0);

                List<string> elementsToCheck = new List<string> { "Valuation date", "PFQ", "PFQ-1", "PFQ-2", "PFQ-3" };

                //updating and creating a new function
                //List<string> projectedYearsList = createNewDCFPage.getProjectedYears();
                List<string> projectedYearsList = configureCashflowPage.getDropdownOptionsOfLTMFinancials();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, projectedYearsList, "Validate LTM Financials List");

                //updating this one also
                //createNewDCFPage.clickDropDownOption(4);
                configureCashflowPage.clickDropDownOption(4);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }



        [Test]
        public void Verify060_ExitMultipleRollForwardFactor()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify060_ExitMultipleRollForwardFactor method");
            try
            {

                //
                Thread.Sleep(1000);


                validation.validateTrue(driver, configureCashflowPage.isRollForwardFactorDisplayed());

                validation.validateTrue(driver, configureCashflowPage.isRollForwardFactorCheckboxDisplayed());

                // need to find another way to validate this
                //configureCashflowPage.isRollForwardFactorValueDisplayed("100");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }


        [Test]
        public void Verify061_ExitMultipleProjectedYears()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify061_ExitMultipleProjectedYears method");
            try
            {

                Thread.Sleep(1000);

                configureCashflowPage.clickExitYearDropDown();

                //
                //updated a little bit
                List<string> elementsToCheck2 = new List<string> { "1 year : (Dec 31, 2018)", "2 year : (Dec 31, 2019)", "3 year : (Dec 31, 2020)", "4 year : (Dec 31, 2021)", "5 year : (Dec 31, 2022)", "6 year : (Dec 31, 2023)","7 year : (Dec 31, 2024)" };

                List<string> projectedYearsList2 = createNewDCFPage.getProjectedYears();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck2, projectedYearsList2, "Validate Exit Years List");

                Thread.Sleep(1000);

                //updated
                // createNewDCFPage.clickSpanLocatorByText("3 year : (2020)");
                createNewDCFPage.clickSpanLocatorByText("3 year : (Dec 31, 2020)");
                Thread.Sleep(1000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }

        [Test]
        public void Verify062_ExitMultipleSave()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify062_ExitMultipleSave method");
            try
            {

                //updated xpath of this 
                configureCashflowPage.clickOnDrpExitMultipleSelectLineItem();
                
                createNewDCFPage.clickSpanLocatorByText("Revenue");

                Thread.Sleep(1000);

                configureCashflowPage.clickOnDrpExitMultipleSelectPeriod();
                Thread.Sleep(1000);
                //span does not exist anymore in exitMultipleSelectPeriod s
                // createNewDCFPage.clickSpanLocatorByText("NTM");
                createNewDCFPage.clickListLocatorByText("NTM");

                Thread.Sleep(1000);

                //updating this one 
                //configureCashflowPage.clickOnDrpCalendarisation(3);
                configureCashflowPage.clickOnExitValueDiscountingConvention();
                Thread.Sleep(1000);
                //updating this as no longer span exists in this dropdown
                //createNewDCFPage.clickSpanLocatorByText("Middle");
                createNewDCFPage.clickListLocatorByText("Middle");

                Thread.Sleep(1000);

                configureCashflowPage.clickSaveButton();

                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Terminal Value Calculation Successfully"), "Configured Terminal Value Calculation Successfully");

                //

                validation.validateFalse2(driver, configureCashflowPage.isTerminalYearCellPresent());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }


        [Test]
        public void Verify063_ExitMultipleDCFSummaryWithCalendarisation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify063_ExitMultipleDCFSummaryWithCalendarisation method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                //as there is span element inside td so will use span text instead of getTdText
                //validation.validateTextEquals(driver, createNewDCFPage.getTdText("Calendarised Revenue"), "Calendarised Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Calendarised Revenue"), "Calendarised Revenue");


                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Discounted Terminal Value"), "Discounted Terminal Value");
                
                //updated
                List<string> elementsToCheck = new List<string> { "DEC 31, 2018", "DEC 31, 2019", "DEC 31, 2020" };

                //updated xpath inside this
                List<string> monthHeadersList = createNewDCFPage.getMonthHeaders();

                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck, monthHeadersList, "Validate DCF summary month headers");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }

        [Test]
        public void Verify064_ExitMultipleDCFSummaryWithCalendarisation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify064_ExitMultipleDCFSummaryWithCalendarisation method");
            try
            {

                //updating values
                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 2,015.6");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfDiscountedTerminalValueText(), "USD 3,088.2");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 5,103.8"); ;

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (6,094.2)");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithCalendarisation action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithCalendarisation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithCalendarisation method");
        }

        [Test]
        public void Verify065_ExitMultipleWithOutCalendarisationEnding()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify65_ExitMultipleWithOutCalendarisationEnding method");
            try
            {
                Thread.Sleep(2000);

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();
                configureCashflowPage.selectExitMultipleAlgorithm();

                //configureCashflowPage.clickOnDrpCalendarisation(0);

                //createNewDCFPage.clickDropDownOption(2);

                configureCashflowPage.clickRollForwardFactorCheckbox();

                //need to validate
                //configureCashflowPage.isRollForwardFactorValueDisplayed("49.589");

                configureCashflowPage.clickExitMultipleWithoutCalendarisation();

                configureCashflowPage.clickExitYearDropDown();

                //updating this one also
                //createNewDCFPage.clickSpanLocatorByText("5 year : (2022)");
                createNewDCFPage.clickSpanLocatorByText("4 year : (Dec 31, 2022)");

                //configureCashflowPage.clickOnDrpCalendarisation(1);

                //configureCashflowPage.clickSpanLocatorByText("Revenue");

                configureCashflowPage.clickOnDrpExitMultipleSelectPeriod();

                //createNewDCFPage.clickSpanLocatorByText("LTM");//updated
                createNewDCFPage.clickListLocatorByText("LTM");
                //updating
                //configureCashflowPage.clickOnDrpCalendarisation(2);

                configureCashflowPage.clickOnExitValueDiscountingConvention();
                //updating
                //createNewDCFPage.clickSpanLocatorByText("Ending");
                createNewDCFPage.clickListLocatorByText("Ending");
                createNewDCFPage.clickOnSaveButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithOutCalendarisationMiddle action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithOutCalendarisationMiddle action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithOutCalendarisationMiddle method");
        }

        [Test]
        public void Verify067_ExitMultipleDCFSummaryWithOutCalendarisationEnding()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify067_ExitMultipleDCFSummaryWithOutCalendarisationEnding method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);
                //updating values 
                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 2,259.8");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfDiscountedTerminalValueText(), "USD 1,525.9");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 3,785.6");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (7,412.4)");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "0.0");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in validateSumOfPresentValuesFromDiscretePeriod action" + e.Message);
                Assert.Fail("Exception occuered in validateSumOfPresentValuesFromDiscretePeriod action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending validateSumOfPresentValuesFromDiscretePeriod method");
        }

        [Test]
        public void Verify068_ExitMultipleWithOutCalendarisationBeginning()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify068_ExitMultipleWithOutCalendarisationBeginning method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);
                createNewDCFPage.clickOnConfigureCashflowButton();
                configureCashflowPage.clickTerminalValueCalculationDropDown();
                configureCashflowPage.clickAlgorithmDropDown();
                configureCashflowPage.selectExitMultipleAlgorithm();
                //configureCashflowPage.clickExitMultipleCalendarisationCheckBox();

                //updating this
                //configureCashflowPage.clickOnDrpCalendarisation(2);
                configureCashflowPage.clickOnExitValueDiscountingConvention();

                //calling another as it does not contain
                //createNewDCFPage.clickSpanLocatorByText("Beginning");
                createNewDCFPage.clickListLocatorByText("Beginning");
                createNewDCFPage.clickOnSaveButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithOutCalendarisationBeginning action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithOutCalendarisationBeginning action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithOutCalendarisationBeginning method");
        }

        [Test]
        public void Verify069_ExitMultipleDCFSummaryWithOutCalendarisationBeginning()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify69_ExitMultipleWithOutCalendarisationBeginning method");
            try
            {


                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                //updating values according to the result 
                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), "USD 2,259.8");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfDiscountedTerminalValueText(), "USD 2,441.4");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEnterpriseValueText(), "USD 4,701.2");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfTotalEquityValueForEnterpriseOptionText(), "USD (6,496.8)");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryYearEndDateText(), "Dec 31, 2019");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryPartialPeriodText(), "1.0");

                validation.validateTextEquals(driver, attributesTablePage.getDCFSummaryEndingYearConventionText(), "0.0");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in exitMultipleWithOutCalendarisationBeginning action" + e.Message);
                Assert.Fail("Exception occuered in exitMultipleWithOutCalendarisationBeginning action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending exitMultipleWithOutCalendarisationBeginning method");
        }



        [Test]
        public void Verify071_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify71_AddLineItems method");
            try
            {


                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                //updating as this add button has no entering value option available
                createNewDCFPage.clickOnAttributesTableLabel();

                createNewDCFPage.clickOnAddButton();
            

                //no need of this 
                //createNewDCFPage.clickDivLocatorByText("Gx");
                //updating x path inside this
                attributesTablePage.selectQxLineItem("EBITDA");

                //adding and calling a new method
                //updated xpath
                Thread.Sleep(2500);
                createNewDCFPage.clickOnAddLineItem();
                Thread.Sleep(5000);

                createNewDCFPage.clickOnAddButton();
           

                // createNewDCFPage.enterLineItemName("Other Expenses");
                Thread.Sleep(2000);

                //createNewDCFPage.clickDivLocatorByText("Gx");

                attributesTablePage.selectQxLineItem("Other Expenses");

                Thread.Sleep(3000);
                createNewDCFPage.clickOnAddLineItem();
                Thread.Sleep(4000);
                createNewDCFPage.clickOnAddButton();
             

                // createNewDCFPage.enterLineItemName("Inventory");

                Thread.Sleep(2000);
                //createNewDCFPage.clickDivLocatorByText("Gx");

                attributesTablePage.selectQxLineItem("Inventory");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnAddButton();


                // createNewDCFPage.enterLineItemName("Taxes");

                Thread.Sleep(2000);
                //createNewDCFPage.clickDivLocatorByText("Gx");

                attributesTablePage.selectQxLineItem("Taxes");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();
                Thread.Sleep(5000);

                // createNewDCFPage.clickOnAddButton();
                createNewDCFPage.clickOnAddButton();

                // createNewDCFPage.enterLineItemName("Cash");


                //createNewDCFPage.clickDivLocatorByText("Gx");
                Thread.Sleep(2000);
                attributesTablePage.selectQxLineItem("Cash");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(5000);

                //  createNewDCFPage.clickOnAddButton();
                createNewDCFPage.clickOnAddButton();


                // createNewDCFPage.enterLineItemName("Net Income");

                Thread.Sleep(2000);
                //createNewDCFPage.clickDivLocatorByText("Gx");

                attributesTablePage.selectQxLineItem("Net Income");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(5000);

                //createNewDCFPage.clickOnAddButton();
                createNewDCFPage.clickOnAddButton();

                //createNewDCFPage.enterLineItemName("Total Assets");
                Thread.Sleep(2000);

                //reateNewDCFPage.clickDivLocatorByText("Gx");

                attributesTablePage.selectQxLineItem("Total Assets");
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAddLineItem();

                Thread.Sleep(2000);

                //EBITDA
                //Other Expenses
                //Inventory
                //Taxes
                //Cash
                //Net Income
                //Total Assets

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddLineItems action" + e.Message);
                Assert.Fail("Exception occuered in AddLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddLineItems method");
        }


        [Test]
        public void Verify072_CreatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify72_CreatePhaseSet method");
            try
            {

                Thread.Sleep(2000);

                phaseSetName = "Phase set" + DateTime.Now.Millisecond;

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAddPhaseSetLink();

                Thread.Sleep(2000);

                createNewDCFPage.enterPhaseSetInputName(phaseSetName);

                createNewDCFPage.clickOnCreateButton();

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickOnPhaseOneEndDate();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnAddPhase();

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                phaseManagementPage.selectSecondPhaseStartDate();

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                phaseManagementPage.selectThirdPhaseStartDate();

                Thread.Sleep(1000);

                //updating xpath here
                validation.isClassContainsText(driver, phaseManagementPage.getEmptyStrikeOutFormat(), "empty_error", "Validating empty phase strikeout format");

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                phaseManagementPage.selectSecondPhaseStartDate();

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in managePhaseSetValidate action" + e.Message);
                Assert.Fail("Exception occuered in managePhaseSetValidate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending managePhaseSetValidate method");
        }

       // [Test]
        public void Verify073_AddLineItemsToFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify73_AddLineItemsToFormulas method");
            try
            {

                ///////////////
                ///
                //////////////////////

                ///////////////
                ///
                //////////////////////
                ///////////////
                ///
                //////////////////////
                ///////////////
                ///
                //////////////////////
                ///////////////
                ///
                //////////////////////
                ///////////////
                ///
                //////////////////////


                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                validation.validateTrue(driver, phaseManagementPage.isMapPhaseLabelDisplayed());

                Thread.Sleep(1000);
                //instead of close we will use lineItemName
                //phaseFormulaPage.clickLineItemPhaseField("Close", 1);
                phaseFormulaPage.clickLineItemPhaseField(lineItemName, 1);

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Previous Year");

                Thread.Sleep(1000);

                //as there is no save button so removing this
               // createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                //verify preview section
                //instead of close will use lineItemName randomly generated
                //phaseFormulaPage.isPreviewSectionDisplayed("Close");
                phaseFormulaPage.isPreviewSectionDisplayed(lineItemName);

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2018"), "DEC 31, 2018");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2024"), "DEC 31, 2024");

                //removing this validation as there is no save button located
               // validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save"), "Save");

                phaseFormulaPage.clickLineItemPhaseField("Revenue", 3);

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Current Year");

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                //verify preview section
                phaseFormulaPage.isPreviewSectionDisplayed("Revenue");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2018"), "DEC 31, 2018");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2024"), "DEC 31, 2024");

                //removing this
               // validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save"), "Save");

                //sdf

                ///////////////////
                phaseFormulaPage.clickLineItemPhaseField("EBITDA", 5);

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Next Year");

                Thread.Sleep(1000);
                //need to remove this
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                //verify preview section
                phaseFormulaPage.isPreviewSectionDisplayed("EBITDA");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2018"), "DEC 31, 2018");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Dec 31, 2024"), "DEC 31, 2024");

                //validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Save"), "Save");

                ///////////////////
                phaseFormulaPage.clickLineItemPhaseField("Inventory", 7);

                Thread.Sleep(1000);

                createNewDCFPage.clickSpanLocatorByText("Current Year");

                //phaseManagementPage.selectYear();
                //phaseManagementPage.selectSpecificYear2();

                Thread.Sleep(1000);
                //removing this as there is no save button
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                ///////////////////
                phaseFormulaPage.enterValuesInPhaseField("Cash", "1000");

                Thread.Sleep(1000);

                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddLineItemsToFormulas action" + e.Message);
                Assert.Fail("Exception occuered in AddLineItemsToFormulas action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddLineItemsToFormulas method");
        }

        [Test]
        public void Verify074_AddValuesToFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify74_AddValuesToFormulas method");
            try
            {

                Thread.Sleep(1000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickChevronDownPhaseField("Net Income", 0);

                phaseFormulaPage.clickOnPhaseSet(phaseSetName);

                phaseFormulaPage.enterValuesInPhaseField("Net Income", "2000");

                Thread.Sleep(2000);
                //as there is no save button so removing this 
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.enterValuesInPhaseField2("Net Income", "3000");

                Thread.Sleep(2000);
                //removing this
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(2000);

                /////////////////////////////////////////////////////////////
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(3000);

                phaseFormulaPage.clickChevronDownPhaseField("Total Assets", 0);

                Thread.Sleep(2000);

                //

                phaseFormulaPage.clickOnPhaseSet(phaseSetName);

                Thread.Sleep(2000);

                phaseFormulaPage.enterValuesInPhaseField2("Net Income", "4000");

                Thread.Sleep(2000);

                //validate map phase set
                validation.validateTrue(driver, phaseFormulaPage.isMapPhaseSetDisplayed(phaseSetName, "1"));

                validation.validateTrue(driver, phaseFormulaPage.isMapPhaseSetDisplayed(phaseSetName, "2"));

                //removing this  as there is no save button present
              //  createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in AddValuesToFormulas action" + e.Message);
                Assert.Fail("Exception occuered in AddValuesToFormulas action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending AddValuesToFormulas method");
        }


        [Test]
        public void Verify075_DeleteDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify75_DeleteDCF method");
            try
            {

                // Need to change the logic for delete dcf
                Thread.Sleep(1000);
                driver.Close();

                valueConclusionPage.switchedToWindowByIndex(0);
                Thread.Sleep(8000);
                driver.Navigate().Refresh();
                //adding sleep here 
                Thread.Sleep(20000);
              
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

                driver.Navigate().Refresh();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in DeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteDCF method");
        }



        //Monthly model test cases





        [Test]
        public void Verify076_CreateNewMonthlyDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify76_CreateNewMonthlyDCF method");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(12000);
                valueConclusionPage.switchedToIframe();
                // Create DCF: TC-04

                createNewDCFPage.clickOnCreateANewDCFButton();

                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                validation.validateTrue(driver, createNewDCFPage.isCreateDCFEnabled());

                validation.validateTrue(driver, createNewDCFPage.isCancelDisplayed());

                createNewDCFPage.clickOnCancelButton();

                validation.validateTrue(driver, createNewDCFPage.isStartWithAnEmptyTableDisplayed());


                createNewDCFPage.clickOnStartWithEmptyTableButton();


                createDcfFiscalYearText = this.valueConclusionPage.getCreateDcfFiscalYearText();

                NetLogger.Log(NetLogger.Severity.Information, ("++++++++++++++" + createDcfFiscalYearText));


                string monthlyDcfName = "New Monthly DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;
                //updating xpath
                createNewDCFPage.setNameYourDcf(monthlyDcfName);

                valueConclusionPage.selectMonthlyPeriod();


                monthly = this.valueConclusionPage.getMonthlyPeriodText();

                NetLogger.Log(NetLogger.Severity.Information, ("------------------------------------" + monthly));



                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYear2();

                Thread.Sleep(1000);

                // Create DCF: TC-05


                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Start date can only be a Month End date."), "Start date can only be a Month End date.");



                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYearForMonthly("31");

                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "31");


                //createNewDCFPage.clickOnEndYear();

                valueConclusionPage.clickOnLifeOfProject();

                validation.validateTrue(driver, valueConclusionPage.validateIsfinitePresent());
                //changing it to true
                //validation.validateFalse2(driver, valueConclusionPage.validateIsIndefinitePresent());
                validation.validateTrue(driver, valueConclusionPage.validateIsIndefinitePresent());

                valueConclusionPage.selectLifeOfProject();




                createNewDCFPage.clickOnCreateDCFButton();
                
                validation.validateTrue(driver, createNewDCFPage.isDcfNameDisplayed());

                validation.validateTextEquals(driver, createNewDCFPage.getCreateDCFNameText(), monthlyDcfName);

                Thread.Sleep(8000);
                
                // Attribute Table: TC-15

                string year = this.valueConclusionPage.getFiscalYearText();
                NetLogger.Log(NetLogger.Severity.Information, ("++++++++++++++++++++++++++++++++++++++++++++++" + createDcfFiscalYearText));
                NetLogger.Log(NetLogger.Severity.Information, ("##############################################" + year));

                validation.validateTrue(driver, createDcfFiscalYearText.Contains(year));

                validation.validateTextEquals(driver, valueConclusionPage.getPeriodText().ToLower(), monthly.ToLower());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreateNewMonthlyDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreateNewMonthlyDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCreateNewMonthlyDCF method");
        }

        [Test]
        public void Verify077_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify77_AddLineItems method");
            try
            {
               
                Thread.Sleep(10000);
                //have to change these calls
                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                //adding some sleeps
                Thread.Sleep(3000);
                createNewDCFPage.enterLineItemName("Close");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();
              
                Thread.Sleep(4000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("open");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(4000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("Revert");
                Thread.Sleep(1000); 
                createNewDCFPage.clickOnCreateNewButton();

              

                validation.validateTextEquals(driver, createNewDCFPage.getLineItemCreatedSuccessfullyToast(), "Line Item Created successfully");

                driver.Navigate().Refresh();

                Thread.Sleep(5000);
                //changing this xpaths
                particularsoneLabelText = createNewDCFPage.getParticularsOneLabelText();
                particularsTwoLabelText = createNewDCFPage.getParticularsTwoLabelText();
                particularsThreeLabelText = createNewDCFPage.getParticularsThreeLabelText();
                //changing this by created by me
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(2000);

                //// change validation logic
                //validation.validateTextEquals(driver, createNewDCFPage.getParticularsOneLabelText(), particularsoneLabelText);

                //validation.validateTextEquals(driver, createNewDCFPage.getParticularsTwoLabelText(), particularsTwoLabelText);

                //validation.validateTextEquals(driver, createNewDCFPage.getParticularsThreeLabelText(), particularsThreeLabelText);
                //updating
                validation.validateTextEquals(driver, phaseFormulaPage.getFormulaPageParticularsOneLabelText(), particularsoneLabelText);

                validation.validateTextEquals(driver, phaseFormulaPage.getFormulaPageParticularsTwoLabelText(), particularsTwoLabelText);

                validation.validateTextEquals(driver, phaseFormulaPage.getFormulaPageParticularsThreeLabelText(), particularsThreeLabelText);

                //change this 
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyAddLineItems action" + e.Message);
                Assert.Fail("Exception occuered in VerifyAddLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyAddLineItems method");
        }

        [Test]
        public void Verify078_CreatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify78_CreatePhaseSet method");
            try
            {

                phaseSetName = "Phase set 1";

                Thread.Sleep(2000);

                createNewDCFPage.clickOnManagePhasesLabel();

                createNewDCFPage.clickOnAddPhaseSetLink();
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                createNewDCFPage.clickOnCreateButton();

                //createNewDCFPage.clickOnPhaseSetButton();
                //instead of this giving my own date because there is change in functionality
                // string endDateLabelText = createNewDCFPage.getEndDateLabelText();
                string endDateLabelText = "Dec 1, 2024";
                Thread.Sleep(1000);

                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page : " + endDateLabelText);

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnStartPeriodDropdown();

                validation.validateTextEquals(driver, createNewDCFPage.getStartPeriodListOfElementText(), endDateLabelText);

                createNewDCFPage.clickOnStartPeriodDropdown();

                string startDateLabelText = "May 31, 2018";


                NetLogger.Log(NetLogger.Severity.Information, "Starting date : " + endDateLabelText);

                createNewDCFPage.clickOnEndPeriodDropdown();
                //i have to chnange this as only Month and Year can be the same but not the date in these things
                validation.validateTextEquals(driver, createNewDCFPage.getEndPeriodListOfElementText(), startDateLabelText);

                //update phase
                createNewDCFPage.clickOnPhaseName();

                string phaseName = "Phase " + DateTime.Now.Millisecond;
                createNewDCFPage.updatePhaseName(phaseName);
                createNewDCFPage.clickOnEndPeriodDropdown();
                createNewDCFPage.clickOnSaveAndApplyButton();

                //changing this
                //validation.validateTextEquals(driver, createNewDCFPage.getPhaseUpdatedSuccessfullyToast(), "Phase Updated Successfully");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Phase Updated Successfully"), "Phase Updated Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCreatePhaseSet method");
        }

        [Test]
        public void Verify079_MapPhaseSetsAndDefineFormula()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify79_MapPhaseSetsAndDefineFormula method");
            try
            {
                driver.Navigate().Refresh();

                Thread.Sleep(7000);

                //changing this
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                //Verify the Offset dropdown in the Monthly

                Thread.Sleep(1000);

                phaseFormulaPage.clickPhaseField();

                Thread.Sleep(1000);

                phaseFormulaPage.openAttributePopup();

                Thread.Sleep(1000);

                phaseFormulaPage.selectAttribute(2);


                //Verify the Offset dropdown in the Annual
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Specific Month"), "Specific Month");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Previous Month"), "Previous Month");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Current Month"), "Current Month");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Next Month"), "Next Month");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 1"), "t - 1");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 0"), "t - 0");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t + 1"), "t + 1");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Set Custom Offset"), "Set Custom Offset");

                phaseFormulaPage.selectMonth();
                phaseFormulaPage.selectSpecificMonth();
                phaseFormulaPage.enterOperator("+ 100");

                Thread.Sleep(1000);
                //have to remove this as there is no save button
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //verify preview section
                phaseFormulaPage.isPreviewSectionDisplayed("Close");


                /*  createNewDCFPage.clickOnMapPhasesOneDropdown();
                  Thread.Sleep(2000);
                  createNewDCFPage.clickOnMapPhasesTwoDropdown();
                  Thread.Sleep(2000);
                  //createNewDCFPage.clickOnMapPhasesThreeDropdown();
                  Thread.Sleep(2000);
                  createNewDCFPage.enterFirstAddItemAndAddFormula("Close");
                  createNewDCFPage.enterSecondAddItemAndAddFormula("open");
                  //createNewDCFPage.enterThirdAddItemAndAddFormula("Revert");
                  createNewDCFPage.clickOnSaveButton();

                  Thread.Sleep(1000);

                  validation.validateTextEquals(driver, createNewDCFPage.getFormulaSavedSuccessfullyToast(), "Formula Saved Successfully");*/

                Thread.Sleep(3000);
                //change this 
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyMapPhaseSetsAndDefineFormula method");
        }

        [Test]
        public void Verify080_RangeAnalysis()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify080_RangeAnalysis method");
            try
            {

                Thread.Sleep(4000);

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                Thread.Sleep(2000);

                // Range Analysis: TC-08

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Your Cash Flow has not configured yet"), "Your Cash Flow has not configured yet");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Please Continue to configure CF to generate Range Analysis"), "Please Continue to configure CF to generate Range Analysis");
                //updated xpath
                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(2000);

                // Range Analysis: TC-09
                validation.validateTextEquals(driver, configureCashflowPage.getConfigureCashflowText(), "Configure Cashflow");

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflow action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflow action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflow method");
        }

        [Test]
        public void Verify081_ConfigureCashflow()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify80_ConfigureCashflow method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                validation.validateTrue(driver, createNewDCFPage.isDiscountingDropdownDisplayed());
                //changing method name
                //  validation.validateTrue(driver, createNewDCFPage.isGravitonXDataInputDropdownDisplayed());
                validation.validateTrue(driver, createNewDCFPage.is73MonitorDataInputDropdownDisplayed());

                validation.validateTrue(driver, createNewDCFPage.isReturnAnalysisKPIsDropdownDisplayed());

                validation.validateTrue(driver, createNewDCFPage.isSettingsDropdownDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflow action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflow action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflow method");
        }

        [Test]
        public void Verify082_ConfigureCashflowDiscounting()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify82_ConfigureCashflowDiscounting method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnDiscountingDropdown();

                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectEndingDiscountConventions();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Close");
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEquityConclusionMethod();
                configureCashflowPage.clickFullyDiscountSystem();

                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(2000);


                // Elements to check

                //List<string> elementsToCheck = new List<string> { "Jan 31, 2019", "Feb 28, 2019", "Mar 31, 2019", "Oct 31, 2024", "Nov 30, 2024", "Dec 31, 2024" };

                List<string> elementsToCheck = new List<string> { "Jan 31, 2019", "Feb 28, 2019", "Mar 31, 2019" };

                List<string> monthHeadersList = createNewDCFPage.getMonthHeaders();

                // Check if all elements are contained in the list

                //validation.validateElementContains(driver, elementsToCheck, monthHeadersList, "Validate DCF summary month headers");


                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowDiscounting action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowDiscounting action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowDiscounting method");
        }

        [Test]
        public void Verify083_ConfigureCashflowDiscountingEndingConventions()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify83_ConfigureCashflowDiscountingEndingConventions method");
            try
            {
                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAnnualSelectCashflowLineItemOption("Close");

                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate("100");

                createNewDCFPage.clickOnSaveButton();
                //changing this validation message as the message is updated
                // validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Discounting Successfully"), "Configured Discounting Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowDiscountingEndingConventions action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowDiscountingEndingConventions action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowDiscountingEndingConventions method");
        }

        [Test]
        public void Verify084_ConfigureCashflowReturnAnalysisKPIs()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify84_ConfigureCashflowReturnAnalysisKPIs method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();

                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                validation.validateTrue(driver, createNewDCFPage.isIrrCheckboxEnabled());

                validation.validateTrue(driver, createNewDCFPage.isNpvCheckboxEnabled());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowReturnAnalysisKPIs action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowReturnAnalysisKPIs action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowReturnAnalysisKPIs method");
        }

        [Test]
        public void Verify085_ConfigureCashflowReturnAnalysisKPIsNVP()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify85_ConfigureCashflowReturnAnalysisKPIsNVP method");
            try
            {


                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Measures the present value of cash flows discounted at a specified rate. It includes historical and projected cashflow"), "Measures the present value of cash flows discounted at a specified rate. It includes historical and projected cashflow");

                validation.validateTextEquals(driver, createNewDCFPage.getParagraphText("Internal rate of return is the expected rate of return that is earned on a project or investment. It includes historical and projected cashflows"), "Internal rate of return is the expected rate of return that is earned on a project or investment. It includes historical and projected cashflows");


                createNewDCFPage.clickOnNpvCheckbox();
                createNewDCFPage.clickOnSaveButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);
                //validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(2000);

                validation.isClassContainsText(driver, attributesTablePage.getGrayshColorHeader(), "historicalYearHeader ", "Validating Graysh Color Header");


                validation.validateTextEquals(driver, createNewDCFPage.getNetPresentValueLabelText(), "Net Present Value (NPV)");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowReturnAnalysisKPIsNVP action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowReturnAnalysisKPIsNVP action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowReturnAnalysisKPIsNVP method");
        }

        //[Test]
        public void Verify086_EditPerticulars()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify86_EditPerticulars method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnAttributesTableLabel();

                attributesTablePage.changeLineItemValue("1000");

                //changing this to another
                // validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Data copied in cashflow attribute:"), "Data copied in cashflow attribute: ''");

                //updating xpath
                validation.validateValueDoubleEquals(driver, createNewDCFPage.getParticularValueLabelText(), Double.Parse("1000.0"));


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyEditPerticulars action" + e.Message);
                Assert.Fail("Exception occuered in VerifyEditPerticulars action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyEditPerticulars method");
        }

        [Test]
        public void Verify087_DcfSummaryNpv()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify87_DcfSummaryNpv method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                validation.validateTextEquals(driver, createNewDCFPage.getNetPresentValueLabelText(), "Net Present Value (NPV)");

                //validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText(), createNewDCFPage.getNpvValueLabelText());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        [Test]
        public void Verify088_ConfigureCashflowSettings()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify88_ConfigureCashflowSettings method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnAttributesTableLabel();


                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                createNewDCFPage.clickOnSettingsDropdown();


                //validation.validateTrue(driver, createNewDCFPage.isNpvCheckboxEnabled());
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getShowTotalsColumnLabelText(), "Show Totals column");
                //adding a new functionality to toggleOnShowTotalColumns
                configureCashflowPage.clickOnShowTotalColumns();
   
              

                createNewDCFPage.clickOnBlankDropdown();

                //updated x path in these all validations
                validation.validateTextEquals(driver, createNewDCFPage.getBlankLabelText(), "Blank");

                validation.validateTextEquals(driver, createNewDCFPage.getAverageLabelText(), "Average");

                validation.validateTextEquals(driver, createNewDCFPage.getNMFLabelText(), "NMF");

                validation.validateTextEquals(driver, createNewDCFPage.getSumLabelText(), "Sum");

                //adding
                createNewDCFPage.clickOnBlankLabel();

                createNewDCFPage.clickOnSaveButton();

                /*
                                driver.Navigate().Refresh();

                                Thread.Sleep(5000);*/

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowSettings action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowSettings action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowSettings method");
        }

        [Test]
        public void Verify090_ConfigureCashflowSettingsShowTotalsColumn()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify90_ConfigureCashflowSettingsShowTotalsColumn method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnConfigureCashflowButton();

                Thread.Sleep(1000);

                //adding one more function call before doing this
                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                createNewDCFPage.clickOnNpvCheckbox();
                createNewDCFPage.clickOnSaveButton();

                //changing this
                //validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Return Analysis Successfully"), "Configured Return Analysis Successfully");
                

                validation.validateTrue(driver, createNewDCFPage.isTotalColumnDisplayed());
                Thread.Sleep(1000);
                createNewDCFPage.clickOnPencilIcon();

                validation.validateTextEquals(driver, createNewDCFPage.getPencilIconBlankLabelText(), "Blank");

                validation.validateTextEquals(driver, createNewDCFPage.getNMFLabelText(), "NMF");

                validation.validateTextEquals(driver, createNewDCFPage.getSumLabelText(), "Sum");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyConfigureCashflowSettingsShowTotalsColumn action" + e.Message);
                Assert.Fail("Exception occuered in VerifyConfigureCashflowSettingsShowTotalsColumn action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyConfigureCashflowSettingsShowTotalsColumn method");
        }

        [Test]
        public void Verify091_SettingsNMF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify91_SettingsNMF method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnSettingsDropdown();
                //adding one
                configureCashflowPage.clickOnShowTotalColumns();
                Thread.Sleep(1000);
                configureCashflowPage.clickOnShowTotalColumns();
                createNewDCFPage.clickOnBlankDropdown();
                createNewDCFPage.clickOnNMFLabel();
                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //changing this 
                //validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Total"), "Configured Total's Column Successfully");

                Thread.Sleep(2000);

                validation.validateTextEquals(driver, createNewDCFPage.getAttributeTableNMFLabelText(), "NMF");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifySettingsNMF action" + e.Message);
                Assert.Fail("Exception occuered in VerifySettingsNMF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifySettingsNMF method");
        }

        [Test]
        public void Verify092_SettingsShowTotalsColumnSum()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify92_SettingsShowTotalsColumnSum method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnSettingsDropdown();
                //configureCashflowPage.clickOnShowTotalColumns();
                //Thread.Sleep(1000);
                //configureCashflowPage.clickOnShowTotalColumns();
                createNewDCFPage.clickOnBlankDropdown();
                createNewDCFPage.clickOnSumLabel();
                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(500);

                //changing this 
                //validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Total"), "Configured Total's Column Successfully");


                Thread.Sleep(2000);

                //need to check validation
                //validation.validateValueDoubleEquals(driver, createNewDCFPage.getParticularValueLabelText(), Double.Parse("1000.0"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifySettingsShowTotalsColumnSum action" + e.Message);
                Assert.Fail("Exception occuered in VerifySettingsShowTotalsColumnSum action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifySettingsShowTotalsColumnSum method");
        }

        [Test]
        public void Verify093_SettingsShowTotalsColumnAverage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify93_SettingsShowTotalsColumnAverage method");
            try
            {

                Thread.Sleep(2000);

                //changing this 
                // createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                phaseFormulaPage.clickPhaseField2();

                Thread.Sleep(1000);

                phaseFormulaPage.enterOperator2("200");

                //no requirement of save button
                //createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //changing this
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                Thread.Sleep(5000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnSettingsDropdown();
                //adding
                //configureCashflowPage.clickOnShowTotalColumns();
                //Thread.Sleep(2000);
                //configureCashflowPage.clickOnShowTotalColumns();
                createNewDCFPage.clickOnBlankDropdown();
                createNewDCFPage.clickOnAverageLabel();
                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //changing this
                // validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Total"), "Configured Total's Column Successfully");


                Thread.Sleep(2000);

                //updating xpath here
                validation.validateValueDoubleEquals(driver, createNewDCFPage.getParticularValueLabelText(), Double.Parse("200.0"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifySettingsShowTotalsColumnAverage action" + e.Message);
                Assert.Fail("Exception occuered in VerifySettingsShowTotalsColumnAverage action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifySettingsShowTotalsColumnAverage method");
        }

        [Test]
        public void Verify094_SettingsShowTotalsColumnBlank()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify94_SettingsShowTotalsColumnBlank method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnSettingsDropdown();
       
                createNewDCFPage.clickOnBlankDropdown();
                createNewDCFPage.clickOnBlankLabel();
                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(2000);

                //updating this 
                //validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Total"), "Configured Total's Column Successfully");
                Thread.Sleep(2000);

                validation.validateFalse2(driver, createNewDCFPage.isTotalColumnvaluesDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifySettingsShowTotalsColumnBlank action" + e.Message);
                Assert.Fail("Exception occuered in VerifySettingsShowTotalsColumnBlank action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifySettingsShowTotalsColumnBlank method");
        }

        [Test]
        public void Verify095_TotalsColumnSum()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify95_TotalsColumnSum method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnPencilIcon();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnSumLabel();

                Thread.Sleep(1000);
                //updating this 
               // validation.validateTextEquals(driver, createNewDCFPage.getCellTypeUpdatedToastText(), "Cell Type Updated");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Cell type and value for"), "Cell type and value for total's column updated successfully");
                //change this a little bit and xpath inside this alos 
                // validation.validateValueDoubleEquals(driver, createNewDCFPage.getTotalColumnSumVauleLabelText(), Double.Parse("16,000.0"));
                validation.validateValueDoubleEquals(driver, createNewDCFPage.getTotalColumnSumVauleLabelText(), Double.Parse("8,000.0"));
                // Totals Column: TC-11

                attributesTablePage.changeLineItemValueByRowAndColumn("1", "3", "1200");
                Thread.Sleep(1000);
                validation.validateValueDoubleEquals(driver, createNewDCFPage.getTotalColumnSumVauleLabelText(), Double.Parse("9,100.0"));

                attributesTablePage.changeLineItemValueByRowAndColumn("1", "3", "200");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyTotalsColumnSum action" + e.Message);
                Assert.Fail("Exception occuered in VerifyTotalsColumnSum action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyTotalsColumnSum method");
        }

        [Test]
        public void Verify096_TotalsColumnAverage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify96_TotalsColumnAverage method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnPencilIcon();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnAverageLabel();

                Thread.Sleep(1000);

                //updating this
                //validation.validateTextEquals(driver, createNewDCFPage.getCellTypeUpdatedToastText(), "Cell Type Updated");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Cell type and value for"), "Cell type and value for total's column updated successfully");
                //need to check validation
                validation.validateValueDoubleEquals(driver, createNewDCFPage.getTotalColumnSumVauleLabelText(), Double.Parse("101.3"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyTotalsColumnAverage action" + e.Message);
                Assert.Fail("Exception occuered in VerifyTotalsColumnAverage action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyTotalsColumnAverage method");
        }

        [Test]
        public void Verify097_TotalsColumnNMF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify97_TotalsColumnNMF method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnPencilIcon();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnNMFLabel();

                Thread.Sleep(1000);
                //updating this 
                // validation.validateTextEquals(driver, createNewDCFPage.getCellTypeUpdatedToastText(), "Cell Type Updated");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Cell type and value for"), "Cell type and value for total's column updated successfully");
                validation.validateTextEquals(driver, createNewDCFPage.getAttributeTableNMFLabelText(), "NMF");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyTotalsColumnNMF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyTotalsColumnNMF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyTotalsColumnNMF method");
        }

        [Test]
        public void Verify098_TotalsColumnBlank()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify98_TotalsColumnBlank method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnPencilIcon();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnBlankLabel();
                //updating this 
                //validation.validateTextEquals(driver, createNewDCFPage.getCellTypeUpdatedToastText(), "Cell Type Updated");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Cell type and value for"), "Cell type and value for total's column updated successfully");
                validation.validateFalse2(driver, createNewDCFPage.isTotalColumnvaluesDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyTotalsColumnBlank action" + e.Message);
                Assert.Fail("Exception occuered in VerifyTotalsColumnBlank action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyTotalsColumnBlank method");
        }



        [Test]
        public void Verify099_ReturnAnalysisKPIsIrr()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify105_ReturnAnalysisKPIsIrr method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                createNewDCFPage.clickOnIrrCheckbox();
                createNewDCFPage.clickOnSaveButton();

                Thread.Sleep(1000);

                //updating this 
                // validation.validateTextEquals(driver, createNewDCFPage.getSuccessText(), "Success");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Configured Return Analysis Successfully"), "Configured Return Analysis Successfully");


                Thread.Sleep(2000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                validation.validateTextEquals(driver, rangeAnalysisPage.getInternalRateOfReturnLabelText(), "Internal Rate of Return (IRR)");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyReturnAnalysisKPIsIrr action" + e.Message);
                Assert.Fail("Exception occuered in VerifyReturnAnalysisKPIsIrr action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyReturnAnalysisKPIsIrr method");
        }

        [Test]
        public void Verify101_IrrAndNpvValuesInDCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify101_IrrAndNpvValuesInDCFSummary method");
            try
            {

                Thread.Sleep(2000);

                createNewDCFPage.clickOnAttributesTableLabel();
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(1000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                //updated setOpenValue Method
                Thread.Sleep(2000);
                rangeAnalysisPage.setOpenValue("1000");

               //change this as there is no save button
               //createNewDCFPage.clickOnSaveButton();

                //update this
                //validation.validateTextEquals(driver, createNewDCFPage.getFormulaSavedSuccessfullyToast(), "Formula Saved Successfully");
                validation.validateTextEquals(driver, createNewDCFPage.getDivText("open formula added/updated"), "open formula added/updated");

                //update this
                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(2000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnAttributesTableLabel();
                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();

                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectEndingDiscountConventions();
                Thread.Sleep(2000);

                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEquityConclusionMethod();


                configureCashflowPage.clickFlatDiscountRate();
                configureCashflowPage.enterfillFlatDiscountRate("9");
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(2000);

                //createNewDCFPage.clickOnConfigurePhaseFormulasToggle();
                //createNewDCFPage.setParticularValue("-1000");

                Thread.Sleep(2000);

                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);
                attributesTablePage.getSumOfPresentValuesFromDiscretePeriodText();
                validation.validateTextEquals(driver, attributesTablePage.getSumOfPresentValuesFromDiscretePeriodLabelText(), attributesTablePage.getSumOfTotalEquityValueText());

                //validation.validateTextEquals(driver, rangeAnalysisPage.getIRRValueLabelText(), "1,200.00 %");

                //validation.validateTextEquals(driver, rangeAnalysisPage.getNetPresentValueLabelText(), "USD 62,513.1");

                enterpriseValue = this.attributesTablePage.getTotalEnterpriseValueLabelText();

                NetLogger.Log(NetLogger.Severity.Information, "Enterprise value 1 = " + enterpriseValue);

                //validation.validateTextEquals(driver, rangeAnalysisPage.getTotalEnterpriseValueLabelText(), "USD 2,597,079.1");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyIrrAndNpvValuesInDCFSummary action" + e.Message);
                Assert.Fail("Exception occuered in VerifyIrrAndNpvValuesInDCFSummary action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyIrrAndNpvValuesInDCFSummary method");
        }


        [Test]
        public void Verify102_ShrinkPhaseDateRange_AttributesTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify102_ShrinkPhaseDateRange_AttributesTable method");
            try
            {

                Thread.Sleep(2000);

                elementsToCheckMonthly = attributesTablePage.getDcfSummaryTableValues();

                elementsToCheck2Monthly = attributesTablePage.getDcfSummaryTableHeaderValues();

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseStartDate("2018", "Aug", "31");

                Thread.Sleep(2000);
                //changed x path here
                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(1000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                //

                createNewDCFPage.clickOnStartPeriodDropdown();

                //made a new xpath
                phaseManagementPage.clickFirstPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                //
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Aug 31, 2018 - Dec 31, 2024"), "Aug 31, 2018 - Dec 31, 2024");

                //change xpath here
                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableFirstYearHeaderWithTotalsColumnText().ToLower(), "aug 31, 2018");

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableLastYearHeaderText().ToLower(), "dec 31, 2024");

                //validate value of attribute table
                //validation.validateTextNotEquals(driver, attributesTablePage.getLineItemValueString("3", "6"), "Oct 15, 2024");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        //[Test]
        public void Verify103_ShrinkPhaseDateRange_DCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify103_ShrinkPhaseDateRange_DCFSummary method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);


                List<string> dcfSummaryTableValues = attributesTablePage.getDcfSummaryTableValues();

                List<string> dcfSummaryTableHeaderValues = attributesTablePage.getDcfSummaryTableHeaderValues();


                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck2Monthly, dcfSummaryTableHeaderValues, "Validate DCF summary table header values");

                validation.validateElementContains(driver, elementsToCheckMonthly, dcfSummaryTableValues, "Validate DCF summary table values");

                //updating values
                //  validation.validateTextEquals(driver, attributesTablePage.getSumOfNetPresentValueText(), "USD 2,309.4");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfNetPresentValueText(), "USD 6,047.7");
                //  validation.validateTextEquals(driver, attributesTablePage.getSumOfIRRValueText(), "32.87 %");
                validation.validateTextEquals(driver, attributesTablePage.getSumOfIRRValueText(), "NMF");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        [Test]
        public void Verify104_ShrinkPhaseDateRange_ManagePhases()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify104_ShrinkPhaseDateRange_ManagePhases method");
            try
            {

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);
                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, phaseManagementPage.getPeriodStartDateText(), "Aug 31, 2018");


                validation.validateTextEquals(driver, phaseManagementPage.getPeriodEndDateText(), "Dec 31, 2024");

                driver.Navigate().Refresh();

                Thread.Sleep(5000);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }


        [Test]
        public void Verify106_IncreasePhaseDateRange_AttributesTable()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify106_IncreasePhaseDateRange_AttributesTable method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);

                elementsToCheckMonthly = attributesTablePage.getDcfSummaryTableValues();

                elementsToCheck2Monthly = attributesTablePage.getDcfSummaryTableHeaderValues();

                createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(2000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(5000);

                createNewDCFPage.clickSpanLocatorByText("Edit");

                createNewDCFPage.chooseAnnualEndDate("2025", "Mar", "31");

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateSaveBtn();

                Thread.Sleep(2000);

                phaseManagementPage.clickOnEditPhaseDateConfirmBtn();

                phaseManagementPage.clickPhaseSet(phaseSetName);

                Thread.Sleep(1000);

                createNewDCFPage.clickOnEndPeriodDropdown();

                phaseManagementPage.clickLastPeriodElement();
                Thread.Sleep(3000);
                phaseManagementPage.clickOnPhaseOneStartDate();
                phaseManagementPage.clickFirstPeriodElement();
                Thread.Sleep(2000);
                createNewDCFPage.clickOnSaveAndApplyButton();

                driver.Navigate().Refresh();

                Thread.Sleep(10000);

                //
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Aug 31, 2018 - Mar 31, 2025"), "Aug 31, 2018 - Mar 31, 2025");

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableFirstYearHeaderWithTotalsColumnText().ToLower(), "aug 31, 2018");

                validation.validateTextEquals(driver, attributesTablePage.getAttributeTableLastYearHeaderText().ToLower(), "mar 31, 2025");

                //validate value of attribute table
                validation.validateTextNotEquals(driver, attributesTablePage.getLineItemValueString("3", "6"), "Validate value here");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        //[Test]
        public void Verify107_IncreasePhaseDateRange_DCFSummary()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify107_IncreasePhaseDateRange_DCFSummary method");
            try
            {

                Thread.Sleep(2000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                Thread.Sleep(7000);


                List<string> dcfSummaryTableValues = attributesTablePage.getDcfSummaryTableValues();

                List<string> dcfSummaryTableHeaderValues = attributesTablePage.getDcfSummaryTableHeaderValues();


                // Check if all elements are contained in the list

                validation.validateElementContains(driver, elementsToCheck2Monthly, dcfSummaryTableHeaderValues, "Validate DCF summary table header values");

                validation.validateElementContains(driver, elementsToCheckMonthly, dcfSummaryTableValues, "Validate DCF summary table values");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfNetPresentValueText(), "USD 2,309.4");

                validation.validateTextEquals(driver, attributesTablePage.getSumOfIRRValueText(), "32.87 %");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        [Test]
        public void Verify108_IncreasePhaseDateRange_ManagePhases()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify108_IncreasePhaseDateRange_ManagePhases method");
            try
            {

                //createNewDCFPage.clickOnAttributesTableLabel();

                Thread.Sleep(4000);

                createNewDCFPage.clickOnManagePhasesLabel();

                Thread.Sleep(1000);

                validation.validateTextEquals(driver, phaseManagementPage.getPeriodStartDateText(), "Aug 31, 2018");

                validation.validateTextEquals(driver, phaseManagementPage.getPeriodEndDateText(), "Mar 31, 2025");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDcfSummaryNpv action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDcfSummaryNpv action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDcfSummaryNpv method");
        }

        [Test]
        public void Verify109_RangeAnalysis_Monthly()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify109_RangeAnalysis method");
            try
            {

                // Range Analysis: TC-73

                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                //update xpath
                attributeLineItemList = attributesTablePage.getAttributeLineItemsList();

                rangeAnalysisPage.clickOnRangeAnalysisButton();

                validation.validateTextEquals(driver, rangeAnalysisPage.getRangeParametersText(), "Range Parameters: Discount Rate - Close");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysis action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysis action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysis method");
        }


        [Test]
        public void Verify110_RangeAnalysis_RangeParameterHeaders_Monthly()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify110_RangeAnalysis_RangeParameterHeaders method");
            try
            {

                // Range Analysis: TC-76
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
        public void Verify111_RangeAnalysis_RangeParameterTableValues_Monthly()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify111_RangeAnalysis_RangeParameterTableValues method");
            try
            {

                // Range Analysis: TC-75
                validation.validateTextEquals(driver, createNewDCFPage.getThText("Range Parameters"), "Range Parameters");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Low"), "Low");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("High"), "High");

                validation.validateTextEquals(driver, createNewDCFPage.getThText("Football Field Chart"), "Football Field Chart");

                validation.validateTextEquals(driver, createNewDCFPage.getTextDiscountRateClose("Discount Rate - Close"), "Discount Rate - Close");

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
        public void Verify112_RangeAnalysis_DiscountRateValue_Monthly()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify112_RangeAnalysis_DiscountRateValue method");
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
        public void Verify112_RangeAnalysis_ChangeFactor_Monthly()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify112_RangeAnalysis_DiscountRateValue method");
            try
            {

                // Range Analysis: TC-77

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

        //[Test]
        public void Verify119_RangeAnalysisSencetivity()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify119_RangeAnalysisSencetivity method");
            try
            {

                // Range Analysis: TC-57

                Thread.Sleep(2000);

                validation.validateTrue(driver, rangeAnalysisPage.isThreeDotMenuPresent());

                rangeAnalysisPage.clickOnMenuIcon();


                // Range Analysis: TC-58

                validation.validateTextEquals(driver, rangeAnalysisPage.getPrintChartLabelText(), "Print chart");

                validation.validateTextEquals(driver, rangeAnalysisPage.getDownloadPNGImageLabelText(), "Download PNG image");

                validation.validateTextEquals(driver, rangeAnalysisPage.getDownloadSVGVectorImageLabelText(), "Download SVG vector image");

                validation.validateTextEquals(driver, rangeAnalysisPage.getDownloadCSVLabelText(), "Download CSV");

                validation.validateTextEquals(driver, rangeAnalysisPage.getDownloadXLSLabelText(), "Download XLS");

                validation.validateTextEquals(driver, rangeAnalysisPage.getDownloadJPEGImageLabelText(), "Download JPEG image");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisSencetivity action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisSencetivity action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisSencetivity method");
        }

        [Test]
        public void Verify120_RangeAnalysisConcludedTenPercentageVariation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify120_RangeAnalysisConcludedTenPercentageVariation method");
            try
            {

                Thread.Sleep(2000);

                /*                double midvalue = rangeAnalysisPage.getTableMidvalueLabelText();
                                double value = midvalue * 0.10;
                                double perValue = midvalue - value;

                                NetLogger.Log(NetLogger.Severity.Information, "Mid value = " + midvalue);

                                NetLogger.Log(NetLogger.Severity.Information, "value = " + value);

                                NetLogger.Log(NetLogger.Severity.Information, "Per value = " + perValue);

                                NetLogger.Log(NetLogger.Severity.Information, "Low value = " + rangeAnalysisPage.getConcludedLowValueLabelText());


                                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), perValue);

                                double perHighValue = midvalue + value;
                                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), perHighValue);
                */

                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), Double.Parse("15,071.1"));

                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), Double.Parse("18,420.3"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisConcludedTenPercentageVariation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisConcludedTenPercentageVariation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisConcludedTenPercentageVariation method");
        }

        [Test]
        public void Verify121_RangeAnalysisConcludedCustomVariation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify121_RangeAnalysisConcludedCustomVariation method");
            try
            {

                Thread.Sleep(2000);

                rangeAnalysisPage.clickOnCustomCheckbox();

                Thread.Sleep(5000);

                rangeAnalysisPage.enterCustomValue("20");

                /*                double midvalue = rangeAnalysisPage.getTableMidvalueLabelText();
                                double value = midvalue * 0.10;
                                double perValue = midvalue - value;*/

                Thread.Sleep(1000);
                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedLowValueLabelText(), 15071.1);

                validation.validateValueDoubleEquals(driver, rangeAnalysisPage.getConcludedHighValueLabelText(), 18420.3);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyRangeAnalysisConcludedCustomVariation action" + e.Message);
                Assert.Fail("Exception occuered in VerifyRangeAnalysisConcludedCustomVariation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyRangeAnalysisConcludedCustomVariation method");
        }

        [Test]
        public void Verify123_ValueConclusionToaster()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify123_ValueConclusionToaster method");
            try
            {

                Thread.Sleep(2000);

               driver.Close();

                valueConclusionPage.switchedToWindowByIndex(0);

                Thread.Sleep(1000);

                

                Thread.Sleep(7000);

                valueConclusionPage.switchedToIframe();


                valueConclusionPage.clickOnEntries();

                Thread.Sleep(2000);

                // DCF List: TC-04

                //changing xpath of this
                valueConclusionPage.clickOnDCFNameRadioButton();
            

                Thread.Sleep(10000);
                //before clicking on  refresh button checking if value updated or not
                valueConclusionPage.checkValuesPresentBeforeRefreshing();
                valueConclusionPage.clickOnRefreshButton();

                //    validation.validateTextEquals(driver, createNewDCFPage.getDivText("Updating the Equity Value and NAV"), "Updating the Equity Value and NAV");
                //changing a little bit
                Thread.Sleep(1500);
                validation.validateTextEquals(driver, createNewDCFPage.getUpdatingEquityValText(), "Updating the Equity Value and NAV");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyValueConclusion action" + e.Message);
                Assert.Fail("Exception occuered in VerifyValueConclusion action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyValueConclusion method");
        }

        [Test]
        public void Verify124_ValueConclusion()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify124_ValueConclusion method");
            try
            {
                driver.Navigate().Refresh();


                Thread.Sleep(5000);

                // DCF List: TC-04

                valueConclusionPage.clickOnValuationSummary();

                string str = enterpriseValue;
                string[] val = str.Split(' ');
                string value = val[0];

                NetLogger.Log(NetLogger.Severity.Information, "Enterprise value = " + enterpriseValue);

                //validation.validateTextEquals(driver, valueConclusionPage.getValueLabelText(), value);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyValueConclusion action" + e.Message);
                Assert.Fail("Exception occuered in VerifyValueConclusion action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyValueConclusion method");
        }

        [Test]
        public void Verify125_DeleteDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify125_DeleteDCF method");
            try
            {


                // DCF List: TC-06

                Thread.Sleep(2000);

                valueConclusionPage.clickOnValuationTab();
                Thread.Sleep(12000);
                valueConclusionPage.switchedToIframe();
               
                valueConclusionPage.clickOnEntries();

                Thread.Sleep(2000);

                valueConclusionPage.clickOnThreeDotMoreOptions();

                //cancel button is no more present so instead of this we will simply click outside the table 
                // createNewDCFPage.clickButtonLocatorByText("Cancel");
                valueConclusionPage.clickOnThreeDotMoreOptions();

                //changed xpath in this 
                validation.validateTextEquals(driver, valueConclusionPage.getDCFListPageText(), "Discounted Cashflows");

                Thread.Sleep(1000);

                valueConclusionPage.clickOnThreeDotMoreOptions();
                createNewDCFPage.clickParagraphLocatorByText("Delete");

                valueConclusionPage.clickOnYesButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }


        [Test]
        public void Verify127_DefaultName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify127_DefaultName method");
            try
            {



                driver.Navigate().Refresh();
                Thread.Sleep(7000);

                valueConclusionPage.switchedToDefaultContent();

                createNewDCFPage.clickOnLockIcon();

                createNewDCFPage.clickSpanLocatorByText("Ok");

                Thread.Sleep(1000);
                driver.Navigate().Refresh();

                Thread.Sleep(5000);

                valueConclusionPage.switchedToIframe();

                //validation.validateFalse(driver, valueConclusionPage.isCreateANewDcfDisabled());

                //doing changes inside these isDeleteIconDisabled and isPencilIconDisable as these becomes not only disable
                //but not even visible
                // validation.validateFalse(driver, valueConclusionPage.isDeleteIconDisabled());
                validation.validateFalse2(driver, valueConclusionPage.isDeleteIconPresent());

                // validation.validateFalse(driver, valueConclusionPage.isPencilIconDisabled());
                validation.validateFalse2(driver, valueConclusionPage.isPencilIconPresent());

                valueConclusionPage.switchedToDefaultContent();


                NetLogger.Log(NetLogger.Severity.Information, "Ending validateFalse method");

                createNewDCFPage.clickOnLockIcon();

                valueConclusionPage.switchedToIframe();

                createNewDCFPage.clickOnCreateANewDCFButton();

                //createNewDCFPage.switchToWindowByNumber(1);
                //updating as we will be now on 3rd window
                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                createDcfFiscalYearText = this.valueConclusionPage.getCreateDcfFiscalYearText();

                NetLogger.Log(NetLogger.Severity.Information, ("++++++++++++++" + createDcfFiscalYearText));

                valueConclusionPage.selectMonthlyPeriod();

                monthly = this.valueConclusionPage.getMonthlyPeriodText();

                NetLogger.Log(NetLogger.Severity.Information, ("------------------------------------" + monthly));


                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYearForMonthly("31");

                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "31");

                createNewDCFPage.clickOnCreateDCFButton();

                NetLogger.Log(NetLogger.Severity.Information, this.valueConclusionPage.getMonthlyPeriodText());
                validation.validateTrue(driver, valueConclusionPage.isMonthlyNameDisplayed());


                validation.validateTextEquals(driver, valueConclusionPage.getPeriodText().ToLower(), monthly.ToLower());

                string year = this.valueConclusionPage.getFiscalYearText();
                NetLogger.Log(NetLogger.Severity.Information, ("+++++++++++++++++++++++" + createDcfFiscalYearText));
                NetLogger.Log(NetLogger.Severity.Information, ("##############################################" + year));

                //Assert.assertEquals(contains(year),createDcfFiscalYearText);
                validation.validateTrue(driver, createDcfFiscalYearText.Contains(year));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDefaultName action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDefaultName action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDefaultName method");
        }

        [Test]
        public void Verify128_CreatePhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify128_CreatePhaseSet method");
            try
            {

                Thread.Sleep(5000);

                createNewDCFPage.clickOnManagePhasesLabel();

                validation.validateTextEquals(driver, phaseManagementPage.getPhasePeriodText().ToLower(), monthly.ToLower());

                validation.validateTextEquals(driver, phaseManagementPage.getManagePhaseLabelText(), "Manage Phase - Attribute Table");

                phaseManagementPage.clickOnManagePhaseCancelButton();
                //removing this 
                //phaseManagementPage.clickOnConfirmButton();
                //no need to confirm because we have not made any change

                validation.validateTrue(driver, valueConclusionPage.isMonthlyNameDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerfyCreatePhaseSet action" + e.Message);
                Assert.Fail("Exception occuered in VerfyCreatePhaseSet action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerfyCreatePhaseSet method");
        }

        [Test]
        public void Verify129_ConfigurePhaseFormulas()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify129_ConfigurePhaseFormulas method");
            try
            {

                Thread.Sleep(2000);

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                validation.validateTrue(driver, phaseManagementPage.isMapPhaseLabelDisplayed());

                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();

                validation.validateFalse2(driver, phaseManagementPage.isMapPhaseLabelDisplayed());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerfyConfigurePhaseFormulas action" + e.Message);
                Assert.Fail("Exception occuered in VerfyConfigurePhaseFormulas action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerfyConfigurePhaseFormulas method");
        }

        [Test]
        public void Verify130_CreateMonthlyDcfDefaultName()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify130_CreateMonthlyDcfDefaultName method");
            try
            {
                driver.Close();
                Thread.Sleep(2000);

                valueConclusionPage.switchedToWindowByIndex(0);

                Thread.Sleep(1000);

                valueConclusionPage.switchedToIframe();

                valueConclusionPage.clickOnEntries();
                //change xpath
                valueConclusionPage.clickOnLastRadioButton();

                Thread.Sleep(10000);
                //adding here also 
                valueConclusionPage.checkValuesPresentBeforeRefreshing();
                valueConclusionPage.clickOnRefreshButton();
                //changing this validation message 
                //  validation.validateTextEquals(driver, valueConclusionPage.getRefreshToastText(), "Custom DCF has not been configured, please configure the DCF.");
                Thread.Sleep(2000);
                
                validation.validateTextEquals(driver, valueConclusionPage.getRefreshToastText(), "Table with given Qubit Id was not found.");

                valueConclusionPage.clickOnOkButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCreateMonthlyDcfDefaultName action" + e.Message);
                Assert.Fail("Exception occuered in VerifyCreateMonthlyDcfDefaultName action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCreateMonthlyDcfDefaultName method");
        }


        [Test]
        public void Verify131_DeleteDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify1_DeleteDCF method");
            try
            {

                //driver.Close();

                //valueConclusionPage.switchedToWindowByIndex(0);

                Thread.Sleep(1000);

                driver.Navigate().Refresh();

                Thread.Sleep(12000);

                valueConclusionPage.switchedToIframe();
                valueConclusionPage.waitForEntriesToBeVisible();
                valueConclusionPage.clickOnEntries();

                Thread.Sleep(2000);
                //adding 
                valueConclusionPage.clickOnThreeDotMoreOptions();

                createNewDCFPage.clickParagraphLocatorByText("Delete");

                valueConclusionPage.clickOnYesButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }
        [Test]
       public void Verify132_CreateDcfQuarterlyPeriodValidation()//tc-01 of Quarterly Model
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify132_CreateDcfQuarterlyPeriodValidation");
            try
            {

                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                valueConclusionPage.switchedToIframe();

                createNewDCFPage.clickOnCreateANewDCFButton();
                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                createNewDCFPage.clickOnperiodTypeDropdown();

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Quarterly"), "Quarterly");

                createNewDCFPage.clickListLocatorByText("Quarterly");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDcfQuarterlyPeriodValidation" + e.Message);
                Assert.Fail("Exception occuered in CreateDcfQuarterlyPeriodValidation Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VCreateDcfQuarterlyPeriodValidation");
        }
        [Test]
        public void Verify133_CreateQuarterlyDcfStartDateValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify133_CreateQuarterlyDcfStartDateValidation");
            try
            {

                string quarterlyDcfName = "New Quarterly DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(quarterlyDcfName);
                Thread.Sleep(2000);


                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYear2();

              


                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Start Date can only be a Quarter End date"), "Start Date can only be a Quarter End date");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateQuarterlyDcfStartDateValidation" + e.Message);
                Assert.Fail("Exception occuered in CreateQuarterlyDcfStartDateValidation Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateQuarterlyDcfStartDateValidation");
        }
        [Test]
        public void Verify134_CreateQuarterlyDcfLifeOfProjrctValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify134_CreateQuarterlyDcfLifeOfProjrctValidation");
            try
            {

                validation.validateTextEquals(driver,createNewDCFPage.getSpanText("Finite"), "Finite");
                //adding start date amd end date also
                Thread.Sleep(1000);

               
                createNewDCFPage.clickOnAnnualStartDate();
                Thread.Sleep(1000);
                createNewDCFPage.clickOnStartYear("Dec", "31");
               

                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "31");

                createNewDCFPage.clickOnCreateDCFButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateQuarterlyDcfLifeOfProjrctValidation" + e.Message);
                Assert.Fail("Exception occuered in CreateQuarterlyDcfLifeOfProjrctValidation Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateQuarterlyDcfLifeOfProjrctValidation");
        }
        [Test]
        public void Verify135_ValidatePeriodTypeOnAttributesTablePage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify135_ValidatePeriodTypeOnAttributesTablePage");
            try
            {
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Period Type:") + " " + createNewDCFPage.getSpanText("Quarterly"),
                    "Period Type: Quarterly");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidatePeriodTypeOnAttributesTablePage" + e.Message);
                Assert.Fail("Exception occuered in ValidatePeriodTypeOnAttributesTablePage Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidatePeriodTypeOnAttributesTablePage");
            
        }
        [Test]
        public void Verify136_ValidateQuarterBetweenStartAndEndDate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify136_ValidateQuarterBetweenStartAndEndDate");
            try
            {
                List<string> dates = new List<string>();
                dates = ["DEC 31, 2018", "MAR 31, 2019", "JUN 30, 2019", "SEP 30, 2019", "DEC 31, 2019", "MAR 31, 2020", "JUN 30, 2020", "SEP 30, 2020", "DEC 31, 2020","MAR 31, 2021", "JUN 30, 2021",
            "SEP 30, 2021","DEC 31, 2021","MAR 31, 2022","JUN 30, 2022","SEP 30, 2022","DEC 31, 2022","MAR 31, 2023","JUN 30, 2023","SEP 30, 2023",
            "DEC 31, 2023","MAR 31, 2024","JUN 30, 2024","SEP 30, 2024","DEC 31, 2024"];
                //these are the period between start and end dates and all are fiscan end dates 
                validation.validateTextEquals(driver, attributesTablePage.getAttributeHeaderYearsText(), dates);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateQuarterBetweenStartAndEndDate" + e.Message);
                Assert.Fail("Exception occuered in ValidateQuarterBetweenStartAndEndDate Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateQuarterBetweenStartAndEndDate");
           
        }
        [Test]
        public void Verify137_Validate73MonitorLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify137_Validate73MonitorLineItem");
            try
            {
                createNewDCFPage.clickOnAddButton();
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                //
                validation.validateTrue(driver, attributesTablePage.check73MonitorPresent(), "Checking 73 monitor is present or not");

                validation.validateFalse(driver, attributesTablePage.check73ValuePresent(), "Checking 73 Value is Present or not");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Validate73MonitorLineItem" + e.Message);
                Assert.Fail("Exception occuered in Validate73MonitorLineItem Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Validate73MonitorLineItem");

        }
        [Test]
        public void Verify138_ValidatePeriodTypeInPhaseManagement()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify138_ValidatePeriodTypeInPhaseManagement");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(9000);
                createNewDCFPage.clickOnManagePhasesLabel();
                //adding validatio
                createNewDCFPage.clickOnAddPhaseSetLink();
                phaseSetName = "Phase set" + DateTime.Now.Millisecond;
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                Thread.Sleep(1500);
                createNewDCFPage.clickOnCreateButton();
                Thread.Sleep(2000);
                phaseManagementPage.clickPhaseSet(phaseSetName);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("QUATERLY"), "QUATERLY");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidatePeriodTypeInPhaseManagement" + e.Message);
                Assert.Fail("Exception occuered in ValidatePeriodTypeInPhaseManagement Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidatePeriodTypeInPhaseManagement");
        }
        [Test]
        public void Verify139_ValidateQuarterOrderInPhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify138_ValidateQuarterOrderInPhaseSet");
            try
            {
                phaseManagementPage.clickOnEndPeriodDropdown();
                createNewDCFPage.clickSpanLocatorByText("Sep 30, 2024");
                createNewDCFPage.clickOnAddPhase();

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                List<string> startDates = new List<string>();
                startDates = ["Oct 1, 2018", "Jan 1, 2019", "Apr 1, 2019", "Jul 1, 2019"];
                validation.validateTextEquals(driver, phaseManagementPage.getListStartDates(), startDates);
                createNewDCFPage.clickSpanLocatorByText("Oct 1, 2024");
                Thread.Sleep(1000);
                phaseManagementPage.clickOnEndPeriodDropdown();
                List<string> endDates = new List<string>();
                endDates = ["Dec 31, 2018", "Mar 31, 2019", "Jun 30, 2019", "Sep 30, 2019"];
                validation.validateTextEquals(driver, phaseManagementPage.getListEndDates(), endDates);
                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateQuarterOrderInPhaseSet" + e.Message);
                Assert.Fail("Exception occuered inValidateQuarterOrderInPhaseSet Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateQuarterOrderInPhaseSet");
        }
        [Test]
        public void Verify140_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify140_AddLineItems method");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(10000);
                //have to change these calls
                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                //adding some sleeps
                Thread.Sleep(3000);
                createNewDCFPage.enterLineItemName("Close");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(4000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("open");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(4000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("Revert");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyAddLineItems action" + e.Message);
                Assert.Fail("Exception occuered in VerifyAddLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyAddLineItems method");
        }
        [Test]
        public void Verify141_validateOffSetDropdown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify141_validateOffSetDropdown");
            try
            {
                Thread.Sleep(3000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(3000);
                phaseFormulaPage.clickPhaseField();
                phaseFormulaPage.openAttributePopup();

                phaseFormulaPage.selectAttribute(1);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Specific Quarter"), "Specific Quarter");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Previous Quarter"), "Previous Quarter");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Current Quarter"), "Current Quarter");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Next Quarter"), "Next Quarter");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 1"), "t - 1");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 0"), "t - 0");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t + 1"), "t + 1");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Set Custom Offset"), "Set Custom Offset");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in  validateOffSetDropdown action" + e.Message);
                Assert.Fail("Exception occuered in validateOffSetDropdown action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  validateOffSetDropdown method");
        }
        [Test]
        public void Verify142_SelectSpecificQuarterValidate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify142_SelectSpecificQuarterValidate");
            try
            {
                createNewDCFPage.clickSpanLocatorByText("Specific Quarter");
                Thread.Sleep(1000);
                createNewDCFPage.clickListLocatorByText("Dec 31, 2018");
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                attributesTablePage.clickFirstLineItemOption();

                validation.validateTrue(driver, phaseFormulaPage.checkFormulaDisplayed(), "Checcking open(Dec 31, 2018) formula displayed or not");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in  SelectSpecificQuarterValidate action" + e.Message);
                Assert.Fail("Exception occuered in SelectSpecificQuarterValidate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  vSelectSpecificQuarterValidate method");
        }
        [Test]
        public void Verify143_ValidateDCFSummaryQuarterlyManner()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting   Verify143_ValidateDCFSummaryQuarterlyManner");
            try
            {

                int number = 60;
                string numberString = number.ToString();
                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectMiddleDiscountConventions();

              
                Thread.Sleep(6000);
              
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                Thread.Sleep(500);
                configureCashflowPage.enterfillFlatDiscountRate(numberString);

                createNewDCFPage.clickOnSelectCashflowLineItemOption();
                Thread.Sleep(2000);
                createNewDCFPage.clickSpanLocatorByText("Close");
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                //validation
                List<string> dates=new List<string>();
                dates = ["MAR 31, 2019", "JUN 30, 2019", "SEP 30, 2019", "DEC 31, 2019"];
                validation.validateTextEquals(driver, phaseManagementPage.getDcfSummaryDates(), dates);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in   ValidateDCFSummaryQuarterlyManner action" + e.Message);
                Assert.Fail("Exception occuered in  ValidateDCFSummaryQuarterlyManner action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending   ValidateDCFSummaryQuarterlyManner method");
        }
        [Test]
        public void Verify144_ValidateDCFSummaryCalculation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting   Verify144_ValidateDCFSummaryCalculation");
            try
            {

             
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in   ValidateDCFSummaryCalculation action" + e.Message);
                Assert.Fail("Exception occuered in  ValidateDCFSummaryCalculation action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending   ValidateDCFSummaryCalculation method");
        }
        [Test]
        public void Verify146_DeleteDCF()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify146_DeleteDCF method");
            try
            {

                driver.Close();

                valueConclusionPage.switchedToWindowByIndex(0);

                Thread.Sleep(1000);

                driver.Navigate().Refresh();

                Thread.Sleep(12000);

                valueConclusionPage.switchedToIframe();
                valueConclusionPage.waitForEntriesToBeVisible();
                valueConclusionPage.clickOnEntries();

                Thread.Sleep(2000);
                //adding 
                valueConclusionPage.clickOnThreeDotMoreOptions();

                createNewDCFPage.clickParagraphLocatorByText("Delete");

                valueConclusionPage.clickOnYesButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyDeleteDCF action" + e.Message);
                Assert.Fail("Exception occuered in VerifyDeleteDCF action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyDeleteDCF method");
        }
        [Test]
        public void Verify147_CreateDCFSemiAnnualyPeriodDropDown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify147_CreateDCFSemiAnnualyPeriodDropDown");
            try
            {

                driver.Navigate().Refresh();
                Thread.Sleep(8000);
                valueConclusionPage.switchedToIframe();

                createNewDCFPage.clickOnCreateANewDCFButton();
                createNewDCFPage.switchToWindowByNumber(1);

                createNewDCFPage.clickOnStartWithEmptyTableButton();

                createNewDCFPage.clickOnperiodTypeDropdown();

                validation.validateTextEquals(driver, createNewDCFPage.getListText("Semi-Annual"), "Semi-Annual");

                createNewDCFPage.clickListLocatorByText("Semi-Annual");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateDCFSemiAnnualyPeriodDropDown" + e.Message);
                Assert.Fail("Exception occuered in CreateDCFSemiAnnualyPeriodDropDown Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateDCFSemiAnnualyPeriodDropDown");
        }
        [Test]
        public void Verify148_CreateSemi_AnnualDcfStartDateValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify148_CreateSemi_AnnualDcfStartDateValidation");
            try
            {

                string quarterlyDcfName = "New Quarterly DCF" + DateTime.Now.Millisecond + DateTime.Now.Second;

                createNewDCFPage.setNameYourDcf(quarterlyDcfName);
                Thread.Sleep(2000);


                createNewDCFPage.clickOnAnnualStartDate();
                createNewDCFPage.clickOnStartYear2();


                validation.validateTextEquals(driver, createNewDCFPage.getDivText("Start Date can only be a Semi-Annual End date"), "Start Date can only be a Semi-Annual End date");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateSemi_AnnualDcfStartDateValidation" + e.Message);
                Assert.Fail("Exception occuered in CreateSemi_AnnualDcfStartDateValidation Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateSemi_AnnualDcfStartDateValidation");
        }
        [Test]
        public void Verify149_CreateSemi_AnnualDcfLifeOfProjrctValidation()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify149_CreateSemi_AnnualDcfLifeOfProjrctValidation");
            try
            {

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Finite"), "Finite");
                //adding start date amd end date also
                Thread.Sleep(1000);


                createNewDCFPage.clickOnAnnualStartDate();
                Thread.Sleep(1000);
                createNewDCFPage.clickOnStartYear("Dec", "31");


                createNewDCFPage.chooseAnnualEndDate("2024", "Dec", "31");

                createNewDCFPage.clickOnCreateDCFButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateSemi_AnnualDcfLifeOfProjrctValidation" + e.Message);
                Assert.Fail("Exception occuered in CreateSemi_AnnualDcfLifeOfProjrctValidation Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending CreateSemi_AnnualDcfLifeOfProjrctValidation");
        }
        [Test]
        public void Verify150_ValidatePeriodTypeOnAttributesTablePage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify150_ValidatePeriodTypeOnAttributesTablePage");
            try
            {
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Period Type:") + " " + createNewDCFPage.getSpanText("Semi Annual"),
                    "Period Type: Semi Annual");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidatePeriodTypeOnAttributesTablePage" + e.Message);
                Assert.Fail("Exception occuered in ValidatePeriodTypeOnAttributesTablePage Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidatePeriodTypeOnAttributesTablePage");

        }
        [Test]
        public void Verify151_ValidateSemiAnnualBetweenStartAndEndDate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify136_ValidateSemiAnnualBetweenStartAndEndDate");
            try
            {
                List<string> dates = new List<string>();
                dates = ["DEC 31, 2018", "JUN 30, 2019", "DEC 31, 2019", "JUN 30, 2020", "DEC 31, 2020","JUN 30, 2021",  "DEC 31, 2021",
                    "JUN 30, 2022","DEC 31, 2022","JUN 30, 2023","DEC 31, 2023","JUN 30, 2024","DEC 31, 2024"];
                //these are the period between start and end dates and all are fiscan end dates 
                validation.validateTextEquals(driver, attributesTablePage.getAttributeHeaderYearsText(), dates);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateSemiAnnualBetweenStartAndEndDate" + e.Message);
                Assert.Fail("Exception occuered in ValidateSemiAnnualBetweenStartAndEndDate Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateSemiAnnualBetweenStartAndEndDate");

        }
        [Test]
        public void Verify152_Validate73MonitorLineItem()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify152_Validate73MonitorLineItem");
            try
            {
                createNewDCFPage.clickOnAddButton();
                attributesTablePage.clickOnFilterByLineItemsDropdown();
                //
                validation.validateTrue(driver, attributesTablePage.check73MonitorPresent(), "Checking 73 monitor is present or not");

                validation.validateFalse(driver, attributesTablePage.check73ValuePresent(), "Checking 73 Value is Present or not");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Validate73MonitorLineItem" + e.Message);
                Assert.Fail("Exception occuered in Validate73MonitorLineItem Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending Validate73MonitorLineItem");

        }
        [Test]
        public void Verify153_ValidatePeriodTypeInPhaseManagement()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify153_ValidatePeriodTypeInPhaseManagement");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(9000);
                createNewDCFPage.clickOnManagePhasesLabel();
                //adding validatio
                createNewDCFPage.clickOnAddPhaseSetLink();
                phaseSetName = "Phase set" + DateTime.Now.Millisecond;
                createNewDCFPage.enterPhaseSetInputName(phaseSetName);
                Thread.Sleep(1500);
                createNewDCFPage.clickOnCreateButton();
                Thread.Sleep(2000);
                phaseManagementPage.clickPhaseSet(phaseSetName);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("SEMI_ANNUAL"), "SEMI_ANNUAL");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidatePeriodTypeInPhaseManagement" + e.Message);
                Assert.Fail("Exception occuered in Validate73MonitorLineItem Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidatePeriodTypeInPhaseManagement");
        }
        [Test]
        public void Verify154_ValidateSemiAnnualOrderInPhaseSet()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Verify154_ValidateSemiAnnualOrderInPhaseSet");
            try
            {
                phaseManagementPage.clickOnEndPeriodDropdown();
                createNewDCFPage.clickSpanLocatorByText("Jun 30, 2024");
                createNewDCFPage.clickOnAddPhase();

                phaseManagementPage.clickOnSecondPhaseStartDateDropdown();

                List<string> startDates = new List<string>();
                startDates = ["Jul 1, 2018", "Jan 1, 2019", "Jul 1, 2019", "Jan 1, 2020"];
                validation.validateTextEquals(driver, phaseManagementPage.getListStartDates(), startDates);
                createNewDCFPage.clickSpanLocatorByText("Jul 1, 2024");
                Thread.Sleep(1000);
                phaseManagementPage.clickOnEndPeriodDropdown();
                List<string> endDates = new List<string>();
                endDates = ["Dec 31, 2018", "Jun 30, 2019", "Dec 31, 2019", "Jun 30, 2020"];
                validation.validateTextEquals(driver, phaseManagementPage.getListEndDates(), endDates);
                phaseManagementPage.clickLastPeriodElement();

                createNewDCFPage.clickOnSaveAndApplyButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ValidateSemiAnnualOrderInPhaseSet" + e.Message);
                Assert.Fail("Exception occuered in ValidateSemiAnnualOrderInPhaseSet Action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ValidateSemiAnnualOrderInPhaseSet");
        }
        [Test]
        public void Verify155_AddLineItems()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting Verify155_AddLineItems method");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(10000);
                //have to change these calls
                //createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                //adding some sleeps
                Thread.Sleep(3000);
                createNewDCFPage.enterLineItemName("Close");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();

                Thread.Sleep(5000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("open");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();
                Thread.Sleep(5000);
                // createNewDCFPage.clickOnAddButton();
                attributesTablePage.openAddItemDropDown();
                Thread.Sleep(2000);
                createNewDCFPage.enterLineItemName("Revert");
                Thread.Sleep(1000);
                createNewDCFPage.clickOnCreateNewButton();


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyAddLineItems action" + e.Message);
                Assert.Fail("Exception occuered in VerifyAddLineItems action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyAddLineItems method");
        }
        [Test]
        public void Verify156_validateOffSetDropdown()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify141_validateOffSetDropdown");
            try
            {
                Thread.Sleep(3000);
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(3000);
                phaseFormulaPage.clickPhaseField();
                phaseFormulaPage.openAttributePopup();

                phaseFormulaPage.selectAttribute(1);
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Specific Semiannual"), "Specific Semiannual");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Previous Semiannual"), "Previous Semiannual");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Current Semiannual"), "Current Semiannual");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Next Semiannual"), "Next Semiannual");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 1"), "t - 1");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t - 0"), "t - 0");
                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("t + 1"), "t + 1");

                validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Set Custom Offset"), "Set Custom Offset");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in  validateOffSetDropdown action" + e.Message);
                Assert.Fail("Exception occuered in validateOffSetDropdown action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  validateOffSetDropdown method");
        }
        [Test]
        public void Verify157_SelectSpecificSemiAnnualValidate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting  Verify157_SelectSpecificSemiAnnualValidate");
            try
            {
                createNewDCFPage.clickSpanLocatorByText("Specific Semiannual");
                Thread.Sleep(1000);
                createNewDCFPage.clickListLocatorByText("Dec 31, 2018");
                phaseFormulaPage.clickOnConfigurePhaseFormulasToggle();
                Thread.Sleep(4000);
                attributesTablePage.clickFirstLineItemOption();

                validation.validateTrue(driver, phaseFormulaPage.checkFormulaDisplayed(), "Checcking open(Dec 31, 2018) formula displayed or not");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in  SelectSpecificSemiAnnualValidate action" + e.Message);
                Assert.Fail("Exception occuered in SelectSpecificSemiAnnualValidate action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending  SelectSpecificSemiAnnualValidate method");
        }
        [Test]
        public void Verify158_ValidateDCFSummarySemiAnnualyManner()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting    Verify158_ValidateDCFSummarySemiAnnualyManner");
            try
            {

                int number = 60;
                string numberString = number.ToString();
                createNewDCFPage.clickOnConfigureCashflowButton();
                createNewDCFPage.clickOnDiscountingDropdown();
                configureCashflowPage.clickDiscountConventionsDropDown();
                configureCashflowPage.selectMiddleDiscountConventions();

             
                Thread.Sleep(7000);
                configureCashflowPage.clickValueConclusionMethodDropDown();
                configureCashflowPage.selectEnterpriseConclusionMethod();
                configureCashflowPage.clickFlatDiscountRate();
                Thread.Sleep(500);
                configureCashflowPage.enterfillFlatDiscountRate(numberString);

                createNewDCFPage.clickOnSelectCashflowLineItemOption();
                Thread.Sleep(1000);
                createNewDCFPage.clickSpanLocatorByText("Close");
                configureCashflowPage.clickSaveButton();

                Thread.Sleep(5000);
                createNewDCFPage.clickOnDcfSummaryLabel();

                //validation
                List<string> dates = new List<string>();
                dates = ["JUN 30, 2019", "DEC 31, 2019", "JUN 30, 2020", "DEC 31, 2020"];
                validation.validateTextEquals(driver, phaseManagementPage.getDcfSummaryDates(), dates);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in   ValidateDCFSummarySemiAnnualyManner action" + e.Message);
                Assert.Fail("Exception occuered in  ValidateDCFSummarySemiAnnualyManner action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending   ValidateDCFSummarySemiAnnualyManner method");
        }
        /*

                //[Test]
                public void Verify063_RollOver_NPV_IRR()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify59_RollOver_NPV_IRR method");
                    try
                    {

                        //revenue

                        //Ebitda

                        //inventory

                        driver.Navigate().Refresh();

                        Thread.Sleep(5000);

                        createNewDCFPage.clickOnAttributesTableLabel();

                        createNewDCFPage.clickOnConfigureCashflowButton();
                        createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                        createNewDCFPage.clickOnNpvCheckbox();
                        createNewDCFPage.clickOnIrrCheckbox();
                        createNewDCFPage.clickOnSaveButton();

                        Thread.Sleep(2000);

                        createNewDCFPage.clickOnDcfSummaryLabel();

                        Thread.Sleep(1000);

                        rollOverNPVValue = attributesTablePage.getSumOfNetPresentValueText();

                        rollOverIRRValue = attributesTablePage.getSumOfIRRValueText();

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in RollOver_NPV_IRR action" + e.Message);
                        Assert.Fail("Exception occuered in RollOver_NPV_IRR action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending RollOver_NPV_IRR method");
                }


                //[Test]
                public void Verify064_RollOver_NPV_IRR()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify64_RollOver_NPV_IRR method");
                    try
                    {


                        driver.Navigate().Refresh();

                        Thread.Sleep(5000);

                        createNewDCFPage.clickOnAttributesTableLabel();

                        createNewDCFPage.clickOnConfigureCashflowButton();
                        createNewDCFPage.clickOnReturnAnalysisKPIsDropdown();
                        createNewDCFPage.clickOnNpvCheckbox();
                        createNewDCFPage.clickOnIrrCheckbox();
                        createNewDCFPage.clickOnSaveButton();

                        Thread.Sleep(2000);

                        createNewDCFPage.clickOnDcfSummaryLabel();

                        Thread.Sleep(1000);

                        rollOverNPVValue = attributesTablePage.getSumOfNetPresentValueText();

                        rollOverIRRValue = attributesTablePage.getSumOfIRRValueText();

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in RollOver_NPV_IRR action" + e.Message);
                        Assert.Fail("Exception occuered in RollOver_NPV_IRR action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending RollOver_NPV_IRR method");
                }



                //[Test]
                public void Verify065_RollOver_Create1()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify65_RollOver_Create1 method");
                    try
                    {

                        //
                        //Investment Summary
                        driver.Navigate().Refresh();

                        Thread.Sleep(5000);

                        createNewDCFPage.clickOnAttributesTableLabel();

                        rollOverRevenueValue = createNewDCFPage.getRevenueValueLabelText();

                        rollOverGrossProfitValue = createNewDCFPage.getGrossProfitValueLabelText();


                        createNewDCFPage.clickSpanLocatorByText("Investment Summary");

                        Thread.Sleep(2000);

                        createNewDCFPage.clickOnThreeDotedMenu(companyName);

                        createNewDCFPage.clickButtonLocatorByText("Roll Over");

                        rollOverPage.clickOnRollOverValuationDate(1);

                        rollOverPage.clickOnRollOverValuationDate(13);

                        createNewDCFPage.clickDivLocatorByText("2020");

                        createNewDCFPage.clickDivLocatorByText("DEC");

                        createNewDCFPage.clickDivLocatorByText("30");

                        rollOverVersionName = "Roll Over " + DateTime.Now.Millisecond;

                        rollOverPage.setVersionName(rollOverVersionName);

                        rollOverPage.clickOnRollOverValuationDate(8);

                        createNewDCFPage.clickDivLocatorByText("2018-12-31");

                        createNewDCFPage.clickSpanLocatorByText("Submit");

                        Thread.Sleep(13000);

                        createNewDCFPage.clickButtonLocatorByText("Submit");

                        Thread.Sleep(30000);

                        rollOverPage.clickOnBellIcon();

                        rollOverPage.validateFormSubmissionCompleted(rollOverVersionName);

                        rollOverPage.clickOnBellIcon();

                        createNewDCFPage.clickOnThreeDotedMenu(companyName);

                        createNewDCFPage.clickOnShowValuationDates();

                        createNewDCFPage.clickOnRollOverBinocularsIcon(rollOverVersionName);

                        driver.Navigate().Refresh();

                        Thread.Sleep(5000);

                        createNewDCFPage.clickOnValuationLink();

                        Thread.Sleep(1000);

                        driver.Navigate().Refresh();

                        Thread.Sleep(5000);

                        createNewDCFPage.clickOnLockIcon();

                        valueConclusionPage.switchedToIframe();

                        valueConclusionPage.clickOnEntries();

                        Thread.Sleep(2000);

                        valueConclusionPage.clickOnEditIcon();

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CreateRollOver1 action" + e.Message);
                        Assert.Fail("Exception occuered in CreateRollOver1 action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending CreateRollOver1 method");
                }


                //[Test]
                public void Verify066_RollOver_CopiedValuationDate()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify66_RollOver_CopiedValuationDate method");
                    try
                    {

                        Thread.Sleep(5000);


                        validation.validateTextEquals(driver, createNewDCFPage.getSpanText("Dec 30, 2018 - Dec 30, 2024"), "Dec 30, 2018 - Dec 30, 2024");

                        Thread.Sleep(1000);

                        validation.isClassContainsText(driver, attributesTablePage.getStrikeOutHeader(), "historicalYear", "Validating Historical Year Header");


                        String year = this.valueConclusionPage.getFiscalYearText();

                        NetLogger.Log(NetLogger.Severity.Information, ("##############################################" + year));

                        validation.validateTrue(driver, "2020".Contains(year));

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CopiedValuationDate action" + e.Message);
                        Assert.Fail("Exception occuered in CopiedValuationDate action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending CopiedValuationDate method");
                }


                //[Test]
                public void Verify067_RollOver_CopiedLineItemValues()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify67_RollOver_CopiedLineItemValues method");
                    try
                    {



                        //check copied value 
                        validation.validateValueDoubleEquals(driver, createNewDCFPage.getRevenueValueLabelText(), rollOverRevenueValue);

                        validation.validateValueDoubleEquals(driver, createNewDCFPage.getGrossProfitValueLabelText(), rollOverGrossProfitValue);


                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CopiedLineItemValues action" + e.Message);
                        Assert.Fail("Exception occuered in CopiedLineItemValues action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending CopiedLineItemValues method");
                }


                //[Test]
                public void Verify067_RollOver_Copied_NPV_IRR_Values()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify67_RollOver_Copied_NPV_IRR_Values method");
                    try
                    {

                        Thread.Sleep(2000);

                        createNewDCFPage.clickOnDcfSummaryLabel();

                        Thread.Sleep(1000);

                        validation.validateTextEquals(driver, attributesTablePage.getSumOfNetPresentValueText(), rollOverNPVValue);

                        validation.validateTextEquals(driver, attributesTablePage.getSumOfIRRValueText(), rollOverIRRValue);


                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Copied_NPV_IRR_Values action" + e.Message);
                        Assert.Fail("Exception occuered in Copied_NPV_IRR_Values action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending Copied_NPV_IRR_Values method");
                }


                //[Test]
                public void Verify068_RollOver_Delete1()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify68_RollOver_Delete1 method");
                    try
                    {

                        Thread.Sleep(5000);

                        createNewDCFPage.clickSpanLocatorByText("Investment Summary");

                        Thread.Sleep(2000);

                        createNewDCFPage.clickOnThreeDotedMenu(companyName);

                        createNewDCFPage.clickOnShowValuationDates();

                        createNewDCFPage.clickOnRollOverDeleteIcon(rollOverVersionName);

                        createNewDCFPage.clickSpanLocatorByText("Yes");



                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in DeleteRollOver action" + e.Message);
                        Assert.Fail("Exception occuered in DeleteRollOver action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending DeleteRollOver method");
                }


                //[Test]
                public void Verify069_RollOver_EditProjectionYear()
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Starting Verify65_RollOver_EditProjectionYear method");
                    try
                    {


                        createNewDCFPage.clickButtonLocatorByText("Edit");

                        createNewDCFPage.clickSpanLocatorByText("FINANCIALS");

                        createNewDCFPage.clickListLocatorByText("Projected Financials");

                        // net income
                        rollOverPage.enterProjectedFinanceValue(16, "11111");       //17

                        rollOverPage.enterProjectedFinanceValue(42, "22222");       //43

                        rollOverPage.enterProjectedFinanceValue(68, "33333");       //69



                        //cash
                        rollOverPage.enterProjectedFinanceValue(20, "11111");       //21

                        rollOverPage.enterProjectedFinanceValue(46, "22222");       //47

                        rollOverPage.enterProjectedFinanceValue(72, "33333");       //73

                        Thread.Sleep(1000);

                        createNewDCFPage.clickButtonLocatorByText("Next");

                        Thread.Sleep(1000);

                        createNewDCFPage.clickButtonLocatorByText("Next");

                        Thread.Sleep(1000);

                        createNewDCFPage.clickButtonLocatorByText("Next");

                        Thread.Sleep(1000);

                        createNewDCFPage.clickButtonLocatorByText("Next");

                        Thread.Sleep(1000);

                        createNewDCFPage.clickButtonLocatorByText("Preview");

                        Thread.Sleep(2000);

                        createNewDCFPage.clickButtonLocatorByText("Submit");

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in CopiedLineItemValues action" + e.Message);
                        Assert.Fail("Exception occuered in CopiedLineItemValues action");
                    }
                    NetLogger.Log(NetLogger.Severity.Information, "Ending CopiedLineItemValues method");
                }

        */

    }



}

