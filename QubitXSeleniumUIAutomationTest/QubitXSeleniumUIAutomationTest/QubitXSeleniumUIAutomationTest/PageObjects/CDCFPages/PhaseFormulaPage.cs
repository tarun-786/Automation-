
using System;
using NUnit.Framework.Constraints;
using OpenQA.Selenium;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class PhaseFormulaPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();



        public PhaseFormulaPage(IWebDriver driver)
        {
            this.driver = driver;
        }


        private By lblSelectACell = By.XPath("//span[text()='Select a cell']");

        private By lblFX = By.XPath("//span[text()='Select a cell']/following::img");

        private By lblMapPhaseSets = By.XPath("//span[text()='Map phase sets and define formula']");

        private By lblParticulars = By.XPath("//span[text()='Particulars']");

        private By lblMapPhases = By.Id("map-phases");

        private By lblPhases = By.Id("phases-column");

        private By tglConfigurePhaseFormulas = By.XPath("//span[@class='p-inputswitch-slider']/parent::div");

        private By lblFxFormula = By.XPath("//span[text()='Close(Dec 31, 2020) + 100']");

        //private By lblMapPhasesStartDate = By.XPath("//div[@class='dates-container']/descendant::span[text()='Dec 31, 2018']");
        //updated for any start or end date
        private By lblMapPhasesStartDate = By.XPath("(//div[@class='dates-container']/descendant::span[@class='date'])[1]");
        private By lblMapPhasesEndDate = By.XPath("(//div[@class='dates-container']/descendant::span[@class='date'])[2]");


        //private By lblLineItemList = By.XPath("//td/descendant::p");
        //updating its xpath 
        private By lblLineItemList = By.XPath("//td[@class='p-element p-frozen-column p-editable-column ng-star-inserted']");

        //making one another locator 
        private By lblLineItemList2 = By.XPath("//td/descendant::p");
        //updating this string
        // private String lblPreviewSection = "//span[contains(text(),'Preview')]/following::span[contains(text(),'${lineItem}')]/following::span[contains(text(),'Default Phase Set')]/following::span[contains(text(),'Phase 1')]";

        private String lblPreviewSection = "//span[contains(text(),'Preview')]/parent::div/span[contains(text(),'${lineItem}')]";
        //private String customAttributeName = "//h5[text()='Custom attributes']/following::span[contains(text(),'${attributeName}')]";
        private String customAttributeName = "//h5[text()='CUSTOM ATTRIBUTES']/following::span[contains(text(),'${attributeName}')]";

        private By phaseHighlighted = By.XPath("//th[contains(text(),'Phases')]/following::td[@class='hightlight-formula ng-star-inserted'][1]");

        //li/span[contains(text(),'Phase set169')]
        //updating this
        //  private String phaseSetName = "//li/span[contains(text(),'${phaseName}')]";
        private String phaseSetName = "//li[contains(text(),'${phaseName}')]";

        //private String mapPhaseSetName = "//p[text()=' Close ']/following::span[text()='${phaseName}'][${index}]";
        //updating it to the locator
        private String mapPhaseSetName = "(//div[@class='p-dropdown p-component p-inputwrapper p-inputwrapper-filled']/span[normalize-space()='${phaseName}'])['$Index']";


        private By attributeAlertText1 = By.XPath("//h5[text()=' Update your references ']");

        private By attributeAlertText2 = By.XPath("//span[@class='prompt-msg']");




        private By lblPhaseField = By.XPath(
           "//th[contains(text(),'Phases')]/following::input[1]");
        private By lblPhaseField2 = By.XPath(
            "//th[contains(text(),'Phases')]/following::input[2]");


        private By lblRevenuePhaseField = By.XPath("//p[contains(text(),'Revenue')]/following::input[1]");

        private By lblTerminalYearField = By.XPath("//p[contains(text(),'Revenue')]/following::input[2]");

        private string lblLineItemPhaseField = "//p[contains(text(),'${lineItemName}')]/following::input[1]";

        private string lblLineItemPhaseField2 = "//p[contains(text(),'${lineItemName}')]/following::input[2]";

        private string icnChevronDownPhaseField = "//p[contains(text(),'${lineItemName}')]/following::chevrondownicon";


        private By lblAttribute = By.XPath("//h5[contains(text(),'Attributes')]/following-sibling::li");
        private By lblSelectYear = By.XPath("//span[contains(text(),'Specific Year')]");
        private By lblSelectSpecificYear = By.XPath("//li[contains(text(),'Dec 31, 2020')]");

        private By lblSelectMonth = By.XPath("//span[contains(text(),'Specific Month')]");
        private By lblSelectSpecificMonth = By.XPath("//li[contains(text(),'Dec 31, 2020')]");

        private By lblSelectSpecificYear2 = By.XPath("//li[contains(text(),'Dec 31, 2022')]");
        private By lblSelectNextYear = By.XPath("//span[contains(text(),'Next year')]");
        private By lblSecondAttribute = By.XPath("//h5[contains(text(),'Attributes')]/following-sibling::li[2]");
        private By txtfillCustomOffsetField = By.XPath("//input[@id='custom-input']");
        private By lblApplyCustomOffsetField = By.XPath("//span[contains(text(),'Apply')]");
        private By lblThirdAttribute = By.XPath("//div[@class='p-tabview-panels']//li[1]");
        private By lblCustomSelectYear = By.XPath("//p-radiobutton[@value='CUSTOM']//div[@class='p-radiobutton-box']");
        private By enterCustomYear = By.XPath("//span[contains(text(),'Set Custom Offset')]/following::input");

        private By phaseFormulaStartDate = By.XPath("//span[text()='Oct 31, 2015']");

        private By phaseFormulaEndDate = By.XPath("//span[text()='Dec 16, 2027']");

        private By lblPhaseFields = By.XPath("//th[contains(text(),'Phases')]/following::input");

        private string lblPhaseFieldWithIndex = "//th[contains(text(),'Phases')]/following::input[${index}]";

        //adding 
        private By lblParticularsOne = By.XPath("(//div[@class='body-title-content']/p[@class='p-element property_value'])[1]");
        private By lblParticularsTwo = By.XPath("(//div[@class='body-title-content']/p[@class='p-element property_value'])[2]");
        private By lblParticularsThree = By.XPath("(//div[@class='body-title-content']/p[@class='p-element property_value'])[3]");
        private By formulaSpan = By.XPath("//span[normalize-space()='open(Dec 31, 2018)']");
        public Boolean isSelectACellDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblSelectACell, "is Select A Cell Displayed");

        }

        public Boolean isFXDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblFX, "is FX image Displayed");

        }

        public Boolean isPhasesDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblPhases, "is PhasesDisplayed");

        }

        public Boolean isMapPhasesDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblMapPhases, "is MapPhases Displayed");

        }

        public Boolean isParticularsDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblParticulars, "is Particulars Displayed");

        }

        public Boolean isMapPhaseSetsDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblMapPhaseSets, "is MapPhaseSets Displayed");

        }

        public void clickOnConfigurePhaseFormulasToggle()
        {
            commonMethod.WaitUntilElementClickable(driver, tglConfigurePhaseFormulas);
            //adding hover also 
            commonMethod.mouseHover(driver, tglConfigurePhaseFormulas);
            commonMethod.clickElement(driver, tglConfigurePhaseFormulas, "Clicked Configure Phase Formulas Toggle");

        }

        public Boolean isFxFormulaDisplayed()
        {
            return commonMethod.checkElementEnabled(driver, lblFxFormula, "is FxFormula Displayed");

        }

        public String getMapPhasesStartDateText()
        {
            return commonMethod.getElementText(driver, lblMapPhasesStartDate, " get Map Phases Start Date Text");
        }
        public String getMapPhasesEndDateText()
        {
            return commonMethod.getElementText(driver, lblMapPhasesEndDate, " get Map Phases End Date Text");
        }


        public void clickOnPhaseSet(String phaseName)
        {

            Thread.Sleep(2000);
            commonMethod.clickElement(driver, By.XPath(phaseSetName.Replace("${phaseName}", phaseName)), "click on " + phaseName + " Phase set");

        }


        public List<String> getLineItemList()
        {
            commonMethod.explicitWaitByVisibility(driver, lblLineItemList);
            return commonMethod.getListElements(driver, lblLineItemList, "Get Line Item List");
        }

        public Boolean isDefaultMapPhaseSetDisplayed(String mapPhaseName)
        {

            bool result = false;

            for (int i = 1; i <= 4; i++)
            {
                //updating the function
                //if (commonMethod.checkElementEnabled(driver, By.XPath(mapPhaseSetName.Replace("${phaseName}", mapPhaseName).Replace("${index}", i.ToString())), "is DefaultMapPhaseSet Displayed"))
                //{
                //    result = true;

                //}
                if (commonMethod.checkElementEnabled(driver, By.XPath(mapPhaseSetName.Replace("${phaseName}", mapPhaseName).Replace("${Index}", i.ToString())), "is DefaultMapPhaseSet Displayed"))
                {
                    result = true;

                }
            }

            return result;

        }

        public Boolean isMapPhaseSetDisplayed(String mapPhaseName, String index)
        {
            //updating this
            return commonMethod.checkElementEnabled(driver, By.XPath(mapPhaseSetName.Replace("${phaseName}", mapPhaseName).Replace("${Index}", index)), "is MapPhaseSet Displayed");

            //  return commonMethod.checkElementEnabled(driver, mapPhaseSetName, "is MapPhaseSet Displayed");

        }

        public Boolean isPreviewSectionDisplayed(String lineItem)
        {
            return commonMethod.checkElementEnabled(driver, By.XPath(lblPreviewSection.Replace("${lineItem}", lineItem)), "is PreviewSection Displayed");

        }

        public Boolean isCustomAttributePresent(String attributeName)
        {
            return commonMethod.checkElementPresent(driver, By.XPath(customAttributeName.Replace("${attributeName}", attributeName)), "is CustomAttribute Present");

        }


        public void clickOnCustomAttribute(String attributeName)
        {

            commonMethod.clickElement(driver, By.XPath(customAttributeName.Replace("${attributeName}", attributeName)), "click on " + attributeName + " attribute name");

        }

        public Boolean isHighlightedAttributePresent()
        {
            return commonMethod.checkElementPresent(driver, phaseHighlighted, "is Highlighted Attribute Present");

        }

        public string getAttributeAlertText1()
        {
            return commonMethod.getElementText(driver, attributeAlertText1, "Get Attribute Alert Text 1");

        }

        public string getAttributeAlertText2()
        {
            return commonMethod.getElementText(driver, attributeAlertText2, "Get Attribute Alert Text 2");

        }

        public void clickPhaseField()
        {
            commonMethod.WaitUntilElementClickable(driver, lblPhaseField);
            commonMethod.clickElement(driver, lblPhaseField, "clickPhaseField");
        }

        public void clickPhaseField2()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPhaseField2);
            commonMethod.clickElement(driver, lblPhaseField2, "clickMapPhaseDropDown");
        }

        public void clickTerminalYearField()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTerminalYearField);
            commonMethod.clickElement(driver, lblTerminalYearField, "clickTerminalYearField");

        }

        public void enterTerminalYearValue(string strOperator)
        {
            commonMethod.explicitWaitByVisibility(driver, lblTerminalYearField);
            commonMethod.enterKeysFormula(driver, lblTerminalYearField, strOperator, "enterTerminalYearValue");
            
            driver.FindElement(lblTerminalYearField).SendKeys(Keys.Enter);
        }

        public void clickLineItemPhaseField(string lineItemName, int index)
        {


            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName)));
            commonMethod.clickElement(driver, By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName)), "clickPhaseField");

            Thread.Sleep(2000);

            driver.FindElement(By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName))).SendKeys(Keys.Control + Keys.Space);

            commonMethod.clickElementsByIndex(driver, lblAttribute, index, "selectAttribute");


        }

        public void enterValuesInPhaseField(string lineItemName, string value)
        {

            Thread.Sleep(2000);
            commonMethod.WaitUntilElementClickable(driver, By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName)));
            commonMethod.clickElement(driver, By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName)), "clickPhaseField");

            Thread.Sleep(2000);

            commonMethod.enterKeysFormula(driver, By.XPath(lblLineItemPhaseField.Replace("${lineItemName}", lineItemName)), value, "enterPhaseFieldValue");


        }

        public void enterValuesInPhaseField2(string lineItemName, string value)
        {

            Thread.Sleep(2000);

            commonMethod.WaitUntilElementClickable(driver, By.XPath(lblLineItemPhaseField2.Replace("${lineItemName}", lineItemName)));
            commonMethod.clickElement(driver, By.XPath(lblLineItemPhaseField2.Replace("${lineItemName}", lineItemName)), "clickPhaseField");

            Thread.Sleep(2000);

            commonMethod.enterKeysFormula(driver, By.XPath(lblLineItemPhaseField2.Replace("${lineItemName}", lineItemName)), value, "enterPhaseFieldValue");


        }

        public void clickChevronDownPhaseField(string lineItemName, int index)
        {


            commonMethod.clickElementsByIndex(driver, By.XPath(icnChevronDownPhaseField.Replace("${lineItemName}", lineItemName)), index, "clickChevronDownPhaseField");


        }

        public void clickRevenuePhaseField()
        {
            commonMethod.explicitWaitByVisibility(driver, lblRevenuePhaseField);
            commonMethod.clickElement(driver, lblRevenuePhaseField, "clickRevenuePhaseField");

        }

        public void enterRevenuePhaseValue(string strOperator)
        {
            commonMethod.explicitWaitByVisibility(driver, lblRevenuePhaseField);
            commonMethod.enterKeysFormula(driver, lblRevenuePhaseField, strOperator, "enterRevenuePhaseValue");
            driver.FindElement(lblRevenuePhaseField).SendKeys(Keys.Enter);
        }



        public void openAttributePopup()
        {
           // commonMethod.explicitWaitByVisibility(driver, lblPhaseField);
            commonMethod.clickElement(driver, lblPhaseField, "openAttributePopup");
            //Actions actions = new Actions(driver);

            driver.FindElement(lblPhaseField).SendKeys(Keys.Control + Keys.Space);
            /*actions.KeyDown(Keys.Control)
                       .KeyDown(Keys.Space).Build().Perform();*/
        }

        public void selectAttribute(int index)
        {
            commonMethod.clickElementsByIndex(driver, lblAttribute, index, "selectAttribute");
        }

        public void selectYear()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectYear);
            commonMethod.clickElement(driver, lblSelectYear, "selectYear");
        }

        public void selectSpecificYear()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectSpecificYear);
            commonMethod.clickElement(driver, lblSelectSpecificYear, "selectSpecificYear");
        }

        public void selectMonth()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectMonth);
            commonMethod.clickElement(driver, lblSelectMonth, "selectMonth");
        }

        public void selectSpecificMonth()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectSpecificMonth);
            commonMethod.clickElement(driver, lblSelectSpecificMonth, "selectSpecificMonth");
        }

        public void selectSpecificYear2()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectSpecificYear2);
            commonMethod.clickElement(driver, lblSelectSpecificYear2, "selectSpecificYear");
        }

        public void enterOperator(string strOperator)
        {
            commonMethod.explicitWaitByVisibility(driver, lblPhaseField);
            commonMethod.enterKeysFormula(driver, lblPhaseField, strOperator, "enterOperator");
        }

        public void enterOperator2(string strOperator)
        {
            commonMethod.explicitWaitByVisibility(driver, lblPhaseField2);
            commonMethod.enterKeysFormula(driver, lblPhaseField2, strOperator, "enterOperator");
        }

        public void selectSecondAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSecondAttribute);
            commonMethod.clickElement(driver, lblSecondAttribute, "selectSecondAttribute");
        }

        public void selectNextYear()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSelectNextYear);
            commonMethod.clickElement(driver, lblSelectNextYear, "selectNextYear");
        }

        public void selectThirdAttribute()
        {
            commonMethod.explicitWaitByVisibility(driver, lblThirdAttribute);
            commonMethod.clickElement(driver, lblThirdAttribute, "selectThirdAttribute");
        }

        public void selectCustomYear()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCustomSelectYear);
            commonMethod.clickElement(driver, lblCustomSelectYear, "selectCustomYear");
        }

        public void fillCustomOffsetField(string strOperator)
        {
            commonMethod.explicitWaitByVisibility(driver, enterCustomYear);
            commonMethod.enterKeys3(driver, enterCustomYear, strOperator, "fillCustomOffsetField");
        }

        public void clickApplyCustomOffsetField()
        {
            commonMethod.explicitWaitByVisibility(driver, lblApplyCustomOffsetField);
            commonMethod.clickElement(driver, lblApplyCustomOffsetField, "clickApplyCustomOffsetField");
        }

        public void clearFormula()
        {
            commonMethod.WaitUntilElementClickable(driver, lblPhaseField);
            commonMethod.clearText2(driver, lblPhaseField, "clearFormula");
        }

        public void clearTerminalYearFormula()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTerminalYearField);
            commonMethod.clearText2(driver, lblTerminalYearField, "clearTerminalYearFormula");
        }

        public String getPhaseFormulaStartDateText()
        {

            return commonMethod.getElementText(driver, phaseFormulaStartDate, "Get Phase formulaStartDateText");

        }

        public String getPhaseFormulaEndDateText()
        {

            return commonMethod.getElementText(driver, phaseFormulaEndDate, "Get Phase formulaEndDateText");

        }

        public void clickPhaseFieldByIndex(int index)
        {
            commonMethod.clickElementsByIndex(driver, lblPhaseFields, index, "clickPhaseField");
        }

        public void enterOperatorByIndex(int index, string strOperator)
        {
            commonMethod.enterKeys4(driver, lblPhaseFields, index, strOperator, "enterOperator in PhaseField");
        
        }

        public void doubleClickPhaseFieldByIndex(int index)
        {
            commonMethod.doubleClickElementsByIndex(driver, lblPhaseFields, index, "doubleClickPhaseField");
        }

        public void openAttributePopup1(string val)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblPhaseFieldWithIndex.Replace("${index}", val)));


            commonMethod.clickElement(driver, By.XPath(lblPhaseFieldWithIndex.Replace("${index}", val)), "openAttributePopup");
            //Actions actions = new Actions(driver);

            driver.FindElement(By.XPath(lblPhaseFieldWithIndex.Replace("${index}", val))).SendKeys(Keys.Control + Keys.Space);
            /*actions.KeyDown(Keys.Control)
                       .KeyDown(Keys.Space).Build().Perform();*/
        }
        public void enterOperatorWithIndex(String val, string strOperator)
        {
            commonMethod.enterKeysFormula(driver, By.XPath(lblPhaseFieldWithIndex.Replace("${index}", val)), strOperator, "enterOperator");
        }
        //adding a new one

        public List<String> getLineItemList2()
        {
            commonMethod.explicitWaitByVisibility(driver,lblLineItemList2);
            return commonMethod.getListElements(driver, lblLineItemList2, "Get Line Item List");
        }
        public void pressEnterKeyOnLabelPhaseField()
        {
         
            driver.FindElement(lblPhaseField).SendKeys(Keys.Enter);
        }
        public String getFormulaPageParticularsOneLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsOne);
            return commonMethod.getElementsText(driver, lblParticularsOne);
        }
        public String getFormulaPageParticularsTwoLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsTwo);
            return commonMethod.getElementsText(driver, lblParticularsTwo);
        }
        public String getFormulaPageParticularsThreeLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsThree);
            return commonMethod.getElementsText(driver, lblParticularsThree);
        }
        public bool checkFormulaDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, formulaSpan, "Checking open(Dec 31, 2018) is present or not");
        }
    }

}
