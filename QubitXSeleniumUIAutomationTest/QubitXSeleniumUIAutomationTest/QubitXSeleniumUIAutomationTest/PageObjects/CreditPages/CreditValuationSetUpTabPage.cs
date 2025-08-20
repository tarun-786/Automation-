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
    public class CreditValuationSetUpTabPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditValuationSetUpTabPage(IWebDriver driver)
        {
            this.driver = driver;
        }

                
        private By floatingBaseRateCurve = By.XPath("//div[contains(text(),' Floating Base Rate Curve ')]/following-sibling::div");        
        private By editInValuationSetUpTabPage = By.XPath("//button[contains(text(), 'Edit')]");
        //button[contains(text(), 'Preview')]
        public void clickEditButtonInValuationSetUpTab()
        {
            commonMethod.clickElement(driver, editInValuationSetUpTabPage, "Clicked editInValuationSetUpTabPage");
        }
        public string getFloatingBaseRateCurveValue()
        {            
            string floatingBaseRateValue = commonMethod.getElementText(driver, floatingBaseRateCurve, "Get value of  Floating Base Rate Curve ");
            return floatingBaseRateValue;
        }
        
        //-------------------------
    }
}
