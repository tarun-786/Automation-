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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GeneralDetailsPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GeneralDetailsPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By previewInGeneralDetails = By.XPath("//button[contains(text(), 'Preview')]");
        private By submitInGeneralDetails = By.XPath("//button[contains(text(), 'Submit')]");

        //button[contains(text(), 'Submit')]
        public void clickPreviewButtonInGeneralDetailsPage()
        {
            commonMethod.clickElement(driver, previewInGeneralDetails, "Clicked Preview Button In General Details Page");
        }

        public void clickSubmitButtonInGeneralDetailsPage()
        {
            commonMethod.clickElement(driver, submitInGeneralDetails, "Clicked Submit Button In General Details Page");
        }

    }
}
