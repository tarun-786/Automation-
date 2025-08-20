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
    public class GxMultiTagToolPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxMultiTagToolPage(IWebDriver driver) => this.driver = driver;

        private By multiTagTooltipIcon = By.XPath("//div[@class='mat-tooltip-trigger table-sidebar-tooltip notification-bedge left']");

        public By selectTemplateAttributesDropdown = By.XPath("//span[@class='e-input-group e-control-wrapper e-ddl e-lib e-keyboard']");

        public By multiTagCloseIcon = By.XPath("(//span[@class='close-icon'])[2]");

        
        // custom methods
        public void clickmultiTagTooltipIcon()
        {
            commonMethod.clickElementByExplicitWait(driver, multiTagTooltipIcon, 20, "Clicked multiTagTooltipIcon");
        }

        public void clickSelectTemplateAttributesDropdown()
        {
            commonMethod.clickElement(driver, selectTemplateAttributesDropdown, "Clicked selectTemplateAttributes");
        }

        public void selectTemplateAttribute(String value)
        {

            commonMethod.explicitWaitByVisibility(driver, commonMethod.getSpanLocatorByText(value));

            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(commonMethod.getSpanLocatorByText(value)));
            actions.Build().Perform();

            commonMethod.clickElement(driver, commonMethod.getSpanLocatorByText(value), value + " Selected");
        }

        public void clickMultiTagCloseIcon()
        {
            commonMethod.clickElement(driver, multiTagCloseIcon, "Clicked multiTagCloseIcon");
        }

    }
}
