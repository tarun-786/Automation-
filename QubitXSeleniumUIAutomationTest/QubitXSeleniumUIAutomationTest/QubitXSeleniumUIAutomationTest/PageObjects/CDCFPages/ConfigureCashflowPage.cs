
using System.Xml.Linq;
using AventStack.ExtentReports.Utils;
using OpenQA.Selenium;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class ConfigureCashflowPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public ConfigureCashflowPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By drpFiniteDropDown = By.XPath("//label[contains(text(),'Finite')]");
        private By lblIndefiniteDropDown = By.XPath("//label[contains(text(),'Indefinite']");
        private By btnIndefiniteRadioButton = By
            .XPath("//li[@aria-label='Indefinite']//p-radiobutton[@name='projects']");
        private By drpTerminalValueCalculationDropDown = By
            .XPath("//span[contains(text(),'Terminal Value Calculation')]");

        private By drpAlgorithmDropDown = By
                .XPath("//p-dropdown[@id='algorithm']//div[@aria-label='dropdown trigger']");

        // private By lblSelectGordanGrowthAlgorithm = By.XPath("//label[contains(text(),'Select an Algorithm')]/following::li[1]");
        //updating its xpath 
        private By lblSelectGordanGrowthAlgorithm = By.XPath("//ul[@id='algorithm_list']/p-dropdownitem/li[normalize-space()='Gordon Growth Model']");

        //updating its xPath 
        // private By lblSelectExitMultipleAlgorithm = By.XPath("//label[contains(text(),'Select an Algorithm')]/following::li[2]");
        private By lblSelectExitMultipleAlgorithm = By.XPath("//ul[@id='algorithm_list']/p-dropdownitem/li[normalize-space()='Exit Multiple']");
        //private By lblExitMultipleCalendarisation = By.XPath("//label[contains(text(),'Calendarisation')]/parent::div/descendant::div[3]");

        //adding a new xpath 

        private By lblSelectHModelAlgorithm=By.XPath("//ul[@id='algorithm_list']/p-dropdownitem/li[normalize-space()='H Model']");

        //private By lblExitMultipleCalendarisation = By.XPath("//div[@aria-label='Yes']");
        private By lblExitMultipleCalendarisation = By.XPath("(//div[@aria-label='Yes'])[1]");

        //updating
        private By lblExitMultipleWithoutCalendarisation = By.XPath("(//div[@aria-label='No'])[1]");

        ////////
        private By lblLTMDate = By.XPath("//label[contains(text(),'LTM Date')]");

        private By lblExitMultiple = By.XPath("//label[text()='Exit multiple:']");

        private By lblRollForwardFactor = By.XPath("//label[text()='Roll Forward Factor']");

        private By lblTerminalYearCell = By.XPath("//th[contains(text(),'TERMINAL YEAR')]");


        private By lblRollForwardFactorCheckbox = By.XPath("//p-checkbox[@tooltipposition='left']//div[@class='p-checkbox-box p-highlight']");

        private By drpExitYear = By.XPath("//label[contains(text(),'Exit Year:')]/following::div[@role='button'][1]");

        private By drpSelectLineItem = By.XPath("//label[contains(text(),'Calendarisation required')]/following::div[@role='button'][2]");

        private By drpExitMultiplePeriod = By.XPath("//label[contains(text(),'Calendarisation required')]/following::div[@role='button'][3]");

        private By drpDiscountPeriodType = By.XPath("//label[contains(text(),'Calendarisation required')]/following::div[@role='button'][4]");

        private String rollForwardFactorValue = "//input[contains(@aria-valuenow,'{value}')]";


        private By lblFillLongTermGrowthRate = By.XPath("//input[@id='minmax']");

        private By drpDisceteCashFlowPeriodDropDown = By
                .XPath("//label[contains(text(),'No. of Discrete Cash Flow Periods')]/following::div[2]");


        private By lblSelectDisceteCashFlowPeriod = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']");
        private By drpDiscountPeriodTypeDropDown = By.XPath(
            "//label[text()='Discount period Type']/parent::div/child::p-dropdown/div/span/following-sibling::div");
        private By lblselectDiscountPeriodType = By.XPath("//span[@class='ng-star-inserted'][normalize-space()='Middle']");
        private By lblselectDiscountBeginningPeriodType = By.XPath("//span[@class='ng-star-inserted'][normalize-space()='Beginning']");

        //private By drpCalendarisation = By.XPath("//h5[contains(text(),'Calendarisation required')]/following::div[@role='button']");
        private By drpCalendarisation = By.XPath("(//h5[contains(text(),'Calendarisation required')]/following::div[@role='button'])[1]");
        private By drpCalendarisation1 = By.XPath("//h5[contains(text(),'Calendarisation required')]/following::div[@role='button']");

        //updating its xpath
        //private By drpExitMultipleSelectLineItem = By.Id("rowNumber");
        private By drpExitMultipleSelectLineItem = By.XPath("//div[@id='rowNumber']/descendant::div");

        // private By drpExitMultipleSelectPeriod = By.Id("exitMultiplePeriod");
        private By drpExitMultipleSelectPeriod = By.XPath("//div[@id='exitMultiplePeriod']/descendant::div");

        private By highGrowthPhase = By.XPath("//h3[contains(text(),'High Growth Phase')]");

        private By stableGrowthPhase = By.XPath("//h3[contains(text(),'Stable Growth Phase')]");

        private By drpLastYearOfCashFlowDropDown = By
                .XPath("//label[contains(text(),'Last year of Cashflow')]/following::div[2]");

        private By drpAttributeConsideredForHighGrowthRate = By.XPath("//label[contains(text(),'Attribute Considered for High Growth Rate')]/following::div[2]");

        private By lblLongTermGrowthRate = By.XPath("//label[contains(text(),'Long Term Growth Rate (G2/LTGR)')]/following::input");

        private By lblInitialHighGrowthRate = By.XPath("//label[contains(text(),'Long Term Growth Rate (G2/LTGR)')]/following::input[2]");

        //updating its xpath
        // private By lblCashFlowD0 = By.XPath("//label[contains(text(),'Cashflow (D0)')]/following::input[@aria-valuenow='205']");
        private By lblCashFlowD0 = By.XPath("//p-inputnumber[@class='p-element p-inputwrapper ng-untouched ng-pristine p-inputwrapper-filled']//input[@id='minmax']");
        // partial period

        private By checkedBoxShowPartialPeriodCheckboc = By.XPath("//div[@class='p-checkbox-box p-highlight']");

        private By unCheckedBoxShowPartialPeriodCheckboc = By.XPath("//div[@class='p-checkbox-box']");

        //private By drpPartialPeriodMethods = By.Id("partialPeriodMethods");
        private By drpPartialPeriodMethods = By.XPath("//div[@id='partialPeriodMethods']");
        //private By lblPartialPeriodMethods = By.XPath("//span[contains(text(),'Partial Period')]/following::span[@class='ng-star-inserted']");
        private By lblPartialPeriodMethods = By.XPath("//span[@class='p-element ng-star-inserted']");

        private By partialPeriodDefaultPhase = By.XPath("//span[contains(text(),'Default Phase Set')]/following::span[contains(text(),'Partial Period')]");

        private By configurePartialPeriodLineItems = By.XPath("//span[contains(text(),'Attributes')]/following::p[contains(@class,'partial_formula_title')]");

        private By attributeLineItems = By.XPath("//th[contains(text(),'Partial period if applicable')]/following::p[contains(@class,'property_value')]");

        private By phaseFormulaMapPhases = By.XPath("//th[contains(text(),'Map Phases')]/following::span[@role='combobox']");

        private By configurePartialPeriodMapPhases = By.XPath("//p[contains(text(),'Configure Partial Period')]/following::span[@role='combobox']");

        private By configurePartialPeriodSTUB = By.XPath("//p[contains(text(),'Configure Partial Period')]/following::input[contains(@class,'p-filled')]");

        private By configurePartialPeriodInput = By.XPath("//p[contains(text(),'Configure Partial Period')]/following::input");

        private By partialPeriodStartDateValue = By.XPath("//span[contains(text(),'Start Date')]/following::h4[1]");

        private By partialPeriodEndDateValue = By.XPath("//span[contains(text(),'End Date')]/following::h4[1]");

        private By configurePartialPeriodPreview = By.XPath("//span[contains(text(),'Preview')]/following::td");

        private By dcfSummarySTUBTxt = By.XPath("//th[contains(text(),'STUB')]");

        private By dcfSummaryYTDTxt = By.XPath("//th[contains(text(),'YTD')]");

        private By partialPeriodTxt = By.XPath("//span[contains(text(),'Partial Period')]");

        private By exitMultipleLineItem = By.XPath("//label[contains(text(),'Select Line Item')]/following::span[@class='ng-star-inserted'][text()='Revenue']");


        private By customAttributeName = By.XPath("//label[contains(text(),'ATTRIBUTE NAME')]/following-sibling::span/descendant::input");

        private By customAttributeValue = By.XPath("//label[contains(text(),'ATTRIBUTE VALUE')]/following-sibling::span/descendant::input");

        private By lblcustomAttributeName = By.XPath("(//labeL[contains(text(),'ATTRIBUTE NAME')])[2]");

        private By lblcustomAttributeValue = By.XPath("(//labeL[contains(text(),'ATTRIBUTE VALUE')])[2]");

        private String lblAttributeName = "//span[contains(text(),'Custom Attributes')]/following::td[contains(text(),'${attributeName}')]";

        private By searchAttributeName = By.XPath("//input[@placeholder='Search']");

        private By editAttribute = By.XPath("//span[contains(text(),'Custom Attributes')]/following::img[@alt='Edit icon']");

        private By lblEditAttribute = By.XPath("//span[@class='modal-header-title']");

        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////

         private By btnEditAttributeSave = By.XPath("//span[@class='modal-header-title']/following::span[contains(text(),'Confirm & Proceed')]");
      

        private By lblEditAttributeAlert = By.XPath("//h4[contains(text(),'Updating this value will automatically update the references in the Cashflow.')]");

        private By deleteAttribute = By.XPath("//span[contains(text(),'Custom Attributes')]/following::img[@alt='Delete icon']");

        private By lblDeleteAttributeAlert1 = By.XPath("//p[contains(text(),'You’re about to delete this attribute.')]");

        private By lblDeleteAttributeAlert2 = By.XPath("//h5[contains(text(),'This action will affect all related phases and formulas.')]");

        private By lblDeleteAttributeAlert3 = By.XPath("//span[@class='prompt-msg']");

        private By lblDeleteAttributeAlert4 = By.XPath("//span[@class='delete-selection-title']");

        private By lblDeleteAttributeAlert5 = By.XPath("//label[text()='Delete the attribute permanently']");

        private By lblDeleteAttributeAlert6 = By.XPath("Update references in the Formula Management (Recommended)");



        private By lblConfirmDeleteAttributeAlert1 = By.XPath("//p[contains(text(),'You’re about to permanently delete this attribute. ')]");

        private By lblConfirmDeleteAttributeAlert2 = By.XPath("//h5[contains(text(),' This action will update all related instances in phases and formulas. ')]");

        private By lblConfirmDeleteAttributeAlert3 = By.XPath("(//span[@class='heading2'])[last()]");

        private By confirmDeleteAttributeAlertBox = By.XPath("//span[@class='heading2']/following-sibling::input");

        private By configureCashflowCloseButton = By.XPath("//h5[text()='Configure Cashflow']/following::button[1]");

        private By drpDiscountConventions = By .XPath("//p-dropdown[@id='discountingConvention']//div[@aria-label='dropdown trigger']");
        private By lblSelectEndingDiscountConventions = By.XPath("//li[normalize-space()='Ending']");
        //private By lblValueConclusionMethodDropDown = By
        //    .XPath("//p-dropdown[@id='valueConclusionMethod']//div[@aria-label='dropdown trigger']");
        //updated xpath
        private By lblValueConclusionMethodDropDown = By.XPath("//div[@class='p-inputgroup']//div[@aria-label='dropdown trigger']");
        private By lblEnterpriseConclusionMethod = By.XPath("//li[normalize-space()='Enterprise']");
        private By lblEquityConclusionMethod = By.XPath("//li[normalize-space()='Equity']");
        private By lblFlatDiscountRate = By.XPath("//p-radiobutton[@value='flat-discount']");
        private By lblFullyDiscountSystem = By.XPath("//p-radiobutton[@value='fully-discount']");

        private By icnFullyDiscountRefresh = By.Id("refresh-icon");
        private By lblEditDiscountRate = By.XPath("//a[normalize-space()='Edit discount rate']");
        private By lblFillFlatDiscountRate = By.XPath("//input[@placeholder='Please enter a number']");
        //private By btnSaveButton = By.XPath("//button[@class='p-ripple p-element p-button p-component']");
        private By btnSaveButton = By.XPath("//button[@class='p-ripple p-element p-button p-component sidebar_main_btn']");
        //private By lbltMiddleDiscountConventions = By.XPath("//li[@aria-label='Middle']");

        private By lbltMiddleDiscountConventions = By.XPath("//li[normalize-space()='Middle']");
        //private By lblBeginningDiscountConventions = By.XPath("//li[@aria-label='Beginning']");
        private By lblBeginningDiscountConventions = By.XPath("//li[normalize-space()='Beginning']");


        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>
        private By btnSubmitCustomAttribute = By.XPath("//span[text()='Confirm & Proceed']");

        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private By btnAddCustomAttribute = By.XPath("//span[text()='Add Custom Attribute']");

        private By lblConfigureCashflow = By.XPath("//h5[contains(text(),'Configure Cashflow')]");

        //adding
        private By calendarisationHoverText = By.XPath("//div[@role='tooltip']/div[@class='p-tooltip-text']");

        private By drpdownLTMFinancialsOption = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']/li");

        private By drpExitValueDiscountingConvention = By.XPath("(//span[@class='p-element p-dropdown-label p-inputtext ng-star-inserted'])[last()]");

        private By toggleShowTotalColumns = By.XPath("//input[@id='totals_switch']/parent::div/following-sibling::span");
        private By editCustomAttributeName = By.XPath("//input[@class='p-inputtext p-component p-element custom-attr-input ng-untouched ng-pristine ng-valid p-filled']");
        private By editCustomAttributeValue = By.XPath("//input[@class='custom-attr-input ng-untouched ng-pristine ng-valid']");
        private By drpProjectedVersion = By.XPath("//div[@id='gxProjected']/div/chevrondownicon");
        private By selectListFirstItem = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']/li");

        public void clickLifeOfProjectDropDown()
        {
            //commonMethod.explicitWaitByVisibility(driver, lblApplyCustomOffsetField);

            IList<IWebElement> elements = driver.FindElements(drpFiniteDropDown);

            bool isFiniteDisplayed = elements.IsNullOrEmpty();

            if (!isFiniteDisplayed)
            {
                commonMethod.clickElement(driver, drpFiniteDropDown, "Life of project drop down");
            }
            else
            {
                commonMethod.clickElement(driver, lblIndefiniteDropDown, "Life of project drop down");
            }
        }

        public void clickIndefiniteRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnIndefiniteRadioButton);
            commonMethod.clickElement(driver, btnIndefiniteRadioButton, "clickIndefiniteRadioButton");
        }

        public void clickTerminalValueCalculationDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpTerminalValueCalculationDropDown);
            commonMethod.clickElement(driver, drpTerminalValueCalculationDropDown, "clickTerminalValueCalculationDropDown");
        }

        public void clickAlgorithmDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpAlgorithmDropDown);
            commonMethod.clickElement(driver, drpAlgorithmDropDown, "clickAlgorithmDropDown");
        }

        public void selectGordanGrowthAlgorithm()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectGordanGrowthAlgorithm);
            commonMethod.clickElement(driver, lblSelectGordanGrowthAlgorithm, "selectGordanGrowthAlgorithm");
        }

        public void selectExitMultipleAlgorithm()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectExitMultipleAlgorithm);
            commonMethod.clickElement(driver, lblSelectExitMultipleAlgorithm, "selectExitMultipleAlgorithm");
        }

        public void clickExitMultipleCalendarisation()
        {
            commonMethod.explicitWaitByVisibility(driver, lblExitMultipleCalendarisation);
            commonMethod.clickElement(driver, lblExitMultipleCalendarisation, "clickExitMultipleCalendarisation");
        }

        public void clickExitMultipleWithoutCalendarisation()
        {
            commonMethod.clickElement(driver, lblExitMultipleWithoutCalendarisation, "clickExitMultipleWithoutCalendarisation");
        }

        public void mouseHoverExitMultipleCalendarisationCheckBox()
        {
            commonMethod.explicitWaitByVisibility(driver, lblExitMultipleCalendarisation);

            commonMethod.mouseHover(driver, lblExitMultipleCalendarisation);

        }

        public void fillLongTermGrowthRate(string strRate)
        {
            commonMethod.explicitWaitByVisibility(driver, lblFillLongTermGrowthRate);
            commonMethod.enterKeys3(driver, lblFillLongTermGrowthRate, strRate, "fillLongTermGrowthRate");
        }

        public void clickDisceteCashFlowPeriodDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpDisceteCashFlowPeriodDropDown);
            commonMethod.clickElement(driver, drpDisceteCashFlowPeriodDropDown, "clickDisceteCashFlowPeriodDropDown");
        }

        public void selectDisceteCashFlowPeriod(int index)
        {

            commonMethod.clickElementsByIndex(driver, lblSelectDisceteCashFlowPeriod, index, "selectDisceteCashFlowPeriod");
        }

        public void clickDiscountPeriodTypeDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpDiscountPeriodTypeDropDown);
            commonMethod.clickElement(driver, drpDiscountPeriodTypeDropDown, "clickDiscountPeriodTypeDropDown");
        }

        public void selectDiscountPeriodType()
        {
            commonMethod.explicitWaitByVisibility(driver, lblselectDiscountPeriodType);
            commonMethod.clickElement(driver, lblselectDiscountPeriodType, "clickDiscountPeriodTypeDropDown");
        }


        public void selectDiscountBeginningPeriodType()
        {
            commonMethod.explicitWaitByVisibility(driver, lblselectDiscountBeginningPeriodType);
            commonMethod.clickElement(driver, lblselectDiscountBeginningPeriodType, "selectDiscountBeginningPeriodType");
        }

        public void clickOnDrpCalendarisation(int index)
        {
            commonMethod.clickElementsByIndex(driver, drpCalendarisation1, index, "clickOnDrpCalendarisation");
        }

        public void clickOnDrpExitMultipleSelectLineItem()
        {
            commonMethod.clickElement(driver, drpExitMultipleSelectLineItem, "clickOnDrpExitMultipleSelectLineItem");
        }

        public void clickOnDrpExitMultipleSelectPeriod()
        {
            commonMethod.scrollToElement(driver, drpExitMultipleSelectPeriod, "Scrolling to this");
            commonMethod.clickElement(driver, drpExitMultipleSelectPeriod, "clickOnDrpExitMultipleSelectPeriod");
        }

        public bool validateShowPartialPeriodCheckBox()
        {

            return commonMethod.checkElementPresent(driver, checkedBoxShowPartialPeriodCheckboc, "Validating Show Partial Period Check Box");

        }

        public void clickOnCheckedShowPartialPeriodCheckBox()
        {
            commonMethod.clickElement(driver, checkedBoxShowPartialPeriodCheckboc, "clickOnCheckedShowPartialPeriodCheckBox");
        }

        public void clickOnUnCheckedShowPartialPeriodCheckBox()
        {
            commonMethod.explicitWaitByVisibility(driver, unCheckedBoxShowPartialPeriodCheckboc);

            commonMethod.clickElement(driver, unCheckedBoxShowPartialPeriodCheckboc, "clickOnUnCheckedShowPartialPeriodCheckBox");
        }

        public string getHighGrowthPhaseText()
        {
            commonMethod.fluentWaitByVisibility(driver, highGrowthPhase);
            return commonMethod.getElementText(driver, highGrowthPhase, "getHighGrowthPhaseText");
        }

        public string getStableGrowthPhaseText()
        {
            commonMethod.fluentWaitByVisibility(driver, stableGrowthPhase);
            return commonMethod.getElementText(driver, stableGrowthPhase, "getHighGrowthPhaseText");
        }

        public void clickLastYearOfCashFlowDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpLastYearOfCashFlowDropDown);
            commonMethod.clickElement(driver, drpLastYearOfCashFlowDropDown, "clickLastYearOfCashFlowDropDown");
        }

        public void clickDrpAttributeConsideredForHighGrowthRate()
        {
            commonMethod.explicitWaitByVisibility(driver, drpAttributeConsideredForHighGrowthRate);
            commonMethod.clickElement(driver, drpAttributeConsideredForHighGrowthRate, "clickDrpAttributeConsideredForHighGrowthRate");
        }


        public void enterValuesInHGrowth(int index, string value)
        {
            commonMethod.enterKeys4(driver, lblLongTermGrowthRate, index, value, "enterValuesInHGrowth");

            Thread.Sleep(1000);
        }


        public void checkCashFlowD0Value()
        {

            commonMethod.checkElementPresent(driver, lblCashFlowD0, "Validate CashFlowD0 Value");

        }

        public void clickPartialPeriodMethodsDrp()
        {
            commonMethod.explicitWaitByVisibility(driver, drpPartialPeriodMethods);
            commonMethod.clickElement(driver, drpPartialPeriodMethods, "clickPartialPeriodMethodsDrp");
        }

        public List<string> getPartialPeriodMethods()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPartialPeriodMethods);
            return commonMethod.getListElements(driver, lblPartialPeriodMethods, "Get Partial Period Metohds List");
        }

        public List<string> getConfigurePartialPeriodLineItemList()
        {
            commonMethod.explicitWaitByVisibility(driver, configurePartialPeriodLineItems);
            return commonMethod.getListElements(driver, configurePartialPeriodLineItems, "Get Configure Partial Period Line Item List");
        }

        public List<string> getAttributeLineItemsList()
        {
            commonMethod.explicitWaitByVisibility(driver, attributeLineItems);
            return commonMethod.getListElements(driver, attributeLineItems, "Get Attribute Line Item List");
        }

        public List<string> getPhaseFormulaMapPhasesList()
        {
            commonMethod.explicitWaitByVisibility(driver, phaseFormulaMapPhases);
            return commonMethod.getListElements(driver, phaseFormulaMapPhases, "Get Phase Formula Map PhasesList");
        }

        public List<string> getConfigurePartialPeriodMapPhasesList()
        {
            commonMethod.explicitWaitByVisibility(driver, configurePartialPeriodMapPhases);
            return commonMethod.getListElements(driver, configurePartialPeriodMapPhases, "Get Configure Partial Period Map Phases List");
        }

        public List<string> getConfigurePartialPeriodSTUBList()
        {
            commonMethod.explicitWaitByVisibility(driver, configurePartialPeriodSTUB);
            return commonMethod.getListElements(driver, configurePartialPeriodSTUB, "Get Configure Partial Period STUB List");
        }

        public void mouseHoverPartialPeriodDefaultPhase()
        {

            commonMethod.mouseHover(driver, partialPeriodDefaultPhase);

        }

        public string getPartialPeriodStartDateText()
        {
            return commonMethod.getElementText(driver, partialPeriodStartDateValue, "getPartialPeriodStartDateText");

        }

        public string getPartialPeriodEndDateText()
        {
            return commonMethod.getElementText(driver, partialPeriodEndDateValue, "getPartialPeriodEndDateText");

        }

        public void clickConfigurePartialPeriodSTUBByIndex(int index)
        {
            
            commonMethod.clickElementsByIndex(driver, configurePartialPeriodSTUB, index, "clickConfigurePartialPeriodSTUB");
        }

        public void enterConfigurePartialPeriodByIndex(int index, string value)
        {
            //commonMethod.clickElementsByIndex(driver, configurePartialPeriodInput, index, "clickConfigurePartialPeriodYTD");

            commonMethod.enterKeys4(driver, configurePartialPeriodInput, index, value, value + " Entered Configure Partial Period Input");

        }


        /*        public Double getConfigurePartialPeriodPreviewText()
                {
                    string str = commonMethod.getElementText(driver, configurePartialPeriodPreview, "Get Configure Partial Period Preview Text");
                    double doubleValue = double.Parse(str);
                    return doubleValue;
                }*/

        public string getConfigurePartialPeriodPreviewText()
        {
            return commonMethod.getElementText(driver, configurePartialPeriodPreview, "Get Configure Partial Period Preview Text");

        }

        public string getDCFSummarySTUBText()
        {
            return commonMethod.getElementText(driver, dcfSummarySTUBTxt, "Get DCFSummarySTUB Text");

        }

        public string getDCFSummaryYTDText()
        {
            return commonMethod.getElementText(driver, dcfSummaryYTDTxt, "Get DCFSummaryYTD Text");

        }

        public bool validatePartialPeriodText()
        {

            return commonMethod.checkElementPresent(driver, partialPeriodTxt, "Validating Partial Period Text");

        }

        public bool validateDCFSummarySTUBText()
        {

            return commonMethod.checkElementPresent(driver, dcfSummarySTUBTxt, "Validating DCF Summary STUB Text");

        }

        public Boolean isCalendarisationCheckboxDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblExitMultipleCalendarisation, "Calendarisation Checkbox Displayed");

        }

        public Boolean isLTMDateDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblLTMDate, "LTM Date Displayed");

        }

        public Boolean isExitYearDropDownDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, drpExitYear, "Exit Year Dropdown Displayed");

        }

        public Boolean isSelectLineItemDropDownDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, drpSelectLineItem, "Select Line Item Dropdown Displayed");

        }

        public Boolean isExitMultiplePeriodDropDownDisplayedsd()
        {
            return commonMethod.checkElementDisplayed(driver, drpExitMultiplePeriod, "Exit Multiple Period Dropdown Displayed");

        }

        public Boolean isExitMultipleDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblExitMultiple, "Exit Multiple Displayed");

        }

        public Boolean isDiscountPeriodTypeDropDownDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, drpDiscountPeriodType, "Discount Period Type Dropdown Displayed");

        }

        public Boolean isRollForwardFactorDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblRollForwardFactor, "Roll Forward Factor Displayed");

        }

        public Boolean isRollForwardFactorCheckboxDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblRollForwardFactorCheckbox, "Roll Forward Factor Checkbox Displayed");

        }

        public void clickRollForwardFactorCheckbox()
        {
            commonMethod.clickElement(driver, lblRollForwardFactorCheckbox, "clickRollForwardFactorCheckbox");
        }

        public Boolean isRollForwardFactorValueDisplayed(String value)
        {
            return commonMethod.checkElementDisplayed(driver, By.XPath(rollForwardFactorValue.Replace("${value}", value)), "Roll Forward Factor Value Validate");


        }

        public Boolean isTerminalYearCellPresent()
        {
            return commonMethod.checkElementPresent(driver, lblTerminalYearCell, "Terminal Year Cell Present");

        }


        public void clickExitMultipleLineItem()
        {
            commonMethod.clickElement(driver, exitMultipleLineItem, "clickExitMultipleLineItem");
        }


        public void enterCustomAttributeName(string value)
        {
            commonMethod.enterKeys3(driver, customAttributeName, value, "Enter Custom Attribute Name");

        }

        public void enterCustomAttributeValue(string value)
        {
            commonMethod.enterKeys3(driver, customAttributeValue, value, "Enter Custom Attribute Value");

        }


        public Boolean isCustomAttributeNameDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblcustomAttributeName, "Custom Attribute Name Displayed");

        }

        public Boolean isCustomAttributeValueDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, lblcustomAttributeValue, "Custom Attribute Value Displayed");

        }

        public Boolean isCustomAttributeValuePresent(String attributeName)
        {


            return commonMethod.checkElementPresent(driver, By.XPath(lblAttributeName.Replace("${attributeName}", attributeName)), "Custom Attribute Name Present");

        }


        public void enterAttributeNameInSearch(string value)
        {
            commonMethod.enterKeys3(driver, searchAttributeName, value, "enterAttributeNameInSearch");

        }

        public void clickEditAttribute()
        {
            commonMethod.clickElement(driver, editAttribute, "clickEditAttribute");
        }

        public string getEditAttributeText()
        {
            return commonMethod.getElementText(driver, lblEditAttribute, "Get Edit Attribute Text");

        }


        public void clickEditAttributeSaveButton()
        {
            commonMethod.clickElement(driver, btnEditAttributeSave, "clickEditAttributeSaveButton");
        }

        public string getEditAttributeAlertText()
        {
            return commonMethod.getElementText(driver, lblEditAttributeAlert, "Get Edit Attribute Alert Text");

        }

        public void clickDeleteAttribute()
        {
            commonMethod.clickElement(driver, deleteAttribute, "clickDeleteAttribute");
        }


        public string getDeleteAttributeAlertText1()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert1, "Get Delete Attribute Alert Text 1");

        }

        public string getDeleteAttributeAlertText2()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert2, "Get Delete Attribute Alert Text 2");

        }

        public string getDeleteAttributeAlertText3()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert3, "Get Delete Attribute Alert Text 3");

        }

        public string getDeleteAttributeAlertText4()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert4, "Get Delete Attribute Alert Text 4");

        }

        public string getDeleteAttributeAlertText5()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert5, "Get Delete Attribute Alert Text 5");

        }

        public string getDeleteAttributeAlertText6()
        {
            return commonMethod.getElementText(driver, lblDeleteAttributeAlert6, "Get Delete Attribute Alert Text 6");

        }


        public string getConfirmDeleteAttributeAlertText1()
        {
            return commonMethod.getElementText(driver, lblConfirmDeleteAttributeAlert1, "Get Confirm Delete Attribute Alert Text 1");

        }

        public string getConfirmDeleteAttributeAlertText2()
        {
            return commonMethod.getElementText(driver, lblConfirmDeleteAttributeAlert2, "Get Confirm Delete Attribute Alert Text 2");

        }
        public string getConfirmDeleteAttributeAlertText3()
        {
            return commonMethod.getElementText(driver, lblConfirmDeleteAttributeAlert3, "Get Confirm Delete Attribute Alert Text 3");

        }

        public void enterConfirmDeleteAttributeAlertBoxValue(string value)
        {
            commonMethod.enterKeys3(driver, confirmDeleteAttributeAlertBox, value, "Enter Confirm Delete Attribute Alert Box Value");

        }

        public void clickDiscountConventionsDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpDiscountConventions);
            commonMethod.clickElement(driver, drpDiscountConventions, "clickDiscountConventionsDropDown");
        }

        public void selectEndingDiscountConventions()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectEndingDiscountConventions);
            commonMethod.clickElement(driver, lblSelectEndingDiscountConventions, "clickDiscountConventionsDropDown");
        }

        public void clickValueConclusionMethodDropDown()
        {
            commonMethod.clickElement(driver, lblValueConclusionMethodDropDown, "clickValueConclusionMethodDropDown");
            //changing xpath of this because previous xpath was not unique
        }

        public void selectEquityConclusionMethod()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEquityConclusionMethod);
            commonMethod.clickElement(driver, lblEquityConclusionMethod, "selectEquityConclusionMethod");
            //updated the xpath here
        }

        public void clickFullyDiscountSystem()
        {
            commonMethod.clickElement(driver, lblFullyDiscountSystem, "clickFullyDiscountSystem");
        }

        public void clickFullyDiscountRefreshIcon()
        {
            commonMethod.clickElement(driver, icnFullyDiscountRefresh, "clickFullyDiscountRefreshIcon");
        }

        public void clickEditDiscountRate()
        {
            commonMethod.clickElement(driver, lblEditDiscountRate, "clickEditDiscountRate");
        }

        public void clickSaveButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnSaveButton);
            //Updated the btnSaveButton xpath because previous one was invalid
            commonMethod.clickElement(driver, btnSaveButton, "clickSaveButton");
        }


        public void selectEnterpriseConclusionMethod()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEnterpriseConclusionMethod);
            commonMethod.clickElement(driver, lblEnterpriseConclusionMethod, "selectEnterpriseConclusionMethod");
        }

        public void clickFlatDiscountRate()
        {
            commonMethod.explicitWaitByVisibility(driver, lblFlatDiscountRate);
            commonMethod.clickElement(driver, lblFlatDiscountRate, "clickFlatDiscountRate");
        }

        public void enterfillFlatDiscountRate(String discountRate)
        {

            commonMethod.enterKeys3(driver, lblFillFlatDiscountRate, discountRate, "enterfillFlatDiscountRate");
        }

        public void selectMiddleDiscountConventions()
        {
            commonMethod.explicitWaitByVisibility(driver, lbltMiddleDiscountConventions);
            commonMethod.clickElement(driver, lbltMiddleDiscountConventions, "selectMiddleDiscountConventions");
        }



        public void selectBeginningDiscountConventions()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBeginningDiscountConventions);
            commonMethod.clickElement(driver, lblBeginningDiscountConventions, "selectBeginningDiscountConventions");
        }




        public void clickDeleteAttributePermanently()
        {
            commonMethod.clickElement(driver, lblDeleteAttributeAlert5, "clickDeleteAttributePermanently");
        }

        public void clickUpdateAttributeReference()
        {
            commonMethod.clickElement(driver, lblDeleteAttributeAlert6, "clickUpdateAttributeReference");
        }

        public void pasteTextIntoElement()
        {
            commonMethod.pasteIntoElement(driver, searchAttributeName, "Paste Text Into Element");
        }

        public void clickConfigureCashflowCloseButton()
        {
            commonMethod.clickElement(driver, configureCashflowCloseButton, "clickConfigureCashflowCloseButton");
        }

        public string getSearchFieldAttributeText()
        {
            return commonMethod.getElementText(driver, searchAttributeName, "Get Search Field Attribute Text");

        }

        public void doubleClickFlateDiscountRate()
        {

            commonMethod.doubleClickElement(driver, lblFillFlatDiscountRate, "Double Clicked Flat Discount Rate");

        }

        public void doubleClickInitialHighGrowthRate()
        {

            commonMethod.doubleClickElement(driver, lblInitialHighGrowthRate, "Double Clicked Initial High Growth Rate");

        }

        public void clickAddCustomAttribute()
        {
            commonMethod.clickElement(driver, btnAddCustomAttribute, "clickAddCustomAttribute");
        }


        public void clickAddCustomAttributeSubmitButton()
        {
            commonMethod.clickElement(driver, btnSubmitCustomAttribute, "clickAddCustomAttributeSubmitButton");
        }

        public string getAddCustomAttributeText()
        {
            return commonMethod.getElementText(driver, btnSubmitCustomAttribute, "Get Add Custom Attribute Text");

        }

        public String getConfigureCashflowText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblConfigureCashflow);
            return commonMethod.getElementText(driver, lblConfigureCashflow, "Get Configure Cashflow Text");
        }

        public void clickExitYearDropDown()
        {
            commonMethod.clickElement(driver, drpExitYear, "clickExitYearDropDown");
        }


        //adding a new method 
        public String getTextOfGordonGrowthModel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectGordanGrowthAlgorithm);
            return commonMethod.getElementText(driver, lblSelectGordanGrowthAlgorithm, "Getting text of gordon growth model option");
        }
        //adding a new method 
        public String getTextOfExitMultipleModel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectExitMultipleAlgorithm);
            return commonMethod.getElementText(driver, lblSelectExitMultipleAlgorithm, "getting text of exit multiple model option");
        }
        //adding a new method
        public String getTextOfHModel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectHModelAlgorithm);
            return commonMethod.getElementText(driver, lblSelectHModelAlgorithm, "getting text of exit multiple model option");
        }
        //adding a new method
        public void selectHModelAlgorithm()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectHModelAlgorithm);
            commonMethod.clickElement(driver, lblSelectHModelAlgorithm, "Selecting H Model algorithm for terminal Value calculation");
        }
        public String getCalendarisationHoverText()
        {
            commonMethod.explicitWaitByVisibility(driver, calendarisationHoverText);
            return commonMethod.getElementText(driver, calendarisationHoverText, "Getting text when hovering over calendarisation");
        }
        public List<String> getDropdownOptionsOfLTMFinancials()
        {
            commonMethod.explicitWaitByVisibility(driver, drpdownLTMFinancialsOption);
            return commonMethod.getListElements(driver, drpdownLTMFinancialsOption, "Get Projected Years");
        }
        public void clickDropDownOption(int index)
        {
            commonMethod.clickElementsByIndex(driver, drpdownLTMFinancialsOption, index, "Click Drop Down Option");
        }
        public void clickOnExitValueDiscountingConvention()
        {
            commonMethod.explicitWaitByVisibility(driver, drpExitValueDiscountingConvention);
            commonMethod.scrollToElement(driver, drpExitValueDiscountingConvention, "Scrolling to the exit value discounting convention");
            commonMethod.clickElement(driver, drpExitValueDiscountingConvention, "CLicking on dropdown of Exit Value Discounting Convention");
        }
        public void clickOnShowTotalColumns()
        {
            commonMethod.explicitWaitByVisibility(driver, toggleShowTotalColumns);
            commonMethod.mouseHover(driver, toggleShowTotalColumns);
            commonMethod.clickOnElement(driver, toggleShowTotalColumns, "clicking on toggle button of show total columns");
        }
        public void enterEditCustomAttributeName(String name)
        {
            commonMethod.enterKeys3(driver, editCustomAttributeName, name, "Enter Edit Custom Attribute Name");
        }
        public void enterEditCustomAttributeValue(String value)
        {
            commonMethod.enterKeys3(driver, editCustomAttributeValue, value, "Enter Edit Custom Attribute Name");
        }
        public void clickOnProjectedVersionDropdown()
        {
            commonMethod.WaitUntilElementClickable(driver, drpProjectedVersion);
            commonMethod.clickElement(driver, drpProjectedVersion, "clicking on projected version Dropdown");
        }
        public void selectListFirstItemFromDropdown()
        {
            commonMethod.WaitUntilElementClickable(driver, selectListFirstItem);
            commonMethod.clickElement(driver, selectListFirstItem, "Seleting first item from list");
        }
    }
}