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
    public class GxExtractedAttributesPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxExtractedAttributesPage(IWebDriver driver) => this.driver = driver;

        private By addCommentInput = By.Id("comment");

        //common parameterized locator
        private static By getExtractedAttributeLocatorByRowAndColumn(int row, int column)
        {

            return By.Id($"row{row}col{column}");
            //return By.XPath($"//td[@id='row{row}col{column}']");

        }

        private static By getExtractedAttributeInputLocatorByRowAndColumn(int row, int column)
        {
            return By.Id($"inputRow{row}Col{column}");
        }


        private static By getSideBarTooltipLocatorByIndex(int index)
        {
            return By.XPath($"(//div[@class='mat-tooltip-trigger table-sidebar-tooltip left'])[{index}]");
        }


        // custom methods
        public void clickExtractedAttribute(int row, int column)
        {
            commonMethod.clickElementByExplicitWait(driver, getExtractedAttributeLocatorByRowAndColumn(row, column), 15, "Clicked extractedAttribute");

        }

        public void enterValueToExtractedAttribute(int row, int column, String value)
        {
            commonMethod.enterKeys3(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column), value, "Entered " + value + " to extractedAttribute");
        }

        public void clickSideBarTooltip(int index)
        {
            commonMethod.clickElement(driver, getSideBarTooltipLocatorByIndex(index), "Clicked commentsTooltip");
        }

        public void enterValueToComments(String value)
        {
            commonMethod.enterKeys3(driver, addCommentInput, value, 25, "Entered " + value + " to comments");
        }

        public void clickButton(String value, String stepDescription)
        {
            commonMethod.clickElement(driver, commonMethod.getButtonLocatorByText(value), "Clicked " + stepDescription + " Button");
        }

    }
}
