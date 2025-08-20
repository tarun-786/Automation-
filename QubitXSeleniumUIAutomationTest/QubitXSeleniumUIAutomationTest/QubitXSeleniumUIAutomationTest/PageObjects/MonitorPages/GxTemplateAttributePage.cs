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
    public class GxTemplateAttributePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxTemplateAttributePage(IWebDriver driver) => this.driver = driver;

        private By findTemplateAttributeIcon = By.XPath("//i[@class='mat-tooltip-trigger fa fa-info-circle pointer']");


        //common parameterized locator
        private static By getTemplateAttributeLocatorByIndex(int index)
        {
            //return By.XPath($"//tbody/tr[{index}]/td[1]/div[1]/span[1]");

            return By.XPath($"(//td[@class='first-col sticky-col main-first-col'])[{index}]");
        }

        private static By getRemoveTemplateAttributeLocatorByIndex(int index)
        {

            return By.XPath($"//div[@id='typedAttributeNameDisplayFirstCol{index}']//span[@class='attribute-close d-none ng-star-inserted']");
        }

        // custom methods

        public void clickTemplateAttribute(int index)
        {
            commonMethod.clickElement(driver, getTemplateAttributeLocatorByIndex(index), "Clicked templateAttribute");
        }

        public void clickSelectTemplateAttribute(String text)
        {
            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(text), "TemplateAttribute Selected");
        }

        public void clickFindTemplateAttributeIcon()
        {
            commonMethod.clickElement(driver, findTemplateAttributeIcon, "Clicked findTemplateAttributeIcon");
        }

        public void clickRemoveTemplateAttribute(int index)
        {
            commonMethod.clickElement(driver, getRemoveTemplateAttributeLocatorByIndex(index), "Clicked removeTemplateAttribute");
        }

    }
}
