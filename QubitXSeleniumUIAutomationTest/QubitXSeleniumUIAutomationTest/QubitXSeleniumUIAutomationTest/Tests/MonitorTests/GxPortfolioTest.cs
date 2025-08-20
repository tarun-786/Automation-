using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using OpenQA.Selenium.DevTools.V125.Page;


namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxPortfolioTest : BaseClass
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
        String companyName;
        GxTemplatePage templatePage;
        GxGeneralDetailsPage generalDetailsPage;
        CommonUtils commonMethod;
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
                templatePage = new GxTemplatePage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                //new HomePage(driver, _test).navToMyAccountsPage();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in Setup action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending initApplication");
        }

        [Test]
        public void verify01_PortfolioPage()
        {
            NetLogger.Log(NetLogger.Severity.Information, "************Starting verifyPortfolioPage");
            try
            {

                Thread.Sleep(5000);
                homeTab.clickOnHomeTab();
                Thread.Sleep(2000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);

                //validation.validateTextEquals(driver, homeTab.getRecentWorkText(), "Recent Work");


                validation.validateTextEquals(driver, homeTab.getDivText("Add Company"), "Add Company");

                validation.validateTextEquals(driver, homeTab.getSpanText("Companies"), "Companies");

                validation.validateTextEquals(driver, homeTab.getDivText("My Portfolio"), "My Portfolio");

                validation.validateTextEquals(driver, homeTab.getDivText("Analytics"), "Analytics");

                validation.validateTextEquals(driver, homeTab.getDivText("Data Requests"), "Data Requests");

                validation.validateTextEquals(driver, homeTab.getDivText("My Approvals"), "My Approvals");

                // validation.validateTextEquals(driver, homeTab.getDivText("Campaign Management 2.0"), "Campaign Management 2.0");

                //  validation.validateTextEquals(driver, homeTab.getDivText("Qualitative Analysis"), "Qualitative Analysis");

                //validation.validateTextEquals(driver, homeTab.getDivText("Gx Settings"), "Gx Settings");

                validation.validateTextEquals(driver, homeTab.getDivText("73 Monitor"), "73 Monitor");

                //validation.validateTextEquals(driver, homeTab.getDivText("How to use excel plugin?"), "How to use excel plugin?");

                validation.validateTrue(driver, homeTab.isGXSettingDisplayed());

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyPortfolioPage action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyPortfolioPage action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPortfolioPage");
        }

        [Test]
        public void verify02_CreateCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateCompany");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                Thread.Sleep(5000);
                portfolioPage.clickOnAddButton();

                //validation.validateTextEquals(driver, portfolioPage.getCompanyCreatedSuccessToast(), "Company Created Successfully");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, portfolioPage.getCreatedCompanyText(), companyName);
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCreateCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCreateCompany");
        }
        public void verifyFillGeneralDetails()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyFillGeneralDetails");
            try
            {
                homeTab.clickOnHomeTab();
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                portfolioPage.clickOnAddCompany();
                companyName = portfolioPage.enterCompanyName();
                portfolioPage.clickOnAddButton();
                Thread.Sleep(5000);

                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

                validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);
                driver.Navigate().Refresh();
                generalDetailsPage.clickOnAddData();


                generalDetailsPage.enterClientSector("EduT");
                Thread.Sleep(5000);
                String selectedSectorOption = " EduTech ";
                generalDetailsPage.clickOnSpanText(selectedSectorOption);

                Thread.Sleep(2000);


                generalDetailsPage.enterGeography("United");
                Thread.Sleep(5000);
                String selectedGeograpghyOption = " United Arab Emirates ";
                generalDetailsPage.clickOnSpanText(selectedGeograpghyOption);


                homeTab.ClickButton("Save");
                NetLogger.Log(NetLogger.Severity.Information, "************Starting verifyFillGeneralDetails");

                validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                portfolioPage.clickOnPortfolioTab();

                portfolioPage.clickOnFilterOption("GEOGRAPHY");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                validation.validateTrue(driver, portfolioPage.checkGeographyFilterList("United Arab Emirates"));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCreateCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyFillGeneralDetails");
        }

        [Test]
        public void Verify03_CompanyView()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting VerifyCompanyView");
            try
            {
                Thread.Sleep(15000);
                homeTab.clickOnHomeTab();
                Thread.Sleep(10000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                NetLogger.Log(NetLogger.Severity.Information, "***************Starting VerifyCompanyView");

                validation.validateTrue(driver, portfolioPage.isViewIconDisplayed());

                portfolioPage.clickOnViewIcon();

                validation.validateTrue(driver, ContainsAll(portfolioPage.getViewElements(), getPropertyList("Company Name,Investment Date,Geography,Sector,Created By,Created On")));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in VerifyCompanyView action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in VerifyCompanyView action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending VerifyCompanyView");
        }

        [Test]
        public void verify04_TableHeadersWithViewMenu()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTableHeadersWithViewMenu");
            try
            {
                Thread.Sleep(15000);
                homeTab.clickOnHomeTab();
                Thread.Sleep(10000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);

                validation.validateTrue(driver, portfolioPage.isViewIconDisplayed());

                portfolioPage.clickOnViewIcon();

                validation.validateTextEquals(driver, homeTab.getDivText("Edit View"), "Edit View");
                /*
                validation.validateTrue(driver, ContainsAll(convertUppercase(portfolioPage.getViewCheckedOptions()), convertUppercase(portfolioPage.getTableHeaders())));

                portfolioPage.clickOnUncheckedOption();

                validation.validateTrue(driver, ContainsAll(convertUppercase(portfolioPage.getViewCheckedOptions()), convertUppercase(portfolioPage.getTableHeaders())));

                portfolioPage.clickOncheckedOption();

                validation.validateTrue(driver, ContainsAll(convertUppercase(portfolioPage.getViewCheckedOptions()), convertUppercase(portfolioPage.getTableHeaders())));*/
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyTableHeadersWithViewMenu action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTableHeadersWithViewMenu action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTableHeadersWithViewMenu");
        }

        [Test]
        public void verify05_CompaniesFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCompaniesFilter");
            try
            {
               driver.Navigate().Refresh();
                Thread.Sleep(5000);
                
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                int selectAllCount = portfolioPage.getFilterCheckedOptions();
                portfolioPage.clickOnSelectAllOption();
                Thread.Sleep(2000);

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(),0);

                Thread.Sleep(3000);
                String selectedOption = portfolioPage.clickOnSelectedFilterOption();

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, portfolioPage.checkCompanyNames(selectedOption));

                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                homeTab.clickOnDivButton("Clear");
                portfolioPage.clickOnCurrentFilterOption("COMPANY NAME");
                Thread.Sleep(5000);

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount);

                portfolioPage.clickOnFilterButton();
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCompaniesFilter action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCompaniesFilter action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCompaniesFilter");
        }

        [Test]
        public void verify06_CompaniesFilterSearch()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCompaniesFilterSearch");
            try
            {
                driver.Navigate().Refresh();
                 Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("Automation");
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, portfolioPage.checkCompanyNames("Automation"));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyCompaniesFilterSearch action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCompaniesFilterSearch action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyCompaniesFilterSearch");
        }

        [Test]
        public void verify07_InvestmentDateFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyInvestmentDateFilter");
            try
            {
                homeTab.clickOnHomeTab();
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(4000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnFilterOption("INVESTMENT DATE");
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.SelectStartDate();
                portfolioPage.clickOnFilterButton();
                portfolioPage.SelectEndDate();
                Thread.Sleep(2000);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                validation.validateTrue(driver, portfolioPage.checkInvestmentDateFilter());
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyInvestmentDateFilter action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyInvestmentDateFilter action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyInvestmentDateFilter");
        }

        [Test]
        public void verify08_GeographyFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGeographyFilter");
            try
            {
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

                validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);
                driver.Navigate().Refresh();
                generalDetailsPage.clickOnAddData();
                Thread.Sleep(3000);
                generalDetailsPage.enterGeography("United");
                Thread.Sleep(4000);
                String selectedGeograpghyOption = "United Arab Emirates";
                generalDetailsPage.clickOnSpanText(selectedGeograpghyOption);


                homeTab.clickOnButton("Save");
                Thread.Sleep(4000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                portfolioPage.clickOnPortfolioTab();

                portfolioPage.clickOnFilterOption("GEOGRAPHY");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                validation.validateTrue(driver, portfolioPage.checkGeographyFilterList("United Arab Emirates"));

                portfolioPage.clickOnSelectAllOption();

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);
                Thread.Sleep(5000);
                String selectedOption = portfolioPage.clickOnSelectedFilterOption();
                Thread.Sleep(5000);
                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, portfolioPage.checkGeographyList(selectedOption));


            }
            catch (Exception e)
            {


                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGeographyFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyGeographyFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeographyFilter");
        }

        [Test]
        public void verify09_GeograpghyFilterSearch()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGeograpghyFilterSearch");
            try
            {
                homeTab.clickOnHomeTab();
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnProductName();
                homeTab.enterFundNameInSearchBar("Automation");
                homeTab.ClickOnSelectedFund("Automation");
                
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("GEOGRAPHY");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter("United Arab Emirates");
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, portfolioPage.checkGeographyList("United Arab Emirates"));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyGeograpghyFilterSearch action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGeograpghyFilterSearch action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeograpghyFilterSearch");
        }

        [Test]
        public void verify10_SectorFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySectorFilter");
            try
            {
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                 portfolioPage.clickOnPortfolioTab();
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                portfolioPage.clickOnCreatedCompany();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

                validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                generalDetailsPage.clickOnEdit();
                Thread.Sleep(2000);
                generalDetailsPage.enterClientSector("EduTech");
                Thread.Sleep(2000);
                String selectedSectorOption = " EduTech ";
                homeTab.clickOnButton(selectedSectorOption);

                homeTab.clickOnButton("Save");
                Thread.Sleep(5000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                Thread.Sleep(5000);
                portfolioPage.enterSearchNameInFilter(companyName);
                Thread.Sleep(5000);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);
                validation.validateTrue(driver, portfolioPage.checkSectorFilterList("EduTech"));
              
                

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifySectorFilter action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySectorFilter action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySectorFilter");
        }

        [Test]
        public void verify11_SectorFilterSearch()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySectorFilterSearch");
            try
            {
                Thread.Sleep(3000);
                driver.Navigate().Refresh();
                Thread.Sleep(4000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(5000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                Thread.Sleep(5000);
                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(7000);

                validation.validateTrue(driver, portfolioPage.checkSectorList("EduTech"));

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifySectorFilterSearch action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySectorFilterSearch action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeograpghyFilterSearch");
        }

        [Test]
        public void verify12_DeleteCompany()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteCompany");
            try
            {

                portfolioPage.clickOnPortfolioTab();
                Thread.Sleep(4000);
                driver.Navigate().Refresh();
                Thread.Sleep(3000);
                portfolioPage.clickOnFilterOption("COMPANY NAME");
                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(companyName);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(5000);
                driver.Navigate().Refresh();
                portfolioPage.clickOnCreatedCompany();

                validation.validateTextEquals(driver, homeTab.getSpanText("Overview"), "Overview");

                deleteCompany(templatePage, companyName);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDisableTemplate action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDisableTemplate action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }

    }
}