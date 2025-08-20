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
    public class CreditDiscountRatePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditDiscountRatePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
            private By concludedValuTab = By.XPath("//a[contains(text(), 'Concluded Value')]");
        private By calibrationTab = By.XPath("//a[contains(text(), 'Calibration')]");
        private By buildUpTab = By.XPath("//a[contains(text(), 'Build-up')]");

        public void clickConcludedValueTab()
        {
            commonMethod.clickElement(driver, concludedValuTab, "Clicked concludedValuTab");
        }
        public void clickCalibrationTab()
        {
            commonMethod.clickElement(driver, calibrationTab, "Clicked calibrationTab");
        }
        public void clickBuildUpTab()
        {
            commonMethod.clickElement(driver, buildUpTab, "Clicked buildUpTab");
        }
        //-------------------------
    }
}
