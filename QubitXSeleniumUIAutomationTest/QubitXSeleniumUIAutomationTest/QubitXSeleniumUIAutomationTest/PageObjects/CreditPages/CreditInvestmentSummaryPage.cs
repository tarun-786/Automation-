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
    public class CreditInvestmentSummaryPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditInvestmentSummaryPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
        private By investmentSummaryItem = By.XPath("//table[@class='e-table']");

        public void clickInvestmentSummary()
        {
            commonMethod.clickElement(driver, investmentSummaryItem, "Clicked investment summary security");
        }
        //-------------------------
       
    }
}
