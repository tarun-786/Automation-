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
    public class GxHeaderPropertiesPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxHeaderPropertiesPage(IWebDriver driver) => this.driver = driver;

        //hardcoded now xpath to select investment summary

        private By leftSectionAdjustIcon = By.XPath("//div[@class='left-section-adjust']//span");

        private By headerPropertiesDropdown = By.XPath("(//span[@class='open-actionform mr-0'])[1]");

        private By templateDropdown = By.XPath("//span[@aria-label='dropdownlist']");

        //private By applyPropertiesDropdown = By.XPath("(//div[@aria-haspopup='menu'])[5]");

        //private By selectBusinessUnit = By.XPath("//label[@for='mat-radio-11-input']//span[@class='mat-radio-label-content']");

        private By applyButton = By.XPath("//span[@class='apply-btn float-right w-100']");


        //common parameterized locator
        private static By getDropDownLocatorByRowAndColumn(int row, int column)
        {
            return By.XPath($"//tbody/tr[{row}]/td[{column}]/div[1]/div[1]/label[1]");
        }

        private static By getSelectTemplateLocatorByIndex(int index)
        {
            return By.XPath($"//ul[@id='mapTemplate_options'][1]//li[{index}]");
        }

        // custom methods
        public void clickLeftSectionAdjustIcon()
        {
            commonMethod.clickElementByExplicitWait(driver, leftSectionAdjustIcon, 25, "Clicked leftSectionAdjustIcon");
        }

        public void clickHeaderPropertiesDropdown()
        {
            commonMethod.clickElement(driver, headerPropertiesDropdown, "Clicked headerPropertiesDropdown");
        }

        public void clickTemplateDropdown()
        {
            commonMethod.clickElementByExplicitWait(driver, templateDropdown, 10, "Clicked templateDropdown");
        }

        public void clickSelectTemplate(String value)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(value), value + "  Template Selected");
        }

        public void clickDropdown(int row, int column, string stepDescription)
        {
            commonMethod.clickElementByExplicitWait(driver, getDropDownLocatorByRowAndColumn(row, column), 10, "Clicked "+ stepDescription + " Dropdown");
        }

        public void clickSelectPeriod(String text)
        {
            commonMethod.clickElementByExplicitWait(driver, commonMethod.getSpanLocatorByText(text), 10, "Period Selected");
        }

        public void clickSelectUnit(String text)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(text), "Unit Selected");
        }

        public void clickSelectCurrency(String text)
        {
            commonMethod.clickElement(driver, commonMethod.getParagraphLocatorByText(text), "Currency Selected");
        }

        /*        public void clickSelectBusinessUnit()
                {
                    commonMethod.clickElement(driver, selectBusinessUnit, "BusinessUnit Selected");
                }*/

        public void clickApplyPropertiesDropdown(int index)
        {
            By applyPropertiesDropdown = By.XPath($"(//div[@aria-haspopup='menu'])[{index}]");

            commonMethod.clickElement(driver, applyPropertiesDropdown, "Clicked Apply Properties Dropdown");
        }

        public void clickSelectApplyProperties(String text)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(text), "Apply Properties Selected");
        }

        public void clickApplyButton()
        {
            commonMethod.clickElement(driver, applyButton, "Clicked applyButton");
        }

    }
}
