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
    public class CreditCalibrationPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditCalibrationPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
        private By refreshButton = By.XPath("//div[contains(text(), ' Amendment Date: ')]/i");
        private By lessApplicableBenchmarkRate = By.XPath("//td[contains(text(), ' Less: applicable benchmark risk-free rate as of Amendment Date ')]/span");
        private By plusApplicableBenchmarkRate = By.XPath("//td[contains(text(), ' Plus: applicable benchmark risk-free rate as of Valuation Date ')]/span");
        //private By saveButton = By.XPath("//button[contains(text(), ' Save ')]");
        //private By saveButtonDisabled = By.XPath("//button[@ng-reflect-disabled='true']");
        private By saveButtonDisabled = By.XPath("(//button[@disabled])[1]");        
        private By editInDiscountRateTabPage = By.XPath("//div[contains(text(), ' Edit ')]");

        public bool checkSaveButtonDisabled()
        {            
            bool disabled = commonMethod.checkElementPresent(driver, saveButtonDisabled, "Clicked refresh button");
            return disabled;
        }
        public void clickEditButtonInDiscountRateTab()
        {
            commonMethod.clickElement(driver, editInDiscountRateTabPage, "Clicked editInDiscountRateTabPage");
        }
        public void clickRefreshButton()
        {
            commonMethod.clickElement(driver, refreshButton, "Clicked refresh button");
        }
        public void clickLessApplicableBenchmarkRate()
        {
            commonMethod.clickElement(driver, lessApplicableBenchmarkRate, "Clicked lessApplicableBenchmarkRate button");
        }
        public void clickPlusApplicableBenchmark()
        {
            commonMethod.clickElement(driver, plusApplicableBenchmarkRate, "Clicked plusApplicableBenchmarkRate button");
        }
        //public void clickSaveButton()
        //{
        //    commonMethod.clickElement(driver, saveButton, "Clicked Save button");
        //}
        //-----------------
       
    }
}
