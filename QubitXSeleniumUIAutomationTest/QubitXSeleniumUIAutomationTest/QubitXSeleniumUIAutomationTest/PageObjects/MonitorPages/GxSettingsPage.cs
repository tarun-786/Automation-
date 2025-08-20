using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxSettingsPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxSettingsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnSettings = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[6]");

        private By ddDecimal = By.XPath("//label[text()='Decimals']//following::mat-select/div/descendant::span/following::div[1]");

        private By ddLstDecimal = By.XPath("//span[text()=' 2 ']");

        private By btnSave = By.XPath("//button[text()='Save']");

        public void clickOnSettingsIcon()
        {
            commonMethod.clickElement(driver, icnSettings, "Clicked Settings Icon");
        }
        public void clickOnDecimalDropdown()
        {
            commonMethod.clickElement(driver, ddDecimal, "Clicked Decimal");
        }
        public void clickOnDecimalOption()
        {
            commonMethod.clickElement(driver, ddLstDecimal, "Clicked Decimal Option");
        }
        public void clickOnSaveButton()
        {
            commonMethod.clickElement(driver, btnSave, "Clicked Save Button");
        }

    }
}
