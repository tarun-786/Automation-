#region File Header
/*  ----------------------------------------------------------------------------
 *  QubitXSeleniumUIAutomation Automation : 73STrings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RazorEngine.Templating;

using SharpCompress.Common;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GxMapAndAdjustmentPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxMapAndAdjustmentPage(IWebDriver driver) => this.driver = driver;

        //hardcoded now xpath to select investment summary

        private By leftSectionAdjustIcon = By.XPath("//div[@class='left-section-adjust']//span");

        private By headerPropertiesDropdown = By.XPath("(//span[@class='open-actionform mr-0'])[1]");

        private By templateDropdown = By.XPath("(//label[contains(text(),'Select Template')]/following::span)[1]");

        private By applyButton = By.XPath("//span[@class='apply-btn float-right w-100']");

        private By findTemplateAttributeIcon = By.XPath("//i[@class='mat-tooltip-trigger fa fa-info-circle pointer']");

        private By addCommentInput = By.Id("comment");

        private By adjustmentNameInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[1]");

        private By adjustmentTypeDropdown = By.XPath("//label[text()=' Type ']/following::s73-dropdown/div/div");

        private By addAdjustmentTypeOption = By.XPath("//span[text()=' Add ']");

        private By lessAdjustmentTypeOption = By.XPath("//span[text()=' Less ']");

        private By adjustmentsTooltipIcon = By.XPath("//div[@class='mat-tooltip-trigger table-sidebar-tooltip left ng-star-inserted']");

        private By adjustmentValueInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[2]");

        private By adjustmentCommentInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[3]");

        private By checkUncheckAllOption = By.XPath("//div[@id='cdk-accordion-child-0']/descendant::label[1]");

        private By uncheckLastColumnOption = By.XPath("//div[@id='cdk-accordion-child-1']/descendant::label[5]");

        private By multiTagTooltipIcon = By.XPath("//div[@class='mat-tooltip-trigger table-sidebar-tooltip notification-bedge left']");

        public By selectTemplateAttributesDropdown = By.XPath("//label[contains(text(),'Select Template Attributes')]/following::span/span");

        public By sideBarTooltipCloseIcon = By.XPath("(//span[@class='close-icon'])");

        public By setRowLevelPropertyOption = By.XPath("(//span[contains(text(),'Set row level property')])");

        public By setRowLevelPropertyDropdown = By.XPath("(//div[@id='placeholder'])[1]");

        public By headerTypeDateText = By.XPath("(//div[@id='selected-option'])[2]");

        public String rowLevelPropertyAttribute = "//h6[contains(text(),'Row Level Properties')]/following::span[text()='${text}']";

        public By unitHeaderText = By.XPath("(//span[contains(text(),'Unit')])[1]");

        public By currencyHeaderText = By.XPath("(//span[contains(text(),'Currency')])[1]");

        public String changeLogNewValue = "//span[contains(text(),'New Value')]/following::span[contains(text(),'${text}')]";

        public String extractedAttribute = "(//span[contains(text(),'Template Attributes')])[1]/following::tr[${row}]//td[1]";

        public String extractedAttributeInput = "(//span[contains(text(),'Template Attributes')])[1]/following::tr[${row}]//td[1]/div/span/input";

        public By viewAllMultiTagsCheckBox = By.XPath("(//span[contains(text(),'View all multi-tags')]/ancestor::label/span)[1]");

        public By fieldLabelingDropdown = By.XPath("//label[contains(text(),'Field Labeling')]/following::i-tabler");

        public By ignoreCellIcon = By.XPath("//span[contains(text(),'Ignore Cell')]/descendant::span/img");
        public By imgformulaicon = By.XPath("//div[@class='facebook-icon ng-star-inserted']//img");
        public By lblGrossprofit = By.XPath("//span[text()='Gross Profit']/../..");
        private By btnCross = By.XPath("//i[@class='fas fa-times close-icon']");
        private By lblExtractedAttibutes = By.XPath("//span[@class='mat-option-text']");
        public void clickOnFirstExtractedAttibute()
        {
            commonMethod.clickElementByExplicitWait(driver, lblExtractedAttibutes, 220, "Clicked lblExtractedAttibutes");
        }
        public void clickOnSecondExtractedAttibute()
        {
            commonMethod.clickElementsByIndex(driver, lblExtractedAttibutes, 1, "Clicked lblExtractedAttibutes");
        }
        //common parameterized locator
        private static By getExtractedAttributeInputLocatorByRowAndColumn(int row, int column)
        {
            return By.Id($"inputRow{row}Col{column}");
        }

        private static By getSoftDeleteDropdownLocatorByText(String text)
        {

            return By.XPath($"//mat-panel-title[contains(text(),'{text}')]");


        }

        private static By getCheckUncheckOptionLocatorByIndex(int optionIndex, int dropdownIndex)
        {

            //return By.XPath($"//div[@id='cdk-accordion-child-{index}']/descendant::label[{optionIndex}]");


            return By.XPath($"(//div[contains(@id, 'cdk-accordion-child')]/descendant::label[{optionIndex}])[{dropdownIndex}]");

        }

        private static By getExtractedAttributeLocatorByRowAndColumn(int row, int column)
        {

            return By.Id($"row{row}col{column}");
            //return By.XPath($"//td[@id='row{row}col{column}']");

        }

        private static By getDropDownLocatorByRowAndColumn(int row, int column)
        {
            return By.XPath($"//tbody/tr[{row}]/td[{column}]/div[1]/div[1]/label[1]");
        }

        /*        private static By getTemplateAttributeLocatorByIndex(int index)
                {
                    //return By.XPath($"//tbody/tr[{index}]/td[1]/div[1]/span[1]");

                    return By.XPath($"(//td[@class='first-col sticky-col main-first-col'])[{index}]");
                }*/

        private static By getSideBarTooltipLocatorByIndex(int index)
        {
            return By.XPath($"(//div[@class='mat-tooltip-trigger table-sidebar-tooltip left'])[{index}]");
        }

        private static By getEnableDisableTemplateLocatorByIndex(int index)
        {
            //return By.XPath($"//p[contains(text(),'Enable / Disable Template')]/following::span[{index}]");
            return By.XPath($"(//p[contains(text(),'Enable / Disable Template')]/following::label/span)");
        }


        // custom methods

        //header properties locator
        public void clickLeftSectionAdjustIcon()
        {
            try
            {
                commonMethod.clickElementByExplicitWait(driver, leftSectionAdjustIcon, 220, "Clicked leftSectionAdjustIcon");
            }
            catch (Exception e) { }
        }

        public void clickHeaderPropertiesDropdown()
        {
            commonMethod.clickElement(driver, headerPropertiesDropdown, "Clicked headerPropertiesDropdown");
        }

        public void clickTemplateDropdown()
        {
            commonMethod.clickElementByExplicitWait(driver, templateDropdown, 10, "Clicked templateDropdown");
        }

        public void clickDropdown(int row, int column, string stepDescription)
        {
            commonMethod.clickElementByExplicitWait(driver, getDropDownLocatorByRowAndColumn(row, column), 10, "Clicked " + stepDescription + " Dropdown");
        }


        /*        public void clickSelectBusinessUnit()
                {
                    commonMethod.clickElement(driver, selectBusinessUnit, "BusinessUnit Selected");
                }*/

        public void clickApplyPropertiesDropdown(int index)
        {
            //By applyPropertiesDropdown = By.XPath($"(//div[@aria-haspopup='menu'])[{index}]");
            By applyPropertiesDropdown = By.XPath($"(//span[text()='Apply properties'])[{index}]");

            commonMethod.clickElement(driver, applyPropertiesDropdown, "Clicked Apply Properties Dropdown");
        }

        public void clickApplyButton()
        {
            commonMethod.clickElement(driver, applyButton, "Clicked applyButton");
        }



        //template attribute locator
        private static By getRemoveTemplateAttributeLocatorByIndex(int index)
        {

            return By.XPath($"//div[@id='typedAttributeNameDisplayFirstCol{index}']//span[@class='attribute-close d-none ng-star-inserted']");
        }
        public void clickOnCrossButton()
        {
            try
            {
                commonMethod.clickElement(driver, btnCross, "Click on Cross button");
            }
            catch (Exception e) { }
        }
        public void clickTemplateAttribute(int row)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(extractedAttribute.Replace("${row}", row.ToString())));
            commonMethod.clickElements(driver, By.XPath(extractedAttribute.Replace("${row}", row.ToString())), "Clicked templateAttribute");
        }

        public void clickFindTemplateAttributeIcon()
        {
            commonMethod.clickElement(driver, findTemplateAttributeIcon, "Clicked findTemplateAttributeIcon");
        }

        public void clickRemoveTemplateAttribute(int index)
        {
            commonMethod.clickElement(driver, getRemoveTemplateAttributeLocatorByIndex(index), "Clicked removeTemplateAttribute");
        }


        public void enterValueToTemplateAttribute(int row, String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(extractedAttributeInput.Replace("${row}", row.ToString())));
            commonMethod.enterKeys4(driver, By.XPath(extractedAttributeInput.Replace("${row}", row.ToString())), text, "Entered " + text + " to templateAttribute");

        }




        //Extracted Attribute locator
        public void clickExtractedAttribute(int row, int column)
        {
            commonMethod.clickElementByExplicitWait(driver, getExtractedAttributeLocatorByRowAndColumn(row, column), 55, "Clicked extractedAttribute");

        }

        public String getExtractedAttributeValue(int row, int column)
        {
            commonMethod.explicitWaitByVisibility(driver, getExtractedAttributeLocatorByRowAndColumn(row, column));
            return commonMethod.getElementText(driver, getExtractedAttributeLocatorByRowAndColumn(row, column), "Get ExtractedAttribute Value");
        }

        public void enterValueToExtractedAttribute(int row, int column, String value)
        {
            commonMethod.enterKeys3(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column), value, "Entered " + value + " to extractedAttribute");
        }

        public void clickSideBarTooltip(int index)
        {
            commonMethod.explicitWaitByVisibility(driver, getSideBarTooltipLocatorByIndex(index));
            commonMethod.clickElementByExplicitWait(driver, getSideBarTooltipLocatorByIndex(index), 40, "Clicked SideBar tooltip");
        }
        public void clickOnChangelogSideBar()
        {
            commonMethod.explicitWaitByVisibility(driver, getSideBarTooltipLocatorByIndex(5));
            commonMethod.clickOnElement(driver, getSideBarTooltipLocatorByIndex(5), "Clicked SideBar tooltip");
        }

        public void enterValueToComments(String value)
        {
            commonMethod.enterKeys3(driver, addCommentInput, value, 25, "Entered " + value + " to comments");
        }


        // change log locator

        public String getChangeLogNewValue(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(changeLogNewValue.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(changeLogNewValue.Replace("${text}", text)), "Get " + text + " Text");
        }

        // setting locator

        public void clickEnableDisableTemplateCheckbox(int index)
        {
            commonMethod.clickElementsByIndex(driver, getEnableDisableTemplateLocatorByIndex(index), 0, "Clicked enableDisableTemplateCheckBox");
        }

        // Adjustment tool locator
        public void clickadjustmentsTooltipIcon()
        {
            commonMethod.clickElement(driver, adjustmentsTooltipIcon, "Clicked adjustmentsTooltipIcon");
        }

        public void enterAdjustmentName(String value)
        {
            commonMethod.enterKeys3(driver, adjustmentNameInput, value, 180, "Entered " + value + " to adjustmentName");
        }

        public void clickAdjustmentTypeDropdown()
        {
            commonMethod.clickElement(driver, adjustmentTypeDropdown, "Clicked adjustmentTypeDropdown");
        }

        public void selectAddAdjustmentType()
        {
            commonMethod.clickElement(driver, addAdjustmentTypeOption, "Clicked addAdjustmentType");
        }

        public void selectLessAdjustmentType()
        {
            commonMethod.clickElement(driver, lessAdjustmentTypeOption, "Clicked lessAdjustmentType");
        }

        public void enterValueToAdjustmentValue(String value)
        {
            commonMethod.enterKeys2(driver, adjustmentValueInput, value, "Entered " + value + " to adjustmentValue");
        }

        public void enterValueToAdjustmentComment(String value)
        {
            commonMethod.enterKeys3(driver, adjustmentCommentInput, value, "Entered " + value + " to adjustmentComment");
        }


        // soft delete tool locator
        public void clickSoftDeleteDropdown(String text)
        {
            commonMethod.clickElement(driver, getSoftDeleteDropdownLocatorByText(text), "Clicked softDeleteRowDropdown");
        }

        public void clickCheckUncheckOption(int index, int optionIndex)
        {
            commonMethod.clickElement(driver, getCheckUncheckOptionLocatorByIndex(index, optionIndex), "Perforemed click on checkUncheckOption");
        }

        public void clickUncheckLastColumnOption()
        {
            commonMethod.clickElement(driver, uncheckLastColumnOption, "Clicked uncheckLastColumnOption");
        }




        // multi tag tool locator
        public void clickmultiTagTooltipIcon()
        {
            commonMethod.clickElementByExplicitWait(driver, multiTagTooltipIcon, 20, "Clicked multiTagTooltipIcon");
        }

        public void clickSelectTemplateAttributesDropdown()
        {
            commonMethod.clickElement(driver, selectTemplateAttributesDropdown, "Clicked selectTemplateAttributes");
        }

        /*        public void selectTemplateAttribute(String value)
                {

                    commonMethod.explicitWaitByVisibility(driver, commonMethod.getSpanLocatorByText(value));

                    Actions actions = new Actions(driver);
                    actions.MoveToElement(driver.FindElement(commonMethod.getSpanLocatorByText(value)));
                    actions.Build().Perform();

                    commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(value), value + " Selected");
                }*/

        public void clickSideBarTooltipCloseIcon()
        {
            commonMethod.clickElementsByIndex(driver, sideBarTooltipCloseIcon, 1, "Clicked sideBarTooltipCloseIcon");
        }




        // row level property locator

        public void rightClickExtractedAttribute(int row, int column)
        {
            commonMethod.rightClickElement(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column), "Right Clicked Extracted Attribute");

        }
        public void rightClickAttribute()
        {
            commonMethod.rightClickElement(driver, lblGrossprofit, "Right Clicked public void rightClickExtractedAttribute(int row, int column)\r\n        {\r\n            commonMethod.rightClickElement(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column), \"Right Clicked Extracted Attribute\");\r\n\r\n        } Attribute");

        }

        public void rightClickIgnoredExtractedAttribute(int row, int column)
        {
            commonMethod.rightClickElement(driver, getExtractedAttributeLocatorByRowAndColumn(row, column), "Right Clicked Ignored Extracted Attribute");

        }

        public void clickSetRowLevelPropertyOption()
        {
            commonMethod.clickElementsByIndex(driver, setRowLevelPropertyOption, 1, "Clicked setRowLevelPropertyOption");
        }

        public void clickRowLevelPropertyDropdown(String stepDescription)
        {
            commonMethod.clickElement(driver, setRowLevelPropertyDropdown, "Clicked " + stepDescription + " Dropdown");
        }

        public String getRowLevelPropertyAttributeText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(rowLevelPropertyAttribute.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(rowLevelPropertyAttribute.Replace("${text}", text)), "Get " + text + " Text");
        }


        public String getHeaderTypeDateText()
        {
            commonMethod.explicitWaitByVisibility(driver, headerTypeDateText);
            return commonMethod.getElementText(driver, headerTypeDateText, "Get Date Text");
        }

        public String getUnitHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, unitHeaderText);
            return commonMethod.getElementText(driver, unitHeaderText, "Get Unit Text");
        }

        public String getCurrencyHeaderText()
        {
            commonMethod.explicitWaitByVisibility(driver, currencyHeaderText);
            return commonMethod.getElementText(driver, currencyHeaderText, "Get Currency Text");
        }



        public By validateRowLevelPropertyAttribute(String text)
        {

            return By.XPath(rowLevelPropertyAttribute.Replace("${text}", text));
        }

        public By validateMultiTagTooltipIcon()
        {

            return multiTagTooltipIcon;
        }

        public By validateSideBarTooltipIcon(int index)
        {

            return getSideBarTooltipLocatorByIndex(index);

        }
        public void moveToElementExtractedAttribute(int row, int column)
        {

            commonMethod.explicitWaitByVisibility(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column));
            Thread.Sleep(2000);
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(getExtractedAttributeInputLocatorByRowAndColumn(row, column)));
            actions.Build().Perform();
            Thread.Sleep(3000);


        }

        public void moveToElementIgnoredExtractedAttribute(int row, int column)
        {

            commonMethod.explicitWaitByVisibility(driver, getExtractedAttributeLocatorByRowAndColumn(row, column));
            Thread.Sleep(2000);
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(getExtractedAttributeLocatorByRowAndColumn(row, column)));
            actions.Build().Perform();
            Thread.Sleep(3000);


        }

        public void clickViewAllMultiTagsCheckBox()
        {
            commonMethod.clickElementByExplicitWait(driver, viewAllMultiTagsCheckBox, 20, "Clicked viewAllMultiTagsCheckBox");
        }

        public void clickFieldLabelingDropdown()
        {
            commonMethod.clickElement(driver, fieldLabelingDropdown, "Clicked fieldLabelingDropdown");
        }

        public void moveElementToIgnoreGuideIcon()
        {

            commonMethod.explicitWaitByVisibility(driver, ignoreCellIcon);
            Thread.Sleep(2000);
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(ignoreCellIcon));
            actions.Build().Perform();
            Thread.Sleep(3000);


        }
        public Boolean checkFormulaIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, imgformulaicon);
            return commonMethod.checkElementDisplayed(driver, imgformulaicon, "Check formula icon is displayed");
        }
    }
}
