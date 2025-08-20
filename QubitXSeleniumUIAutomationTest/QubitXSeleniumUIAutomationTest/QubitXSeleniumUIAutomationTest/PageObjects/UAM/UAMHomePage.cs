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

    internal class UAMHomePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();


        public UAMHomePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        By qxValuationButton = By.XPath("//div[contains(text(), 'Qx')]");
        By addEntities = By.XPath("//div[contains(text(), ' Add Entities ')]");
        public void selectQxValuation()
        {

            commonMethod.clickElement(driver, qxValuationButton, "Click to Qx Button ");
        }
        public void selectAddEntities()
        {
            commonMethod.clickElement(driver, addEntities, "Click to Qx Button ");

            //commonMethod
        }
    }
}

