using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.GxPages
{
    public class GxAuditModePage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxAuditModePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnAuditMode = By.XPath("(//div[@mattooltipclass='newTooltipUI left'])[3]");

        private By lblHeaders = By.XPath("(//span[@class='comment-list'])[1]");

        private By btnDownload = By.XPath("//div[text()=' Download ']");

        private By lstDownloadThePage = By.XPath("//span[text()=' Download this page ']");

        private By btnOk = By.XPath("//span[text()='Ok']");

        public void clickOnAuditMode()
        {
            commonMethod.clickElement(driver, icnAuditMode, "Clicked Audit Mode");
        }
        public void clickOnHeaders()
        {
            commonMethod.clickElement(driver, lblHeaders, "Clicked Headers");
        }
        public void clickOnDownloadButton()
        {
            commonMethod.clickElement(driver, btnDownload, "Clicked Download button");
        }
        public void clickOnDownloadThePageList()
        {
            commonMethod.clickElement(driver, lstDownloadThePage, "Clicked Download the page list");
        }
        public void clickOnOKButton()
        {
            commonMethod.clickElement(driver, btnOk, "Clicked Ok Button");
        }

    }
}
