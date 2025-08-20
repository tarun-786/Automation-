using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxShowAndHideTabPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxShowAndHideTabPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnAdjustments = By.XPath("(//button[text()='Apply ']//following::mat-select[2]/following::span[@class='editIcon ng-star-inserted']/div)[1]");

        private By lblShowHideTabs = By.XPath("//span[text()='Show/Hide Tabs']");

        private By btnSave = By.XPath("//button[text()=' Save ']");

        private By chkBoxShowHide = By.XPath("//input[@type='checkbox']");

        private By chkBoxIncomeStatement = By.XPath("(//label[@class='mat-checkbox-layout'])[1]");

        private By chkBoxBalanceSheet = By.XPath("(//label[@class='mat-checkbox-layout'])[2]");

        private By btnReset = By.XPath("//button[text()=' Reset ']");
        private By chkCovenant = By.XPath("(//label[@class='mat-checkbox-layout'])[6]");

        private By chkCapTable = By.XPath("(//label[@class='mat-checkbox-layout'])[7]");
       
        public void clickOnAdjustmentsIcon()
        {
            commonMethod.clickElement(driver, icnAdjustments, "Selected Period Type");
        }
        public void clickOnSaveButton()
        {
            commonMethod.clickElement(driver, btnSave, "Selected Period Type");
        }
        public String getShowAndHideText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblShowHideTabs);
            return commonMethod.getElementText(driver, lblShowHideTabs, " in searchCompany");
        }
        public List<string> selectCheckBox()
        {
            IList<IWebElement> chkBoxes = driver.FindElements(lblShowHideTabs);
            List<string> checkBoxTexts = new List<string>();

            foreach (IWebElement checkBox in chkBoxes)
            {
                IJavaScriptExecutor jsExec = (IJavaScriptExecutor)driver;
                jsExec.ExecuteScript("arguments[0].click();", checkBox);

                // Assuming you want to return the text of each checkbox
                checkBoxTexts.Add(checkBox.Text);
            }

            return checkBoxTexts;
        }
        public void clickOnIncomeStatementCheckBox()
        {
            commonMethod.clickElement(driver, chkBoxIncomeStatement, "Selected Period Type");
        }
        public void clickOnBalanceSheetCheckBox()
        {
            commonMethod.clickElement(driver, chkBoxBalanceSheet, "Selected Period Type");
        }
        public void clickOnResetButton()
        {
            commonMethod.clickElement(driver, btnReset, "Selected Period Type");
        }
        public void clickOnCovenantCheckBox()
        {
            commonMethod.clickElement(driver, chkCovenant, "Selected Period Type");
        }
        public void clickOnCapTableCheckBox()
        {
            commonMethod.clickElement(driver, chkCapTable, "Selected Period Type");
        }
       
    }
}
