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
    public class GxAdjustmentsToolPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxAdjustmentsToolPage(IWebDriver driver) => this.driver = driver;

        private By adjustmentNameInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[1]");

        private By adjustmentTypeDropdown = By.Id("text-container");

        private By addAdjustmentTypeOption = By.XPath("(//div[@class='basic-list-item'])[1]");

        private By lessAdjustmentTypeOption = By.XPath("(//div[@class='basic-list-item'])[2]");

        private By adjustmentsTooltipIcon = By.XPath("//div[@class='mat-tooltip-trigger table-sidebar-tooltip left ng-star-inserted']");

        private By adjustmentValueInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[2]");

        private By adjustmentCommentInput = By.XPath("//span[contains(text(),'Add Adjustment')]/following::input[3]");

        
        // custom methods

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

    }
}
