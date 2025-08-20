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

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class CreditValuationPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditValuationPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
        private By discountRateTab = By.XPath("//span[contains(text(), 'Discount Rate')]");

        private By valuationSetupTab = By.XPath("//span[contains(text(), 'Details')]");

        public void clickDiscountRateTab()
        {
            commonMethod.clickElement(driver, discountRateTab, "Clicked discountRateTab");
        }
        public void clickValuationSetupTab()
        {
            commonMethod.clickElement(driver, valuationSetupTab, "Clicked valuationSetupTab");
        }
        //-------------------------
    }
}
