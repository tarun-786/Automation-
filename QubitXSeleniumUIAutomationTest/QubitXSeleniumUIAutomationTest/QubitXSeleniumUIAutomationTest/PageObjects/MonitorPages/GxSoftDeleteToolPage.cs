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
    public class GxSoftDeleteToolPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxSoftDeleteToolPage(IWebDriver driver) => this.driver = driver;

        private By checkUncheckAllOption = By.XPath("//div[@id='cdk-accordion-child-0']/descendant::label[1]");

        private By uncheckLastColumnOption = By.XPath("//div[@id='cdk-accordion-child-1']/descendant::label[5]");


        //common parameterized locator
        private static By getSoftDeleteDropdownLocatorByText(String text)
        {

            return By.XPath($"//mat-panel-title[contains(text(),'{text}')]");
           

        }

        private static By getCheckUncheckOptionLocatorByIndex(int optionIndex, int dropdownIndex)
        {

            //return By.XPath($"//div[@id='cdk-accordion-child-{index}']/descendant::label[{optionIndex}]");


            return By.XPath($"(//div[contains(@id, 'cdk-accordion-child')]/descendant::label[{optionIndex}])[{dropdownIndex}]");

        }


        // custom methods
        public void clickSoftDeleteDropdown(String text)
        {
            commonMethod.clickElement(driver, getSoftDeleteDropdownLocatorByText(text), "Clicked softDeleteRowDropdown");
        }

        public void clickCheckUncheckOption(int index, int optionIndex)
        {
            commonMethod.clickElement(driver, getCheckUncheckOptionLocatorByIndex(index, optionIndex), "Clicked checkUncheckAllOption");
        }

        public void clickUncheckLastColumnOption()
        {
            commonMethod.clickElement(driver, uncheckLastColumnOption, "Clicked uncheckLastColumnOption");
        }

    }
}
