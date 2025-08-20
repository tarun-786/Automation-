using OpenQA.Selenium;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Interactions;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxHighlightCellPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxHighlightCellPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnHighlightCell = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[4]");

        private By ddFieldLabling = By.XPath("//label[text()=' Field Labeling ']/following::mat-form-field");

        private By ddLstFieldLabling = By.XPath("//span[text()=' Currency Change ']");


        // Highlight cell

        private By defaultHighlightCellValueLocator = By.XPath("//span[contains(text(),'Highlight Cells')]/following::span[(text()='None')]");

        private String highlightedCells = "//tbody/tr[${row}]/td[${column}]";

        private By allCells = By.XPath("//tbody/tr/td");

        //tbody/tr[2]/td[contains(@class, 'currencyChange')]

        // Locator for cells after unit change (highlighted cells)
        private By unitChangeHighlightedCells = By.XPath("//td[contains(@class, 'cellUnitChange')]");

        // add cell

        private By icnAddCell = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[5]");

        private String lblCommonAddCellValueLocator = "//span[contains(text(),'Add Cell')]/following::span[contains(text(),'${text}')]";

        private String lblCommonAddCellLabelLocator = "//span[contains(text(),'Add Cell')]/following::label[contains(text(),'${text}')]";

        private By txtAddCellValue = By.XPath("(//span[contains(text(),'Add Cell')]/following::input)[4]");

        private By addValueCell = By.XPath("//tbody/tr[3]/td[2]");

        private By addDataCell = By.XPath("//tbody/tr[3]//td[3]");

        private By cellHistoryCell = By.XPath("//tbody/tr[1]/td[2]");
        private By lblAddCell = By.XPath("//tbody/tr[2]/td[2]");
        private By lblAddValueCell = By.XPath("(//tbody/tr[3]/td[2]/descendant::div/span/span)[1]");

        private By lblAddDataValueCell = By.XPath("(//tbody/tr[3]/td[3]/descendant::div/span/span)[1]");

        private By lblCellHistoryCell = By.XPath("(//tbody/tr[1]/td[3]/descendant::div/span/span)[1]");

        private By lblAddCellUnit = By.XPath("//span[contains(text(),'Add Cell')]/following::label[(text()='Unit')]");

        // setting icon

        private By icnSetting = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[6]");

        private By defaultSettingValueLocator = By.XPath("//span[contains(text(),'Settings')]/following::span[(text()='1 (Default)')]");

        private By ddDecimals = By.XPath("//label[text()='Decimals']/following::mat-form-field");


        private By decimalsValue = By.XPath("//label[text()='Decimals']/following::span[contains(text(),'2')]");

        private By decimalThreeValue = By.XPath("//label[text()='Decimals']/following::span[contains(text(),'3')]");


        //inside cell 
        private By txtDeleteCell = By.XPath("(//span[contains(text(),'Delete Cell')])[2]");

        //cell history

        private By icnCloseCellHistory = By.XPath("(//span[contains(text(),'Cell History')]/following::img)[1]");

        private By icnRedirectCellHistory = By.XPath("(//span[contains(text(),'Cell History')]/following::img)[2]");

        private By icnDownloadCellHistory = By.XPath("(//span[contains(text(),'Cell History')]/following::img)[3]");

        private By icnViewCellHistory = By.XPath("(//span[contains(text(),'Cell History')]/following::img)[4]");

        public By icnClose = By.XPath("//span[@class='close-icon']");

        // edit cell

        private By editCellNewValue = By.XPath("(//span[contains(text(),'Edit Cell')]/following::input)[2]");

        // Add comment cell

        private By lblAddComment = By.XPath("//Label[contains(text(),'Add Comment')]");

        private By txtAddComment = By.XPath("//Label[contains(text(),'Add Comment')]/following::textarea");

        private By icnCellComment = By.XPath("(//tbody/tr[1]/td[3]/descendant::div/span/span)[2]");

        private String cellComment = "(//p[contains(text(),'${text}')])[1]";


        // draft file

        public By attributeAllCellText = By.XPath("//span[contains(text(),'Attributes')]/following::tr/td/div/span");

        private By icnBalanceSheet = By.XPath("(//span[contains(text(),'Balance Sheet')])[2]");

        private By icnIncomeStatement = By.XPath("(//span[contains(text(),'Income Statement')])[2]");

        private By attributeTxt = By.XPath("//span[contains(text(),'Attribute')]");

        private By txtMappedAttributes = By.XPath("//span[contains(@class,'table-attribute') and not(text()='Attributes')]");

        private By lstUploadedData = By.XPath("//span[contains(@class,'contant ')]");


        // drill down cell

        private String icnDrillDown = "(//span[contains(text(),'Drill Down')]/following::img)[${index}]";

        private By drilldowncell = By.XPath("//div[@class='facebook-icon ng-star-inserted']//img/../../../..//td[2]");

        /*        private By icnRedirectDrillDown = By.XPath("(//span[contains(text(),'Drill Down')]/following::img)[2]");

                private By icnDownloadDrillDown = By.XPath("(//span[contains(text(),'Drill Down')]/following::img)[3]");

                private By icnViewDrillDown = By.XPath("(//span[contains(text(),'Drill Down')]/following::img)[4]"); */

        private String drillDownCellTxt = "(//span[contains(text(),'Drill Down')]/following::div/p)[${index}]";

        public By icnDrillDownClose = By.XPath("(//span[@class='close-icon'])[2]");


        // delete cell

        private By icnDeleteCellClose = By.XPath("(//span[contains(text(),'Delete Cell')])[2]/following::img");

        private By btnDeleteYes = By.XPath("(//button[contains(text(),'Yes')])[2]");

        private By btnDeleteNo = By.XPath("(//button[contains(text(),'No')])[2]");

        private By icnDeleteAllHistory = By.XPath("(//span[contains(text(),'Delete Cell')])[2]/following::input[2]");

        //

        public String attributeCellText = "//span[contains(text(),'Attributes')]/following::tr[${row}]/td[${column}]/div/span";

        public String lblHighlightCell = "//span[text()='${text}']/../../following::td";

        private By icnWrapText = By.XPath("//div[@class='comparision-body d-flex align-items-center filter-btn-wrap']/div[last()-1]");

        public void clickOnHighlightCell()
        {
            commonMethod.clickElement(driver, icnHighlightCell, "Clicked High light cell");
        }
        public void clickOnFieldLabeling()
        {
            commonMethod.clickElement(driver, ddFieldLabling, "Clicked Field labeling");
        }
        public void clickOnFieldLabelingOption()
        {
            commonMethod.clickElement(driver, ddLstFieldLabling, "Clicked Field labeling option");
        }

        // Highlight cell


        public String getHighlightCellValueText()
        {
            return commonMethod.getElementText(driver, defaultHighlightCellValueLocator, "Get Highlight Cell Value Text");
        }

        public By getHighlightedCellsLocatorByRowAndColumn(int row, int column)
        {
            return By.XPath(highlightedCells.Replace("${row}", row.ToString()).Replace("${column}", column.ToString()));
        }



        public By getAllCellsLocator()
        {
            return allCells;
        }



        // add cell

        public void clickOnAddCell()
        {
            commonMethod.clickElement(driver, icnAddCell, "Clicked Add cell");
        }

        public String getAddCellValueText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonAddCellValueLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonAddCellValueLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getAddCellLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonAddCellLabelLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonAddCellLabelLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public void enterCellValue(String value)
        {
            commonMethod.enterKeys2(driver, txtAddCellValue, value, "Enter Cell Value");
        }

        public void clickOnAddValueCell()
        {
            commonMethod.clickElement(driver, addValueCell, "Clicked Add Value Cell");
        }

        public void clickOnAddDataCell()
        {
            commonMethod.rightClickElement(driver, addDataCell, "Clicked Add Value Cell");
        }
        public void clickOnCellHistoryCell()
        {
            commonMethod.clickElement(driver, cellHistoryCell, "Clicked Cell History Cell");
        }
        public void clickOnForAddCell()
        {
            commonMethod.clickElement(driver, lblAddCell, "Clicked Cell History Cell");
        }
        public String getAddValueCellText()
        {
            return commonMethod.getElementText(driver, lblAddValueCell, "Get Add Value Cell Text");
        }

        public String getAddDataCellValueText()
        {
            return commonMethod.getElementText(driver, lblAddDataValueCell, "Get Add Value Cell Text");
        }
        public String getCellHistoryCellText()
        {
            return commonMethod.getElementText(driver, lblCellHistoryCell, "Get Cell History Cell Text");
        }


        public String getAddCellUnitText()
        {
            return commonMethod.getElementText(driver, lblAddCellUnit, "Get Add Cell Unit Text");
        }

        // setting icon

        public void clickOnSettingIcon()
        {
            commonMethod.clickElement(driver, icnSetting, "Clicked Setting Icon");
        }

        public String getSettingValueText()
        {
            return commonMethod.getElementText(driver, defaultSettingValueLocator, "Get Setting Value Text");
        }
        public void clickOnDecimalsDropdown()
        {
            commonMethod.clickElement(driver, ddDecimals, "Clicked Decimals Dropdown");
        }

        public void clickOnDecimalsValue()
        {
            commonMethod.clickElement(driver, decimalsValue, "Clicked Decimals Value");
        }
        public void clickOnDecimalThreeValue()
        {
            commonMethod.clickElement(driver, decimalThreeValue, "Clicked Decimals Value");
        }

        // inside cell


        public void rightClickOnAddValueCell()
        {
            commonMethod.rightClickElement(driver, addValueCell, "Right Clicked Add Value Cell");
        }

        public void rightClickOnCellHistoryCell()
        {
            commonMethod.rightClickElement(driver, cellHistoryCell, "Right Clicked Cell History Cell");
        }

        public void rightClickOnCellToEdit()
        {
            commonMethod.rightClickElement(driver, addValueCell, "Clicked Add Value Cell");
        }

        public String getInsideCellDeleteText()
        {
            commonMethod.explicitWaitByVisibility(driver, txtDeleteCell);
            return commonMethod.getElementText(driver, txtDeleteCell, "Get Delete Cell Text");
        }

        // cell history
        public void validateCloseCellHistory()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCloseCellHistory);
            validation.validateElementExists(driver, icnCloseCellHistory, "Validate close button");

        }


        public void clickOnRedirectCellHistory()
        {

            validation.validateElementExists(driver, icnRedirectCellHistory, "Validate redirect button");

            commonMethod.clickElement(driver, icnRedirectCellHistory, "Clicked Redirect Cell History");

        }
        public Boolean isRedirectCellHistoryDisable()
        {

            validation.validateElementExists(driver, icnRedirectCellHistory, "Validate redirect button");

            return driver.FindElement(icnRedirectCellHistory).GetAttribute("class").Contains("disable");

        }



        public void clickOnDownloadCellHistory()
        {

            validation.validateElementExists(driver, icnDownloadCellHistory, "Validate download button");

            commonMethod.clickElement(driver, icnDownloadCellHistory, "Clicked Download Cell History");

        }

        public void clickOnViewCellHistory()
        {

            validation.validateElementExists(driver, icnViewCellHistory, "Validate view button");

            commonMethod.clickElement(driver, icnViewCellHistory, "Clicked View Cell History");

        }


        public void switchingTabs(int windowIndex)
        {
            IList<string> windowHandles = driver.WindowHandles;
            driver.SwitchTo().Window(windowHandles[windowIndex]);
        }

        public void clickOnCloseIcon()
        {

            commonMethod.clickElement(driver, icnClose, "Clicked Close Icon");

        }

        // Edit cell

        public void enterEditCellValue(String value)
        {
            commonMethod.enterKeys3(driver, editCellNewValue, value, "Enter Edit Cell Value");
        }

        // add comment 


        public String getAddCommentText()
        {
            return commonMethod.getElementText(driver, lblAddComment, "Get Add Comment Text");
        }

        public void enterAddCommentValue(String value)
        {
            commonMethod.enterKeys3(driver, txtAddComment, value, "Enter Comment");
        }


        public void moveToElementCellCommentIcon()
        {

            commonMethod.explicitWaitByVisibility(driver, icnCellComment);
            Thread.Sleep(2000);
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(icnCellComment));
            actions.Build().Perform();
            Thread.Sleep(3000);


        }


        public String getCellCommentText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(cellComment.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(cellComment.Replace("${text}", text)), "Get " + text + " Text");
        }

        //delete cell

        public By getDeleteCellCloseIcon()
        {
            return icnDeleteCellClose;
        }

        public void clickOnDeleteCell()
        {

            validation.validateElementExists(driver, txtDeleteCell, "Validate Delete Cell");

            commonMethod.clickElement(driver, txtDeleteCell, "Clicked Delete Cell");

        }

        public void clickOnDeleteYesButton()
        {

            validation.validateElementExists(driver, btnDeleteYes, "Validate Delete Yes Button");

            commonMethod.clickElement(driver, btnDeleteYes, "Clicked Delete Yes Button");

        }

        public void verifyDeleteNoButton()
        {

            validation.validateElementExists(driver, btnDeleteNo, "Validate Delete No Button");

        }

        public Boolean verifyCellPresent()
        {
            try
            {
                validation.validateElementExists(driver, btnDeleteNo, "Validate Delete No Button");
                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }


        //draft file

        public void clickOnBalanceSheet()
        {

            validation.validateElementExists(driver, icnBalanceSheet, "Validate Balance Sheet");

            commonMethod.clickElement(driver, icnBalanceSheet, "Clicked Balance Sheet");

        }

        public void clickOnIncomeStatement()
        {

            validation.validateElementExists(driver, icnIncomeStatement, "Validate Income Statement");

            commonMethod.clickElement(driver, icnIncomeStatement, "Clicked Income Statement");

        }

        public By getAttributeText()
        {
            return attributeTxt;
        }

        public By getAttributeAllCellText()
        {
            return attributeAllCellText;
        }

        // drill down cell

        public void validateCloseDrillDown(String index)
        {

            validation.validateElementExists(driver, By.XPath(icnDrillDown.Replace("${index}", index)), "Validate close button");

        }

        public void validateRedirectDrillDown(String index)
        {

            validation.validateElementExists(driver, By.XPath(icnDrillDown.Replace("${index}", index)), "Validate Redirect button");

        }

        public void validateDownloadDrillDown(String index)
        {

            validation.validateElementExists(driver, By.XPath(icnDrillDown.Replace("${index}", index)), "Validate download button");

        }

        public void validateViewDrillDown(String index)
        {

            validation.validateElementExists(driver, By.XPath(icnDrillDown.Replace("${index}", index)), "Validate view button");

        }

        public String getFormulaDrillDownText(String index)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)));

            return commonMethod.getElementText(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)), "Validate formula in drill down");

        }

        public String getAttribut1ValueDrillDownText(String index)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)));

            return commonMethod.getElementText(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)), "Validate attribute 1 value in drill down");

        }

        public String getAttribut2ValueDrillDownText(String index)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)));

            return commonMethod.getElementText(driver, By.XPath(drillDownCellTxt.Replace("${index}", index)), "Validate attribute 2 value in drill down");

        }


        public void clickOnDrillDownCloseIcon()
        {

            commonMethod.clickElement(driver, icnDrillDownClose, "Clicked Drill Down Close Icon");

        }

        public void clickCellsByRowAndColumn(int row, int column)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(highlightedCells.Replace("${row}", row.ToString()).Replace("${column}", column.ToString())));
            commonMethod.clickElement(driver, By.XPath(highlightedCells.Replace("${row}", row.ToString()).Replace("${column}", column.ToString())), "Click Cells");

            Thread.Sleep(2000);

            commonMethod.rightClickElement(driver, By.XPath(highlightedCells.Replace("${row}", row.ToString()).Replace("${column}", column.ToString())), "Right Clicked Cell");

        }



        public void clickOnDeleteAllHistory()
        {

            validation.validateElementExists(driver, icnDeleteAllHistory, "Validate Delete All History Icon");

            commonMethod.clickElement(driver, icnDeleteAllHistory, "Clicked Delete All History Icon");

        }

        public String getAttributeCellText(int row, int column)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(attributeCellText.Replace("${row}", row.ToString()).Replace("${column}", column.ToString())));

            return commonMethod.getElementText(driver, By.XPath(attributeCellText.Replace("${row}", row.ToString()).Replace("${column}", column.ToString())), "Get Attribute Cell Text");
        }

        public void clickOnDrillDownCell()
        {
            commonMethod.explicitWaitByVisibility(driver, drilldowncell);
            commonMethod.clickElement(driver, drilldowncell, "Clicked Delete All History Icon");
            commonMethod.rightClickElement(driver, drilldowncell, "Get Attribute Cell Text");

        }

        public List<String> getMappedAttributesList()
        {
            commonMethod.explicitWaitByVisibility(driver, txtMappedAttributes);
            return commonMethod.getListElements(driver, txtMappedAttributes, "Get txtMappedAttributes elements");
        }
        public List<String> getUploadedDataList()
        {
            commonMethod.explicitWaitByVisibility(driver, lstUploadedData);
            return commonMethod.getListElements(driver, lstUploadedData, "Get lstUploadedData elements");
        }
        public Boolean isHighlightCell(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblHighlightCell.Replace("${text}", text)));

            return driver.FindElement(By.XPath(lblHighlightCell.Replace("${text}", text))).GetAttribute("class").Contains("cellLabelingHighlight");
        }
        public Boolean isTextExpanded()
        {
            commonMethod.explicitWaitByVisibility(driver, lstUploadedData);
            return driver.FindElement(lstUploadedData).GetAttribute("class").Contains("hide");
        }
        public void clickOnwrapTextIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnWrapText);
            commonMethod.clickElement(driver, icnWrapText, "Selected icnWrapText Type");
        }
        public Boolean iswrapTextIconSelected()
        {
            commonMethod.explicitWaitByVisibility(driver, icnWrapText);
            return driver.FindElement(icnWrapText).GetAttribute("class").Contains("active");
        }
        public Boolean iswrapTextIconDisabled()
        {
            commonMethod.explicitWaitByVisibility(driver, icnWrapText);
            return driver.FindElement(icnWrapText).GetAttribute("class").Contains("disabled");
        }
    }

}
