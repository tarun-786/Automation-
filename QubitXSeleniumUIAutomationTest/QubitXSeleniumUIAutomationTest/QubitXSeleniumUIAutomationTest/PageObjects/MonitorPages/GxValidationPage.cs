
using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxValidationPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxValidationPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By icnAddValidation = By.XPath("//div[@class='large tertiary']");
        private By txtValidationFormula = By.XPath("//input[contains(@class,'mat-autocomplete-trigger mat-chip-input')]");
        private By lstTemplateButtons = By.XPath("//div[@class='large tertiary']");
        private By btnExpand = By.XPath("//button[@class='p-ripple p-element p-button p-component p-button-icon-only p-button-rounded p-button-text p-button-plain']");
        private By lstFilters = By.XPath("//span[@class='ml-1']//div[@class='s73-icon']");
        private By lstvalueRadioButtons = By.XPath("//span[@class='mat-radio-container']");
        private By txtValidationValue = By.XPath("(//input[contains(@class,'mat-input-element mat-form-field-autofill-control ')])[3]");
        private By btnSave = By.XPath("//div[@class='medium primary']");
        private By imgCancel = By.XPath("//div[@class='layer-heading1 ng-star-inserted']/img");
        private By lblPortfolio = By.XPath("//li[text()=' Portfolio ']");
        private By txtAttibute = By.XPath("(//input[@role='combobox'])[9]");
        private By rdoAttribute = By.XPath("//span[@class='mat-radio-outer-circle']");
        private By drpFiledLabling = By.Id("text-container");
        private By imgClose = By.XPath("//span[@class='close-icon'][last()]");
        private By lblAttribute = By.XPath("(//span[@class='mat-tooltip-trigger'])[1]");
        private By txtFirstAttribute = By.XPath("(//div[@class='align-items-center body-content d-flex systemSelectedColor'])[1]");
        private By imgAttributeClose = By.XPath("(//img[@src='./close_black.svg'])[2]");
        private By txtSecondAttribute = By.XPath("(//div[@class='align-items-center body-content d-flex systemSelectedColor'])[2]");
        private By imgSecondAttributeClose = By.XPath("(//img[@src='./close_black.svg'])[3]");
        private By txtThirdAttribute = By.XPath("(//div[@class='align-items-center body-content d-flex systemSelectedColor'])[3]");
        private By imgThirdAttributeClose = By.XPath("(//img[@src='./close_black.svg'])[4]");
        private By txtFourthAttribute = By.XPath("(//div[@class='align-items-center body-content d-flex systemSelectedColor'])[4]");
        private By imgFourthAttributeClose = By.XPath("(//img[@src='./close_black.svg'])[5]");
        private By lblCell = By.Id("row1col1");
        private By lblEqualsCondition = By.XPath("(//span[text()='Equal to'])[1]");
        private By lblCondionCurrency = By.XPath("(//p[@class='m-0 ng-star-inserted'])[3]/span");
        private By lblHighlightCellsCondition = By.XPath("(//div[@class='d-flex ng-star-inserted']/p)[1]");
        private By lblValue = By.XPath("(//span[@mattooltipclass='newTooltipUI below'])[1]");
        private By txtRightClick = By.XPath("(//input[@type='text'])[1]");
        private By txtAttributeCell = By.XPath("(//input[@type='text'])[3]");
        private By lblHome = By.XPath("//li[@class='home-tab']");
        private By txtFivthAttibute = By.XPath("(//input[@role='combobox'])[5]");
        private By txtSixthAttibute = By.XPath("(//input[@role='combobox'])[6]");
        private By txtNinthAttibute = By.XPath("(//input[@role='combobox'])[9]");
        private By txtTenthAttibute = By.XPath("(//input[@role='combobox'])[10]");
        private By lblJunFirstValue = By.XPath("(//div[@class='body-content comment-list']/span)[1]");
        private By lblJunSecondValue = By.XPath("(//div[@class='body-content comment-list']/span)[8]");
        private By lblJunThirdValue = By.XPath("(//div[@class='body-content comment-list']/span)[15]");
        private By lblTotalValue = By.XPath("(//strong[@class='ng-star-inserted'])[2]");
        private By icnHighlighter = By.XPath("(//div[@class='mat-tooltip-trigger table-sidebar-tooltip left'])[1]");
        private By icnClose = By.XPath("//span[@class='close-icon']");
        private By icnEdit = By.XPath("(//div[@class='large secondary'])[1]");
        private By icnStartDateCalender = By.XPath("(//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right'])[1]");
        private By icnRightArrow = By.XPath("(//div[@class='small tertiary']//i-tabler[@class='itabler-icon'])[2]");
        private By icnLeftArrow = By.XPath("(//div[@class='small tertiary']//i-tabler[@class='itabler-icon'])[1]");
        private By btnOk = By.XPath("//div[text()='OK']");
        private By rdoEbita = By.XPath("//span[text()=' EBITDA ']");

        public void clickOnAddValidationButton()
        {
            commonMethod.explicitWaitByVisibility(driver, icnAddValidation);
            commonMethod.clickElement(driver, icnAddValidation, "Click on Addvalidation button");
        }
        public void enterValidationFormula(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationValue);
            commonMethod.enterKeys(driver, txtValidationValue, text, "Entered Version name");

        }
        public void enterFormula(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationFormula);
            commonMethod.clickElements(driver, txtValidationFormula, "Click on txtFormula button");
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtValidationFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterTestFormula(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationFormula);
            commonMethod.clickElements(driver, txtValidationFormula, "Click on txtFormula button");
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtValidationFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterFormulaBased(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationFormula);
            driver.FindElement(txtValidationFormula).SendKeys(Keys.ArrowLeft);

            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtValidationFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterLeftFormulaBased(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationFormula);
            driver.FindElement(txtValidationFormula).SendKeys(Keys.ArrowLeft);
            Thread.Sleep(2000);
            driver.FindElement(txtValidationFormula).SendKeys(Keys.ArrowRight);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtValidationFormula, text, "Entered enterFormula name");
            Thread.Sleep(4000);

        }
        public void enterFormulaBasedValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtValidationFormula);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtValidationFormula, text, "Entered enterFormula name");

        }
        public void clickOnEditButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 1, "Click on Edit button");
        }
        public void clickOnDeleteButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTemplateButtons);
            commonMethod.clickElementsByIndex(driver, lstTemplateButtons, 2, "Click on Delete button");
        }
        public void clickOnExpandButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnExpand);
            commonMethod.clickElement(driver, btnExpand, "Click on btnExpand button");
        }
        public void clickOnAttributesFilterButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilters);
            commonMethod.clickElement(driver, lstFilters, "Click on lstFilters button");
        }
        public void clickOnFormulaRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lstvalueRadioButtons);
            commonMethod.clickElementsByIndex(driver, lstvalueRadioButtons, 1, "Click on Formula button");
        }
        public void clickOnSaveButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Click on clickOnSaveButton button");
        }
        public void clickOnCancelImage()
        {
            commonMethod.explicitWaitByVisibility(driver, imgCancel);
            commonMethod.clickElement(driver, imgCancel, "Click on clickOnCancelImage button");
        }
        public void clickOnPortfolioLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPortfolio);
            commonMethod.clickElement(driver, lblPortfolio, "Click on clickOnPortfolio Label");
        }
        public void entertAttibuteName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtAttibute);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtAttibute, text, "Entered enter Attrinute name");

        }
        public void clickOnAttributeRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, rdoAttribute);
            commonMethod.clickElement(driver, rdoAttribute, "Click on clickOnAttributeRadioButton Label");
        }
        public void clickOnFiledLablingDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFiledLabling);
            commonMethod.clickElement(driver, drpFiledLabling, "Click on clickOnFiledLablingDropdown Label");
        }
        public void clickOnCloseImage()
        {
            commonMethod.explicitWaitByVisibility(driver, imgClose);
            commonMethod.clickElement(driver, imgClose, "Click on clickOnCloseImage Label");
        }
        public String getAttributeText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAttribute);
            return commonMethod.getElementText(driver, lblAttribute, "Get getAttributeText Text");
        }
        public void clickOnFirstAttributeCancelIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, txtFirstAttribute);
            commonMethod.mouseHover(driver, txtFirstAttribute);
            commonMethod.clickElement(driver, imgAttributeClose, "Click on clickOnCloseImage Label");
        }
        public void clickOnSecondAttributeCancelIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, txtSecondAttribute);
            commonMethod.mouseHover(driver, txtSecondAttribute);
            commonMethod.clickElement(driver, imgAttributeClose, "Click on clickOnSecondAttributeCancelIcon Label");
        }
        public void clickOnThirdAttributeCancelIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, txtThirdAttribute);
            commonMethod.mouseHover(driver, txtThirdAttribute);
            commonMethod.clickElement(driver, imgAttributeClose, "Click on clickOnThirdAttributeCancelIcon Label");
        }
        public void clickOnFourthAttributeCancelIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, txtThirdAttribute);
            commonMethod.mouseHover(driver, txtThirdAttribute);
            commonMethod.clickElement(driver, imgAttributeClose, "Click on clickOnFourthAttributeCancelIcon Label");
        }
        public void MouseoverOnCell()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCell);
            commonMethod.mouseHover(driver, lblCell);
            //return commonMethod.getElementText(driver, lblEqualsCondition, "Get getCellValidationText Text");
        }
        public void clickOnCell()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCell);
            commonMethod.mouseHover(driver, lblCell);
            commonMethod.clickElement(driver, lblCell, "Click on clickOnCell Label");
        }
        public String getCondionCurrencyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCell);
            commonMethod.mouseHover(driver, lblCell);
            return commonMethod.getElementText(driver, lblCondionCurrency, "Get getCondionCurrencyText Text");
        }
        public String getHighlightCellsConditionText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblHighlightCellsCondition);
            return commonMethod.getElementText(driver, lblHighlightCellsCondition, "Get getHighlightCellsConditionText Text");
        }
        public String getgreaterThanValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblValue);
            return commonMethod.getElementText(driver, lblValue, "Get getHighlightCellsConditionText Text");
        }

        public void rightClickOnCell()
        {
            commonMethod.explicitWaitByVisibility(driver, txtRightClick);
            commonMethod.mouseHover(driver, txtRightClick);
            commonMethod.clickElement(driver, txtRightClick, "Click on rightClickOnCell Label");
        }
        public void enterAttributeCellValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtAttributeCell);
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, txtAttributeCell, "Click on rightClickOnCell Label");
            Thread.Sleep(2000);
            commonMethod.clearText(driver, txtAttributeCell, "Click on rightClickOnCell Label");
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtAttributeCell, text, "Entered enterFormula name");
        }
        public void clickOnHomeTab()
        {
            commonMethod.explicitWaitByVisibility(driver, lblHome);
            commonMethod.clickElement(driver, lblHome, "Click on clickOnHomeTab Label");
        }
        public void entertNinthAttibuteName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtNinthAttibute);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtNinthAttibute, text, "Entered enter Attrinute name");

        }
        public void entertTenthAttibuteName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtTenthAttibute);
            Thread.Sleep(2000);
            commonMethod.fileUpload(driver, txtTenthAttibute, text, "Entered enter Attrinute name");

        }
        public String getJunFirstValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblJunFirstValue);
            return commonMethod.getElementText(driver, lblJunFirstValue, "Get getJunFirstValueText Text");
        }
        public String getJunSecondValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblJunSecondValue);
            return commonMethod.getElementText(driver, lblJunSecondValue, "Get getJunSecondValueText Text");
        }
        public String getJunThirdValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblJunThirdValue);
            return commonMethod.getElementText(driver, lblJunThirdValue, "Get getJunThirdValueText Text");
        }
        public String getTotalValueText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTotalValue);
            return commonMethod.getElementText(driver, lblTotalValue, "Get getTotalValueText Text");
        }
        public void clickOnHighlighterIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnHighlighter);
            commonMethod.clickElement(driver, icnHighlighter, "Click on clickOnHighlighterIcon Label");
        }
        public void clickOnCloseIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnClose);
            commonMethod.clickElement(driver, icnClose, "Click on clickOnCloseIcon Label");
        }
        public void clickOnEditIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEdit);
            commonMethod.clickElement(driver, icnEdit, "Click on clickOnEditIcon Label");
        }
        public void clickOnStartDateCalenderIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnStartDateCalender);
            commonMethod.clickElement(driver, icnStartDateCalender, "Click on clickOnStartDateCalenderIcon");
            commonMethod.clickElement(driver, icnRightArrow, "Click on clickOnStartDateCalenderIcon");
        }
        public void clickOnMonthCalenderIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnLeftArrow);
            commonMethod.clickElement(driver, icnLeftArrow, "Click on clickOnStartDateCalenderIcon");

        }
        public void clickOnOkButton()
        {
            commonMethod.explicitWaitByVisibility(driver, icnLeftArrow);
            commonMethod.clickElement(driver, btnOk, "Click on clickOnStartDateCalenderIcon");

        }
        public void clickOnEbitaRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, rdoEbita);
            commonMethod.clickElement(driver, rdoEbita, "Click on clickOnEbitaRadioButton");

        }


    }
}
