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
    public class CreditPortfolioSummaryPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditPortfolioSummaryPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
            private By portfolioSummary = By.XPath("(//span[contains(text(), 'Philipson Wine ApS')])[2]");

        public void clickPortfolioSummary()
        {
            commonMethod.clickElement(driver, portfolioSummary, "Clicked investment summary security");
        }
        //-------------------------
    }
}
