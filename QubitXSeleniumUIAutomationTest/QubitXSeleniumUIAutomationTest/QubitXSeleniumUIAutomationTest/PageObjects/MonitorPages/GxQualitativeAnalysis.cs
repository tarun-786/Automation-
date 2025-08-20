using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxQualitativeAnalysis
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxQualitativeAnalysis(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By tabQualitativeAnalysis = By.XPath("//div[2][@mattooltipclass='newTooltipUI left']");

        private By btnAdd = By.XPath("(//span[text()='Add'])[1]");

        private By txtBoxTitle = By.XPath("//label[text()='Title']//following::input[1]");

        private By txtBoxCommentary = By.XPath("//label[text()='Commentary']//following::textarea");

        private By lblCommentary = By.XPath("//label[text()='Commentary']");

        private By btnAddQualitative = By.XPath("(//span[text()='Add'])[2]");

        public void clickOnQualitativeAnalysis()
        {
            commonMethod.clickElement(driver, tabQualitativeAnalysis, "Clicked Qualitative Analysis");
        }
        public void clickOnAddButton()
        {
            commonMethod.clickElement(driver, btnAdd, "Clicked Add Button");
        }
        public void setTitle()
        {
            commonMethod.clickElement(driver, txtBoxTitle, "Clicked Title");
            commonMethod.enterKeys(driver, txtBoxTitle,"Test", "Entered Title");
        }
        public void setCommentary()
        {
            commonMethod.scrollToElement(driver,lblCommentary, "Scroll to commentry");
            commonMethod.clickElement(driver, txtBoxCommentary, "Clicked Commentary");
            commonMethod.enterKeys(driver, txtBoxCommentary, "Testing", "Entered Commentary");
        }
        public void clickOnAddQualitative()
        {
            commonMethod.clickElement(driver, btnAddQualitative, "Clicked Add Qualitative");
        }
    }
}
