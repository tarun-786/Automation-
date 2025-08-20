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
    public class GxSetRowLevelPropertyPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxSetRowLevelPropertyPage(IWebDriver driver) => this.driver = driver;

        public By setRowLevelPropertyOption = By.XPath("(//span[contains(text(),'Set row level property')])[2]");

        public By setRowLevelPropertyDropdown = By.XPath("(//div[@id='placeholder'])[1]");


        //common parameterized locator
        private static By getExtractedAttributeInputLocatorByRowAndColumn(int row, int column)
        {
            return By.Id($"inputRow{row}Col{column}");
        }

        // custom methods
        public void clickExtractedAttribute(String value)
        {
            commonMethod.clickElementByExplicitWait(driver, commonMethod.getSpanLocatorByText(value), 30, "Clicked Extracted Attribute " + value);

        }

        public void rightClickExtractedAttribute(int row, int column)
        {
            commonMethod.rightClickElement(driver, getExtractedAttributeInputLocatorByRowAndColumn(row, column), "Right Clicked Extracted Attribute");

        }

        public void clickSetRowLevelPropertyOption()
        {
            commonMethod.clickElement(driver, setRowLevelPropertyOption, "Clicked setRowLevelPropertyOption");
        }

        public void clickRowLevelPropertyDropdown(String stepDescription)
        {
            commonMethod.clickElement(driver, setRowLevelPropertyDropdown, "Clicked " + stepDescription + " Dropdown");
        }

        public void selectRowLevelProperty(String value, String stepDescription)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(value), "Selected " + value + " in " + stepDescription);
        }

        public void selectCurrencyRowLevelProperty(String value)
        {
            commonMethod.clickElement(driver, commonMethod.getParagraphLocatorByText(value), "Selected " + value + " in Currency");
        }

        public void clickDeleteRowLevelProperty(String value)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(value), "Clicked " + value + " in Delete Row Level Property");
        }

    }
}
