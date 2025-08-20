using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxEntitySwitcherPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxEntitySwitcherPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By icnEntitySwitcher = By.XPath("//i[@class='fa-solid fa-caret-down icon-position ng-star-inserted']");

        private By txtNameOfBusinessUnit = By.XPath("//input[@placeholder='Enter']");

        private By icnEdit = By.XPath("(//span[@class='editIcon ng-star-inserted'])[1]");

        private By icnDelete = By.XPath("//span[@class='ng-star-inserted']");

        private By icnCancel = By.XPath("//div[@class='close-icon']");

        private By icnArchive = By.XPath("(//span[@class='p-inputswitch-slider'])[3]");

        private By icnMBUDelete = By.XPath("(//div[@class='ng-star-inserted']/div/s73-icon-button/div/s73-icon/div/i-tabler)[3]");

        private By lblCompanyTitle = By.XPath("//div[@class='company-title']");

        private By lblTitle = By.XPath("//div[@class='company-title']");

        private By lblCompany = By.XPath("(//span[@class='icon-text'])[1]");

        private By icnMBUEdit = By.XPath("(//span[@class='editIcon ng-star-inserted'])[2]");

        private By icnMBUNameEdit = By.XPath("(//span[@class='editIcon ng-star-inserted'])[3]");

        private By txtMBUUnitName = By.XPath("//input[@class='inputBox ng-pristine ng-valid ng-touched']");

        private By lblMBUName = By.XPath("//div[contains(text(),' Business Unit')]/following::li");

        private By drpFilter = By.XPath("//select[@class='filter-select-container user-preference-filter ng-pristine ng-valid ng-touched']");

        private By lblCompanyName = By.XPath("(//span[@class='icon-text'])[1]");

        private By lstAToZ = By.XPath("//option[@value='A_TO_Z']");

        private By lstZToA = By.XPath("//option[@value='Z_TO_A']");

        private By lstNewToOld = By.XPath("//option[@value='NEW_TO_OLD']");

        private By lstOldToNew = By.XPath("//option[@value='OLD_TO_NEW']");

        private By lstLastUsed = By.XPath("//option[@value='LAST_USED']");

        private By msgError = By.CssSelector("mat-error[class='mat-error companyExistError ng-star-inserted']");

        private By lblentityCompanyName = By.XPath("(//span[@class='icon-text'])[5]");

        private By btnAdd = By.XPath("(//div[@class='large primary'])[last()]");

        private By txtSearch = By.XPath("//input[@id='undefined']");

        private By lblToast = By.XPath("//div[@class='mat-dialog-content']");

        private By btnYes = By.XPath("//span[text()='Yes']");

        private By lblBusinessUnit = By.XPath("//div[text()='Business Unit 3']");

        private By txtEditMBUName = By.XPath("//div[@class='row descriptionRow']/div/input");

        private By txtMbuName = By.XPath("//input[@class='inputBox ng-valid ng-dirty ng-touched']");

        private By lblEntityCompanyName = By.XPath("(//span[@class='icon-text'])[4]");

        private By icnCompanyEdit = By.XPath("(//span[@class='editIcon ng-star-inserted'])[1]");

        private By lblMBU = By.XPath("(//span[text()=' Business Unit 2 '])[2]");

        public void clickEntitySwitcherIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEntitySwitcher);
            commonMethod.clickElement(driver, icnEntitySwitcher, "clicked Entity Switcher Icon");
        }
        public void enterNameOfBusinessUnit(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtNameOfBusinessUnit);
            commonMethod.clickElement(driver, txtNameOfBusinessUnit, "Entered NameOfBusinessUnit");
            commonMethod.clearText(driver, txtNameOfBusinessUnit, "Entered NameOfBusinessUnit");
            commonMethod.enterKeys(driver, txtNameOfBusinessUnit, text, "Entered NameOfBusinessUnit");
        }
        public void enterSearchCompany(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearch);
            commonMethod.clickElement(driver, txtSearch, "Entered NameOfBusinessUnit");
            commonMethod.enterKeys(driver, txtSearch, text, "Entered NameOfBusinessUnit");
        }
        public Boolean isEditIconDisplayed()
        {
            commonMethod.mouseHover(driver, icnEdit);
            commonMethod.explicitWaitByVisibility(driver, icnEdit);
            return commonMethod.checkElementDisplayed(driver, icnEdit, "Edit Icon is displayed");
        }
        public Boolean isDeleteIconDisplayed()
        {
            commonMethod.mouseHover(driver, icnDelete);
            commonMethod.explicitWaitByVisibility(driver, icnDelete);
            return commonMethod.checkElementDisplayed(driver, icnDelete, "Delete Icon is displayed");
        }
        public void clickOnCancelIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnCancel);
            commonMethod.clickElement(driver, icnCancel, "clicked Cancel Icon");
        }
        public void clickOnArchiveIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnArchive);
            commonMethod.clickElement(driver, icnArchive, "clicked Archive Icon");
        }
        public Boolean isMBUDeleteIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, icnMBUDelete);
            return commonMethod.checkElementDisplayed(driver, icnMBUDelete, "MBU Delete Icon is displayed");
        }
        public String getTableHeader()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTitle);
            return commonMethod.getElementText(driver, lblTitle, "get Company title");
        }
        public void clickOnCompanyLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompany);
            commonMethod.clickElement(driver, lblCompany, "clicked Comapny label Icon");
        }
        public void clickOnMBUEditIcon()
        {
            commonMethod.mouseHover(driver, icnMBUEdit);
            commonMethod.explicitWaitByVisibility(driver, icnMBUEdit);
            commonMethod.clickElement(driver, icnMBUEdit, "clicked MBU Edit Icon");
        }
        public void clickOnMBUCompanyIcon()
        {
            commonMethod.mouseHover(driver, icnCompanyEdit);
            commonMethod.explicitWaitByVisibility(driver, icnCompanyEdit);
            commonMethod.clickElement(driver, icnCompanyEdit, "clicked MBU Edit Icon");
        }
        public void clickOnMBUNameEditIcon()
        {
            commonMethod.mouseHover(driver, icnMBUNameEdit);
            commonMethod.explicitWaitByVisibility(driver, icnMBUNameEdit);
            commonMethod.clickElement(driver, icnMBUNameEdit, "clicked MBU Edit Icon");
        }
        public void enteBusinessUnitName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtMBUUnitName);
            commonMethod.clickElement(driver, txtMBUUnitName, "Entered edit MBU name");
            commonMethod.clearText(driver, txtMBUUnitName, "Entered edit MBU name");
            commonMethod.enterKeys(driver, txtMBUUnitName, text, "Entered edit MBU name");
        }
        public String getMBUNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblMBUName);
            return commonMethod.getElementText(driver, lblMBUName, "get MBU name title");
        }
        public void clickOnFilter()
        {
            commonMethod.explicitWaitByVisibility(driver, drpFilter);
            commonMethod.clickElement(driver, drpFilter, "clicked Filter");
        }
        public String getCompanyNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompanyName);
            return commonMethod.getElementText(driver, lblCompanyName, "get Company name");
        }
        public void clickOnFilterAToZ()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAToZ);
            commonMethod.clickElement(driver, lstAToZ, "clicked Filter option AToZ");
        }
        public void clickOnFilterZToA()
        {
            commonMethod.explicitWaitByVisibility(driver, lstZToA);
            commonMethod.clickElement(driver, lstZToA, "clicked Filter option ZToA");
        }
        public void clickOnFilterNewToOld()
        {
            commonMethod.explicitWaitByVisibility(driver, lstNewToOld);
            commonMethod.clickElement(driver, lstNewToOld, "clicked Filter option NewToOld");
        }
        public void clickOnFilterOldToNew()
        {
            commonMethod.explicitWaitByVisibility(driver, lstOldToNew);
            commonMethod.clickElement(driver, lstOldToNew, "clicked Filter option OldToNew");
        }
        public void clickOnFilterLastUsed()
        {
            commonMethod.explicitWaitByVisibility(driver, lstLastUsed);
            commonMethod.clickElement(driver, lstLastUsed, "clicked Filter option LastUsed");
        }
        public String getErrorText()
        {
            commonMethod.explicitWaitByVisibility(driver, msgError);
            return commonMethod.getElementText(driver, msgError, "get MBU name titleBusiness Unit name already exist.");
        }
        public String getentityCompanyNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblentityCompanyName);
            return commonMethod.getElementText(driver, lblentityCompanyName, "get getentityCompanyName Text");
        }
        public String getAddButtonText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAdd);
            return commonMethod.getElementText(driver, btnAdd, "get btnAdd Text");
        }
        public void clickOnAddButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAdd);
            commonMethod.clickElement(driver, btnAdd, "clicked Add button");
        }
        public Boolean isToastDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblToast);
            return commonMethod.checkElementDisplayed(driver, lblToast, "Toast displayed");
        }
        public void clickOnYesButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnYes);
            commonMethod.clickElement(driver, btnYes, "clicked Yes button");
        }
        public Boolean isBusinessUnitDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblBusinessUnit);
            return commonMethod.checkElementDisplayed(driver, lblBusinessUnit, "isBusinessUnitDisplayed displayed");
        }
        public void enteEditBusinessUnitName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtEditMBUName);
            commonMethod.clickElement(driver, txtEditMBUName, "Entered edit MBU name");
            Thread.Sleep(2000);
            commonMethod.clearText(driver, txtEditMBUName, "Entered edit MBU name");
            Thread.Sleep(2000);
            commonMethod.enterKeys(driver, txtEditMBUName, text, "Entered edit MBU name");
        }
        public String getEntityCompanyNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEntityCompanyName);
            return commonMethod.getElementText(driver, lblEntityCompanyName, "get getEntityCompanyNameText Text");
        }
        public void clickOnEntityCompanyName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEntityCompanyName);
            commonMethod.clickElement(driver, lblEntityCompanyName, "clicked Entity Company Name");
        }
        public void clickOnMBU()
        {
            commonMethod.explicitWaitByVisibility(driver, lblMBU);
            commonMethod.clickElement(driver, lblMBU, "clicked Entity Company Name");
        }
        public String getEntityMBUNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblMBU);
            return commonMethod.getElementText(driver, lblMBU, "get getEntityCompanyNameText Text");
        }
    }
}
