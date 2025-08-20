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


using OpenQA.Selenium;
using System;
using System.Threading;
using AventStack.ExtentReports;

namespace QubitXSeleniumUIAutomationTest.PageObjects
{
    
    internal class HomePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();
        

        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void selectFund(string fundName)
        {
            By fund = By.XPath("//p[contains(text(),'" + fundName + "')]");
            commonMethod.clickElement(driver, fund, "Click to Fund ");
        }

    }
}

