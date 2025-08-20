
using OpenQA.Selenium;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class PhaseManagementPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public PhaseManagementPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By btnCancelPhaseSetButton = By.XPath("(//span[text()='Cancel'])[2]");
        private By lblStartDate = By.XPath("//tbody/tr[1]/td[2]/p-dropdown[1]/div[1]/div");
        private By drpStartDate = By.XPath("(//div[@role='button'])[5]");
        private By lstDuplicateStartDate = By.XPath("(//span[text()='Dec 31, 2018'])[last()]");
        //adding a locator
        private By firstStartDateAfterlstDuplicateDate = By.XPath("(//span[text()='Jan 1, 2019'])[last()]");
        private By lstStartDate = By.XPath("(//span[text()='Dec 31, 2019'])[last()]");
        private By btnAddAPhase = By.XPath("//span[text()='Add a Phase']");
        private By drpSecondPhaseStartDate = By.XPath("(//div[@role='button'])[6]");
      
        private By drpPhaseStartDate = By.XPath("//span[contains(text(),'Start Date')]/following::div[1]");
        //chaNGED DATE HERE from 31 to 1 jan;
        private By lstSecondPhaseStartDate = By.XPath("(//span[text()='Jan 1, 2020'])[last()]");
        //updated
        private By lstSecondPhaseEndDate = By.XPath("(//span[text()='Dec 31, 2022'])[last()]");
        private By drpThirdPhaseStartDate = By.XPath("(//div[@role='button'])[8]");
        //changed date here also 
        private By lstThirdPhaseStartDate = By.XPath("//span[text()='Jan 1, 2023']");
        private By lstThirdPhaseEndDate = By.XPath("//span[text()='Jul 09, 2024']");
        private By drpEndPeriod = By.XPath("(//div[@role='button'])[last()]");
        //adding a new xpath
        private By initialStartDate=By.XPath("(//span[text()='Jan 1, 2018'])[last()]");
        //private By lblPhaseSet = By.XPath("//body//app-root//app-side-bar//li[2]");

        private string lblPhaseSet = "//span[contains(text(),'${text}')]/parent::a";

        //private string icnPhaseError = "span[contains(text(),'${text}')]/following-sibling::img";
        private string icnPhaseError = "//div[@class='phase_error_state ng-star-inserted']/img";

        //private By deletePhase3 = By.XPath("//tbody/tr[3]/td[4]/div[1]/img[1]");
        //updating its xpath 
        private By deletePhase3 = By.XPath("//table/tbody/tr[3]/td[4]/div/span[normalize-space()='Delete']");
        private By lblNameInDeleteBox = By
            .XPath("//label[contains(text(),'TYPE “CONFIRM” TO CONTINUE')]/following-sibling::input");
        private By btnDeletePhase3 = By.XPath("//span[text()='Yes, Delete']");
        private By txtNameInDeleteBox = By
            .XPath("//input[@class='p-inputtext p-component p-element confirmText ng-untouched ng-pristine ng-valid']");
        private By drpMapPhaseDropDown = By.XPath("(//div[@class='p-dropdown-trigger'])[5]");

       
        private By lblEndPeriodLastLocator = By.XPath("(//span[@class='ng-star-inserted'])[last()]");

        private By drpCalendarisation = By.XPath("//label[contains(text(),'Calendarisation required')]/following::div[@role='button']");

       // private By lstPeriod = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']");
        //updating its xpath
        private By lstPeriod = By.XPath("(//p-dropdownitem[@class='p-element ng-star-inserted'])[last()]");

        private By periodStartDate = By.XPath("//span[@class='start_date']");

        private By periodEndDate = By.XPath("//span[@class='end_date']");

        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //private By confirmButton = By.XPath("//span[contains(text(),'Confirm & Proceed')]/parent::button");
        //updating xpath of this 
        private By confirmButton = By.XPath("//span[contains(text(),'Create')]/parent::button");

        private By addPhaseButton = By.XPath("//span[contains(text(),'Add a Phase')]/parent::button");

        private string errorPhaseSet = "//span[contains(text(),'${text}')]/parent::div/parent::div";

        private By emptyPhaseSet = By.XPath("//span[contains(text(),'Empty')]/parent::div/parent::div");
        private By emptyPhaseSet2 = By.XPath("//font[contains(text(),'Empty')]/parent::font/parent::span/parent::div/parent::div");

        private By errorPhaseDateRange = By.XPath("(//div[@role='button'])[6]/parent::div/parent::p-dropdown");

        private By cancelPhaseSetBtn = By.XPath("//span[contains(text(),'Create new phase set')]/following::span[contains(text(),'Cancel')]");

        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// 
        // private By editPhaseDateSaveBtn = By.XPath("//span[contains(text(),'Edit parameters')]/following::span[text()='Confirm & Proceed']");
        private By editPhaseDateSaveBtn = By.XPath("//button[@class='p-ripple p-element p-button p-component modal_main_btn']/span");
        private By editPhaseDateConfirmBtn = By.XPath("//span[contains(text(),'Update table period')]/following::span[text()='Confirm']");

        private By btnManagePhaseCancel = By.XPath("//span[text()='Cancel']");
        private By lblPhasePeriod = By.XPath("//div[@class='period_type_section']/span[@class='line_item_prop_value']");
        private By lblManagePhase = By.XPath("//div[@class='sBarTitle ng-star-inserted']/h5");
        private By lblMapPhase = By.XPath("//span[text()='Map phase sets and define formula']");

        //added
        private By firstStartPeriod = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']");
        private String startDates = "(//p-dropdownitem[@class='p-element ng-star-inserted'])[${index}]";
        private String endDates = "(//p-dropdownitem[@class='p-element ng-star-inserted'])[${index}]";
        private string datesDcfSummary = "(//th[@id='date'])[${index}]";

        public void clickCancelPhaseSetButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnCancelPhaseSetButton);
            commonMethod.clickElement(driver, btnCancelPhaseSetButton, "Cancel Phase Set");
        }

        public void clickOnStartPeriodDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, lblStartDate);
            commonMethod.clickElement(driver, lblStartDate, "clickOnStartPeriodDropdown");
        }

        public void clickOnEndPeriodDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpEndPeriod);
            commonMethod.clickElement(driver, drpEndPeriod, "clickOnEndPeriodDropdown");
        }

        public void clickOnPhaseOneStartDate()
        {
            commonMethod.explicitWaitByVisibility(driver, drpStartDate);
            commonMethod.clickElement(driver, drpStartDate, "clickOnPhaseOneStartDate");
        }

        public void clickOnPhaseOneDuplicateDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstDuplicateStartDate);
            commonMethod.clickElement(driver, lstDuplicateStartDate, "clickOnPhaseOneDuplicateStartDate");
        }

        public void clickOnPhaseOneEndDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstStartDate);
            commonMethod.clickElement(driver, lstStartDate, "clickOnPhaseOneEndDate");
        }

        public void clickOnSecondPhaseStartDateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpSecondPhaseStartDate);
            commonMethod.clickElement(driver, drpSecondPhaseStartDate, "selectSecondPhaseStartDate");
        }


        public void clickOnPhaseStartDateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpPhaseStartDate);
            commonMethod.clickElement(driver, drpPhaseStartDate, "clickOnPhaseStartDateDropdown");
        }

        public void selectSecondPhaseStartDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSecondPhaseStartDate);
            commonMethod.clickElement(driver, lstSecondPhaseStartDate, "lstSecondPhaseStartDate");
        }

        public void clickOnSecondPhaseEndDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSecondPhaseEndDate);
            commonMethod.clickElement(driver, lstSecondPhaseEndDate, "clickOnSecondPhaseEndDate");
        }

        public void clickOnThirdPhaseStartDateDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpThirdPhaseStartDate);
            commonMethod.clickElement(driver, drpThirdPhaseStartDate, "selectThirdPhaseStartDate");
        }


        public void selectThirdPhaseStartDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstThirdPhaseStartDate);
            commonMethod.clickElement(driver, lstThirdPhaseStartDate, "selectThirdPhaseStartDate");
        }

        public void clickOnThirdPhaseEndDate()
        {

            commonMethod.explicitWaitByVisibility(driver, lstThirdPhaseEndDate);
            commonMethod.scrollToElement(driver, lstThirdPhaseEndDate, "clickOnThirdPhaseEndDate");
            commonMethod.clickElement(driver, lstThirdPhaseEndDate, "clickOnThirdPhaseEndDate");
        }

        public void     clickFirstPeriodElement()
        {

            List<string> periodList = commonMethod.getListElements(driver, firstStartPeriod, "Get period list elements");

            string firstElement = periodList[0];

            //commonMethod.clickElement(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", lastElement)), "Clicked " + lastElement);

            commonMethod.clickElementsByIndex(driver, firstStartPeriod, 0, "Clicked " + firstElement);

        }

        public void clickLastPeriodElement()
        {
            commonMethod.explicitWaitByVisibility(driver, lstPeriod);

            List<string> periodList = commonMethod.getListElements(driver, lstPeriod, "Get period list elements");

            string lastElement = periodList[periodList.Count - 1];

            //commonMethod.clickElement(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", lastElement)), "Clicked " + lastElement);

            commonMethod.clickElement(driver, lblEndPeriodLastLocator, "Clicked " + lastElement);

        }

        public void clickPhaseSet(string phaseSetName)
        {

            commonMethod.WaitUntilElementClickable(driver, By.XPath(lblPhaseSet.Replace("${text}", phaseSetName)));
            commonMethod.clickElement(driver, By.XPath(lblPhaseSet.Replace("${text}", phaseSetName)), "click on " + phaseSetName);


        }

        public void clickOnDeletePhase3()
        {
            //

            commonMethod.explicitWaitByVisibility(driver, deletePhase3);
            commonMethod.clickElement(driver, deletePhase3, "clickOnDeletePhase3");
        }

        public void clickDeletePhase3()
        {
            commonMethod.explicitWaitByVisibility(driver, lblNameInDeleteBox);

            commonMethod.enterKeys2(driver, lblNameInDeleteBox, "CONFIRM", "Enter CONFIRM in delete box");

            commonMethod.clickElement(driver, btnDeletePhase3, "clickDeletePhase3");


        }

        public void clickMapPhaseDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMapPhaseDropDown);
            commonMethod.clickElement(driver, drpMapPhaseDropDown, "clickMapPhaseDropDown");
        }



        public void clickOnDrpCalendarisation(int index)
        {
            commonMethod.clickElementsByIndex(driver, drpCalendarisation, index, "clickOnDrpCalendarisation");
        }



        public string getPeriodStartDateText()
        {
            commonMethod.fluentWaitByVisibility(driver, periodStartDate);
            return commonMethod.getElementText(driver, periodStartDate, "get periodStartDateText");
        }


        public string getPeriodEndDateText()
        {
            commonMethod.fluentWaitByVisibility(driver, periodEndDate);
            return commonMethod.getElementText(driver, periodEndDate, "get periodEndDateText");
        }


        public By getCreatePhaseButton()
        {
            return confirmButton;
        }

        public void clickOnConfirmButton()
        {
            commonMethod.explicitWaitByVisibility(driver, confirmButton);
            commonMethod.clickElement(driver, confirmButton, "Clicked Confirm Button");

        }

        public By getAddPhaseButton()
        {
            return addPhaseButton;
        }

        public By getEmptyStrikeOutFormat()
        {
            return emptyPhaseSet;
        }
        //adding new
        public By getEmptyStrikeOutFormat2()
        {
            return emptyPhaseSet2;
        }

        public By getPhaseSetErrorPreview(string phaseSetName)
        {

            return By.XPath(errorPhaseSet.Replace("${text}", phaseSetName));
        }

        public By getErrorPhaseDateRange()
        {
            return errorPhaseDateRange;
        }


        public void checkPhaseSetErrorIcon(string phaseSetName)
        {


            commonMethod.checkElementPresent(driver, By.XPath(icnPhaseError.Replace("${text}", phaseSetName)), "Validate " + phaseSetName + " PhaseSet Error Icon");


        }


        public void clickOnCancelPhaseSetBtn()
        {

            commonMethod.explicitWaitByVisibility(driver, cancelPhaseSetBtn);
            commonMethod.clickElement(driver, cancelPhaseSetBtn, "clickOnCancelPhaseSetBtn");

        }

        public String getPhasePeriodEndDateText()
        {

            return commonMethod.getElementText(driver, lblEndPeriodLastLocator, "Get Phase periodEndDateText");

        }


        public void clickOnEditPhaseDateSaveBtn()
        {
            commonMethod.WaitUntilElementClickable(driver, editPhaseDateSaveBtn);
            commonMethod.clickElement(driver, editPhaseDateSaveBtn, "clickOnEditPhaseDateSaveBtn");

        }

        public void clickOnEditPhaseDateConfirmBtn()
        {
            commonMethod.WaitUntilElementClickable(driver, editPhaseDateConfirmBtn);
            commonMethod.clickElement(driver, editPhaseDateConfirmBtn, "clickOnEditPhaseDateConfirmBtn");

        }

        public String getPhasePeriodText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPhasePeriod);
            return commonMethod.getElementText(driver, lblPhasePeriod, " get Phase Period Text");
        }

        public String getManagePhaseLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblManagePhase);
            return commonMethod.getElementText(driver, lblManagePhase, " get Manage Phase Label Text");
        }

        public void clickOnManagePhaseCancelButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnManagePhaseCancel);
            commonMethod.clickElement(driver, btnManagePhaseCancel, "Clicked Manage Phase Cancel Button");

        }

        public Boolean isMapPhaseLabelDisplayed()
        {
            return commonMethod.checkElementPresent(driver, lblMapPhase, "is MapPhase Label Displayed");
        }
        public void selectDateAfterPhaseOneDuplicateDate()
        {
            commonMethod.explicitWaitByVisibility(driver, firstStartDateAfterlstDuplicateDate);
            commonMethod.clickElement(driver, firstStartDateAfterlstDuplicateDate, "clickOnPhaseOneDuplicateStartDate");
        }
        public void clickOnInitialStartDate()
        {

            commonMethod.explicitWaitByVisibility(driver, initialStartDate);
            commonMethod.clickElement(driver, initialStartDate, "clicking on jan 1 2018");
        }
        public List<string> getListStartDates()
        {
            List<string> dates=new List<string>();
            for(int i = 1; i <= 4; i++)
            {
                dates.Add(commonMethod.getElementText(driver, By.XPath(startDates.Replace("${index}",i.ToString())),"getting text of start dates"));
            }
            return dates;
        }
        public List<String> getListEndDates()
        {
            List<string> dates = new List<string>();
            for (int i = 1; i <= 4; i++)
            {
                dates.Add(commonMethod.getElementText(driver, By.XPath(endDates.Replace("${index}", i.ToString())), "getting text of start dates"));
            }
            return dates;
        }
        public List<string> getDcfSummaryDates()
        {
            List<string> dates = new List<string>();
            for (int i = 1; i <= 4; i++)
            {
                dates.Add(commonMethod.getElementText(driver, By.XPath(datesDcfSummary.Replace("${index}", i.ToString())), "getting text of start dates"));
            }
            return dates;
        }
    }
}