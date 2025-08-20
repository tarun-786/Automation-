using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxAddDataPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxAddDataPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnAddData = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[5]");

        private By ddAttribute = By.XPath("//label[text()='Attributes']//following::input[1]");

        private By ddLstAttribute = By.XPath("//span[text()='GrossProfit 22']");

        private By ddCurrency = By.XPath("//label[text()='Currency']//following::mat-select[1]/div/div/div");

        private By ddUnit = By.XPath("//label[text()='Unit']//following::mat-select[1]/div/div/div");

        private By ddVersion = By.XPath("//label[text()='Version']//following::mat-select[1]/div/div/div");

        private By ddBusinessUnit = By.XPath("//label[text()='Business Unit']//following::mat-select[1]/div/div/div");

        private By ddPeriod = By.XPath("//label[text()='Period']//following::mat-select[1]/div/div/div");

        private By txtBoxEnterValue = By.XPath("//label[text()='Enter Value']//following::input[1]");

        private By btnSave = By.XPath("//span[text()='Save']");
        private By lblAttribute = By.XPath("(//span[@class='mat-option-text']//span)[1]");
        private By lblAdd = By.XPath("//span[text()='Add']");
       

        public void clickOnAddDataIcon()
        {
            commonMethod.clickElement(driver, icnAddData, "Clicked on Add Data");
        }
        public void selectAttribute()
        {
            commonMethod.clickElement(driver, ddAttribute, "Clicked on Attribute");
            commonMethod.enterKeys(driver, ddAttribute, "Gross", "Entered Attribute");
            commonMethod.clickElement(driver, ddLstAttribute, "Clicked on the Attribute");
        }
        public void setEnterValue()
        {
            commonMethod.clickElement(driver, txtBoxEnterValue, "Clicked on Enter Value text box");
            commonMethod.enterKeys(driver, txtBoxEnterValue, "10", "Entered values");
        }
        public void clickOnSaveButton()
        {
            commonMethod.clickElement(driver, btnSave, "Clicked on Save Button");
        }
        public void enterAttributeName(string attributeName)
        {
            commonMethod.clickElement(driver, ddAttribute, "Clicked on Attribute");
            commonMethod.enterKeys(driver, ddAttribute, attributeName, "Entered Attribute");
            commonMethod.clickElement(driver, lblAttribute, "Clicked on Attribute");
        }
        public void clickOnAdd()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAdd);
            commonMethod.clickElement(driver, lblAdd, "Clicked ");
        }

       
    }
}
