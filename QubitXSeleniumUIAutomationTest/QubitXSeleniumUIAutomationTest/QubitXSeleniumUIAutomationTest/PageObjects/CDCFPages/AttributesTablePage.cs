using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class AttributesTablePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public AttributesTablePage(IWebDriver driver) => this.driver = driver;

        private By dltSecondLineItemName = By.XPath("//tbody/tr[2]/td[1]");
        //updating btnDeleteRowItemXpath using normalized-space
        private By btnDeleteRowItem = By.XPath("//span[normalize-space()='Delete Cashflow Line']");
        //updating this btnCancel also using normalize -space
        private By btnCancel = By.XPath("//button[normalize-space()='Cancel']");
        // private By lblLineItem = By.XPath("(//p[@class='p-element property_value'])[4]/parent::div");
        //updated the xpath by changing tag from p to td 
        private By lblLineItem = By.XPath("(//td[@class='p-element property_value'])[3]/parent::div]");
        private By txtLineItem = By.XPath("//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-fields p-filled ng-star-inserted']");
        //channging xpath of txtName as its class attribute is slightly changed
        private By txtName = By.XPath("//input[@class='p-inputtext p-component p-element confirmText ng-pristine ng-valid ng-touched']");
        // private By msgDeleteSuccessfull = By.XPath("//div[text()='Deleted line item successfully.']");
        //updating its xpath as the tag name used is different
        private By msgDeleteSuccessfull = By.XPath("//p[normalize-space()='Deleted line item successfully.']");

        private By txtDeleteField = By.XPath("//input[@aria-describedby='name-help']");
        private By btnYesDelete = By.XPath("//button[@class='confirm']");
        private By drpGravitonX = By.XPath("//span[text()='Graviton X Data Input']");
        private By drpGxHistorial = By.XPath("//div[@id='gxHistorical']");
        private By lblOption = By.XPath("//li[@class='p-ripple p-element p-dropdown-item p-highlight p-focus']");
        private By drpGxProjected = By.XPath("//div[@id='gxProjected']");
        private By lblprojectedOption = By.XPath("//li[@class='p-ripple p-element p-dropdown-item p-focus']");
        private By lblAttributeTableHeader = By.XPath("(//th[@class='header-title historicalYear ng-star-inserted'])[last()]");
        private By lblFirstLineItemOption = By.XPath("//tbody/tr[1]/td[2]");
        /*private By lblchangeLineItem = By.XPath(
            "//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-fields ng-star-inserted p-filled']");
*/
        //private By lblchangeLineItem = By.XPath("//tbody/tr[2]/td[2]/descendant::input");

        private By lblchangeLineItemTxt = By.XPath("//tbody/tr[2]/td[2]/descendant::span");


        private By txtLineItemField = By.XPath("//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-fields ng-star-inserted']");
        //updated
        private By txtSecondChangeLineItem = By.XPath("//tbody/tr[2]/td[3]");

        private String lineItemLocator = "//tbody/tr[${row}]/td[${column}]";
        private String changeLineItem = "//tbody/tr[${row}]/td[${column}]/descendant::input";

        private String fxLineItemText = "//span[contains(text(),'${formula}')]/parent::div/descendant::span[text()='${lineItem}']";
       

        
        private By txtThirdChangeLineItem = By.XPath("//tbody/tr[2]/td[3]");
        private By txtForthChangeLineItem = By.XPath("//tbody/tr[2]/td[4]");
        private By txtFivthChangeLineItem = By.XPath("//tbody/tr[2]/td[5]");
        private By txtSixthChangeLineItem = By.XPath("//tbody/tr[2]/td[6]");
        private By txtSeventhChangeLineItem = By.XPath("//tbody/tr[2]/td[7]");
        private By txtEightChangeLineItem = By.XPath("//tbody/tr[2]/td[8]");
        private By txtNinthChangeLineItem = By.XPath("//tbody/tr[2]/td[9]");
        private By icnDot = By.XPath("//tbody/tr[3]/td[1]/p-celleditor[1]/div[1]/span[1]/i[1]");
        //  private By lblOutSideTheTable = By.XPath("//p-dropdown[@placeholder='Currency']");
        //updating this 
        private By lblOutSideTheTable = By.XPath("//footer[@class='footer_container ng-star-inserted']");





        private By lblSumOfPresentValuesFromDiscretePeriod = By.XPath("//p[contains(text(),'Sum of Present Values from Discrete Period')]/preceding-sibling::h2");

        private By lblSumOfTotalEquityValue = By.XPath("//p[contains(text(),'Total Equity Value')]/preceding-sibling::h2");

        private By lblSumOfTotalEnterpriseValue = By.XPath("//p[contains(text(),'Total Enterprise Value')]/preceding-sibling::h2");

        private By lblSumOfTotalDiscountedTerminalValue = By.XPath("//p[contains(text(),'Discounted Terminal Value')]/preceding-sibling::h2");

        private By lblSumOfIRRValue = By.XPath("//p[contains(text(),'IRR')]/preceding-sibling::h2");

        private By lblSumOfNPVValue = By.XPath("//p[contains(text(),'Net Present Value')]/preceding-sibling::h2");

        private By lblSumOfTotalEquityValueForEnterpriseOption = By.XPath("//p[contains(text(),'Total Equity Value')]/preceding-sibling::div/descendant::h2");

        private By lblSumOfTotalEnterpriseValueForEquityOption = By.XPath("//p[contains(text(),'Total Enterprise Value')]/preceding-sibling::div/descendant::h2");

        private By lblValidateValue = By.XPath("//div[@class='p-element summary_card ng-star-inserted']//h2[contains(text(),'USD 6,992,158.8')]");

        private By lblValidateSumOfPresentValuesFromDiscretePeriod = By.XPath("//div[@class='p-element summary_card']//h2[contains(text(),'USD 413,747.4')]");
        private By lblValidateEquitySumOfPresentValuesFromDiscretePeriod = By.XPath("//div[@class='p-element summary_card']//h2[contains(text(),'USD 413,747.4')]");


        //dcf Summary table
        private By lblYearEndDate = By.XPath("//tbody/tr[2]//td[2]");
        private By lblPartialPeriod = By.XPath("//tbody/tr[3]//td[2]");
        private By lblEndingYearConvention = By.XPath("//tbody/tr[4]//td[2]");


        private By lblDcfSummaryTableYearEndDateValue = By.XPath("//tbody/tr[3]//td[2]");
        private By lblDcfSummaryPartialPeriodValue = By.XPath("//tbody/tr[4]//td[2]");
        private By lblDcfSummaryEndingYearConventionValue = By.XPath("//tbody/tr[5]//td[2]");

        private By lblDcfSummaryPresentValueOfDiscreteCashFlow = By.XPath("//tbody/tr[6]//td[7]");


        private By fxFormula = By.XPath("//span[contains(text(),'Close(Dec 31, 2020) + 100')]");

        //private String qxLineItem = "//td[text()='Qx']/following-sibling::td[text()='${lineItemName} ']";
        private String qxLineItem = "//div[@class='line-details']/h4[normalize-space()='${lineItemName}']";

        //private By strikeOutHeader = By.XPath("//th[2]");
        //Changed the xpath of this because th[2] were 3 of the elements present, was not a unique locator
        private By strikeOutHeader = By.XPath("//tr[@class='table-header-row ng-star-inserted']/th[2]");

        private By grayshColorHeader = By.XPath("//th[3]");

        private By lblCompleteValue = By.XPath("//h5[contains(text(),'USD 200.0')]");

        private By lblAttributeTableHeaderYTDText = By.XPath("//th[contains(text(),'Mar 31, 2018 (YTD)')]");

        private By lineItemSourceElement = By.XPath("//tbody/tr[2]/td[1]");
        private By lineItemTargetElement = By.XPath("//tbody/tr[3]/td[1]");

        private By terminalValueList = By.XPath("//div[@class='p-tooltip-text']/descendant::p");

        private By terminalValueList2 = By.XPath("//div[@class='p-tooltip-text']/descendant::h6");

        private By updateSecondLineItem = By.XPath("//tbody/tr[2]/td[1]/descendant::input");
        private By updateThirdLineItem = By.XPath("//tbody/tr[3]/td[1]/descendant::input");
        //adding one locatort 
        private By updateTxtSecondLineItemValue = By.XPath("//tbody/tr[2]/td[3]/descendant::input");
        //  private By updatedAttributeTableHeader = By.XPath("//th[contains(text(),'Dec 16, 2027')]");
        private By updatedAttributeTableHeader = By.XPath("//th/div/span[contains(text(),'Dec 16, 2027')]");
        private By phasePreviewStartDate = By.XPath("//h5[contains(text(),'Preview')]/following::span[contains(text(),'Oct 31, 2015')]");


        private By phasePreviewEndDate = By.XPath("//h5[contains(text(),'Preview')]/following::span[contains(text(),'Dec 16, 2027')]");

        private By lblPartialPeriodHeader = By.XPath("//th[contains(text(),'Mar 31, 2018 (YTD)')]");

        // private By lblAttributeTableFirstYearHeader = By.XPath("(//th[2])[1]");
        //updating its xpath 
        private By lblAttributeTableFirstYearHeader = By.XPath("(//tr[2]/th[2])[1]");

        // private By lblAttributeTableFirstYearHeaderWithTotalsColumn = By.XPath("(//th[3])[1]");
        private By lblAttributeTableFirstYearHeaderWithTotalsColumn = By.XPath("(//tr)[2]/th[3]/descendant::span");

        //  private By lblAttributeTableLastYearHeader = By.XPath("(//th[last()])[1]");
        //updating its xpath
        private By lblAttributeTableLastYearHeader = By.XPath("(//tr[2]/th[last()])[1]/descendant::span");

        private By dcfSummaryTableValues = By.XPath("//td");

        private By dcfSummaryTableHeaderValues = By.XPath("//th");
        //update xpath
       // private By attributeLineItems = By.XPath("//p[@class='p-element property_value']");
        private By attributeLineItems = By.XPath("//div[@class='re-order-and-name-section']/descendant::td");

        private By lstOPenLineItem = By.Id("BV2_1");
        private By lblTotalEquityValue = By.XPath("//p[text()='Total Equity Value']/parent::div/h2");
        private By lblIRRValue = By.XPath("//p[text()='Internal Rate of Return (IRR)']/parent::div/h2");
        private By lblNetPresentValue = By.XPath("//p[text()='Net Present Value']/parent::div/h2");
        private By lblTotalEnterpriseValue = By.XPath("//p[text()='Total Enterprise Value']/parent::div//h2");


        ///////////////

        private By msgLineItemError = By.XPath("//div[text()='Please select/assign a version in GravitonX for Projected']");
        //private By msgLineItemWithGivenNameAlreadyExists = By.XPath("//div[text()='Line Item with given Name already exists.']");
        //updated the xpath of this 
        private By msgLineItemWithGivenNameAlreadyExists = By.XPath("//div[@class='toast-content']/p[normalize-space(text()=' Line Item with given Name already exists.')]");
        private By txtLineItemCell = By.XPath("(//td[@class='p-element p-editable-column ng-star-inserted'])[1]");
        //updating using normalize-space
        private By lblDrillDown = By.XPath("//span[normalize-space()='Drill down']");
        private By lblDrillDownPopup = By.XPath("//div[@class='sBarTitle ng-star-inserted']");
        private By btnManagePhaseCancel = By.XPath("//span[text()='Cancel']");
        private By lblSecondLineItemOption = By.XPath("//td[contains(text(),'Qx')]/following::td[contains(text(),'Cost of Goods Sold')]");
        private By lblThirdLineItemOption = By.XPath("//td[contains(text(),'Qx')]/following::td[contains(text(),'Gross Profit Margin')]");
        private By lblSecondLineItemName = By.XPath("//tbody/tr[2]/td[1]/p-celleditor");
        private By lblThirdLineItemName = By.XPath("//tbody/tr[3]/td[1]/p-celleditor");
        private By adjustmentFooter = By.XPath("//div[@class='adjustment_footer']");

        private By adjustmentCashValue = By.XPath("(//span[@class='p-element body_value'])[1]");

        private By adjustmentDebtValue = By.XPath("(//span[@class='p-element body_value'])[2]");
        private By addItemDropdown = By.XPath("//img[@class='ng-star-inserted']/parent::td");

        //adding a new locator 
        private By lblLifeOfProject = By.XPath("//label[@class='menu_item_title']");

        private By attributeHeaderYears = By.XPath("//th[contains(@class,'header-title')]/div/span");

        private By drpFilterLineItems = By.XPath("(//div[@class='p-dropdown p-component p-inputwrapper'])[last()]");
        private By drp73Monitor = By.XPath("//li[contains(@class,'p-ripple p-element p-dropdown-item')][normalize-space()='73 Monitor']");
        private By drp73Value = By.XPath("//li[contains(@class,'p-ripple p-element p-dropdown-item')][normalize-space()='73 Value']");
        //public void openAddItemDropDown()
        //{
        //    Actions actions = new Actions(driver);
        //    actions.KeyDown(Keys.LeftShift)
        //           .SendKeys("@")
        //           .KeyUp(Keys.LeftShift)
        //           .Build()
        //           .Perform();
        //}
        public void openAddItemDropDown()
        {
            commonMethod.WaitUntilElementClickable(driver, addItemDropdown);
            commonMethod.clickOnElement(driver, addItemDropdown,"Opening add Item Dropdown");
        }

        public String getLineItemErrorToastText()
        {
            commonMethod.fluentWaitByVisibility(driver, msgLineItemError);
            return commonMethod.getElementText(driver, msgLineItemError, "Get Line Item Error Toast Text");
        }

        public String getLineItemWithGivenNameAlreadyExistsToastText()
        {
            commonMethod.fluentWaitByVisibility(driver, msgLineItemWithGivenNameAlreadyExists);
            return commonMethod.getElementText(driver, msgLineItemWithGivenNameAlreadyExists, "Get Line Item With Given Name Already Exists Toast Text");
        }


        public void rightClickOnLineItemCell()
        {
            //Actions action = new Actions(driver);
            //action.MoveByOffset(0, 0).Click().Build().Perform();

            commonMethod.explicitWaitByVisibility(driver, txtLineItemCell);
            commonMethod.clickElement(driver, txtLineItemCell, "right Click On Line Item Cell");

            commonMethod.rightClickElement(driver, txtLineItemCell, "right Click On Line Item Cell");

        }

        public String getDrillDownLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDrillDown);
            return commonMethod.getElementText(driver, lblDrillDown, "get Drill Down Label Text");
        }

        public void clickOnDrillDownLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDrillDown);
            commonMethod.clickElement(driver, lblDrillDown, "Clicked Drill Down Label");

        }

        public Boolean isDrillDownPopupDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDrillDownPopup);
            return commonMethod.checkElementDisplayed(driver, lblDrillDownPopup, "DrillDownPopup is Displayed");

        }

        public void clickOnManagePhaseCancelButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnManagePhaseCancel);
            commonMethod.clickElement(driver, btnManagePhaseCancel, "Clicked Manage Phase Cancel button");
        }

        public void clickSecondLineItemOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSecondLineItemOption);
            commonMethod.clickElement(driver, lblSecondLineItemOption, "clickSecondLineItemOption");
        }

        public void clickThirdLineItemOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lblThirdLineItemOption);
            commonMethod.clickElement(driver, lblThirdLineItemOption, "clickThirdLineItemOption");
        }

        public void clickSecondLineItemName(String lineItemName)
        {

            Thread.Sleep(3000);
           commonMethod.clickElement(driver, lblSecondLineItemName, "clickSecondLineItemName");
     
            Thread.Sleep(5000);

            commonMethod.enterKeys3(driver, updateSecondLineItem, lineItemName, "Enter LineItem Name");

        }
        public void clickThirdLineItemName(String lineItemName)
        {

            Thread.Sleep(3000);
            commonMethod.clickElement(driver, lblThirdLineItemName, "clickSecondLineItemName");

            Thread.Sleep(5000);

            commonMethod.enterKeys3(driver, updateThirdLineItem, lineItemName, "Enter LineItem Name");

        }

        /////////////

        public void deleteSecondLineItemName()
        {
            commonMethod.explicitWaitByVisibility(driver, dltSecondLineItemName);
            commonMethod.clickElement(driver, dltSecondLineItemName, "Second Line Item Header");
            commonMethod.rightClickElement(driver, dltSecondLineItemName, "Second Line Item Header");

        }

        public String getDeleteRowItemText()
        {
            commonMethod.fluentWaitByVisibility(driver, btnDeleteRowItem);
            return commonMethod.getElementText(driver, btnDeleteRowItem, "get Delete Row Item Text");
        }

        public void deleteRowItem()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDeleteRowItem);
            commonMethod.clickElement(driver, btnDeleteRowItem, "Delete Row Item");
        }

        public void clickCancelButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCancel);
            commonMethod.clickElement(driver, btnCancel, "Clicked Cancel button");
        }

        public String getLineItemLabelText()
        {
            //commonMethod.fluentWaitByVisibility(driver, lblLineItem);
            //return commonMethod.getElementText(driver, lblLineItem, "get Delete Row Item Text");
            //changing the locator in these functions as secondLineItem is the item which we are deleting
            commonMethod.fluentWaitByVisibility(driver, dltSecondLineItemName);
            return commonMethod.getElementText(driver, dltSecondLineItemName, "get Delete Row Item Text");
        }

        //public void rightClickOnLineItem()
        //{
        //    commonMethod.explicitWaitByVisibility(driver, lblLineItem);
        //    commonMethod.clickElement(driver, lblLineItem, "rightClickOnLineItem");

        //    Thread.Sleep(2000);

        //    commonMethod.rightClickElement(driver, txtLineItem, "rightClickOnLineItem");

        //}

        public void setName(String openValue)
        {
            commonMethod.explicitWaitByVisibility(driver, txtName);
            commonMethod.clickElement(driver, txtName, "invalid line item name");
            commonMethod.enterKeys(driver, txtName, openValue, "Entered invalid line item name");

        }

        public Boolean isYesDeleteButtonEnabled()
        {

            return commonMethod.checkElementPresent(driver, btnYesDelete, "Delete Button Enabled");

        }

        public void clearDeleteField()
        {
            commonMethod.explicitWaitByVisibility(driver, txtDeleteField);
            commonMethod.clickElement(driver, txtDeleteField, "txtDeleteField");
            commonMethod.clearText(driver, txtDeleteField, "clearDeleteField");

        }

        public void setValidName(String openValue)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDeleteField);
            commonMethod.clickElement(driver, txtDeleteField, "invalid line item name");
            commonMethod.enterKeys(driver, txtDeleteField, openValue, "Entered invalid line item name");

        }

        public void clickDeleteButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnYesDelete);
            commonMethod.clickElement(driver, btnYesDelete, "txtDeleteField");
        }

        public String getDeleteSuccessfullToastText()
        {
            commonMethod.fluentWaitByVisibility(driver, msgDeleteSuccessfull);
            return commonMethod.getElementText(driver, msgDeleteSuccessfull, "get DeleteSuccessfullToastText");
        }

        public void SelectGXValues()
        {
            commonMethod.explicitWaitByVisibility(driver, drpGravitonX);
            commonMethod.clickElement(driver, drpGravitonX, "drpGravitonX");

            commonMethod.explicitWaitByVisibility(driver, drpGxHistorial);
            commonMethod.clickElement(driver, drpGxHistorial, "drpGravitonX");

            commonMethod.explicitWaitByVisibility(driver, lblOption);
            commonMethod.clickElement(driver, lblOption, "drpGravitonX");

            commonMethod.explicitWaitByVisibility(driver, drpGxProjected);
            commonMethod.clickElement(driver, drpGxProjected, "drpGravitonX");

            commonMethod.explicitWaitByVisibility(driver, lblprojectedOption);
            commonMethod.clickElement(driver, lblprojectedOption, "drpGravitonX");
        }

        public String getAttributeTableHeaderLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblAttributeTableHeader);
            return commonMethod.getElementText(driver, lblAttributeTableHeader, "get Attribute Table Header Label Text");
        }

        public void clickFirstLineItemOption()
        {
            commonMethod.WaitUntilElementClickable(driver, lblFirstLineItemOption);
            commonMethod.clickOnElement(driver, lblFirstLineItemOption, "clickFirstLineItemOption");
        }

        public void changeLineItemValue(String lineItemName)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSecondChangeLineItem);
            commonMethod.clickElement(driver, txtSecondChangeLineItem, "clickFirstLineItemOption");
           //commented because clicking is already  there in enterKeys3 method
            Thread.Sleep(5000);
            commonMethod.enterKeys3(driver, updateTxtSecondLineItemValue, lineItemName, "change line item value");
            //updating Xpath inside this clickOutsideTheTable function
            Thread.Sleep(1000);
            clickOutSideTheTable();
        }

        public void changeLineItemValueByRowAndColumn(String row, String column, String lineItemValue)
        {

            NetLogger.Log(NetLogger.Severity.Information, "Clicked Line Item " + row + " and "+ column);
            //added
            commonMethod.scrollToElement(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Scrolling to attribute line items required field");
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)));
           
            commonMethod.clickElement(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Clicked Line Item");

            NetLogger.Log(NetLogger.Severity.Information, "Clicked Line Item");

            Thread.Sleep(5000);
            
            commonMethod.enterKeys3(driver, By.XPath(changeLineItem.Replace("${row}", row).Replace("${column}", column)), lineItemValue, "Enter " + lineItemValue + " to line item");

            NetLogger.Log(NetLogger.Severity.Information,  lineItemValue + " entered to line item");

            clickOutSideTheTable();
        }

        public Double getLineItemValueDouble(String row, String column)
        {
            String str = commonMethod.getElementText(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Get Line Item Value");
            double doubleValue = double.Parse(str);
            return doubleValue;
        }

        public string getLineItemValueString(String row, String column)
        {
            return commonMethod.getElementText(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Get Line Item Value");
        }

        public void pressEnterKeyOnSecondLineItem()
        {
            //commonMethod.clickElement(driver, updateSecondLineItem, "pressEnterKey");
            //Actions actions = new Actions(driver);
            driver.FindElement(updateSecondLineItem).SendKeys(Keys.Enter);
        }
        public void pressEnterKeyOnThirdLineItem()
        {
            //commonMethod.clickElement(driver, updateSecondLineItem, "pressEnterKey");
            //Actions actions = new Actions(driver);
            driver.FindElement(updateThirdLineItem).SendKeys(Keys.Enter);
        }

        public void clickDotIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnDot);
            commonMethod.clickElement(driver, icnDot, "clickDotIcon");
        }

        public void clickOutSideTheTable()
        {
            commonMethod.explicitWaitByVisibility(driver, lblOutSideTheTable);
            commonMethod.clickElement(driver, lblOutSideTheTable, "clickOutSideTheTable");
        }

/*        public void dragFirstLineItem()
        {
            *//*            IWebElement sourceElement = driver.FindElement(By.XPath("//tr[@draggable='true']//i[@class='p-element pi pi-ellipsis-v p-datatable-reorderablerow-handle']"));
                        IWebElement targetElement = driver.FindElement(By.XPath("//tbody/tr[1]"));
            *//*

            NetLogger.Log(NetLogger.Severity.Information, "Starting dragFirstLineItem method");

            IWebElement sourceElement = driver.FindElement(By.XPath("//tbody/tr[3]/td[1]/descendant::i"));
            IWebElement targetElement = driver.FindElement(By.XPath("//tbody/tr[1]"));


            // Create an Actions instance to perform drag and drop
            Actions actions = new Actions(driver);

            // Perform the drag and drop action
            actions.DragAndDrop(sourceElement, targetElement).Build().Perform();

            NetLogger.Log(NetLogger.Severity.Information, "Ending dragFirstLineItem method");

        }*/

        public void dragFirstLineItem2()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting dragFirstLineItem method");
            //adding a doubleClick
            commonMethod.doubleClickElement(driver, lineItemSourceElement, "Double clicking on a line item for making it available for drag and drop");
            commonMethod.dragAndDropElement(driver, lineItemSourceElement, lineItemTargetElement, "Drag and drop the line item");

            NetLogger.Log(NetLogger.Severity.Information, "Ending dragFirstLineItem method");

        }




        public String getValidateSumOfPresentValuesFromDiscretePeriod()
        {
            commonMethod.fluentWaitByVisibility(driver, lblValidateSumOfPresentValuesFromDiscretePeriod);
            return commonMethod.getElementText(driver, lblValidateSumOfPresentValuesFromDiscretePeriod, "getValidateSumOfPresentValuesFromDiscretePeriod");
        }

        public String getEquityValidateSumOfPresentValuesFromDiscretePeriod()
        {
            commonMethod.fluentWaitByVisibility(driver, lblValidateEquitySumOfPresentValuesFromDiscretePeriod);
            return commonMethod.getElementText(driver, lblValidateEquitySumOfPresentValuesFromDiscretePeriod, "getEquityValidateSumOfPresentValuesFromDiscretePeriod");
        }

        public String getDCFSummaryYearEndDateText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblYearEndDate);
            return commonMethod.getElementText(driver, lblYearEndDate, "getDCFSummaryYearEndDateText");
        }

        public String getDCFSummaryPartialPeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPartialPeriod);
            return commonMethod.getElementText(driver, lblPartialPeriod, "getDCFSummaryPartialPeriodText");
        }

        public String getDCFSummaryEndingYearConventionText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblEndingYearConvention);
            return commonMethod.getElementText(driver, lblEndingYearConvention, "getDCFSummaryEndingYearConventionText");
        }

        public String getSumOfPresentValuesFromDiscretePeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfPresentValuesFromDiscretePeriod);
            return commonMethod.getElementText(driver, lblSumOfPresentValuesFromDiscretePeriod, "getSumOfPresentValuesFromDiscretePeriodText");
        }

        public String getSumOfTotalEquityValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfTotalEquityValue);
            return commonMethod.getElementText(driver, lblSumOfTotalEquityValue, "getSumOfTotalEquityValueText");
        }

        public String getSumOfTotalEnterpriseValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfTotalEnterpriseValue);
            return commonMethod.getElementText(driver, lblSumOfTotalEnterpriseValue, "getSumOfTotalEnterpriseValueText");
        }

        public String getSumOfDiscountedTerminalValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfTotalDiscountedTerminalValue);
            return commonMethod.getElementText(driver, lblSumOfTotalDiscountedTerminalValue, "getSumOfDiscountedTerminalValueText");
        }

        public String getSumOfIRRValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfIRRValue);
            return commonMethod.getElementText(driver, lblSumOfIRRValue, "getSumOfIRRValueText");
        }

        public String getSumOfNetPresentValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfNPVValue);
            return commonMethod.getElementText(driver, lblSumOfNPVValue, "getSumOfNetPresentValueText");
        }


        public String getSumOfTotalEquityValueForEnterpriseOptionText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfTotalEquityValueForEnterpriseOption);
            return commonMethod.getElementText(driver, lblSumOfTotalEquityValueForEnterpriseOption, "getSumOfTotalEquityValueForEnterpriseOptionText");
        }

        public String getSumOfTotalEnterpriseValueForEquityOptionText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfTotalEnterpriseValueForEquityOption);
            return commonMethod.getElementText(driver, lblSumOfTotalEnterpriseValueForEquityOption, "getSumOfTotalEnterpriseValueForEquityOptionText");
        }

        public void clickLineItemLocatorByRowAndColumn(String row, String column)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)));
            commonMethod.clickElement(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Clicked Line Item");

        }


        public bool validateFxFormulaNotPresent()
        {

            clickOutSideTheTable();
            Thread.Sleep(3000);
            return commonMethod.checkElementPresent(driver, fxFormula, "Is FX Formula Present");

        }
        //adding a new method 
       public bool validateFxFormulaPresent()
        {
            return commonMethod.checkElementPresent(driver, fxFormula, "Is FX Formula Present");
        }

        public void selectQxLineItem(String lineItemName)
        {

            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(qxLineItem.Replace("${lineItemName}", lineItemName)));
            commonMethod.clickElement(driver, By.XPath(qxLineItem.Replace("${lineItemName}", lineItemName)), "Clicked " + lineItemName + " Line Item");

        }


        public String getFxLineItemText(String formula, String lineItem)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(fxLineItemText.Replace("${formula}", formula).Replace("${lineItem}", lineItem)));
            return commonMethod.getElementText(driver, By.XPath(fxLineItemText.Replace("${formula}", formula).Replace("${lineItem}", lineItem)), "Get Fx Line Item Text");

        }

        public By getStrikeOutHeader()
        {
            return strikeOutHeader;
        }


        public By getGrayshColorHeader()
        {
            return grayshColorHeader;
        }

        public String getCompleteValueText()
        {

            commonMethod.explicitWaitByVisibility(driver, lblCompleteValue);

            return commonMethod.getElementText(driver, lblCompleteValue, "Get Complete Value Text");

        }

        public String getAttributeTableHeaderYTDText()
        {

            return commonMethod.getElementText(driver, lblAttributeTableHeaderYTDText, "Get Attribute Table Header Text");

        }

        public bool validateUpdatedAttributeTableHeader()
        {
            commonMethod.scrollToElement(driver, updatedAttributeTableHeader, "Scriolling to Attribute table header");
            return commonMethod.checkElementPresent(driver, updatedAttributeTableHeader, "validateUpdatedAttributeTableHeader");

        }

        public void mouseHoverDiscountedTerminalValue()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSumOfTotalDiscountedTerminalValue);

            commonMethod.mouseHover(driver, lblSumOfTotalDiscountedTerminalValue);

        }

        public List<string> getTerminalValueList()
        {
            commonMethod.explicitWaitByVisibility(driver, terminalValueList);
            return commonMethod.getListElements(driver, terminalValueList, "Get Terminal Value List");
        }

        public List<string> getTerminalValueList2()
        {
            commonMethod.explicitWaitByVisibility(driver, terminalValueList2);
            return commonMethod.getListElements(driver, terminalValueList2, "Get Terminal Value List 2");
        }


        public bool validatePhasePreviewStartDate()
        {

            return commonMethod.checkElementPresent(driver, phasePreviewStartDate, "validatePhasePreviewStartDate");

        }

        public bool validatePhasePreviewEndDate()
        {

            return commonMethod.checkElementPresent(driver, phasePreviewEndDate, "validatePhasePreviewEndDate");

        }

        public String getPartialPeriodHeaderText()
        {

            return commonMethod.getElementText(driver, lblPartialPeriodHeader, "Get Partial Period Header Text");

        }

        public String getAttributeTableFirstYearHeaderText()
        {

            return commonMethod.getElementText(driver, lblAttributeTableFirstYearHeader, "get Attribute Table First Year Header Text");
        }

        public String getAttributeTableFirstYearHeaderWithTotalsColumnText()
        {

            return commonMethod.getElementText(driver, lblAttributeTableFirstYearHeaderWithTotalsColumn, "get Attribute Table First Year Header Text");
        }

      

        public String getAttributeTableLastYearHeaderText()
        {

            return commonMethod.getElementText(driver, lblAttributeTableLastYearHeader, "get Attribute Table Last Year Header Text");
        }


        public List<String> getDcfSummaryTableHeaderValues()
        {
            return commonMethod.getListElements(driver, dcfSummaryTableHeaderValues, "Get DCF Summary Table Header Values");
        }

        public List<String> getDcfSummaryTableValues()
        {
            return commonMethod.getListElements(driver, dcfSummaryTableValues, "Get DCF Summary Table Values");
        }

        public List<string> getAttributeLineItemsList()
        {
            commonMethod.explicitWaitByVisibility(driver, attributeLineItems);
            return commonMethod.getListElements(driver, attributeLineItems, "Get Attribute Line Item List");
        }

        public void doubleClickAttributeTable(String row, String column)
        {

            commonMethod.doubleClickElement(driver, By.XPath(lineItemLocator.Replace("${row}", row).Replace("${column}", column)), "Double Clicked Line Item");

        }

        public void doubleClickSumOfPresentValues()
        {

            commonMethod.doubleClickElement(driver, lblSumOfPresentValuesFromDiscretePeriod, "Double Clicked Sum Of Present Values From Discrete Period");

        }

        public void doubleClickDiscountedTerminalValue()
        {

            commonMethod.doubleClickElement(driver, lblSumOfTotalDiscountedTerminalValue, "Double Clicked Discounted Terminal Value");

        }

        public void doubleClickSumOfTotalEnterpriseValue()
        {

            commonMethod.doubleClickElement(driver, lblSumOfTotalEnterpriseValue, "Double Clicked Sum Of Total Enterprise Value");

        }

        public void doubleClickSumOfTotalEquityValue()
        {

            commonMethod.doubleClickElement(driver, lblSumOfTotalEquityValueForEnterpriseOption, "Double Clicked Sum Of Total Equity Value");

        }

        public void doubleClickNPVValue()
        {

            commonMethod.doubleClickElement(driver, lblSumOfNPVValue, "Double Clicked NPV Value");

        }

        public void doubleClickIRRValue()
        {

            commonMethod.doubleClickElement(driver, lblSumOfIRRValue, "Double Clicked IRR Value");

        }

        public void mouseHoverSumOfTotalEquityValue()
        {

            commonMethod.mouseHover(driver, lblSumOfTotalEquityValueForEnterpriseOption);

        }

        public void clickOnAdjustmentFooter()
        {
            commonMethod.clickElement(driver, adjustmentFooter, "Clicked Adjustment Footer");

        }

        public void doubleClickAdjustmentCashValue()
        {

            commonMethod.doubleClickElement(driver, adjustmentCashValue, "Double Clicked Adjustment Cash Value");

        }

        public void doubleClickAdjustmentDebtValue()
        {

            commonMethod.doubleClickElement(driver, adjustmentDebtValue, "Double Clicked Adjustment Debt Value");

        }

        public void doubleClickPresentValueOfDiscreteCashFlow()
        {

            commonMethod.doubleClickElement(driver, lblDcfSummaryPresentValueOfDiscreteCashFlow, "Double Clicked Present Value Of Discrete Cash Flow");

        }

        public String getSumOfPresentValuesFromDiscretePeriodLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblSumOfPresentValuesFromDiscretePeriod);
            return commonMethod.getElementText(driver, lblSumOfPresentValuesFromDiscretePeriod, "Sum Of Present Values From Discrete Period Label Text");
        }

        public String getTotalEquityValueLabelText()
        {
            return commonMethod.getElementText(driver, lblSumOfTotalEquityValueForEnterpriseOption, " Label Text");
        }

        public String getIRRValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblIRRValue);
            return commonMethod.getElementText(driver, lblIRRValue, " IRR Value Text");
        }

        public String getNetPresentValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblNetPresentValue);
            return commonMethod.getElementText(driver, lblNetPresentValue, " get Net Present Value Text");
        }

        public String getTotalEnterpriseValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblTotalEnterpriseValue);
            return commonMethod.getElementText(driver, lblTotalEnterpriseValue, " get Total Enterprise Value Text");
        }
        //added by me
        public String getTextOfLifeOfProject()
        {
            return commonMethod.getElementText(driver, lblLifeOfProject, "Getting text of life of project");
        }
        public List<string> getAttributeHeaderYearsText()
        {
            commonMethod.explicitWaitByVisibility(driver, attributeHeaderYears);
            return commonMethod.getListElements(driver, attributeHeaderYears, "Get Attribute Line Item List");
        }
        public void clickOnFilterByLineItemsDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFilterLineItems);
            commonMethod.clickElement(driver, drpFilterLineItems, "Clicking on Filter By dropdown line items");
        }
        public bool check73MonitorPresent()
        {
            return commonMethod.checkElementPresent(driver, drp73Monitor, "checking 73 monitor is present under filter dropdown");
        }
        public bool check73ValuePresent()
        {
            return commonMethod.checkElementPresent(driver, drp73Value, "Checking 73 Value is present or not");
        }
        public void selct73ValueOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drp73Value);
            commonMethod.clickOnElement(driver, drp73Value, "Clicking on 73Value Dropdown Option");
        }
        public void select73MonitorOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drp73Monitor);
            commonMethod.clickOnElement(driver, drp73Monitor, "Clicking on 73Value Dropdown Option");
        }
    }
}
