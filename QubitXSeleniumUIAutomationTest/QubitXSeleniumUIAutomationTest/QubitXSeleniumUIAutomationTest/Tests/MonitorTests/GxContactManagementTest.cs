using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports.Configuration;
using QubitXSeleniumUIAutomationTest.Data;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using QubitXSeleniumUIAutomationTest.PageObjects;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxContactManagementTest : BaseClass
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
        String companyName, designation, department, email, phone, linkedInURL;
        GxGeneralDetailsPage generalDetailsPage;
        GxFormulaManagementPage formulaManagementPage;
        GxContactManagementTabPage contactManagementTabPage;
        String contactName;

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
                formulaManagementPage = new GxFormulaManagementPage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                contactManagementTabPage = new GxContactManagementTabPage(driver);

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

                validation.validateListEquals(driver, formulaManagementPage.getAdminSettingsTabList(), getPropertyList("Attribute Management,Template Management,Version Management,Formula Management,Validation,Bulk Upload,Bulk Upload(Beta),Contact Management,Email Centre,Transactions,File Manager,Data Collection,IDP,Configurations"));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAdminSettingsTab action" + e.Message);
                Assert.Fail("Exception occuered in verifyAdminSettingsTab action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAdminSettingsTab");
        }

        [Test]
        public void verify02_ContactList()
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

            validation.validateTextEquals(driver, homeTab.getSpanText("General details"), "General details");

            // validation.validateTextEquals(driver, generalDetailsPage.getCompanyName(), companyName);

            homeTab.ClickSpanButton("Contacts");

            contactManagementTabPage.SwitchingFrames();

            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            validation.validateListEquals(driver, contactManagementTabPage.checkContactTableHeaders(), getPropertyList("Name,Designation,Department,Email,Phone,Url,Email/Status Recipients"));

            validation.validateListEquals(driver, contactManagementTabPage.getContactsListEditDelete(), getPropertyList("Edit,Delete"));

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify03_AddContact()
        {
            Thread.Sleep(5000);

            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnAddContact();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactLabel("Add Contact"), "Add Contact");

            validation.validateTextEquals(driver, contactManagementTabPage.getFillDetailstLabel(" Fill in the details to add a new contact "), "Fill in the details to add a new contact");

            validation.validateTextEquals(driver, homeTab.getLabelText("Profile Photo"), "Profile Photo\r\n(optional)");

            validation.validateListEquals(driver, contactManagementTabPage.getAddContactLabels(), getPropertyList("Name,Designation,Department,Email,Phone no..\r\n(optional),LinkedIn Url\r\n(optional)"));

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify04_AddContactWithValidDetails()
        {
            Thread.Sleep(5000);

            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnAddContact();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactLabel("Add Contact"), "Add Contact");

            contactName = contactManagementTabPage.enterContactName();

            designation = "Software Engineer";
            contactManagementTabPage.enterDesignation(designation);

            Thread.Sleep(3000);

            homeTab.ClickSpanButton(designation);

            department = "Engineering";

            contactManagementTabPage.enterDepartment(department);

            Thread.Sleep(3000);

            homeTab.ClickSpanButton(department);

            Thread.Sleep(5000);

            email = contactManagementTabPage.enterEmail();

            Thread.Sleep(5000);


            homeTab.ClickSpanButton("E-mail Recipients");
            Thread.Sleep(4000);

            /* homeTab.ClickSpanButton("Status Recipients");
             Thread.Sleep(5000);*/

            phone = contactManagementTabPage.enterPhone();
            linkedInURL = "www." + contactName + "linked.in";
            contactManagementTabPage.enterLinkedInURL(linkedInURL);
            homeTab.ClickButton("Save");

            validation.validateTextEquals(driver, homeTab.getSpanText("Contact Saved Successfully"), "Contact Saved Successfully");

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify05_NameFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            NetLogger.Log(NetLogger.Severity.Information, "**************");


            contactManagementTabPage.clickOnNameFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedContactName(), selectedOption);

            contactManagementTabPage.clickOnNameFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify06_SearchNameFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnNameFilter();

            //contactName = "ContactUser71156";
            contactManagementTabPage.enterSearchNameInFilter(contactName);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedContactName(), contactName);

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify07_DesignationFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnDesignationFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            // validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedDesignationName(), selectedOption);

            contactManagementTabPage.clickOnDesignationFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify08_SearchDesignationFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnDesignationFilter();

            // designation = "Software Engineer";
            contactManagementTabPage.enterSearchNameInFilter(designation);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedDesignationName(), designation);

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify09_DepartmentFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnDepartmentFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedDepartmentName(), selectedOption);

            contactManagementTabPage.clickOnDepartmentFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify10_SearchDepartmentFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnDepartmentFilter();

            //department = "Engineering";
            contactManagementTabPage.enterSearchNameInFilter(department);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedDepartmentName(), department);

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify11_EmailFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnEmailFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedEmailName(), selectedOption);

            contactManagementTabPage.clickOnEmailFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();

        }

        [Test]
        public void verify12_SearchEmailFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnEmailFilter();

            //email = "ContactUser57685@gmail.com";
            contactManagementTabPage.enterSearchNameInFilter(email);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedEmailName(), email);

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify13_PhoneFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnPhoneFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedPhoneNoName(), selectedOption);

            contactManagementTabPage.clickOnPhoneFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();

        }

        [Test]
        public void verify14_SearchPhoneFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnPhoneFilter();

            //phone = "929132931";
            contactManagementTabPage.enterSearchNameInFilter(phone);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedPhoneNoName(), phone);

            driver.SwitchTo().ParentFrame();
        }

        [Test]
        public void verify15_LinkedInURLFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");


            contactManagementTabPage.clickOnLinkedInURLFilter();

            int selectAllCount = contactManagementTabPage.getFilterCheckedOptions();

            contactManagementTabPage.clickOnSelectAllOption();

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 0);

            String selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();


            // validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), 1);

            homeTab.ClickButton("OK");

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedLinkedInURLName(), selectedOption);

            contactManagementTabPage.clickOnLinkedInURLFilter();
            Thread.Sleep(3000);

            selectedOption = contactManagementTabPage.clickOnSelectedFilterOption();
            contactManagementTabPage.clickOnSelectAllOption();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

            //validation.validateValueEquals(driver, contactManagementTabPage.getFilterCheckedOptions(), selectAllCount - 1);

            homeTab.ClickButton("OK");

            driver.SwitchTo().ParentFrame();

        }

        [Test]
        public void verify16_SearchLinkedInURLFilter()
        {
            Thread.Sleep(5000);
            homeTab.clickOnHomeTab();
            portfolioPage.clickOnProductName();
            homeTab.enterFundNameInSearchBar("Automation");
            homeTab.ClickOnSelectedFund("Automation");
            
            Thread.Sleep(5000);

            portfolioPage.clickOnCreatedCompany();

            homeTab.ClickSpanButton("Contacts");

            Thread.Sleep(10000);

            contactManagementTabPage.SwitchingFrames();

            validation.validateTextEquals(driver, contactManagementTabPage.getAddContactText(), "Add Contact");

            contactManagementTabPage.clickOnLinkedInURLFilter();

            //linkedInURL="www.ContactUser71156linked.in";
            contactManagementTabPage.enterSearchNameInFilter(linkedInURL);
            homeTab.ClickButton("OK");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, contactManagementTabPage.getSearchedLinkedInURLName(), linkedInURL);

            driver.SwitchTo().ParentFrame();
        }

    }
}