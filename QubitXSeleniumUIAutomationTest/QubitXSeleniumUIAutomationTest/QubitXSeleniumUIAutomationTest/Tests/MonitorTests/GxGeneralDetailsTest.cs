using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using AventStack.ExtentReports.Utils;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.RegularExpressions;
using AventStack.ExtentReports.Model;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    [TestFixture]
    public class GxGeneralDetailsTest : BaseClass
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
        GxContactManagementTabPage contactManagementTabPage;
        GxHomeTabPage homeTab;
        GxDataPage dataPage;
        string companyName;
        GxTemplatePage templatePage;
        string formattedDate;
        string businessUnit;
        string companyId, companyCode;
        GxFormulaManagementPage formulaManagementPage;
        List<string> customAttr = new List<string>();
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
                contactManagementTabPage= new GxContactManagementTabPage(driver); 
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }
        
        [Test]
        public void verify01_GeneralDetailsPage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGeneralDetailsPage");
            try { 
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);
            portfolioPage.clickOnAddCompany();
            companyName = portfolioPage.enterCompanyName();
            portfolioPage.clickOnAddButton();
                Thread.Sleep(5000);
              
             validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

            portfolioPage.clickOnCreatedCompany();

            validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

            validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

            validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);

             Thread.Sleep(5000);
            generalDetailsPage.clickOnAddData();
            Thread.Sleep(5000);

            validation.validateListEquals(driver, generalDetailsPage.getGeneralDetailsLabels(), getPropertyList(
                    "LOGO,LEGAL NAME,COMPANY CODE,SHORT DESCRIPTION,DESCRIPTION,WEBSITE,DOMAIN,FUND,SPV,INVESTMENT DATE,PRODUCT,INDUSTRY," +
                    "SECTOR,COMPANY TYPE,INVESTMENT STATUS,RESTRICTED LIST,INFORMATION RIGHTS,GEOGRAPHY,GEOGRAPHICAL EXPOSURE,HEAD COUNT," +
                    "OFFICE ADDRESS,FISCAL YEAR END,CURRENCY,ACQUISITIONS,COMPETITORS,UNITS,BUSINESS UNIT"));

            validation.validateListEquals(driver, generalDetailsPage.getCancelSaveLabels(), getPropertyList("Cancel,Save"));
               }
               catch (Exception e)
               {
                   Assert.Fail("Exception occuered in verifyGeneralDetailsPage action");
                   NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGeneralDetailsPage action" + e.Message);
               }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeneralDetailsPage");
        }
        
        [Test]
        public void verify02_SaveWithoutData()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveWithoutData");
            try
            {
                //validation.validateTrue(driver, generalDetailsPage.getCompanyCodeText());

                generalDetailsPage.clickOnSaveButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(6000);

                validation.validateTrue(driver, generalDetailsPage.checkCompanyCodeLabel());

                generalDetailsPage.clickOnEdit();
                Thread.Sleep(3000);

                validation.validateTrue(driver, generalDetailsPage.getCompanyCodeText());

                generalDetailsPage.clickOnSaveButton();

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(3000);

                validation.validateTrue(driver, generalDetailsPage.checkCompanyCodeLabel());

                generalDetailsPage.enterCompanyCodeInExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\General Details Template.xlsx", generalDetailsPage.getCompanyCode());

                NetLogger.Log(NetLogger.Severity.Information, "Company id**********************" + generalDetailsPage.getCompanyCode());

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveWithoutData action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveWithoutData action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveWithoutData");
        }

        [Test]
        public void verify03_SaveWithData()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySaveWithData");

            try
            {
                Thread.Sleep(5000);
                generalDetailsPage.clickOnEdit();
                //generalDetailsPage.uploadCompanyLogo(config.logoPath);
                Thread.Sleep(5000);
                generalDetailsPage.enterGeneralDetails("Test Automation legal", "www.testorg.com");
                generalDetailsPage.enterGDTextAreaDetails("Test Automation short desc", "Test Automation desc", "Test Automation Geography Desc");
                homeTab.clickOnButton(" Add New Address ");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Office Address"), "Add Office Address");

                generalDetailsPage.enterAddOfficeAddressDetails("Address Title", "Address");
                generalDetailsPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTrue(driver,ContainsAll( generalDetailsPage.getAddedAddressDetailsLabels(), getPropertyList("Address Title,Address")));

                generalDetailsPage.clickOnSaveButton();

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(8000);
                companyCode = generalDetailsPage.getCompanyCodeLabelText();
                Thread.Sleep(3000);
                validation.validateListEquals(driver, generalDetailsPage.getSavedGDDetails(), getPropertyList("Test Automation legal," + companyCode + ",Test Automation short desc,Test Automation desc,www.testorg.com,Current,Yes,No,PRIVATE,Test Automation Geography Desc"));

                validation.validateTrue(driver, ContainsAll(generalDetailsPage.getSavedAddressDetails(), getPropertyList("Address Title,Address")));

                //validation.validateTrue(driver, generalDetailsPage.isLogouploaded());


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySaveWithData action" + e.Message);
                Assert.Fail("Exception occuered in verifySaveWithData action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySaveWithData");
        }


        [Test]
        public void verify04_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verify50_DeleteCompanyForFormula");
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();
                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");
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
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(2000);

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyExcelDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verify50_DeleteCompanyForFormula action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verify50_DeleteCompanyForFormula");
        }

        [Test]
        public void verify05_AddProduct()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddProduct");
            try
            {
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();
                homeTab.ClickSpanButton("General details");
                Thread.Sleep(5000);
                generalDetailsPage.clickOnAddData();
                homeTab.clickOnButton(" Add Product ");

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Product"), "Add Product");

                generalDetailsPage.enterProductDetails("Test Automation Product", "Test Automation Company", "Test Automation Source");
                generalDetailsPage.enterProductDescription("Test Automation Description");
                generalDetailsPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTrue(driver,ContainsAll( generalDetailsPage.getAddedProductDetailsLabels(), getPropertyList("Test Automation Product,Test Automation Description,Test Automation Company,Test Automation Source")));

                generalDetailsPage.clickOnSaveButton();

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
              
                Thread.Sleep(8000);

                validation.validateListEquals(driver, generalDetailsPage.getSavedProductDetails(), getPropertyList("Test Automation Product,Test Automation Description,Test Automation Company,Test Automation Source"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddProduct action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddProduct action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddProduct");
        }

        [Test]
        public void verify06_AddAcquisition()
        {
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddAcquisition");
                driver.Navigate().Refresh();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("General details");
                Thread.Sleep(5000);
                generalDetailsPage.clickOnEdit();
                Thread.Sleep(5000);
                homeTab.clickOnButton(" Add Acquisitions ");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Acquisitions"), "Add Acquisitions");

                DateTime today = DateTime.Today;
                formattedDate = today.Day.ToString();
                NetLogger.Log(NetLogger.Severity.Information, "Formatee datee*********" + formattedDate);
                generalDetailsPage.setDate(formattedDate);
                homeTab.clickOnButton("Ok");

                formattedDate = today.ToString("MMM d, yyyy");
                NetLogger.Log(NetLogger.Severity.Information, "Formatee datee*********" + formattedDate);
                generalDetailsPage.enterAddAquisitionsDetails("10", "Test Acquirer", "5");
                Thread.Sleep(2000);
                dataPage.clickOnCalender();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" 2012 ");
                Thread.Sleep(2000);
                dataPage.clickOnMonthDropdown();
                Thread.Sleep(4000);
                dataPage.clickOnSelectedMonth();
                Thread.Sleep(4000);
                homeTab.ClickPerfectSpanButton("30");
                Thread.Sleep(2000);
                dataPage.clickOnCalenderOk();
                Thread.Sleep(2000);
                generalDetailsPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTrue(driver, ContainsAll(generalDetailsPage.getAddedAcquisitionsDetails(), getPropertyList("10,Test Acquirer,5")));

                validation.validateTrue(driver, generalDetailsPage.getAddedAcquisitionsDetails().Contains("Jul 30, 2012"));

                generalDetailsPage.clickOnSaveButton();

               // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(8000);
                formattedDate = today.ToString("MMM dd, yyyy");

                validation.validateTextEquals(driver, generalDetailsPage.getSavedAddAcquisitionDateDetails(), "Jul 30, 2012");

                validation.validateListEquals(driver, generalDetailsPage.getSavedAddAcquisitionsDetails(), getPropertyList("10,Test Acquirer,5"));

                }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddAcquisition action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddAcquisition action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddAcquisition");
        }

        [Test]
        public void verify07_AddCompetitors()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddAcquisition");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton("General details");
                generalDetailsPage.clickOnEdit();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Competitors");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Competitors"), "Add Competitors");

                generalDetailsPage.enterAddCompetitorsDetails("Test Automation Competitor", "Test Automation Competitor Description ", "Test Automation Competitor Company", "Test Automation Competitor Source");
                generalDetailsPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTrue(driver, ContainsAll(generalDetailsPage.getAddedCompetitorsDetails(), getPropertyList("Test Automation Competitor,Test Automation Competitor Description,Test Automation Competitor Company,Test Automation Competitor Source")));

                generalDetailsPage.clickOnSaveButton();

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(8000);

                validation.validateListEquals(driver, generalDetailsPage.getSavedCompetitorsDetails(), getPropertyList("Test Automation Competitor,Test Automation Competitor Description,Test Automation Competitor Company,Test Automation Competitor Source"));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddAcquisition action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddAcquisition action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddAcquisition");
        }

        [Test]
        public void verify08_AddBusinessUnit()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddBusinessUnit");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(2000);

                homeTab.ClickSpanButton("General details");
                generalDetailsPage.clickOnEdit();
                homeTab.clickOnButton("Add Business Unit");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Business Unit"), "Add Business Unit");

                businessUnit = generalDetailsPage.enterBusinessUnit();
                generalDetailsPage.clickOnAddButton();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, generalDetailsPage.getAddedBusinessUnitDetails(), businessUnit);

                generalDetailsPage.clickOnSaveButton();
                Thread.Sleep(4000);
                generalDetailsPage.scrollToButtom();
                Thread.Sleep(2000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                validation.validateTextEquals(driver, generalDetailsPage.getSavedBusinessUnitDetails(), businessUnit);

                generalDetailsPage.clickOnBusinessUnitName();

                validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), businessUnit);

                Thread.Sleep(3000);
                templatePage.clickEntitySwitcherButton();
                Thread.Sleep(3000);
                templatePage.enterSearchEntityName(companyName);
                homeTab.ClickSpanButton(companyName);

                validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddBusinessUnit action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddBusinessUnit action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddBusinessUnit");
        }

        // [Test]
        public void verify09_AddInstruments()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyAddInstruments");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(2000);

                homeTab.ClickSpanButton("General details");
                generalDetailsPage.clickOnEdit();
                homeTab.clickOnButton("Add Instrument");

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Instrument"), "Add Instrument");

                generalDetailsPage.enterInstrumentName("Test Automation Instrument");
                generalDetailsPage.clickOnSecurityDropdown();
                homeTab.ClickSpanButton("Equity");
                generalDetailsPage.clickOnAddButton();

                validation.validateListEquals(driver, generalDetailsPage.getAddedInstrumentDetails(), getPropertyList("Test Automation Instrument,EQUITY,No,No"));

                generalDetailsPage.clickOnSaveButton();

                validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAddInstruments action" + e.Message);
                Assert.Fail("Exception occuered in verifyAddInstruments action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAddInstruments");
        }

        [Test]
        public void verify10_DeleteCompanyWithGeneralDetails()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Company Name = " + companyName);

                driver.Navigate().Refresh();
                NetLogger.Log(NetLogger.Severity.Information, "Refreshing the page");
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

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompany action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteCompany action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }
        
        [Test]
        public void verify11_BetaBulkupload()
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
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();
                generalDetailsPage.enterCompanyCodeInExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\General Details Template.xlsx", generalDetailsPage.getCompanyCode());
                NetLogger.Log(NetLogger.Severity.Information, "Company id**********************" + generalDetailsPage.getCompanyCode());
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

                validation.validateTrue(driver, ContainsAll(generalDetailsPage.getGetAllTemplateItems(), getPropertyList("Attributes,Contacts,Extended General Details,Financials,General Details,Global Attributes,Profile,Qualitative Analysis,Security Data,Template,Transactions")));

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
        public void verify12_DownloadGDSupportingAndTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDownloadGDSupportingAndTemplate");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(2000);
                homeTab.clickOnButton(" Get All Templates ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnGetAllTemplateItems("General Details");
                homeTab.clickOnButton(" Supporting Documents");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnSupportingDocumentItems("General Details");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, templatePage.getFileDownloaded(), "File Downloaded Successfully");

                homeTab.ClickSpanButton("Ok");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDownloadGDSupportingAndTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDownloadGDSupportingAndTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDownloadGDSupportingAndTemplate");
        }

        [Test]
        public void verify13_GeneralDetailsBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGeneralDetailsBulkupload");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("General Details");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\General Details Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                validation.validateListEquals(driver, generalDetailsPage.getUploadedGDDetails(), getPropertyListPlus(companyId + "+Renewable energy refers to energy derived from natural processes+Automation+SPV test+2021-12-31+Entertainment+Airlines, Airlines, Transportation, Industrials+United Kingdom+USD+DECEMBER+https://www.example.com+Millions+250+PRIVATE+CURRENT+Renewable energy+Novotel+aug+No+Yes+"));

                homeTab.clickOnButton(" Upload ");

                Thread.Sleep(4000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("General details data updated to system successfully!"), "General details data updated to system successfully!");

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(2000);
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                validation.validateListEquals(driver, generalDetailsPage.getSavedDetails(), getPropertyListPlus("Novotel+aug+Renewable energy+Renewable energy refers to energy derived from natural processes+https://www.example.com+Dec 31, 2021+Current+USD+Millions+Automation+SPV Test+No+Yes+December+Airlines, Airlines, Transportation, Industrials+Entertainment+GBR-United Kingdom+PRIVATE"));

                validation.validateTextEquals(driver, homeTab.getSpanText("250"), "250");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGeneralDetailsBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyGeneralDetailsBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeneralDetailsBulkupload");
        }
        [Test]
        public void verify14_ExtendedGDBulkuploads()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyExtendedGDBulkuploads");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(2000);
                portfolioPage.clickOnCreatedCompany();

                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();
                generalDetailsPage.enterCompanyCodeInExtendedExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Extended General Details Template.xlsx", generalDetailsPage.getCompanyCode());
                NetLogger.Log(NetLogger.Severity.Information, "Company id**********************" + generalDetailsPage.getCompanyCode());
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(4000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                Thread.Sleep(3000);
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Extended General Details");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Extended General Details Template.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnDivButton(" Upload ");
                Thread.Sleep(4000);
                //validation.validateTextEquals(driver, homeTab.getSpanText("General details data updated to system successfully!"), "General details data updated to system successfully!");

                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateListEquals(driver, generalDetailsPage.getSavedCompetitorsDetails(), getPropertyList("Comp1,Comp1 is the best,Comp2,Comp2 is the best"));

                validation.validateTextEquals(driver, generalDetailsPage.getSavedAddAcquisitionDateDetails(), "Dec 31, 2021");

                validation.validateListEquals(driver, generalDetailsPage.getSavedAddAcquisitionsDetails(), getPropertyList("1234.0,CGFGVHJ,400.0"));

                validation.validateListEquals(driver, generalDetailsPage.getSavedProductDetails(), getPropertyList("Product Name Dell,Details Dell,Company Dell,Source Dell"));

                validation.validateListEquals(driver, generalDetailsPage.getSavedAddressDetails(), getPropertyList("Tamil Nadhu,Mysore"));


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyExtendedGDBulkuploads action" + e.Message);
                Assert.Fail("Exception occuered in verifyExtendedGDBulkuploads action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyExtendedGDBulkuploads");
        }
        [Test]
        public void verify15_DeleteCompanyInGD()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompanyInGD");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(2000);
                deleteCompany(templatePage, companyName);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompanyInGD action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteCompanyInGD action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }

        [Test]
        public void verify16_DownloadAttributesSupportingAndTemplate()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDownloadGDSupportingAndTemplate");
            try
            {
                Thread.Sleep(10000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                homeTab.clickOnButton(" Get All Templates ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnGetAllTemplateItems("Attributes");
                homeTab.clickOnButton(" Supporting Documents");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnSupportingDocumentItems("Attributes");
                Thread.Sleep(8000);

                validation.validateTextEquals(driver, templatePage.getFileDownloaded(), "File Downloaded Successfully");

                homeTab.ClickSpanButton("Ok");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDownloadGDSupportingAndTemplate action" + e.Message);
                Assert.Fail("Exception occuered in verifyDownloadGDSupportingAndTemplate action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDownloadGDSupportingAndTemplate");
        }
        
        [Test]
        public void verify17_GDCustomizeAttributeBulkupload()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGDCustomizeAttributeBulkupload");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                customAttr = generalDetailsPage.enterCustomAttributesInExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Custom GD Attributes.xlsx");
                generalDetailsPage.clickOnUploadsItems("Attributes");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Custom GD Attributes.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnButton(" Upload ");

               // validation.validateTextEquals(driver, homeTab.getSpanText("Attributes updated to system successfully"), "Attributes updated to system successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGDCustomizeAttributeBulkupload action" + e.Message);
                Assert.Fail("Exception occuered in verifyGDCustomizeAttributeBulkupload action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGDCustomizeAttributeBulkupload");
        }

        [Test]
        public void verify18_ProfileBulkuploads()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyProfileBulkuploads");
            try
            {
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();

                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);

                portfolioPage.clickOnCreatedCompany();
                homeTab.ClickSpanButton("General details");

                companyId = generalDetailsPage.getCompanyCode();
                NetLogger.Log(NetLogger.Severity.Information, "Attributes size**********************" + customAttr.Count());

                generalDetailsPage.enterCompanyCodeInProfileExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Profile Upload.xlsx", generalDetailsPage.getCompanyCode());
                NetLogger.Log(NetLogger.Severity.Information, "Company id**********************" + generalDetailsPage.getCompanyCode());
                homeTab.ClickSpanButton("Contacts");

                Thread.Sleep(10000);

                contactManagementTabPage.SwitchingFrames();
                contactManagementTabPage.clickOnAddContact();
                string contactName = contactManagementTabPage.enterContactName();
                string designation = "Software Engineer";
                contactManagementTabPage.enterDesignation(designation);
                Thread.Sleep(12000);
                homeTab.ClickSpanButton(designation);
                string department = "Engineering";
                contactManagementTabPage.enterDepartment(department);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(department);
                string email_one = contactManagementTabPage.enterEmail();
                Thread.Sleep(2000);
                homeTab.ClickButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Contact Saved Successfully"), "Contact Saved Successfully");
                Thread.Sleep(2000);
                driver.SwitchTo().ParentFrame();
                homeTab.ClickSpanButton("General details");
                homeTab.ClickSpanButton("Contacts");
                Thread.Sleep(5000);
                contactManagementTabPage.SwitchingFrames();
                contactManagementTabPage.clickOnAddContact();
                contactName = contactManagementTabPage.enterContactName();
                designation = "Software Engineer";
                contactManagementTabPage.enterDesignation(designation);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(designation);
                department = "Engineering";
                contactManagementTabPage.enterDepartment(department);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(department);
                string email_two = contactManagementTabPage.enterEmail();
                Thread.Sleep(2000);
                homeTab.ClickButton("Save");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Contact Saved Successfully"), "Contact Saved Successfully");
                Thread.Sleep(2000);
                driver.SwitchTo().ParentFrame();
                homeTab.ClickSpanButton("General details");
                homeTab.ClickSpanButton("Contacts");
                Thread.Sleep(5000);
                contactManagementTabPage.SwitchingFrames();
                contactManagementTabPage.clickOnAddContact();
                contactName = contactManagementTabPage.enterContactName();
                designation = "Software Engineer";
                contactManagementTabPage.enterDesignation(designation);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(designation);
                department = "Engineering";
                contactManagementTabPage.enterDepartment(department);
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(department);
                string email_three = contactManagementTabPage.enterEmail();
                Thread.Sleep(2000);
                homeTab.ClickButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Contact Saved Successfully"), "Contact Saved Successfully");
                Thread.Sleep(2000);
                driver.SwitchTo().ParentFrame();
                generalDetailsPage.addContactsinProfileExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Profile Upload.xlsx", email_one, email_two, email_three);

                Thread.Sleep(3000);
                homeTab.ClickSpanButton("General details");
                Thread.Sleep(3000);
 
                companyId = generalDetailsPage.getCompanyCode();
                generalDetailsPage.enterCompanyCodeInProfileExcel(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Profile Upload.xlsx", generalDetailsPage.getCompanyCode());
                NetLogger.Log(NetLogger.Severity.Information, "Company id**********************" + generalDetailsPage.getCompanyCode());
                portfolioPage.clickOnPortfolioTab();
                homeTab.clickOnButton("Gx Settings");
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Bulk Upload(Beta)");
                homeTab.clickOnButton(" Upload ");
                Thread.Sleep(2000);
                generalDetailsPage.clickOnUploadsItems("Profile");
                homeTab.uploadFile(BASE_DIR + "\\Tests\\MonitorTests\\Data\\Profile Upload.xlsx");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Success"), "Success");

                homeTab.clickOnDivButton(" Upload ");

                // validation.validateTextEquals(driver, homeTab.getSpanText("General details data updated to system successfully!"), "General details data updated to system successfully!");
                Thread.Sleep(4000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Profile");
                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                validation.validateTrue(driver, customAttr.All(generalDetailsPage.getProfileAttributesLabels().Contains));

                Thread.Sleep(5000);
                homeTab.ClickSpanButton("Contacts");
                Thread.Sleep(5000);
                contactManagementTabPage.SwitchingFrames();
                contactManagementTabPage.clickOnDeleteContact();
                Thread.Sleep(3000);
                 homeTab.ClickSpanButton("Yes");
                Thread.Sleep(5000);
               // contactManagementTabPage.SwitchingFrames();
                contactManagementTabPage.clickOnDeleteContact();
                Thread.Sleep(3000);
                 homeTab.ClickSpanButton("Yes");
                Thread.Sleep(5000);
                contactManagementTabPage.clickOnDeleteContact();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("Yes");
                Thread.Sleep(3000);
                driver.SwitchTo().ParentFrame();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyProfileBulkuploads action" + e.Message);
                Assert.Fail("Exception occuered in verifyProfileBulkuploads action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyExtendedGDBulkuploads");
        }

        [Test]
        public void verify19_UploadedAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedAttribute");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(3000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);
                for (int i = 0; i < customAttr.Count; i++)
                {
                    Thread.Sleep(5000);
                    portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                    Thread.Sleep(4000);

                    validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                    portfolioPage.enterSearchNameInFilter(customAttr[i]);
                    Thread.Sleep(5000);
                    portfolioPage.clickOnFilterButton();
                    Thread.Sleep(5000);

                    validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), customAttr[i]);

                    formulaManagementPage.clickOnDeleteButton();
                    homeTab.ClickSpanButton("Yes, Delete");
                    Thread.Sleep(5000);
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

      /*  public static IEnumerable<object[]> AttributesDataProvider()
        {
            // Path to your Excel file and sheet name
            string excelFilePath = BASE_DIR + "\\Tests\\Gx\\Data\\Custom GD Attributes.xlsx";
            string sheetName = "Sheet1";

            return ReadExcelFile(excelFilePath, sheetName);
        }

        [Test, TestCaseSource(nameof(AttributesDataProvider))]
        public void verify18_UploadedAttribute(string attributeName, string attributeTag, string filedType, string AttributeDisplay, string displayProperty, string periodicity, string aggregation)
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyUploadedAttribute");
            try
            {
                driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attributeName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                NetLogger.Log(NetLogger.Severity.Information, attributeName + "," + attributeTag + "," + filedType + ",Custom," + AttributeDisplay + "," + attributeName + "," + displayProperty + "," + periodicity + "," + aggregation + ",");
                validation.validateListEquals(driver, convertUppercase(generalDetailsPage.getAttributeDetailsInGD()), convertUppercase(getPropertyList(attributeName + "," + attributeTag + "," + filedType + ",Custom," + attributeName + "," + displayProperty + "," + periodicity + "," + aggregation + ",")));

                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyUploadedAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyUploadedAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyUploadedAttribute");
        }*/
        
        [Test]
        public void verify20_DeleteCompanyInProfile()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompanyInGD");
            try
            {
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(2000);
                deleteCompany(templatePage, companyName);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompanyInGD action" + e.Message);
                Assert.Fail("Exception occuered in verifyDeleteCompanyInGD action");

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }
    }
}
