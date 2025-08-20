using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http2.HPack;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using NUnit.Framework;
using System.Runtime.CompilerServices;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.CodeDom.Compiler;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxFormulaManagementPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();
        BaseClass baseClass = new BaseClass();

        public GxFormulaManagementPage(IWebDriver driver)
        {
            this.driver = driver;
        }



        private By lstTableHeaders = By.XPath("//th//div/div/div");
        private String lblCommonH5Text = "//h5//strong[contains(text(),'${text}')]";
        private By lstAttributesdropdown = By.XPath("//p[text()=' Add Custom Attribute ']//following::div[contains(@id,'text-container')]");
        private By txtFormulafor = By.XPath("//input[contains(@class,'text-input__input')]");
        private By txtFormula = By.XPath("//textarea[contains(@class,'mat-autocomplete-')]");
        //private By drpApplicableCompanies = By.XPath("//div[@class='checkbox-dropdown__container']");
        private By txtApplicableCompany = By.XPath("(//input[@id='list-search'])[2]");
        private By lblCreatedFormulaFor = By.XPath("(//td//div//div)[2]");
        private By lblCreatedFormula = By.XPath("(//td//div//div)[4]");
        private By lblCreatedFormulaCompany = By.XPath("(//td//div//div)[8]");
        private By lblPeriod = By.XPath("//span[contains(text(),'Period')]/..");
        private By txtDescription = By.XPath("//input[contains(@class,'add-name-tag-attribute-input tag-search-input ng')]");
        private By lstAttributeButtons = By.XPath("//div[@class='large secondary' or @class='large tertiary']");
        private By txtFormulaDescription = By.XPath("//label[contains(@class,'evaluate')]");
        private By lstAddCustomAttributeLabels = By.XPath("//div[@class='col-4 align-self-center attribute-name-col']//span");
        private By lblSelectedAttributes = By.XPath("//div[@class='col']//span");
        private By txtSearchConsolidatedAttribute = By.XPath("(//div[@class='search ng-untouched ng-pristine ng-valid']//input)[1]");
        private By lstAddAttributeDropdownsLabels = By.XPath("//div[@class='col-4 attribute-name-col']");
        private By drpFieldType = By.XPath("(//p[text()=' Add Custom Attribute ']//following::div[contains(@id,'text-container')])[2]");
        private By txtCategory = By.XPath("(//div[@class='col-7 padding-zero']//input)[3]");
        private By drpDisplayProperty = By.XPath("(//p[text()=' Add Custom Attribute ']//following::div[contains(@id,'text-container')])[5]");
        private By lstDisplayProperty = By.XPath("//label[contains(text(),'Display Property')]//following::div[@class='template-item ng-star-inserted']/span[1]");
        private By lstAdminSettingsTabsLabels = By.XPath("//span[@class='p-tabview-title ng-star-inserted']");
        private By btnSave = By.XPath("//div[@class='page-content-form-action']//button");
        private By btnSelect = By.XPath("//span[@class='right-icon-text']");
        private String lblCommonh5Text = "//h5[contains(text(),'${text}')]";
        private By lstAttributeTags = By.XPath("//div[@class='draggable-attribute-box ng-star-inserted']//div//span");
        private String lblCommonSpanText = "//span[contains(text(),'${text}')]";
        private String lblCommonDivText = "//div[contains(text(),'${text}')]";
        private By lstAttributes = By.XPath("//div[@class='cdk-drag draggable-attribute-box ng-star-inserted']//span[2]");
        private By lstFilterAttributeTags = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' ATTRIBUTE TAG ')]/preceding::th)+1]/div//div/div");
        private By lstFilterAttributeTypes = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' ATTRIBUTE TYPE ')]/preceding::th)+1]/div//div/div");
        private By lstFilterType = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' TYPE ')]/preceding::th)+1]/div//div/div");
        private By lstFilterDescription = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' DESCRIPTION ')]/preceding::th)+1]/div//div/div");
        private By lstFilterDisplayProperty = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' DISPLAY PROPERTY ')]/preceding::th)+1]/div//div/div");
        private By lstFilterPeriodicity = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' PERIODICITY ')]/preceding::th)+1]/div//div/div");
        private By lstFilterAggregation = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),' AGGREGATION ')]/preceding::th)+1]/div//div/div");
        private By lblDataimportStatus = By.XPath("(//ul[@class='tags tags--blue']//li)[2]");
        private By lblDrilldownFormula = By.XPath("//span[contains(text(),'Drill Down')]//following::p[3]");
        private By imgEditCellHistory = By.XPath("//span[@class='viewTooltip']//img[@class='mat-tooltip-trigger edit-cell-history']");
        private By imgDownloadCellHistory = By.XPath("//span[@class='viewTooltip']//img[@class='mat-tooltip-trigger download-cell-history']");
        private By imgViewCellHistory = By.XPath("//span[@class='viewTooltip'][3]//img[@class='mat-tooltip-trigger view-cell-history']");
        private By lstFormulaValues = By.XPath("//div[@class='d-flex detail-linkand-value ng-star-inserted']//p");
        private By txtNumOfAttributes = By.XPath("//div[contains(@class,'d-flex justify-content-between align-items-center')]//p[contains(@class,'gross-profit attribute-lenth-wrap')]");
        private By lstConsolidatedList = By.XPath("//div[@class='selected-attribute-div']/span");
        private By lstSelectedAttributes = By.XPath("//div[@class='col']//span");
        private By btnClose = By.XPath("//i[@class='fas fa-times close-icon']");
        //private By lblSelectedAttributes = By.XPath("//div[@class='col']//span");
        private By txtSearchAttribute = By.XPath("(//div[contains(@class,'search ng')]//input)[2]");


        //new xpaths

        private By btnAddAttribute = By.XPath("//div[text()=' Add Attribute ']");
        private By btnCustom = By.XPath("//div[@class='medium secondary']");
        private By txtAttributeName = By.XPath("//input[contains(@class,'text-input__input')]");
        private By txtAttributeDescription = By.XPath("//textarea[contains(@class,'textarea__input')]");
        private By drpPeriodicity = By.XPath("(//div[@id='text-container']//div[@class='ng-star-inserted'])[4]");
        private By drpAggregation = By.XPath("(//div[@id='text-container']//div[@class='ng-star-inserted'])[5]");
        private By txtTableHeader = By.XPath("(//div[@class='sortArea ng-star-inserted']//div)[1]");
        private By btnAttributSave = By.XPath("//div[@class='medium primary']");
        //private By lstTableHeaders = By.XPath("//div[@id='table-container']//div[contains(@class,'sortArea ng-star-inserted')]/div");
        private By drpApplicableCompanies = By.XPath("//label[text()=' APPLICABLE COMPANIES ']//..//div[@class='checkbox-dropdown__container']");
        private By txtDescriptionofFormula = By.XPath("//label[text()=' Description ']//following-sibling::textarea");
        private String lblFormulaValue = "//span[text()='${text}']/../../following::td/div/span";

        private By lblCompanies = By.XPath("//label[text()=' Companies ']");
        private By drpCompanies = By.XPath("//label[text()=' Companies ']//following-sibling::div");
        private By txtCompaniesSearch = By.XPath("//input[@id='list-search']");
        private By lblCompanyName = By.XPath("(//td//div//div)[7]");
        private By chkMarkAsDefault = By.XPath("((//label[text()=' Mark as Default']//..//label)[2]//span)[1]");
        private By imgInfoIcon = By.XPath("//label[text()=' Mark as Default']//following-sibling::img");
        private By txtinfoIcon = By.XPath("//div[@id='cdk-overlay-1']//div");
        private By markAsDefaultDialogueBox = By.XPath("//div[@role='dialog']");
        private By btnOverride = By.XPath("//div[text()='Override']");
        private By lblDefaultFormulaCompanyName = By.XPath("(//tr//td//div//div)[9]");
        private String chkNewlyAddedCompany = "//label[text()='${text}']//..//div//span//div";
        private By lblFormulaOneCompanyName = By.XPath("(//tr[3]//td//div//div)[8]");
        private By lblFormulaTwoCompanyName = By.XPath("(//tr[2]//td//div//div)[8]");
        private By lstFormulas = By.XPath("//tr[@class='hover-effect ng-star-inserted']");
        private By lstTemplateButtons = By.XPath("//div[@class='large secondary' or @class='large tertiary']");
        By lstCheckbox = By.XPath("//div[@class='p-checkbox p-component p-checkbox-checked']");
        String lstFilterElements = "//tr[@class='hover-effect ng-star-inserted']//td['${row}']//div[1]//div[@class='ng-star-inserted']";
        String requiredcell = "(//input[contains(@id,'mat-input')])['${text}']";

        public void clickOnAddAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddAttribute);
            commonMethod.clickElement(driver, btnAddAttribute, "Click on Custom button");
        }

        public String getAddAttributeText()
        {
            return commonMethod.getElementText(driver, btnAddAttribute, "get text");
        }

        public String getTableHeader()
        {
            commonMethod.explicitWaitByVisibility(driver, txtTableHeader);
            return commonMethod.getElementText(driver, txtTableHeader, "Click on Custom button");
        }

        public void clickOnCustom()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCustom);
            commonMethod.clickElement(driver, btnCustom, "Click on Custom button");
        }

        public String enterAttributeName()
        {
            commonMethod.explicitWaitByVisibility(driver, txtAttributeName);

            Random rm = new Random();
            String name = "TestAttribute" + rm.Next(1, 100000);
            commonMethod.enterKeys(driver, txtAttributeName, name, "Entered Attribute name");
            return name;
        }

        public void enterDescription(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtAttributeDescription);
            commonMethod.enterKeys(driver, txtAttributeDescription, text, "Entered txtDescription name");
        }

        public void clickOnPeriodicityDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpPeriodicity);
            commonMethod.clickElement(driver, drpPeriodicity, "Click on clickOnPeriodicDropdown button");
        }

        public void clickOnAggregationDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpAggregation);
            commonMethod.clickElement(driver, drpAggregation, "Click on clickOnAggregationDropdown button");
        }

        public void clickOnAttributeSave()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAttributSave);
            commonMethod.clickElement(driver, btnAttributSave, "Click onSave button");
        }





        public void clickOnPeriodicDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributesdropdown);
            commonMethod.clickElementsByIndex(driver, lstAttributesdropdown, 2, "Click on clickOnPeriodicDropdown button");
        }
        public void clickOnFormulaDescription()
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormulaDescription);
            commonMethod.clickElement(driver, txtFormulaDescription, "Click on txtFormulaDescription button");

        }

        public void enterFormulaDescription(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormulaDescription);
            commonMethod.enterKeys(driver, txtFormulaDescription, text, "Enter FormulaDescription");

        }
        public void clickOnPeriodicOption()
        {

            commonMethod.explicitWaitByVisibility(driver, lblPeriod);
            commonMethod.clickElements(driver, lblPeriod, "Click on lblPeriod button");
        }
        public void clickOnAggregateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributesdropdown);
            commonMethod.clickElementsByIndex(driver, lstAttributesdropdown, 3, "Click on Aggregate Dropdown button");
        }

        public void clickOnDiplayCategoryDropdown()
        {

            commonMethod.explicitWaitByVisibility(driver, lstAttributesdropdown);
            commonMethod.clickElement(driver, drpDisplayProperty, "Click on Display Category Dropdown button");
        }
        public void clickOnEnterFormulaText()
        {

            commonMethod.explicitWaitByVisibility(driver, txtFormulafor);
            commonMethod.clickElement(driver, txtFormulafor, "Click on Display Category Dropdown button");
        }
        public void clickOnDisplayCategoryOption(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, lstDisplayProperty);
            commonMethod.clickElementsByMatchingText(driver, lstDisplayProperty, text, "Click on Display Category Dropdown button");
        }
        public void enterFormulaFor(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormulafor);
            commonMethod.clickElements(driver, txtFormulafor, "Click on txtFormulafor button");
            Thread.Sleep(2000);
            commonMethod.enterKeys(driver, txtFormulafor, text, "Entered enterFormulaFor name");
            Thread.Sleep(4000);

        }
        public void enterFormula(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormula);
            commonMethod.clickElements(driver, txtFormula, "Click on txtFormula button");
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterFormulaBased(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormula);
            driver.FindElement(txtFormula).SendKeys(Keys.ArrowLeft);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterFormulaBasedValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFormula);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtFormula, text, "Entered enterFormula name");

        }
        public void enterDescriptionForFormula(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDescriptionofFormula);
            commonMethod.clickElement(driver, txtDescriptionofFormula, "Description");
            commonMethod.enterKeys(driver, txtDescriptionofFormula, text, "Entered txtDescription name");
        }
        public void clickOnEditButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeButtons);
            commonMethod.clickElementsByIndex(driver, lstAttributeButtons, 1, "Click on Edit button");
        }
        public void clickOnDeleteButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeButtons);
            commonMethod.clickElementsByIndex(driver, lstAttributeButtons, 2, "Click on Delete button");
        }
        public List<String> getAddCustomAttributeLabels()
        {

            commonMethod.explicitWaitByVisibility(driver, lstAddCustomAttributeLabels);
            return commonMethod.getListElements(driver, lstAddCustomAttributeLabels, "Get Add Custom Attribute Labels list elements");
        }

        public Boolean checkCustomAttributeAdded(String strCustomAttribute)
        {
            try
            {
                commonMethod.explicitWaitByVisibility(driver, lstSelectedAttributes);
                return commonMethod.checkElementsByMatchingText(driver, lstSelectedAttributes, strCustomAttribute, "Check Add Custom Attribute is added to list");
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public void enterSearchAttribute(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchAttribute);
            commonMethod.enterKeys(driver, txtSearchAttribute, Keys.Clear + text, "Entered Search Attribute Text");
            Thread.Sleep(4000);
        }
        public void enterSearchConsolidatedAttribute(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearchConsolidatedAttribute);
            commonMethod.enterKeys(driver, txtSearchConsolidatedAttribute, text, "Entered Search Attribute Text");
            Thread.Sleep(4000);
        }
        public void clickOnSelectedAttribute(String strSearchAttribute)
        {
            commonMethod.explicitWaitByVisibility(driver, lstSelectedAttributes);
            commonMethod.clickElementsByMatchingText(driver, lstSelectedAttributes, strSearchAttribute, "Click on Selected Attribute");
        }

        public void clickOnSearchedConsolidatedAttribute(String strSearchAttribute)
        {
            commonMethod.explicitWaitByVisibility(driver, lstConsolidatedList);
            commonMethod.clickElementsByMatchingText(driver, lstConsolidatedList, strSearchAttribute, "Click on Selected Consolidated Attribute");
        }

        public Boolean checkSearchedConsolidatedAttribute(String strCustomAttribute)
        {
            commonMethod.explicitWaitByVisibility(driver, lstConsolidatedList);
            return commonMethod.checkElementsByMatchingText(driver, lstConsolidatedList, strCustomAttribute, "Check Searched Attribute in Consolidated list");
        }



        public Boolean checkAddAttributeDropdowns(String text)
        {
            By drp_element = By.XPath(lblCommonDivText.Replace("${text}", text));
            return commonMethod.checkElementPresent(driver, drp_element, "Get AttributeDropdowns text");
        }


        public void clickOnFieldTypeDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFieldType);
            commonMethod.clickElement(driver, drpFieldType, "Click on FieldType Dropdown");
        }

        public void enterCategory(String strCategory)
        {
            commonMethod.explicitWaitByVisibility(driver, txtCategory);
            commonMethod.enterKeys(driver, txtCategory, strCategory, "Enter Category Text");

        }

        public List<String> getDisplayCategoryList()
        {

            commonMethod.explicitWaitByVisibility(driver, lstDisplayProperty);
            return commonMethod.getListElements(driver, lstDisplayProperty, "Get Display Propertylist elements");
        }

        public List<String> getAdminSettingsTabList()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAdminSettingsTabsLabels);
            return commonMethod.getListElements(driver, lstAdminSettingsTabsLabels, "Get Admin Setting Tabs Labels");
        }

        public void clickOnSaveButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Click on Save");
        }

        public void clickOnSelectButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSelect);
            commonMethod.clickElement(driver, btnSelect, "Click on Select");
        }


        public void clickOnSelectedAttributeTag(String strAttributeText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributeTags);
            commonMethod.clickElementsByMatchingText(driver, lstAttributeTags, strAttributeText, "Select Attribute Tag from List");
        }
        public String getLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonh5Text.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonh5Text.Replace("${text}", text)), "Get " + text + " Text");
        }

        public void setRearrangeElements()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributes);
            //commonMethod.elementDragAndDrop(driver, lstSelectedAttribute);
            IList<IWebElement> ele = driver.FindElements(lstAttributes);
            IList<IWebElement> search = driver.FindElements(lstAttributes);
            Actions actions = new Actions(driver);
            actions.ClickAndHold(ele[1]);
            actions.MoveToElement(search[0]);
            actions.Release(ele[0]);
            actions.Build().Perform();
            NetLogger.Log(NetLogger.Severity.Information, "arranged");

        }

        public String getSelectedFirstArrtibute()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAttributes);
            IList<IWebElement> ele = driver.FindElements(lstAttributes);
            return ele[0].Text;
        }

        public Boolean checkAttributeTagsListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterAttributeTags);
            List<String> attribute_tags = commonMethod.getListElements(driver, lstFilterAttributeTags, "Get AttributeTags searched text");
            for (int i = 0; i < attribute_tags.Count; i++)
            {
                if (!attribute_tags[i].Contains(searchText))
                    return false;
            }
            return true;
        }

        public Boolean checkAttributeTypesListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterAttributeTypes);
            List<String> attribute_types = commonMethod.getListElements(driver, lstFilterAttributeTypes, "Get AttributeTypes searched text");
            for (int i = 0; i < attribute_types.Count; i++)
            {
                if (!attribute_types[i].Contains(searchText))
                    return false;
            }
            return true;
        }


        public Boolean checkTypeListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterType);
            List<String> description_text = commonMethod.getListElements(driver, lstFilterType, "Get Type searched text");
            for (int i = 0; i < description_text.Count; i++)
            {
                if (!description_text[i].Contains(searchText))
                    return false;
            }
            return true;
        }

        public Boolean checkDescriptionListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterDescription);
            List<String> type = commonMethod.getListElements(driver, lstFilterDescription, "Get Description searched Text text");
            if (searchText.Equals("Blank"))
            {

                foreach (String ele in type)
                {
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < type.Count; i++)
                {
                    if (!type[i].Contains(searchText))
                        return false;
                }
            }
            return true;
        }


        public Boolean checkDisplayPropertyListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterDisplayProperty);
            List<String> displayProperty_text = commonMethod.getListElements(driver, lstFilterDisplayProperty, "Get Display Property searched text");

            if (searchText.Equals("Blank"))
            {

                foreach (String ele in displayProperty_text)
                {
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < displayProperty_text.Count; i++)
                {
                    if (!displayProperty_text[i].Contains(searchText))
                        return false;
                }
            }
            return true;

        }
        public List<String> convertUppercase(List<String> words)
        {
            return words.Select(word => word.ToUpper()).ToList();
        }
        public Boolean checkPeriodicityListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterPeriodicity);
            List<String> periodicity_text = convertUppercase(commonMethod.getListElements(driver, lstFilterPeriodicity, "Get Periodicity searched text"));

            if (searchText.Equals("Blank"))
            {

                foreach (String ele in periodicity_text)
                {
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < periodicity_text.Count; i++)
                {
                    if (!periodicity_text[i].Contains(searchText))
                        return false;

                }
            }
            return true;
        }

        public Boolean checkAggregationListNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterAggregation);
            List<String> aggregation_text = commonMethod.getListElements(driver, lstFilterAggregation, "Get Periodicity searched text");
            if (searchText.Equals("Blank"))
            {

                foreach (String ele in aggregation_text)
                {
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < aggregation_text.Count; i++)
                {
                    if (!aggregation_text[i].Contains(searchText))
                        return false;

                }
            }
            return true;
        }

        public List<String> getTableHeadersList()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTableHeaders);
            return commonMethod.getListElementsText(driver, lstTableHeaders, "Get Table Headers Text");
        }

        public String getAddFormulaLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)), "click on " + text + " Text");
        }


        public Boolean checkAddFormulaLabelText(String text)
        {

            try
            {
                return commonMethod.checkElementPresent(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)), "check Add Formula Text");
            }
            catch (NoSuchElementException)
            {
                // Element is not found
                return false;
            }
        }

        public Boolean checkAddFormulaLabelText2(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)));
            return commonMethod.checkElementDisplayed(driver, By.XPath(lblCommonH5Text.Replace("${text}", text)), "check Add Formula Text");
        }



        public void clickOnApplicableCompaniesDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpApplicableCompanies);
            commonMethod.clickElement(driver, drpApplicableCompanies, "click on applicable companies dropdown");
        }

        public void enterApplicableCompanyName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtApplicableCompany);
            commonMethod.clickElement(driver, txtApplicableCompany, "click on input");
            commonMethod.enterKeys(driver, txtApplicableCompany, Keys.Clear + text, "Enter applicable company Name");

        }

        public String getCreatedFormulaForLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedFormulaFor);
            return commonMethod.getElementText(driver, lblCreatedFormulaFor, "Get created Formula Text");
        }

        public String getCreatedFormulaCompanyLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedFormulaCompany);
            return commonMethod.getElementText(driver, lblCreatedFormulaCompany, "Get created Formula Company Text");
        }

        public void clickOnRequiredField(int index)
        {
            By requiredcel = By.XPath(requiredcell.Replace("${text}",index.ToString()));
            commonMethod.clickElement(driver, requiredcel, "Clickedthe te xt in require field");
        }

        public void enterRequiredField(int index, String text)
        {
            By requiredcel = By.XPath(requiredcell.Replace("${text}", index.ToString()));
            commonMethod.clickElement(driver, requiredcel, "Clicked the text in require field");
            commonMethod.enterKeys(driver, requiredcel, text, "enter the text in require field");
        }

        public String getDataImportStatusText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDataimportStatus);
            return commonMethod.getElementText(driver, lblDataimportStatus, "Get Data Import Text");
        }



        public String getFormulaText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDrilldownFormula);
            return commonMethod.getElementText(driver, lblDrilldownFormula, "Get Formula");
        }

        public String getCreatedFormulaText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedFormula);
            return commonMethod.getElementText(driver, lblCreatedFormula, "Get Formula");
        }

        public String getSumOfFormulaValues()
        {
            double sumOf_values = 0;
            string formattedNumber = null;

            commonMethod.explicitWaitByVisibility(driver, lstFormulaValues);
            List<String> list = commonMethod.getListElements(driver, lstFormulaValues, "Get Formula Values");
            foreach (String ele in list)
            {
                double value = double.Parse(ele, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
                sumOf_values = sumOf_values + value;
                formattedNumber = sumOf_values.ToString("#,##0.0");
            }
            NetLogger.Log(NetLogger.Severity.Information, formattedNumber);
            return formattedNumber;

        }

        public Boolean checkEditCellHistoryIcon()
        {
            List<String> list1 = commonMethod.getListElements(driver, lstFormulaValues, "Get attributes Values");
            List<String> list2 = commonMethod.getListElements(driver, imgEditCellHistory, "Get icons Values");
            IList<IWebElement> icons = driver.FindElements(imgEditCellHistory);
            int attribute_count = list1.Count;
            int icon_count = list2.Count;

            if (attribute_count == icon_count)
            {
                return true;
            }
            return false;
        }

        public Boolean checkDownloadCellHistoryIcon()
        {
            List<String> list1 = commonMethod.getListElements(driver, lstFormulaValues, "Get attributes Values");
            List<String> list2 = commonMethod.getListElements(driver, imgDownloadCellHistory, "Get icons Values");
            IList<IWebElement> icons = driver.FindElements(imgDownloadCellHistory);
            int attribute_count = list1.Count;
            int icon_count = list2.Count;

            if (attribute_count == icon_count)
            {
                return true;
            }
            return false;
        }

        public Boolean checkViewCellHistoryIcon()
        {
            List<String> list1 = commonMethod.getListElements(driver, lstFormulaValues, "Get attributes Values");
            List<String> list2 = commonMethod.getListElements(driver, imgViewCellHistory, "Get icons Values");
            IList<IWebElement> icons = driver.FindElements(imgViewCellHistory);
            int attribute_count = list1.Count;
            int icon_count = list2.Count;

            if (attribute_count == icon_count)
            {
                return true;
            }
            return false;
        }
        public void clickOnRemoveFromSelectedAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectedAttributes);
            commonMethod.mouseHover(driver, lblSelectedAttributes);
            commonMethod.explicitWaitByVisibility(driver, btnClose);
            commonMethod.clickElement(driver, btnClose, "Click on btnClose");
            // commonMethod.clickElementsByMatchingText(driver, lstSelectedAttributes, strSearchAttribute, "Click on Selected Attribute");
        }
        public void enterDescription2(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtAttributeDescription);
            commonMethod.enterKeys(driver, txtAttributeDescription, text, "Entered txtDescription name");
        }
        public String getFormulaValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblFormulaValue.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblFormulaValue.Replace("${text}", text)), "click on formula value cell");
        }

        public void clickOnFormulaValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblFormulaValue.Replace("${text}", text)));
            commonMethod.rightClickElement(driver, By.XPath(lblFormulaValue.Replace("${text}", text)), "click on formula value cell");
        }


        /////////////////

        public void deleteAllFormulas()
        {

            /*string str = "1 - 10 of 20";           
            char che = str[str.Length - 2];
            char ch = str[str.Length - 1];      
            string concatenated = che.ToString() + ch.ToString();*/


            List<String> formulasList = commonMethod.getListElements(driver, lstFormulas, "List of Formulas");
            try
            {
                if (commonMethod.checkElementDisplayed(driver, lblCompanies, "check formulas present"))
                {
                    try
                    {
                        int Count = formulasList.Count;
                        String str = Count.ToString();
                        NetLogger.Log(NetLogger.Severity.Information, str + "for loop");
                        NetLogger.Log(NetLogger.Severity.Information, "formulas displayed");
                        for (int i = 0; i < Count; i++)
                        {
                            NetLogger.Log(NetLogger.Severity.Information, str + "for loop");
                            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
                            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 1, "Click on Delete button");
                            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivText.Replace("${text}", "Ok, Delete")));
                            Thread.Sleep(5000);
                            commonMethod.clickElement(driver, By.XPath(lblCommonDivText.Replace("${text}", "Ok, Delete")), "click on " + "Ok, Delete" + " Text");
                            Thread.Sleep(5000);
                            if (i == 9)
                            {
                                i = 0;
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        NetLogger.Log(NetLogger.Severity.Error, "Exception occurred: " + e);
                        // Exit the loop if there's an exception
                    }
                }
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Information, "not displayed");

            }
        }

        public Boolean checkCompaniesDropdown()
        {
            return commonMethod.checkElementPresent(driver, drpCompanies, "check Companies Dropdown");
        }

        public void clickOnCompaniesDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpCompanies);
            commonMethod.clickElement(driver, drpCompanies, "Entered txtDescription name");
        }

        public Boolean checkCompaniesSearchField()
        {
            commonMethod.explicitWaitByVisibility(driver, txtCompaniesSearch);
            return commonMethod.checkElementPresent(driver, txtCompaniesSearch, "check companies search field");
        }

        public void enterCompaniesSearchField(String strsearchField)
        {
            commonMethod.explicitWaitByVisibility(driver, txtCompaniesSearch);
            commonMethod.enterKeys(driver, txtCompaniesSearch, strsearchField, "Entered strsearchField name");
        }

        public Boolean checkAllCompaniesSelected()
        {
            IList<IWebElement> checkbox = driver.FindElements(lstCheckbox);

            for (int i = 0; i < checkbox.Count; i++)
            {
                if ((checkbox[i].GetAttribute("class").Contains("checked")))
                {
                    return true;
                }
            }
            return false;
        }

        public String getSearchedCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompanyName);
            return commonMethod.getElementText(driver, lblCompanyName, "check companies search field");
        }

        public void mouseHoverToInfoIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, imgInfoIcon);
            commonMethod.mouseHover(driver, imgInfoIcon);
        }
        public String getInfoIconText()
        {
            commonMethod.explicitWaitByVisibility(driver, txtinfoIcon);
            return commonMethod.getElementText(driver, txtinfoIcon, "check companies search field");
        }

        public void clickOnMarkAsDefaultCheckbox()
        {
            commonMethod.explicitWaitByVisibility(driver, chkMarkAsDefault);
            commonMethod.mouseHover(driver, chkMarkAsDefault);
            commonMethod.clickElement(driver, chkMarkAsDefault, "Entered txtDescription name");
        }

        public Boolean checkMarkAsDefaultDialogueBox()
        {
            return commonMethod.checkElementPresent(driver, markAsDefaultDialogueBox, "Check Mark As Default Dialogue Box");
        }

        public String getOverrideText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnOverride);
            return commonMethod.getElementText(driver, btnOverride, "get Override Text");
        }

        public String getDefaultFormulaCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDefaultFormulaCompanyName);
            return commonMethod.getElementText(driver, lblDefaultFormulaCompanyName, "get lblDefaultFormulaCompanyName Text");
        }


        public Boolean checkCompaniesName(String textOne, String textTwo)
        {
            String str = getCreatedFormulaCompanyLabelText();
            NetLogger.Log(NetLogger.Severity.Information, str);
            // Trim the input strings
            textOne = textOne.Trim();
            textTwo = textTwo.Trim();

            // Check if both texts are contained in the string
            if (str.Contains(textTwo) && str.Contains(textTwo))
            {
                return true;
            }
            return false; // Return false if not found
        }

        public Boolean checkDefaultFormulaCompaniesName(String textOne, String textTwo)
        {
            String str = getDefaultFormulaCompanyText();
            NetLogger.Log(NetLogger.Severity.Information, str);
            // Trim the input strings
            textOne = textOne.Trim();
            textTwo = textTwo.Trim();

            // Check if both texts are contained in the string
            if (str.Contains(textTwo) && str.Contains(textTwo))
            {
                return true;
            }
            return false; // Return false if not found
        }

        public Boolean CheckFilteredListElements(int row, String text)
        {
            By lstFilterElement = By.XPath(lstFilterElements.Replace("${row}",row.ToString()));
            commonMethod.explicitWaitByVisibility(driver, lstFilterElement);
            List<String> elements_text = commonMethod.getListElements(driver, lstFilterElement, "Get Type searched text");
            for (int i = 0; i < elements_text.Count; i++)
            {
                if (!elements_text[i].Contains(text))
                    return false;
            }
            return true;
        }

        public String getFormulaOneCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFormulaOneCompanyName);
            return commonMethod.getElementText(driver, lblFormulaOneCompanyName, "get lblDefaultFormulaCompanyName Text");
        }

        public String getFormulaTwoCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFormulaTwoCompanyName);
            return commonMethod.getElementText(driver, lblFormulaTwoCompanyName, "get lblDefaultFormulaCompanyName Text");
        }


    }
}




