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
using NUnit.Framework;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QubitXSeleniumUIAutomationTest.Tests.Gx
{
    internal class GxAttributeManagementTest : BaseClass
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
        GxFormulaManagementPage formulaManagementPage;
        GxGeneralDetailsPage generalDetailsPage;
        string templateName;
        string attibute_one, attibute_updated, attribute_Tag, firstAttribute;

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
                // loginPage.loginWithCredentials("sampath@mailinator.com", "Sam@1411");
                loginPage.loginWithCredentials(config.UserName1, config.Password1);
                Thread.Sleep(5000);
                portfolioPage = new GxPortfolioPage(driver);
                homeTab = new GxHomeTabPage(driver);
                profilePage = new GxProfilePage(driver);
                templatePage = new GxTemplatePage(driver);
                generalDetailsPage = new GxGeneralDetailsPage(driver);
                formulaManagementPage = new GxFormulaManagementPage(driver);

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
                Thread.Sleep(10000);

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
        public void verify02_CreateAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateAttribute");

            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                formulaManagementPage.clickOnCustom();

                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                validation.validateTextEquals(driver, homeTab.getLabelText("Attribute Name "), "ATTRIBUTE NAME *");

                //validation.validateTextEquals(driver, homeTab.getLabelText("Attribute Display"), "ATTRIBUTE DISPLAY");

                validation.validateTextEquals(driver, homeTab.getLabelText("Attribute Tag"), "ATTRIBUTE TAG");

                validation.validateTextEquals(driver, homeTab.getLabelText("Field Type"), "FIELD TYPE");

                validation.validateTextEquals(driver, homeTab.getLabelText("Description"), "DESCRIPTION");

                validation.validateTextEquals(driver, homeTab.getLabelText("Periodicity"), "PERIODICITY");

                validation.validateTextEquals(driver, homeTab.getLabelText("Aggregation"), "AGGREGATION");

                validation.validateTextEquals(driver, homeTab.getLabelText("Display Property"), "DISPLAY PROPERTY");

                validation.validateTextEquals(driver, homeTab.getDivText("Save"), "Save");

                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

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
                Thread.Sleep(5000);
                homeTab.clickOnButton("Back");
                Thread.Sleep(4000);
                // homeTab.ClickSpanButton("Yes, Discard");         
                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateAttribute");
        }

        [Test]
        public void verify03_EditAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyEditAttribute");
            try
            {
                driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(10000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), attibute_one);

                formulaManagementPage.clickOnEditButton();
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, homeTab.getParaText("Edit Custom Attribute"), "Edit Custom Attribute");

                attibute_updated = attibute_one + "Updated";
                formulaManagementPage.enterDescription(attibute_updated);
                homeTab.clickOnButton("Save");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(2000);
                driver.Navigate().Refresh();
                Thread.Sleep(4000);
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_updated);
                Thread.Sleep(7000);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(4000);

                validation.validateTextEquals(driver, homeTab.getDivText(attibute_updated), attibute_updated);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyEditAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyEditAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyEditAttribute");
        }

        [Test]
        public void verify04_SearchAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySearchAttribute");
            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySearchAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifySearchAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySearchAttribute");
        }

        [Test]
        public void verify05_SelectRemoveAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifySelectRemoveAttribute");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));

                formulaManagementPage.clickOnSelectedAttribute(attibute_one);
                Thread.Sleep(2000);
                formulaManagementPage.clickOnRemoveFromSelectedAttribute();

                NetLogger.Log(NetLogger.Severity.Information, "Clicked on Remove");
                Thread.Sleep(4000);

                validation.validateFalse(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));

                //Select
                formulaManagementPage.enterSearchConsolidatedAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkSearchedConsolidatedAttribute(attibute_one));

                homeTab.ClickSpanButton(attibute_one);

                Thread.Sleep(3000);
                //formulaManagementPage.clickOnSelectButton();

                NetLogger.Log(NetLogger.Severity.Information, "Clicked on Select");

                Thread.Sleep(5000);

                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));

                homeTab.clickOnButton("Save");
                Thread.Sleep(3000);
                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifySelectRemoveAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifySelectRemoveAttribute action");
            }

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifySelectRemoveAttribute");
        }

        [Test]
        public void verify06_CreateDuplicateAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateDuplicateAttribute");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                profilePage.enterDuplicateAttributeName(attibute_one);

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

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

                //validation.validateTextEquals(driver, homeTab.getSpanText("An Attribute already there with the same name"), "An Attribute already there with the same name");
                
                driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), attibute_one);

                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyCreateDuplicateAttribute action" + e.Message);
                Assert.Fail("Exception occuered in verifyCreateDuplicateAttribute action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyCreateDuplicateAttribute");
        }

        [Test]
        public void verify07_FieldTypeText()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTextTypeField");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);
                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Income Statement ");
                formulaManagementPage.clickOnFieldTypeDropdown();
                Thread.Sleep(3000);
                homeTab.ClickSpanButton("TEXT");
                formulaManagementPage.enterDescription(attibute_one);
                Thread.Sleep(2000);

                validation.validateTextEquals(driver, homeTab.getLabelText("Description"), "DESCRIPTION");

                validation.validateFalse(driver, formulaManagementPage.checkAddAttributeDropdowns(" Periodicity "));

                validation.validateFalse(driver, formulaManagementPage.checkAddAttributeDropdowns(" Aggregation "));

                validation.validateFalse(driver, formulaManagementPage.checkAddAttributeDropdowns(" Display Property "));

                homeTab.clickOnButton("Save");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(5000);
                homeTab.clickOnButton("Back");
                Thread.Sleep(4000);
                // homeTab.ClickSpanButton("Yes, Discard");
                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTextTypeField action" + e.Message);
                Assert.Fail("Exception occuered in verifyTextTypeField action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTextTypeField");
        }

        //[Test]
        public void verify08_DebtSecurityAttributeTag()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDebtSecurityTag");
            try
            {
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(10000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(15000);

                validation.validateTextEquals(driver, homeTab.getButtonText("Add Custom Attribute"), "Add Custom Attribute");

                validation.validateTextEquals(driver, homeTab.getSpanText("Consolidated List"), "Consolidated List");

                validation.validateTextEquals(driver, homeTab.getSpanText("Selected Attributes"), "Selected Attributes");

                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getSpanText("Add Custom Attribute"), "Add Custom Attribute");

                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

                homeTab.ClickSpanButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Debt Security ");

                validation.validateTextEquals(driver, homeTab.getDivText("Category"), "Category");

                formulaManagementPage.enterDescription(attibute_one);
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregateDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                formulaManagementPage.enterCategory(attibute_one + "Category");
                profilePage.clickOnSaveButton();

                validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");

                Thread.Sleep(4000);

                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(4000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDebtSecurityTag action" + e.Message);
                Assert.Fail("Exception occuered in verifyDebtSecurityTag action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDebtSecurityTag");
        }

        [Test]
        public void verify09_DeleteAttribute()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyDeleteAttribute");
            try
            {
                driver.Navigate().Refresh();
                homeTab.ClickSpanButton("Attribute Management");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE NAME");
                Thread.Sleep(2000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                portfolioPage.enterSearchNameInFilter(attibute_one);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, generalDetailsPage.getAttributeDetails(), attibute_one);

                formulaManagementPage.clickOnDeleteButton();
                homeTab.ClickSpanButton("Yes, Delete");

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
        public void verify10_GeneralDetailsAttributeTag()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyGeneralDetailsAttributeTag");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Add Attribute"), "Add Attribute");

                Thread.Sleep(5000);
                homeTab.clickOnButton("Add Attribute");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getPerfectDivText("Custom"), "Custom");

                validation.validateTextEquals(driver, homeTab.getParaText("All Attributes"), "All Attributes");

                validation.validateTextEquals(driver, homeTab.getParaText("Selected Attributes"), "Selected Attributes");

                Thread.Sleep(5000);
                formulaManagementPage.clickOnCustom();
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getParaText("Add Custom Attribute"), "Add Custom Attribute");

                attibute_one = profilePage.enterAttributeName();

                NetLogger.Log(NetLogger.Severity.Information, attibute_one);

                homeTab.clickOnButton("Select Attribute Tag");
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" General Details ");
                formulaManagementPage.enterDescription(attibute_one);
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicDropdown();
                Thread.Sleep(2000);
                formulaManagementPage.clickOnPeriodicOption();
                formulaManagementPage.clickOnAggregateDropdown();
                Thread.Sleep(2000);
                homeTab.ClickSpanButton(" Yes ");
                formulaManagementPage.clickOnDiplayCategoryDropdown();
                

                validation.validateListEquals(driver, formulaManagementPage.getDisplayCategoryList(), getPropertyList("Percentage,Count,Absolute Number,Currency,Multiple"));

                formulaManagementPage.clickOnDisplayCategoryOption("Currency");
                homeTab.clickOnButton("Save");

                // validation.validateTextEquals(driver, homeTab.getSpanText("Saved Successfully"), "Saved Successfully");
                Thread.Sleep(5000);
                homeTab.clickOnButton("Back");
                Thread.Sleep(4000);
                // homeTab.ClickSpanButton("Yes, Discard");
                // Thread.Sleep(5000);

                formulaManagementPage.enterSearchAttribute(attibute_one);
                Thread.Sleep(5000);

                validation.validateTrue(driver, formulaManagementPage.checkCustomAttributeAdded(attibute_one));
                driver.Navigate().Refresh();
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

                //validation.validateTextEquals(driver, homeTab.getSpanText("Deleted Successfully"), "Deleted Successfully");


            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyGeneralDetailsAttributeTag action" + e.Message);
                Assert.Fail("Exception occuered in verifyGeneralDetailsAttributeTag action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyGeneralDetailsAttributeTag");
        }

        [Test]
        public void verify11_ReArrange()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyReArrange");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(8000);

                homeTab.clickOnButton("Rearrange ");

                validation.validateTextEquals(driver, formulaManagementPage.getLabelText("Attribute Tags"), "Attribute Tags");

                attribute_Tag = "Income Statement";
                formulaManagementPage.clickOnSelectedAttributeTag(attribute_Tag);
                Thread.Sleep(10000);

                validation.validateTextEquals(driver, formulaManagementPage.getLabelText("Re-arrange Attributes for " + attribute_Tag), "Re-arrange Attributes for " + attribute_Tag);

                validation.validateTextEquals(driver, homeTab.getSpanText("Attribute List"), "Attribute List");

                validation.validateTextEquals(driver, homeTab.getDivText("Back"), "Back");

                validation.validateTextEquals(driver, homeTab.getDivText("Save"), "Save");

                firstAttribute = formulaManagementPage.getSelectedFirstArrtibute();

                formulaManagementPage.setRearrangeElements();
                Thread.Sleep(5000);

                validation.validateTextNotEquals(driver, formulaManagementPage.getSelectedFirstArrtibute(), firstAttribute);

                homeTab.clickOnButton("Save");

               // validation.validateTextEquals(driver, homeTab.getSpanText("Attribute sequence saved successfully"), "Attribute sequence saved successfully");
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyReArrange action" + e.Message);
                Assert.Fail("Exception occuered in verifyReArrange action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyReArrange");
        }
        
        [Test]
        public void verify12_AttributeTagFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTagFilter");

            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);

                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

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

                validation.validateTrue(driver, formulaManagementPage.checkAttributeTagsListNames(selectedOption));

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");
                Thread.Sleep(5000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                homeTab.clickOnDivButton("Clear");
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");
                Thread.Sleep(5000);
                NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount);

                portfolioPage.clickOnFilterButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTagFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTagFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTagFilter");
        }

        [Test]
        public void verify13_AttributeTagSearchFilter()
        {

            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTagSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TAG");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                string selectedOption = "Income Statement";
                portfolioPage.enterSearchNameInFilter(selectedOption);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkAttributeTagsListNames(selectedOption));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTagSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTagSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTagSearchFilter");
        }

        [Test]
        public void verify14_AttributeTypeFilter()
        {

            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTypeFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TYPE");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                int selectAllCount = portfolioPage.getFilterCheckedOptions();
                NetLogger.Log(NetLogger.Severity.Information, "**************TotalCount" + selectAllCount);
                portfolioPage.clickOnSelectAllOption();

                //  validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

                string selectedOption = portfolioPage.clickOnSelectedFilterOption();

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkAttributeTypesListNames(selectedOption));

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TYPE");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                selectedOption = portfolioPage.clickOnSelectedFilterOption();
                homeTab.clickOnDivButton("Clear");
                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TYPE");
                Thread.Sleep(5000);
                
                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount);

                portfolioPage.clickOnFilterButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTypeFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTypeFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTypeFilter");
        }

        [Test]
        public void verify15_AttributeTypeSearchFilter()
        {

            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTagSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("ATTRIBUTE TYPE");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                string selectedOption = "NUMERICAL";
                portfolioPage.enterSearchNameInFilter(selectedOption);
                Thread.Sleep(3000);
                portfolioPage.clickOnFilterButton();
                Thread.Sleep(3000);
                validation.validateTrue(driver, formulaManagementPage.checkAttributeTypesListNames(selectedOption));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTagSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTagSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTagSearchFilter");
        }

        [Test]
        public void verify16_TypeFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyAttributeTypeFilter");

            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("TYPE");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                int selectAllCount = portfolioPage.getFilterCheckedOptions();
                NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
                portfolioPage.clickOnSelectAllOption();

                // validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

                string selectedOption = portfolioPage.clickOnSelectedFilterOption();


                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkTypeListNames(selectedOption));

                portfolioPage.clickOnCurrentFilterOption("TYPE");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                selectedOption = portfolioPage.clickOnSelectedFilterOption();
                homeTab.clickOnDivButton("Clear");
                portfolioPage.clickOnCurrentFilterOption("TYPE");
                Thread.Sleep(5000);
                
                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount);

                portfolioPage.clickOnFilterButton();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyAttributeTypeFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyAttributeTypeFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyAttributeTypeFilter");

        }

        [Test]
        public void verify17_TypeSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyTypeSearchFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("TYPE");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                string selectedOption = "Custom";
                portfolioPage.enterSearchNameInFilter(selectedOption);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkTypeListNames(selectedOption));
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTypeSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyTypeSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTypeSearchFilter");
        }

        [Test]
        public void verify18_DescriptionFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyDescriptionFilter");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                int selectAllCount = portfolioPage.getFilterCheckedOptions();
                NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
                portfolioPage.clickOnSelectAllOption();

                // validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

                string selectedOption = portfolioPage.clickOnSelectedFilterOption();

                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkDescriptionListNames(selectedOption));

                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");
                Thread.Sleep(3000);

                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

                homeTab.clickOnDivButton("Clear");
                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");
                Thread.Sleep(5000);
                
                validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount-1);

                portfolioPage.clickOnFilterButton();

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDescriptionFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyTypeSearchFilter action");
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDescriptionFilter");

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDescriptionFilter");

        }

        [Test]
        public void verify19_DescriptionSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyDescriptionSearchFilter");

            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                portfolioPage.clickOnCurrentFilterOption("DESCRIPTION");

                Thread.Sleep(3000);
                validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");
                Thread.Sleep(2000);
                string selectedOption = "TestAttribute";
                portfolioPage.enterSearchNameInFilter(selectedOption);
                portfolioPage.clickOnFilterButton();

                validation.validateTrue(driver, formulaManagementPage.checkDescriptionListNames(selectedOption));

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDescriptionSearchFilter action" + e.Message);
                Assert.Fail("Exception occuered in verifyDescriptionSearchFilter action");
            }

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDescriptionSearchFilter");
        }

        [Test]
        public void verify20_DisplayPropertyFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyDisplayPropertyFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("DISPLAY PROPERTY");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            //  validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkDisplayPropertyListNames(selectedOption));

            portfolioPage.clickOnCurrentFilterOption("DISPLAY PROPERTY");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            homeTab.clickOnDivButton("Clear");
            portfolioPage.clickOnCurrentFilterOption("DISPLAY PROPERTY");
            Thread.Sleep(5000);
           
            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount-1);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisplayPropertyFilter");

        }

        [Test]
        public void verify21_DisplayPropertySearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyDisplayPropertySearchFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("DISPLAY PROPERTY");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            string selectedOption = "Currency";
            portfolioPage.enterSearchNameInFilter(selectedOption);
            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkDisplayPropertyListNames(selectedOption));

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDisplayPropertySearchFilter");
        }

        [Test]
        public void verify22_PeriodicityFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyPeriodicityFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("PERIODICITY");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            //  validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption().ToUpper();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkPeriodicityListNames(selectedOption));

            portfolioPage.clickOnCurrentFilterOption("PERIODICITY");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            homeTab.clickOnDivButton("Clear");
            portfolioPage.clickOnCurrentFilterOption("PERIODICITY");
            Thread.Sleep(5000);
            
            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPeriodicityFilter");
        }

        [Test]
        public void verify23_PeriodicitySearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyPeriodicitySearchFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("PERIODICITY");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            string selectedOption = "PERIOD";
            portfolioPage.enterSearchNameInFilter(selectedOption);
            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkPeriodicityListNames(selectedOption));

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPeriodicitySearchFilter");
        }

        [Test]
        public void verify24_AggregationFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyPeriodicityFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("AGGREGATION");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            int selectAllCount = portfolioPage.getFilterCheckedOptions();
            NetLogger.Log(NetLogger.Severity.Information, "**************" + selectAllCount);
            portfolioPage.clickOnSelectAllOption();

            //  validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 0);

            string selectedOption = portfolioPage.clickOnSelectedFilterOption();

            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), 1);

            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkAggregationListNames(selectedOption));

            portfolioPage.clickOnCurrentFilterOption("AGGREGATION");
            Thread.Sleep(3000);

            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            homeTab.clickOnDivButton("Clear");
            portfolioPage.clickOnCurrentFilterOption("AGGREGATION");
            Thread.Sleep(5000);
           
            validation.validateValueEquals(driver, portfolioPage.getFilterCheckedOptions(), selectAllCount-1);

            portfolioPage.clickOnFilterButton();

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPeriodicityFilter");

        }

        [Test]
        public void verify25_AggregationSearchFilter()
        {
            NetLogger.Log(NetLogger.Severity.Information, "starting verifyPeriodicitySearchFilter");

            driver.Navigate().Refresh();
            Thread.Sleep(5000);
            homeTab.clickOnButton("Gx Settings");
            Thread.Sleep(5000);

            portfolioPage.clickOnCurrentFilterOption("AGGREGATION");

            Thread.Sleep(3000);
            validation.validateTextEquals(driver, homeTab.getDivText("Filter"), "Filter");

            string selectedOption = "Yes";
            portfolioPage.enterSearchNameInFilter(selectedOption);
            portfolioPage.clickOnFilterButton();

            validation.validateTrue(driver, formulaManagementPage.checkAggregationListNames(selectedOption));

            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyPeriodicitySearchFilter");
        }

        [Test]
        public void verify26_TableHeadersWithViewMenu()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting verifyTableHeadersWithViewMenu");
            try
            {
                driver.Navigate().Refresh();
                Thread.Sleep(5000);
                homeTab.clickOnButton("Gx Settings");
                Thread.Sleep(5000);

                validation.validateTrue(driver, portfolioPage.isViewIconDisplayed());

                portfolioPage.clickOnViewIcon();

                // validation.validateListEquals(driver, portfolioPage.getViewCheckedOptions(), portfolioPage.getTableHeaders());

                string attribute_text = profilePage.getEditViewAttributeText();
                NetLogger.Log(NetLogger.Severity.Information, attribute_text);

                portfolioPage.clickOncheckedOption();
                Thread.Sleep(5000);
                portfolioPage.clickOnViewIcon();
                Thread.Sleep(2000);

                validation.validateFalse(driver, profilePage.checkTableHeader(attribute_text));

                portfolioPage.clickOnViewIcon();
                portfolioPage.clickOnUncheckedOption();
                Thread.Sleep(5000);
                portfolioPage.clickOnViewIcon();

                validation.validateTrue(driver, profilePage.checkTableHeader(attribute_text));
            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyTableHeadersWithViewMenu action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyTableHeadersWithViewMenu action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyTableHeadersWithViewMenu");
        }
    }
}

