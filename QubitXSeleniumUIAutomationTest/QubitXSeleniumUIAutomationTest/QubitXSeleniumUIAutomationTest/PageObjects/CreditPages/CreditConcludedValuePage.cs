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
    public class CreditConcludedValuePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public CreditConcludedValuePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //hardcoded now xpath to select investment summary
        
        private By editButton = By.XPath("//div[contains(text(), ' Edit ')]");
        private By discountRateDropDown = By.XPath("//span[contains(text(), 'Discount Rate Type')]/following-sibling::mat-form-field");
        private By constantDiscountRate = By.XPath("//mat-option/span[contains(text(), 'Constant Discount Rate')]");
        private By saveButton = By.XPath("//button[contains(text(), ' Save ')]");

        
        public void clickEditButton()
        {
            commonMethod.clickElement(driver, editButton, "Clicked edit button");
        }
        public void clickDiscountRateDropDown()
        {
            commonMethod.clickElement(driver, discountRateDropDown, "Clicked discountRateDropDown button");
        }
        public void selectConstantDiscountRate()
        {
            commonMethod.clickElement(driver, constantDiscountRate, "Clicked selectConstantDiscountRate button");
                        
        }
        public void clickSaveButton()
        {
            commonMethod.clickElement(driver, saveButton, "Clicked Save button");
        }
        //-----------------
       
    }
}
