
using System.Security.Policy;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    public class CreateNewDCFPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();



        public CreateNewDCFPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private String lblCommonParaText = "//p[contains(text(),'${text}')]";
        private String lblCompany = "(//span[contains(text(),'${companyName}')])[last()]";
        //private By mnuThreeDoted = By.XPath("//span[@class='d-inline-block dropdown']");

        private String mnuThreeDoted = "//span[contains(text(),'${companyName}')]/following::span[1]";

        private By btnShowValuationDates = By.XPath("//button[@class='dropdown-item btn']");
        private By icnBinoculars = By.XPath("(//i[@class='fas fa-binoculars action-icon icon-active ng-star-inserted'])[last()]");

        private String icnRollOverBinoculars = "//label[contains(text(),'${rollOverVersionName}')]/following::i[2]";

        private String icnRollOverDelete = "//label[contains(text(),'${rollOverVersionName}')]/following::i[3]";


        private By icnLock = By.XPath("//img[@class='lock-button ng-star-inserted']");
        private By lnkValuation = By.XPath("//a[text()=' Valuation ']");

      //  private By btnCreateANewDCF = By.XPath("//span[@class='p-button-label ng-star-inserted']");
        private By btnCreateANewDCF = By.XPath("//div[@class='p-element align-right']");


        private By btnStartWithEmptyTable = By.XPath("//button[@class='p-ripple p-element p-button p-component p-button-outlined p-button-secondary']");
        private By lblValuationDate = By.XPath("(//p[@class='desc'])[1]");
        private By tmpStartDateCalender = By.XPath("(//button[@aria-label='Choose Date'])[1]");
        private By tmpChooseMonth = By.XPath("//button[@type='button'][@aria-label='Choose Month']");

        private By tmpChooseYear = By.XPath("//button[@aria-label='Choose Year']");
        private By lstYear = By.XPath("//span[contains(@class,'p-ripple p-element p-yearpicker-year ng-tns')]");
        private By btnPreviousDecade = By.XPath("//button[@aria-label='Previous Decade']");
        private By dtpMonth = By.XPath("(//span[contains(@class,'p-ripple p-element p-monthpicker-month ng-tns-')])[1]");
        private By dtpDate = By.XPath("(//span[@class='p-ripple p-element ng-tns-c1685646730-3 ng-star-inserted'])[last()]");
        private By dtpStartYear = By.XPath("//span[text()=' 2018 ']");
        private By btnEquity = By.XPath("(//div[normalize-space()='73 Value Equity'])[last()]");

        private String dtpEndYear = "//span[text()=' ${year} ']";

        private String dtpStartMonth = "//span[normalize-space()='${month}']";

        private By dtpStartMonthForMonthly = By.XPath("//span[text()=' May ']");


        private By dtpStartMonth2 = By.XPath("//span[text()=' Aug ']");

        private String dtpStartDate = "(//td[@aria-label='${date}'])[last()]";
        private By dtpStartDate2 = By.XPath("//td[@aria-label='15']");

        private By icnEndDateCalender = By.XPath("(//button[@aria-label='Choose Date'])[2]");
        private By dtpEndDate = By.XPath("//td[contains(@class,'p-datepicker-today ng-star-inserted')]");
        private By btnCreateDCF = By.XPath("//span[text()='Next']");
        private By lblDcfName = By.XPath("//h1[@class='title ng-star-inserted']");
        private By btnAdd = By.XPath("(//span[text()='Add']/parent::button)[1]");
        //  private By txtAddLineItem = By.XPath("//input[@placeholder='Search...']");
        //changed xpath of this 
        private By txtAddLineItem = By.XPath("//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-line-fields ng-star-inserted']");
        // private String msgLineItem = "//div[text()='${text}']";
        //changing the xpath of msgLineItem 
        private String msgLineItem = "//div[@class='toast-content']/p[normalize-space(text()='${text}')]";

        //private By btnCreateNew = By.XPath("//button[text()='Create New']");
        private By btnCreateNew = By.XPath("//span[@class='p-element']");
        //changed xpath here         private String msgLineItem = "//div[text()='${text}']";
        private String msgPhase = "//div[text()='${text}'][1]";

        private By lblManagePhases = By.XPath("//span[text()='Manage Phases']");
        private By lnkAddPhaseSet = By.XPath("//span[text()=' Add Phase Set ']/parent::a");
        private By btnAddPhase = By.XPath("//span[contains(text(),'Add a Phase')]");
        private By txtPhaseSetInputName = By.XPath("//input[@id='phaseSetInputName']");
        //private By btnCreate = By.XPath("//span[text()='Confirm & Proceed']");
        private By btnCreate = By.XPath("//span[contains(text(),'Create')]/parent::button");
        private By txtPhaseName = By.XPath("//td[@class='p-element p-editable-column']");
        private By btnSaveAndApply = By.XPath("//span[text()='Save & Apply']");
        private By tglConfigurePhaseFormulas = By.XPath("//span[@class='p-inputswitch-slider']");
        private By drpMapPhasesOne = By.XPath("(//div[@class='p-dropdown-trigger'])[5]");
        private By drpMapPhasesTwo = By.XPath("(//div[@class='p-dropdown-trigger'])[6]");
        private By drpMapPhasesThree = By.XPath("(//div[@class='p-dropdown-trigger'])[last()]");
        private By lblListItem = By.XPath("//li[@class='p-ripple p-element p-dropdown-item']");
        private By txtFirstPhasefield = By.XPath("(//input[@id='formula-inputtt'])[1]");
        private By txtSecondtPhasefield = By.XPath("(//input[@id='formula-inputtt'])[2]");
        private By txtThirdtPhasefield = By.XPath("(//input[@id='formula-inputtt'])[last()]");
        private By iconAttribute = By.XPath("//span[@class='context_menu_item_icon']");
        private By lstFormulas = By.XPath("(//span[@class='adonment']/parent::div)[3]");
        private By btnSave = By.XPath("(//span[text()='Save']/parent::button)[1]");
        private String msgSuccess = "//div[text()='${text}']";
        private By btnDisabledCreateDCF = By.XPath("//span[text()='Next']/ancestor::p-button[@class='p-element p-disabled']");
        private By btnCancel = By.XPath("//span[text()='Cancel']");
        private By lblStartWithAnEmptyTable = By.XPath("//p[text()='Start with an empty table']");
        private By lblDate = By.XPath("//span[text()='12']");
        //updating
        // private By txtNameYourDcf = By.Id("titleName");
        private By txtNameYourDcf = By.XPath("//input[@id='titleName']");
        //updating xpath of this too
         private By lblTitleSection = By.XPath("//div[@class='title_section']/h1");


        //private By lblParticularsOne = By.XPath("(//p[@class='p-element property_value'])[1]");
        private By lblParticularsOne = By.XPath("(//td[@class='p-element property_value'])[1]");

        //private By lblParticularsTwo = By.XPath("(//p[@class='p-element property_value'])[2]");
        private By lblParticularsTwo = By.XPath("(//td[@class='p-element property_value'])[2]");

        //private By lblParticularsThree = By.XPath("(//p[@class='p-element property_value'])[last()]");
        private By lblParticularsThree = By.XPath("(//td[@class='p-element property_value'])[3]");
        private By lblPhaseSet = By.XPath("(//a[@class='p-element p-ripple p-tabview-nav-link'])[5]");
        private By lblEndDate = By.XPath("(//p-dropdown[@optionvalue='dateValue']/div/span)[2]");
        //private By drpStartPeriod = By.XPath("(//div[@role='button'])[8]");
        private By lstStartPeriod = By.XPath("(//li[@class='p-ripple p-element p-dropdown-item'])[last()]");
        private By lblStartDate = By.XPath("(//p-dropdown[@optionvalue='dateValue']/div/span)[1]");
        private By drpEndPeriod = By.XPath("(//div[@role='button'])[last()]/chevrondownicon");
        //adding one locator
        private By drpStartPeriod = By.XPath("(//div[@role='button'])[4]");
        private By lstEndPeriod = By.XPath("(//li[@class='p-ripple p-element p-dropdown-item'])[1]/span");
        //private By lblPhase = By.XPath("//th[contains(text(),'Name of the phases')]/following::p-celleditor/span[contains(text(),'Phase 1')]");

        private By lblPhase = By.XPath("(//th[contains(text(),'Name of the phases')]/following::p-celleditor/span)[last()]");

        private By txtUpdatePhaseName = By.XPath("//th[contains(text(),'Name of the phases')]/following::p-celleditor/input");
        private By drpDiscounting = By.XPath("//span[text()='Discounting']");
        //private By drpBeginningOption = By.XPath("//span[@aria-label='Beginning']");
        //updating xpath of drpBeginningOption
        private By drpBeginningOption = By.XPath("//span[normalize-space()='Beginning']");


        //private By liBeginningOption = By.XPath("//li[@aria-label='Beginning']");
        private By liBeginningOption = By.XPath("//li[normalize-space()='Beginning']");
        // private By liMiddleOption = By.XPath("//li[@aria-label='Middle']");
        private By liMiddleOption = By.XPath("//li[normalize-space()='Middle']");
        // private By liEndingOption = By.XPath("//li[@aria-label='Ending']");
        private By liEndingOption = By.XPath("//li[normalize-space()='Ending']");

        //private By liEquityOption = By.XPath("//li[@aria-label='Equity']");
        //private By liEnterpriseOption = By.XPath("//li[@aria-label='Enterprise']");

        private By liEquityOption = By.XPath("//li[normalize-space()='Equity']");
        private By liEnterpriseOption = By.XPath("//li[normalize-space()='Enterprise']");
        //changing
        //private By drpGravitonXDataInput = By.XPath("//span[text()='Graviton X Data Input']");
        private By drp73MonitorDataInput = By.XPath("//span[text()='73 Monitor Data Input']");
        private By drpReturnAnalysisKPIs = By.XPath("//span[text()='Return Analysis KPIs']");
        private By drpSettings = By.XPath("//span[text()='Settings']");
        private By drpBeginning = By.XPath("//span[text()='Beginning']");
        private By lstMiddle = By.XPath("//span[text()='Middle']");
        private By rdoFullyBuiltDiscountingSystem = By.XPath("//label[text()='Fully built discounting system']");
        private By drpSelectCashflowLineItem = By.XPath("//h5[text()='Select cashflow line item']/parent::div/child::p-dropdown/div/span");
        private By lstSelectCashflowLineItemOption = By.Id("BV2_0");
        private string lstAnualLineItem = "(//span[contains(text(),'${text}')])[last()]";
        private By drpConclusionMethod = By.XPath("//div[@class='value_conclusion_method']/child::div/following-sibling::div/p-dropdown/div/span");
        private By lstEnterprise = By.XPath("//span[text()='Enterprise']");
        //updating Xpath of configure cashflow btn
        //private By btnConfigureCashflow = By.XPath("//span[text()='Configure Cashflow']");
        private By btnConfigureCashflow = By.XPath("(//span[@class='p-button-label ng-star-inserted'][text()='Configure Cashflow'])[1]");
        private By btnConfigurePhaseFormula = By.XPath("//span[contains(text(),'Configure Phase Formulas')]/parent::div/span[1]");
        private By drpDiscountingLst = By.XPath("(//div[contains(@class,'p-toggleable-content ng-tns')]/div/app-discounting-configure-cashflow/section/div/p-dropdown)[1]");
        private By lstEnding = By.XPath("//span[text()='Ending']");
        private By lstEquity = By.XPath("//span[text()='Equity']");
        private By rdoSelectAFlatDiscountRate = By.XPath("//label[text()='Select a flat discount rate(%)']");
        private By txtSelectAFlatDiscountRate = By.XPath("//input[@class='p-inputtext p-component p-element p-inputnumber-input p-filled']");
        private By txtFlatDiscountRate = By.XPath("//input[@class='p-inputtext p-component p-element p-inputnumber-input']");
        private By chkIrr = By.XPath("//span[contains(text(),'Return Analysis KPIs')]/following::p-checkbox[2]/div/div[2]");
        private By chkNpv = By.XPath("//span[contains(text(),'Return Analysis KPIs')]/following::p-checkbox[1]/div/div[2]");
        private By lblDcfSummary = By.XPath("//span[text()='DCF Summary']");
        private By lblNetPresentValue = By.XPath("//p[text()='Net Present Value (NPV)']");
        //private By lnkAttributesTable = By.XPath("//span[text()='Attributes table']");
        //slight change in xpath here
        private By lnkAttributesTable = By.XPath("//span[normalize-space()='Attributes table']");
        private By txtParticular = By.XPath("(//td[@class='p-element p-editable-column ng-star-inserted'])[1]");
        private By txtEditParticular = By.XPath("//input[@class='p-inputtext p-component p-element p-inputtext-sm editable-fields p-filled ng-star-inserted']");
        // private By txtPerticulars = By.XPath("//tbody/tr[1]/td[2]/descendant::input");
        private By txtPerticulars = By.XPath("//tbody/tr[2]/td[3]/descendant::td");
        //  private By txtParticularValue = By.XPath("//tbody/tr[2]/td[3]/descendant::span");
        private By txtParticularValue = By.XPath("//tbody/tr[2]/td[3]/descendant::span/preceding-sibling::td");
        private By txtRevenueValue = By.XPath("//p[contains(text(),'Revenue')]/following::span[1]");
        private By txtGrossProfitValue = By.XPath("//p[contains(text(),'Gross Profit')]/following::span[1]");

        private By lblPresentValue = By.XPath("((//tr[@class='dcf_summary_table_row ng-star-inserted'])[6]/child::td[@class='p-element dcf_summary_table_values historicalYearData ng-star-inserted'])[1]");
        private By lblNpvValue = By.XPath("//p[text()='Net Present Value (NPV)']/preceding-sibling::h2");
        private By lblShowTotalsColumn = By.XPath("//div[@class='total_column_labels']/label[text()='Show Totals column']");
        private By drpBlank = By.XPath("//div[@id='totalColumn']/span");

        // private By lstAverage = By.XPath("//span[text()='Average']");
        private By lstAverage = By.XPath("//li[normalize-space()='Average']");
        //private By lstNMF = By.XPath("//span[text()='NMF']");
        private By lstNMF = By.XPath("//li[normalize-space()='NMF']");
        //private By lstSum = By.XPath("//span[text()='Sum']");
        private By lstSum = By.XPath("//li[normalize-space()='Sum']");
        private By lstBlank = By.XPath("//li[normalize-space()='Blank']");
        private By lblTotalColumn = By.XPath("//th[@class='table-header ng-star-inserted']");
       
        private By iconPencil = By.XPath("(//i[@class='pi pi-pencil ng-star-inserted'])[2]");
        //private By iconPencil = By.XPath("(//div[@class='p-element totals_column']/i[@class='pi pi-pencil ng-star-inserted'])[1]");
        private By txtTotalColumn = By.XPath("(//td[@class='ng-star-inserted'])[1]");
        //private By txtTotalColumn = By.XPath("(//div[@class='content_section_total ng-star-inserted'])[1]");
        //private By txtTotalColumn = By.XPath("//tbody/tr[2]/td[2]/descendant::i");
        private By lblBlank = By.XPath("//span[normalize-space()='Blank']");
        //private By lblNMF = By.XPath("(//span[text()=' NMF '])[last()]");
        // private By lblNMF = By.XPath("(//span[normalize-space()='NMF'])[last()]");
        private By lblNMF = By.XPath("(//div[@class='content_section_total ng-star-inserted']/td[normalize-space()='NMF'])[1]");
        //private By lblTotalColumnSumVaule = By.XPath("//tbody/tr[2]/td[2]/descendant::span");
        private By lblTotalColumnSumVaule = By.XPath("//tbody/tr[1]/td[2]/descendant::span/preceding-sibling::td");
        //private By msgCellTypeUpdated = By.XPath("//div[text()='Cell Type Updated']");

        private By maintenanceAlertCheckBox = By.XPath("//span[contains(text(),'Scheduled maintenance alert')]/following::p-checkbox");


        private By btnIUnderstand = By.XPath("//span[contains(text(),'I understand')]");

        private By allUsersToggle = By.XPath("//span[contains(text(),'All Users')]/parent::div/descendant::mat-slide-toggle");

        private By emailFilter = By.XPath("(//span[contains(text(),'Email')]/following::div[2])[1]");

        private By searchEmail = By.XPath("//input[@class='e-searchinput e-input']");


        private By okButton = By.XPath("(//button[contains(text(),'OK')])[2]");


        private By viewButton = By.XPath("//a[contains(text(),'View')]");


        //private String lblCommonDivLocator = "//div[contains(text(),'${text}')]";
        //as the tag of it is changed
        private String lblCommonDivLocator = "//div[@class='toast-content']/p[contains(normalize-space(),'${text}')]";

        private String lblCommonButtonLocator = "//button[contains(text(),'${text}')]";
        //editing this one
        private String lblCommonSpanLocator = "(//span[contains(text(),'${text}')])[last()]";
        private String lblCommonParagraphLocator = "//p[contains(text(),'${text}')]";
        private String lblCommonListLocator = "//li[contains(text(),'${text}')]";
        private String lblCommonTdLocator = "//td[contains(text(),'${text}')]";
        private String lblCommonThLocator = "//th[contains(text(),'${text}')]";
        private String lblCommonLabelLocator = "//label[contains(text(),'${text}')]";

        private String lblCommonSpanLocator2 = "(//span[contains(text(),'${text}')])[1]";


        private String lblCompanyLocator = "//div[contains(text(),'Company Name')]/following::div[contains(text(),'${companyName}')]";
        //updating xpath
        // private By monthHeaders = By.XPath("//tr/descendant::th");
        private By monthHeaders = By.XPath("//tr/descendant::th[contains(@class,'header-title')]");

        //private By projectedYears = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']");
        //UPDATING ITS xPATH 
        private By projectedYears = By.XPath("//p-dropdownitem[@class='p-element ng-star-inserted']/li/span");

        //update its xpath
        //private By lastProjectedYear = By.XPath("(//p-dropdownitem[@class='p-element ng-star-inserted'])[last()]");
        private By lastProjectedYear = By.XPath("(//p-dropdownitem[@class='p-element ng-star-inserted']/li/span)[last()]");
        private By year2019 = By.XPath("//span[text()=' 2019 ']");

        private By qxValuationButton = By.XPath("//div[contains(text(), '73 Value Equity')]");

        //common parameterized locator
        //adding
        private By btnOkForDoYouWishToContinue = By.XPath("//span[normalize-space()='Ok']");
        private By btnAddLineItem = By.XPath("//button[@class='p-ripple p-element p-button p-component add-line-items-btn']//span[@class='p-button-label ng-star-inserted'][normalize-space()='Add']");
        private String discountRateClose= "(//span[contains(text(),'${text}')])[1]";
        private By txtUpdatingEquityVal = By.XPath("//div[normalize-space()='Updating the Equity Value and NAV']");
        private By irrText = By.XPath("//div[@role='tooltip']/div[@class='p-tooltip-text']");
        private String divText2 = "//div[contains(text(),'${text}')]";

        private By drpPeriod = By.XPath("//label[contains(text(),'Period')]/following::div[@aria-label='dropdown trigger']");
        private By btnRollover = By.XPath("(//button[normalize-space()='Roll Over'])[1]");
        private By calendarValuationDate = By.XPath("//div[text()='Select Date']/parent::div/descendant::div[contains(@class,'mat-form-field-suffix')]/descendant::button");
        private By btnChooseYear = By.XPath("(//button[@aria-label='Choose month and year'])[1]");
        private string selectYear = "//td/div[normalize-space()='${year}']";
        private string selectMonth = "//td/div[normalize-space()='${month}']";
        private string selectDate = "//td/div[normalize-space()='${date}']";
        private By yesReplicatePastValuation = By.XPath("(//span[contains(text(),'Yes')])[3]");
        private string icnBinoculars1 = "//td[contains(text(),'${month} ${date}, ${year}')]/parent::tr/following-sibling::tr/descendant::td/i[@class='fas fa-binoculars action-icon icon-active ng-star-inserted']";
        private By icnPencil = By.XPath("//i[@class='pi pi-pencil']");

        private By icnBinoculars2nd = By.XPath("(//i[@class='fas fa-binoculars action-icon icon-active ng-star-inserted'])[2]");
        private By icnBinoculars1st = By.XPath("(//i[@class='fas fa-binoculars action-icon icon-active ng-star-inserted'])[1]");
        public void selectQxValuation()
        {
            Thread.Sleep(4000);
            commonMethod.clickElement(driver, qxValuationButton, "Click to Qx Button ");
        }
        public String getDivText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getSpanText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)), "Get " + text + " Text");
        }
        //adding
        public String getSpanText2(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator2.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonSpanLocator2.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getButtonText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getTdText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonTdLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonTdLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getThText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonThLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonThLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getParagraphText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getLabelText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonLabelLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonLabelLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public String getListText(String text)
        {
            commonMethod.scrollToElement(driver, By.XPath(lblCommonListLocator.Replace("${text}", text)),"Scrolling to this element");
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonListLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonListLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public void clickDivLocatorByText(string text)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)), "Clicked " + text);

        }

        public void clickSpanLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)));
            commonMethod.clickOnElement(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)), "Clicked " + text);
        }

        public void clickListLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonListLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonListLocator.Replace("${text}", text)), "Clicked " + text);
        }

        public void clickButtonLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)), "Clicked " + text);
        }

        public void clickParagraphLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)), "Clicked " + text);
        }

        public By getSpanLocatorByText(string text)
        {
            return By.XPath(lblCommonSpanLocator.Replace("${text}", text));
        }

        /// //////////////////////////////////////////////////

        public void clickOnAllUsersToggle()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Clicking on All Users Toggle");

            commonMethod.explicitWaitByVisibility(driver, allUsersToggle);
            commonMethod.clickElement(driver, allUsersToggle, "Clicked All Users Toggle");
        }

        public void clickOnEmailFilter()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, emailFilter);
            commonMethod.clickElement(driver, emailFilter, "Clicked Email Filter");
        }

        public void clickOnOkButton()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, okButton);
            commonMethod.clickElement(driver, okButton, "Clicked Ok Button");
        }

        public void clickOnViewButton()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, viewButton);
            commonMethod.clickElement(driver, viewButton, "Clicked View Button");
        }

        public void enterEmailInSearch(String lineItemName)
        {
            Thread.Sleep(3000);
            commonMethod.explicitWaitByVisibility(driver, searchEmail);

            commonMethod.enterKeys(driver, searchEmail, lineItemName, "Entered Email in search");
        }

        public void ClickOnFund(String fundName)
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", fundName)));
            commonMethod.clickElement(driver, By.XPath(lblCommonParaText.Replace("${text}", fundName)), "click on " + fundName + " Text");
        }

        public String getFundNameText(String fundName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParaText.Replace("${text}", fundName)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonParaText.Replace("${text}", fundName)), "Get " + fundName + " Text");

        }

        public void clickOnCompanyLabel(String companyName)
        {
            Thread.Sleep(2000);
            //adding wait
            commonMethod.explicitWaitByVisibility(driver,By.XPath(lblCompany.Replace("${companyName}", companyName)));
            commonMethod.clickElement(driver, By.XPath(lblCompany.Replace("${companyName}", companyName)), "Clicked " + companyName + " company");
        }
        public void clickOnThreeDotedMenu(String companyName)
        {

            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, By.XPath(mnuThreeDoted.Replace("${companyName}", companyName)));
            commonMethod.clickElement(driver, By.XPath(mnuThreeDoted.Replace("${companyName}", companyName)), "click on Three Doted Menu");

        }
        public void clickOnShowValuationDates()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, btnShowValuationDates);
            commonMethod.clickElement(driver, btnShowValuationDates, "Clicked Show Valuation Dates");
        }
        public void clickOnBinocularsIcon()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, icnBinoculars);
            commonMethod.clickElement(driver, icnBinoculars, "Clicked Binoculars Icon");
        }

        public void clickOnRollOverBinocularsIcon(String rollOverVersionName)
        {
            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnRollOverBinoculars.Replace("${rollOverVersionName}", rollOverVersionName)));
            commonMethod.clickElement(driver, By.XPath(icnRollOverBinoculars.Replace("${rollOverVersionName}", rollOverVersionName)), "Clicked Roll Over Binoculars Icon");
        }


        public void clickOnRollOverDeleteIcon(String rollOverVersionName)
        {
            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnRollOverDelete.Replace("${rollOverVersionName}", rollOverVersionName)));
            commonMethod.clickElement(driver, By.XPath(icnRollOverDelete.Replace("${rollOverVersionName}", rollOverVersionName)), "Clicked Roll Over Delete Icon");
        }


        public void clickOnLockIcon()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, icnLock);
            driver.SwitchTo().Frame("iframe");
            commonMethod.explicitWaitByVisibility(driver, btnCreateANewDCF);
            driver.SwitchTo().DefaultContent();
            commonMethod.clickElement(driver, icnLock, "Clicked Lock Icon");
            Thread.Sleep(2000);
        }
        public void clickOnValuationLink()
        {
            commonMethod.explicitWaitByVisibility(driver, lnkValuation);
            commonMethod.clickElement(driver, lnkValuation, "Clicked Valuation");
            Thread.Sleep(2000);
            driver.Navigate().Refresh();
            Thread.Sleep(5000);
        }
        public void clickOnCreateANewDCFButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting clickOnCreateANewDCFButton");

            commonMethod.explicitWaitByVisibility(driver, btnCreateANewDCF);
            commonMethod.clickElement(driver, btnCreateANewDCF, "Clicked Create A New DCF Button");


        }

        public void switchToWindowByNumber(int windowNumber)
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting switch to window");

            driver.SwitchTo().Window(driver.WindowHandles[windowNumber]);

            NetLogger.Log(NetLogger.Severity.Information, "Ending switch to window");

            Thread.Sleep(4000);

        }

        public void clickOnStartWithEmptyTableButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnStartWithEmptyTable);
            commonMethod.clickElement(driver, btnStartWithEmptyTable, "Clicked Valuation");
            Thread.Sleep(2000);
        }
        public void selectStartDate()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting selectStartDate method");

            String str = commonMethod.getElementText(driver, lblValuationDate, "get year");
            String[] annualYear = str.Split(' ');
            String year = annualYear[4];

            commonMethod.clickElement(driver, tmpStartDateCalender, "Clicked Strat date calender icon");
            String date = commonMethod.getElementText(driver, tmpChooseYear, "get date");


            NetLogger.Log(NetLogger.Severity.Information, " year " + year);
            NetLogger.Log(NetLogger.Severity.Information, " Date " + date);


            if (!year.Equals(date))
            {

                commonMethod.clickElement(driver, tmpChooseYear, "Clicked Strat date calender icon");

                IList<IWebElement> listOfYears = driver.FindElements(lstYear);
                foreach (IWebElement e in listOfYears)
                {
                    NetLogger.Log(NetLogger.Severity.Information, "  first foreach loop");
                    if (e.Text.Equals(date))
                    {
                        NetLogger.Log(NetLogger.Severity.Information, " first - if condition  " + e);
                        e.Click();
                    }
                    else
                    {
                        NetLogger.Log(NetLogger.Severity.Information, " click on previous icon  ");
                        commonMethod.clickElement(driver, btnPreviousDecade, "Clicked previous calender icon");
                        foreach (IWebElement de in listOfYears)
                        {
                            NetLogger.Log(NetLogger.Severity.Information, "  " + de.Text);
                            NetLogger.Log(NetLogger.Severity.Information, "  " + e.Text);

                            if (de.Text.Equals(year))
                            {
                                de.Click();

                                break;
                            }

                        }
                    }
                    break;
                }

            }
            commonMethod.clickElement(driver, dtpMonth, "Clicked month calender");
            commonMethod.clickElement(driver, dtpDate, "Clicked date calender");

            NetLogger.Log(NetLogger.Severity.Information, "Ending selectStartDate method");
        }

        public void clickOnAnnualStartDate()
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnStartDateCalender");

            commonMethod.clickElement(driver, tmpStartDateCalender, "Clicked Strat date calender icon");

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnStartDateCalender 2");

            Thread.Sleep(2000);

            commonMethod.clickElement(driver, tmpChooseYear, "Clicked Strat date calender icon");

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnStartDateCalender 3");

            Thread.Sleep(2000);

            commonMethod.clickElement(driver, btnPreviousDecade, "Clicked previous calender icon");

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnStartDateCalender 4");

        }

        public void clickOnStartYear(String month, String date)
        {
            commonMethod.explicitWaitByVisibility(driver, dtpStartYear);
            commonMethod.clickElement(driver, dtpStartYear, "Clicked start year");

            Thread.Sleep(2000);


            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartMonth.Replace("${month}", month)));

            commonMethod.clickElement(driver, By.XPath(dtpStartMonth.Replace("${month}", month)), "Clicked " + month);


            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartDate.Replace("${date}", date)));

            commonMethod.clickElement(driver, By.XPath(dtpStartDate.Replace("${date}", date)), "Clicked " + date);

        }

        public void clickOnStartYearForPartialPeriod(String year, String month, String date)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpEndYear.Replace("${year}", year)));
            commonMethod.clickElement(driver, By.XPath(dtpEndYear.Replace("${year}", year)), "Clicked " + year);

            Thread.Sleep(2000);


            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartMonth.Replace("${month}", month)));

            commonMethod.clickElement(driver, By.XPath(dtpStartMonth.Replace("${month}", month)), "Clicked " + month);


            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartDate.Replace("${date}", date)));

            commonMethod.clickElement(driver, By.XPath(dtpStartDate.Replace("${date}", date)), "Clicked " + date);

        }

        public void clickOnStartYearForMonthly(String date)
        {
            commonMethod.explicitWaitByVisibility(driver, dtpStartYear);
            commonMethod.clickElement(driver, dtpStartYear, "Clicked start year");

            commonMethod.explicitWaitByVisibility(driver, dtpStartMonthForMonthly);
            commonMethod.clickElement(driver, dtpStartMonthForMonthly, "Clicked start month");

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartDate.Replace("${date}", date)));

            commonMethod.clickElement(driver, By.XPath(dtpStartDate.Replace("${date}", date)), "Clicked " + date);

        }



        public void clickOnStartYear2()
        {
            commonMethod.explicitWaitByVisibility(driver, dtpStartYear);
            commonMethod.clickElement(driver, dtpStartYear, "Clicked start year");

            commonMethod.explicitWaitByVisibility(driver, dtpStartMonth2);
            commonMethod.clickElement(driver, dtpStartMonth2, "Clicked start month as aug");

            commonMethod.explicitWaitByVisibility(driver, dtpStartDate2);
            commonMethod.clickElement(driver, dtpStartDate2, "Clicked start Date");

        }

        public void clickOnInvalidStartYear(String month)
        {
            commonMethod.explicitWaitByVisibility(driver, dtpStartYear);
            commonMethod.clickElement(driver, dtpStartYear, "Clicked start year");


            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartMonth.Replace("${month}", month)));

            commonMethod.clickElement(driver, By.XPath(dtpStartMonth.Replace("${month}", month)), "Clicked " + month);


            commonMethod.explicitWaitByVisibility(driver, lblDate);
            commonMethod.clickElement(driver, lblDate, "Clicked start Date");

        }

        public void clickOnAnnualEndDate()
        {
            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked End date calender icon");
            commonMethod.clickElement(driver, tmpChooseYear, "Clicked End date calender icon");
            commonMethod.clickElement(driver, btnPreviousDecade, "Clicked previous calender icon");
        }

        public void clickOnEndYear()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, icnEndDateCalender);
            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked end date calender icon");

            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, dtpEndDate);
            commonMethod.clickElement(driver, dtpEndDate, "Clicked start month");

        }


        public void clickOnEndDateCalenderIcn()
        {
            commonMethod.explicitWaitByVisibility(driver, icnEndDateCalender);
            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked end date calender icon");
        }



        public void chooseAnnualEndDate(String year, String month, String date)
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnEndDateCalender");

            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked End date calender icon");

            Thread.Sleep(2000);

            commonMethod.clickElement(driver, tmpChooseYear, "Clicked Choose year");

            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpEndYear.Replace("${year}", year)));
            commonMethod.clickElement(driver, By.XPath(dtpEndYear.Replace("${year}", year)), "Clicked " + year);


            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartMonth.Replace("${month}", month)));

            commonMethod.clickElement(driver, By.XPath(dtpStartMonth.Replace("${month}", month)), "Clicked " + month);


            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(dtpStartDate.Replace("${date}", date)));

            commonMethod.clickElement(driver, By.XPath(dtpStartDate.Replace("${date}", date)), "Clicked " + date);


        }


        public void chooseStartDate(String year, String month, String date)
        {

            NetLogger.Log(NetLogger.Severity.Information, "Starting icnStartDateCalender");

            commonMethod.clickElement(driver, tmpStartDateCalender, "Clicked Start date calender icon");

            Thread.Sleep(2000);

            commonMethod.clickElement(driver, tmpChooseYear, "Clicked Choose year");

            Thread.Sleep(2000);

            commonMethod.clickElement(driver, By.XPath(dtpEndYear.Replace("${year}", year)), "Clicked " + year);
            Thread.Sleep(1000);

            commonMethod.clickElement(driver, By.XPath(dtpStartMonth.Replace("${month}", month)), "Clicked " + month);


            Thread.Sleep(2000);

            commonMethod.clickElement(driver, By.XPath(dtpStartDate.Replace("${date}", date)), "Clicked " + date);


        }

        public void isCreateDCfDisabled()
        {

            validation.validateFalse2(driver, commonMethod.checkElementEnabled(driver, btnCreateDCF, "Is Create DCF Disabled"));

        }

        public void clickOnCreateDCFButton()
        {

            commonMethod.WaitUntilElementClickable(driver, btnCreateDCF);

            commonMethod.clickElement(driver, btnCreateDCF, "Clicked Create Dcf button");

        }

        public Boolean isDcfNameDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDcfName);
            return commonMethod.checkElementDisplayed(driver, lblDcfName, "Dcf is should displayed");

        }

        public void clickOnAddButton()
        {
            NetLogger.Log(NetLogger.Severity.Information, "Staringing clickOnAddButton method");

            commonMethod.WaitUntilElementClickable(driver, btnAdd);
            commonMethod.clickElement(driver, btnAdd, "Clicked Add button");

            NetLogger.Log(NetLogger.Severity.Information, "Ending clickOnAddButton method");

            Thread.Sleep(3000);

        }

        public void enterLineItemName(String lineItemName)
        {
            commonMethod.WaitUntilElementClickable(driver, txtAddLineItem);
           // commonMethod.clickElement(driver, txtAddLineItem, "Clicked Search field");
          
            commonMethod.enterKeys(driver, txtAddLineItem, lineItemName, "Entered Line Item name");
        }

        public void clickOnCreateNewButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnCreateNew);
            commonMethod.clickElement(driver, btnCreateNew, "Clicked CreateNew button");
        }

        public String getLineItemCreatedSuccessfullyToast()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(msgLineItem.Replace("${text}", "Line Item Created successfully")));
            return commonMethod.getElementText(driver, By.XPath(msgLineItem.Replace("${text}", "Line Item Created successfully")), "Get Line Item Created successfully Text");
        }

        public String getPhaseUpdatedSuccessfullyToast()
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(msgPhase.Replace("${text}", "Phase Updated Successfully")));
            return commonMethod.getElementText(driver, By.XPath(msgPhase.Replace("${text}", "Phase Updated Successfully")), "Get Phase Updated Successfully Text");
        }

        public String getFormulaSavedSuccessfullyToast()
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(msgPhase.Replace("${text}", "Formula Saved Successfully")));
            return commonMethod.getElementText(driver, By.XPath(msgPhase.Replace("${text}", "Formula Saved Successfully")), "Get Formula Saved Successfully Text");
        }


        public void clickOnManagePhasesLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblManagePhases);
            commonMethod.clickElement(driver, lblManagePhases, "Clicked ManagePhases label");
            Thread.Sleep(3000);
        }

        public void clickOnAddPhaseSetLink()
        {
            commonMethod.explicitWaitByVisibility(driver, lnkAddPhaseSet);
            commonMethod.clickElement(driver, lnkAddPhaseSet, "Clicked AddPhaseSet link");
            Thread.Sleep(3000);
        }

        public void clickOnAddPhase()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddPhase);

            commonMethod.checkElementPresent(driver, btnAddPhase, "Validate add phase button");

            commonMethod.clickElement(driver, btnAddPhase, "Clicked AddPhase");
            Thread.Sleep(3000);
        }

        public void enterPhaseSetInputName(String phaseSetInputName)
        {
            Thread.Sleep(3000);
            commonMethod.explicitWaitByVisibility(driver, txtPhaseSetInputName);
            commonMethod.enterKeys(driver, txtPhaseSetInputName, phaseSetInputName, "Entered phaseSetInputName");
        }

        public void clickOnCreateButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnCreate);
   
            commonMethod.clickElement(driver, btnCreate, "Clicked Create button");
          
        }

        public void clickOnPhaseNameField()
        {
            commonMethod.explicitWaitByVisibility(driver, txtPhaseName);
            commonMethod.clickElement(driver, txtPhaseName, "Clicked PhaseName field");
            Thread.Sleep(3000);

            Actions action = new Actions(driver);
            action.MoveByOffset(0, 0).Click().Build().Perform();

        }

        public void clickOnSaveAndApplyButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnSaveAndApply);
            commonMethod.clickElement(driver, btnSaveAndApply, "Clicked SaveAndApply button");
            Thread.Sleep(3000);
        }

        public void clickOnConfigurePhaseFormulasToggle()
        {
            commonMethod.explicitWaitByVisibility(driver, tglConfigurePhaseFormulas);
            commonMethod.clickElement(driver, tglConfigurePhaseFormulas, "Clicked ConfigurePhaseFormulas toggle");
            Thread.Sleep(3000);
        }

        public void clickOnMapPhasesOneDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMapPhasesOne);
            commonMethod.clickElement(driver, drpMapPhasesOne, "Clicked MapPhasesOne toggle");
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, lblListItem, "Clicked ListItem toggle");
        }

        public void clickOnMapPhasesTwoDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMapPhasesTwo);
            commonMethod.clickElement(driver, drpMapPhasesTwo, "Clicked MapPhasesTwo toggle");
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, lblListItem, "Clicked ListItem toggle");
        }

        public void clickOnMapPhasesThreeDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpMapPhasesThree);
            commonMethod.clickElement(driver, drpMapPhasesThree, "Clicked MapPhasesThree toggle");
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, lblListItem, "Clicked ListItem toggle");
        }

        public void enterFirstAddItemAndAddFormula(String phaseSetInputName)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtFirstPhasefield, "Clicked FirstPhase field");
            commonMethod.enterKeys(driver, txtFirstPhasefield, phaseSetInputName, "Entered FirstPhasefield to Add Item");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, iconAttribute, "Clicked Attribute icon");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, lstFormulas, "Clicked Formula ");
        }

        public void enterSecondAddItemAndAddFormula(String phaseSetInputName)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtSecondtPhasefield, "Clicked SecondPhase field");
            commonMethod.enterKeys(driver, txtSecondtPhasefield, phaseSetInputName, "Entered SecondPhasefield to Add Item");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, iconAttribute, "Clicked Attribute icon");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, lstFormulas, "Clicked Formula ");
        }

        public void enterThirdAddItemAndAddFormula(String phaseSetInputName)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtThirdtPhasefield, "Clicked ThirdPhase field");
            commonMethod.enterKeys(driver, txtThirdtPhasefield, phaseSetInputName, "Entered ThirdPhasefield to Add Item");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, iconAttribute, "Clicked Attribute icon");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, lstFormulas, "Clicked Formula ");
        }

        public void clickOnSaveButton()
        {
            commonMethod.WaitUntilElementClickable(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Clicked Save Button");
            Thread.Sleep(1000);
        }

        public String getSuccessText()
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(msgSuccess.Replace("${text}", "Success")));
            return commonMethod.getElementText(driver, By.XPath(msgSuccess.Replace("${text}", "Success")), "Get Success toast Text");
        }

        public Boolean isCreateDCFEnabled()
        {
            commonMethod.explicitWaitByVisibility(driver, btnDisabledCreateDCF);
            return commonMethod.checkElementEnabled(driver, btnDisabledCreateDCF, "Dcf is should enabled");

        }

        public Boolean isCancelDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCancel);
            return commonMethod.checkElementDisplayed(driver, btnCancel, "Cancel icon Displayed");

        }

        public void clickOnCancelButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCancel);
            commonMethod.clickElement(driver, btnCancel, "Clicked Cancel icon  Button");
            Thread.Sleep(3000);
        }

        public Boolean isStartWithAnEmptyTableDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblStartWithAnEmptyTable);
            return commonMethod.checkElementDisplayed(driver, lblStartWithAnEmptyTable, "Start With An Empty Table Displayed");

        }

        public void setNameYourDcf(String nameYourDcf)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtNameYourDcf, "Clicked dcf name field");
            commonMethod.enterKeys(driver, txtNameYourDcf, nameYourDcf, "Entered dcf name");

        }

        public String getCreateDCFNameText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTitleSection);
            return commonMethod.getElementsText(driver, lblTitleSection);
        }

        public Boolean isMonthlyNameDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTitleSection);
            return commonMethod.checkElementDisplayed(driver, lblTitleSection, "is Monthly Name Displayed");

        }

        public String getParticularsOneLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsOne);
            return commonMethod.getElementsText(driver, lblParticularsOne);
        }

        public String getParticularsTwoLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsTwo);
            return commonMethod.getElementsText(driver, lblParticularsTwo);
        }

        public String getParticularsThreeLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblParticularsThree);
            return commonMethod.getElementsText(driver, lblParticularsThree);
        }

        public void clickOnPhaseSetButton()
        {
            commonMethod.explicitWaitByVisibility(driver, lblPhaseSet);
            commonMethod.clickElement(driver, lblPhaseSet, "Clicked lblPhaseSet  Button");
            Thread.Sleep(3000);
        }

        public String getEndDateLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblEndDate);
            return commonMethod.getElementsText(driver, lblEndDate);
        }

        public void clickOnStartPeriodDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, lblStartDate);
            commonMethod.clickElement(driver, lblStartDate, "clickOnStartPeriodDropdown");
        }

        public String getStartPeriodListOfElementText()
        {
            commonMethod.explicitWaitByVisibility(driver, lstStartPeriod);
            return commonMethod.getElementsText(driver, lstStartPeriod);
        }

        public String getStartDateLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblStartDate);
            return commonMethod.getElementsText(driver, lblStartDate);
        }

        public void clickOnEndPeriodDropdown()
        {

            commonMethod.WaitUntilElementClickable(driver, drpEndPeriod);
            commonMethod.clickOnElement(driver, drpEndPeriod, "Clicked EndPeriod dropdown");
            Thread.Sleep(3000);
        }

        public String getEndPeriodListOfElementText()
        {
            commonMethod.explicitWaitByVisibility(driver, lstEndPeriod);
            return commonMethod.getElementsText(driver, lstEndPeriod);

        }

        public void clickOnPhaseName()
        {
            commonMethod.clickElement(driver, lblPhase, "Clicked PhaseName field");
            Thread.Sleep(3000);
        }

        public void updatePhaseName(String phaseName)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtUpdatePhaseName, "Clicked phaseSetInputName field");
            commonMethod.enterKeys3(driver, txtUpdatePhaseName, phaseName, "Updated Phase Name");
        }

        public Boolean isDiscountingDropdownDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, drpDiscounting, "Discounting Dropdown Displayed");

        }

        public void clickOnDiscountingDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpDiscounting);
            commonMethod.clickElement(driver, drpDiscounting, "Clicked Discounting dropdown");
            Thread.Sleep(3000);
        }

        public Boolean isBeginningOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, drpBeginningOption, "Beginning Option Displayed");

        }

        public Boolean isBeginningListOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, liBeginningOption, "Beginning List Option Displayed");

        }

        public Boolean isMiddleListOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, liMiddleOption, "Middle List Option Displayed");

        }

        public Boolean isEndingListOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, liEndingOption, "Ending List Option Displayed");

        }

        public Boolean isEquityListOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, liEquityOption, "Equity List Option Displayed");
            //updated xpath because previous one was not a valid locator
        }

        public Boolean isEnterpriseListOptionDisplayed()
        {
            return commonMethod.checkElementDisplayed(driver, liEnterpriseOption, "Enterprise List Option Displayed");
            //updated xpath because previous one was not a valid locator
        }

        public Boolean is73MonitorDataInputDropdownDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, drp73MonitorDataInput);
            return commonMethod.checkElementDisplayed(driver, drp73MonitorDataInput, "GravitonX Data Input Dropdown Displayed");

        }

        public Boolean isReturnAnalysisKPIsDropdownDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, drpReturnAnalysisKPIs);
            return commonMethod.checkElementDisplayed(driver, drpReturnAnalysisKPIs, "ReturnAnalysis KPIs Dropdown Displayed");

        }

        public Boolean isSettingsDropdownDisplayed()
        {
            return commonMethod.checkElementPresent(driver, drpSettings, "Settings Dropdown Displayed");

        }

        public void clickOnDiscountingconventionsMiddleOption()
        {
            //commonMethod.explicitWaitByVisibility(driver, drpBeginning);
            //commonMethod.clickElement(driver, drpBeginning, "Clicked Discounting conventions Middle Option");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lstMiddle);
            commonMethod.clickElement(driver, lstMiddle, "Clicked Discounting conventions Middle Option");

        }

        public void clickOnSelectCashflowLineItemOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drpSelectCashflowLineItem);
            commonMethod.clickElement(driver, drpSelectCashflowLineItem, "Clicked Select CashflowLineItem Option");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lstSelectCashflowLineItemOption);
            commonMethod.clickElement(driver, lstSelectCashflowLineItemOption, "Clicked Select CashflowLineItem Option");

        }

        public void clickOnAnnualSelectCashflowLineItemOption(string lineItem)
        {
            commonMethod.explicitWaitByVisibility(driver, drpSelectCashflowLineItem);
            commonMethod.clickElement(driver, drpSelectCashflowLineItem, "Clicked Select clickOnAnnualSelectCashflowLineItemOption Option");
            Thread.Sleep(2000);

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lstAnualLineItem.Replace("${text}", lineItem)));
            commonMethod.clickElement(driver, By.XPath(lstAnualLineItem.Replace("${text}", lineItem)), "click on " + lineItem);


        }

        public void clickOnAttributeLineItemOption(string lineItem)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lstAnualLineItem.Replace("${text}", lineItem)));
            commonMethod.clickElement(driver, By.XPath(lstAnualLineItem.Replace("${text}", lineItem)), "click on " + lineItem);


        }


        public void clickOnSelectConclusionMethodEnterpriseOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drpConclusionMethod);
            commonMethod.clickElement(driver, drpConclusionMethod, "Clicked Select CashflowLineItem Option");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lstEnterprise);
            commonMethod.clickElement(driver, lstEnterprise, "Clicked Select CashflowLineItem Option");

        }

        public void clickOnFullyBuiltDiscountingSystemRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, rdoFullyBuiltDiscountingSystem);
            commonMethod.clickElement(driver, rdoFullyBuiltDiscountingSystem, "Clicked Fully Built Discounting System Radio Button");
            Thread.Sleep(2000);

        }

        public void clickOnConfigureCashflowButton()
        {
            Thread.Sleep(2000);

            commonMethod.WaitUntilElementClickable(driver, btnConfigureCashflow);
            commonMethod.clickOnElement(driver, btnConfigureCashflow, "Clicked ConfigureCashflow Button");
            Thread.Sleep(2000);

        }

        public void clickOnDiscountingconventionsEndingOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drpDiscountingLst);
            commonMethod.clickElement(driver, drpDiscountingLst, "Clicked Discounting conventions Ending Option");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lstEnding);
            commonMethod.clickElement(driver, lstEnding, "Clicked Discounting conventions Ending Option");

        }

        public void clickOnSelectConclusionMethodEquityOption()
        {
            commonMethod.explicitWaitByVisibility(driver, drpConclusionMethod);
            commonMethod.clickElement(driver, drpConclusionMethod, "Select Conclusion Method Equity Option");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lstEquity);
            commonMethod.clickElement(driver, lstEquity, "Select Conclusion Method Equity Option");

        }

        public void setSelectAFlatDiscountRate(String selectAFlatDiscountRate)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, rdoSelectAFlatDiscountRate, "Clicked LineItemName field");
            commonMethod.clickElement(driver, txtSelectAFlatDiscountRate, "Clicked SelectAFlatDiscountRate field");
            commonMethod.clearText(driver, txtSelectAFlatDiscountRate, "cleared SelectAFlatDiscountRate field");
            commonMethod.clearText(driver, txtFlatDiscountRate, "cleared FlatDiscountRate field");
            commonMethod.enterKeys(driver, txtFlatDiscountRate, selectAFlatDiscountRate, "Entered FlatDiscountRate name");
        }

        public void clickOnReturnAnalysisKPIsDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpReturnAnalysisKPIs);
            commonMethod.clickElement(driver, drpReturnAnalysisKPIs, "Clicked Return Analysis KPIs Dropdown");
            Thread.Sleep(2000);

        }

        public Boolean isIrrCheckboxEnabled()
        {
            commonMethod.explicitWaitByVisibility(driver, chkIrr);
            return commonMethod.checkElementEnabled(driver, chkIrr, "is Irr Checkbox Enabled");

        }

        public void clickOnIrrCheckbox()
        {
            commonMethod.explicitWaitByVisibility(driver, chkIrr);
            commonMethod.clickElement(driver, chkIrr, "Clicked Irr checkBox");
            Thread.Sleep(2000);

        }

        public Boolean isNpvCheckboxEnabled()
        {
            commonMethod.explicitWaitByVisibility(driver, chkNpv);
            return commonMethod.checkElementEnabled(driver, chkNpv, "is Npv Checkbox Enabled");

        }

        public void clickOnNpvCheckbox()
        {
            commonMethod.explicitWaitByVisibility(driver, chkNpv);
           
            commonMethod.clickOnElement(driver, chkNpv, "Clicked Npv Checkbox");
            Thread.Sleep(2000);

        }

        public void clickOnDcfSummaryLabel()
        {
            commonMethod.WaitUntilElementClickable(driver, lblDcfSummary);
            commonMethod.clickElement(driver, lblDcfSummary, "Clicked Dcf Summary Label");
            Thread.Sleep(2000);

        }

        public String getNetPresentValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblNetPresentValue);
            return commonMethod.getElementText(driver, lblNetPresentValue, "Get Net Present Value Label Text");
        }

        public void clickOnAttributesTableLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lnkAttributesTable);
            commonMethod.clickElement(driver, lnkAttributesTable, "Clicked Attributes Table Label");
            Thread.Sleep(2000);

        }

        public void setParticularValue(String particularValue)
        {
            Thread.Sleep(3000);
            commonMethod.clickElement(driver, txtParticular, "Clicked Particular field");
            Thread.Sleep(2000);
            //commonMethod.clearText(driver, txtEditParticular, "cleared EditParticular ");
            //Thread.Sleep(2000);
            commonMethod.enterKeys3(driver, txtPerticulars, particularValue, "Entered Particular Value");

            Actions action = new Actions(driver);
            action.MoveByOffset(0, 0).Click().Build().Perform();
        }

        public Double getParticularValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtParticularValue);
            String value = commonMethod.getElementText(driver, txtParticularValue, "Get ParticularValueLabel Text");
            double doubleValue = double.Parse(value);
            return doubleValue;
        }


        public Double getRevenueValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtRevenueValue);
            String value = commonMethod.getElementText(driver, txtRevenueValue, "Get Revenue ValueLabel Text");
            double doubleValue = double.Parse(value);
            return doubleValue;
        }

        public Double getGrossProfitValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtGrossProfitValue);
            String value = commonMethod.getElementText(driver, txtGrossProfitValue, "Get GrossProfit ValueLabel Text");
            double doubleValue = double.Parse(value);
            return doubleValue;
        }

        public Double getDcfSummaryPresentValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPresentValue);
            String value = commonMethod.getElementText(driver, lblPresentValue, "Get ParticularValueLabel Text");
            double doubleValue = double.Parse(value);
            return doubleValue;
        }

        public string getNpvValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblNpvValue);

            return commonMethod.getElementText(driver, lblNpvValue, "Get NpvValueLabel Text");

            /* String[] value = str.Split(' ');
             String npvValue = value[1];
             double doubleValue = double.Parse(npvValue);
             return doubleValue;*/
        }

        public void clickOnSettingsDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpSettings);
            commonMethod.clickElement(driver, drpSettings, "Clicked Settings Button");

        }

        public String getShowTotalsColumnLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblShowTotalsColumn);
            return commonMethod.getElementText(driver, lblShowTotalsColumn, "Get ShowTotalsColumnLabel Text");
        }

        public String getBlankLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lstBlank);
            return commonMethod.getElementText(driver, lstBlank, "Get Blank label Text");
        }

        public void clickOnBlankDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpBlank);
            commonMethod.mouseHover(driver, drpBlank);
            commonMethod.clickElement(driver, drpBlank, "Clicked Blank Dropdown");

        }

        public String getAverageLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lstAverage);
            return commonMethod.getElementText(driver, lstAverage, "Get Average label Text");
        }

        public void clickOnAverageLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAverage);
            commonMethod.clickElement(driver, lstAverage, "Clicked Average label");

        }

        public String getNMFLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lstNMF);
            return commonMethod.getElementText(driver, lstNMF, "Get NMF label Text");
        }

        public void clickOnNMFLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lstNMF);
            commonMethod.clickElement(driver, lstNMF, "Clicked NMF Dropdown");

        }

        public String getSumLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lstSum);
            return commonMethod.getElementText(driver, lstSum, "Get Sum label Text");
        }

        public void clickOnSumLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSum);
            commonMethod.clickOnElement(driver, lstSum, "Clicked Sum label"); 

        }

        public Boolean isTotalColumnDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblTotalColumn);
            //chnaging
            //return commonMethod.checkElementEnabled(driver, lblTotalColumn, "is TotalColumn displayed");
            return commonMethod.checkElementDisplayed(driver, lblTotalColumn, "is TotalColumn displayed");
        }

        public void clickOnPencilIcon()
        {
            // Actions action = new Actions(driver);

            //  action.MoveToElement(txtTotalColumn).Build().Perform();
            commonMethod.explicitWaitByVisibility(driver, txtTotalColumn);
            commonMethod.mouseHover(driver, txtTotalColumn);
            commonMethod.explicitWaitByVisibility(driver, iconPencil);
            commonMethod.mouseHover(driver,iconPencil );
            Thread.Sleep(2000);
            commonMethod.clickOnElement(driver, iconPencil, "Clickinb on pemcil icon");
            //commonMethod.clickElement(driver, iconPencil, "Clicked Blank Dropdown");

        }

        public String getPencilIconBlankLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblBlank);
            return commonMethod.getElementText(driver, lblBlank, "Get Pencil Icon Blank Label Text");
        }

        public String getAttributeTableNMFLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblNMF);
            return commonMethod.getElementText(driver, lblNMF, "Get Attribute Table NMF Label Text");
        }

        public Double getTotalColumnSumVauleLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblTotalColumnSumVaule);
            String str = commonMethod.getElementText(driver, lblTotalColumnSumVaule, "Get Total Column Sum Vaule Text");

            double doubleValue = double.Parse(str);
            return doubleValue;
        }


        public void clickOnBlankLabel()
        {
           
            commonMethod.explicitWaitByVisibility(driver, lstBlank);
            commonMethod.clickOnElement(driver, lstBlank, "Clicked Blank label");

        }

        public Boolean isTotalColumnvaluesDisplayed()
        {
            return commonMethod.checkElementPresent(driver, lblTotalColumnSumVaule, "isTotalColumnvaluesDisplayed");

        }

        //public String getCellTypeUpdatedToastText()
       // {
            //commonMethod.fluentWaitByVisibility(driver, msgCellTypeUpdated);
            //return commonMethod.getElementText(driver, msgCellTypeUpdated, "Get Cell Type Updated Toast Text");
        //}

        public void clickOnConfigurePhaseFormulaToggle()
        {
            commonMethod.explicitWaitByVisibility(driver, btnConfigurePhaseFormula);
            commonMethod.clickElement(driver, btnConfigurePhaseFormula, "Clicked Configure Phase Formula Toggle");
        }

        public void clickOnMaintenanceAlertCheckBox()
        {
            commonMethod.explicitWaitByVisibility(driver, maintenanceAlertCheckBox);
            commonMethod.clickElement(driver, maintenanceAlertCheckBox, "Clicked Maintenance Alert Checkbox");
        }

        public void clickOnBtnIUnderstand()
        {
            commonMethod.explicitWaitByVisibility(driver, btnIUnderstand);
            commonMethod.clickElement(driver, btnIUnderstand, "Clicked I Understand Button");
        }


        public Boolean isYearDisabled(String year)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", year)));
            return commonMethod.checkElementEnabled(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", year)), "is " + year + " year  Disabled");

        }


        public List<String> getMonthHeaders()
        {
            commonMethod.explicitWaitByVisibility(driver, monthHeaders);
            return commonMethod.getListElements(driver, monthHeaders, "Get Month Headers");
        }

        public List<String> getProjectedYears()
        {
            commonMethod.explicitWaitByVisibility(driver, projectedYears);
            return commonMethod.getListElements(driver, projectedYears, "Get Projected Years");
        }


        public String getLastProjectedYears()
        {
            commonMethod.explicitWaitByVisibility(driver, lastProjectedYear);
            return commonMethod.getElementText(driver, lastProjectedYear, "Get Last Projected Years");
        }

        public void clickLastProjectedYears()
        {
            commonMethod.explicitWaitByVisibility(driver, lastProjectedYear);
            commonMethod.clickElement(driver, lastProjectedYear, "Click Last Projected Years");
        }

        public void clickDropDownOption(int index)
        {
            commonMethod.clickElementsByIndex(driver, projectedYears, index, "Click Drop Down Option");
        }


        public By getYear2019()
        {

            return year2019;
        }

        public void hoverIrrCheckBox()
        {
            commonMethod.explicitWaitByVisibility(driver, chkIrr);
            commonMethod.mouseHover(driver, chkIrr);


        }


        public void clickStartDateCalender()
        {
            commonMethod.clickElement(driver, tmpStartDateCalender, "Clicked Start Date Calender");
        }

        public void clickEndDateCalender()
        {
            commonMethod.clickElement(driver, icnEndDateCalender, "Clicked End Date Calender");
        }

        public String getMonthText()
        {
            return commonMethod.getElementText(driver, tmpChooseMonth, "Get Month Text");
        }

        public String getYearText()
        {
            return commonMethod.getElementText(driver, tmpChooseYear, "Get Year Text");
        }
        public void ClickOn73Equity()
        {
            commonMethod.explicitWaitByVisibility(driver, btnEquity);
            commonMethod.clickElement(driver, btnEquity, "Clicking on 73 equit value Button");
        }
        //Adding one method
        public void clickOnStartPeriodDropDown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpStartPeriod);
            commonMethod.clickElement(driver, drpStartPeriod, "Clicked EndPeriod dropdown");
            Thread.Sleep(3000);
        }
        public By getCreateNewDCFLocator()
        {
            return btnCreateANewDCF;
        }
        public void  clickOnOkButtonOfDoYouWishToContinue()
        {
            commonMethod.explicitWaitByVisibility(driver, btnOkForDoYouWishToContinue);
            commonMethod.clickElement(driver, btnOkForDoYouWishToContinue, "CLicking 0n ok button for confirming that edited data is saved and want to contunue");
        }
        public void clickOnAddLineItem()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddLineItem);
            commonMethod.clickElement(driver, btnAddLineItem, "CLicking 0n ok button for confirming that edited data is saved and want to contunue");
        }
     
        public String getTextDiscountRateClose(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(discountRateClose.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(discountRateClose.Replace("${text}", text)), "getting text of discount rate close");
        }
        public String getUpdatingEquityValText()
        {
            commonMethod.explicitWaitByVisibility(driver, txtUpdatingEquityVal);
            return commonMethod.getElementText(driver, txtUpdatingEquityVal, "Getting text of updating equity value and nav");
        }
        public String getIrrCheckBoxHoverText()
        {
            commonMethod.explicitWaitByVisibility(driver, irrText);
            return commonMethod.getElementText(driver, irrText, "Getting text Of irrCheckBox Hover");
        }
        public String getDivText2(String text)
        {
            return commonMethod.getElementText(driver,  By.XPath(divText2.Replace("${text}", text)), "Getting text");
        }
        public void clickOnperiodTypeDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpPeriod);
            commonMethod.clickElement(driver, drpPeriod, "Clicking on Period Type dropdown");
        }
        public void clickOnRolloverButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnRollover);
            commonMethod.clickElement(driver, btnRollover, "Clicking on rollover Button");
        }
        public void chooseValuationDate(string year,string month,string date)
        {
            commonMethod.explicitWaitByVisibility(driver, calendarValuationDate);
            commonMethod.clickElement(driver, calendarValuationDate, "Clicking on calendar of valuation date");
            commonMethod.explicitWaitByVisibility(driver, btnChooseYear);
            commonMethod.clickElement(driver, btnChooseYear, "Clicking on choose year button");
            commonMethod.explicitWaitByVisibility(driver, By.XPath(selectYear.Replace("${year}", year)));
            commonMethod.clickElement(driver, By.XPath(selectYear.Replace("${year}", year)), "Selecting this particular year");

            commonMethod.explicitWaitByVisibility(driver, By.XPath(selectMonth.Replace("${month}", month)));
            commonMethod.clickElement(driver, By.XPath(selectMonth.Replace("${month}", month)), "Selecting this particular month");

            commonMethod.explicitWaitByVisibility(driver, By.XPath(selectDate.Replace("${date}", date)));
            commonMethod.clickElement(driver, By.XPath(selectDate.Replace("${date}", date)), "Selecting this particular date");

        }
        public void clickOnAreYouWillingToReplicateAPastValuationExperienceYesButton()
        {
            commonMethod.explicitWaitByVisibility(driver, yesReplicatePastValuation);
            commonMethod.clickElement(driver, yesReplicatePastValuation, "CLicking on yes button of replicate past valuation experience");
        }
        public void clickOnBinocularsIcon1(string year,string month,string date)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnBinoculars1.Replace("${year}",year).Replace("${month}",month).Replace("${date}",date)));
            commonMethod.clickElement(driver, By.XPath(icnBinoculars1.Replace("${year}", year).Replace("${month}", month).Replace("${date}", date)), "Clicking on 1st BinocularsIcon");
        }
        public void clickOnPencilEditIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnPencil);
            commonMethod.clickElement(driver, icnPencil, "Clickinf on edit dcf table pencil icon");
        }
        public void clickOnBinocularsIcon1OfCopyVersion(string year, string month, string date)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnBinoculars1.Replace("${year}", year).Replace("${month}", month).Replace("${date}", date)));
            commonMethod.clickElementsByIndex(driver, By.XPath(icnBinoculars1.Replace("${year}", year).Replace("${month}", month).Replace("${date}", date)),1, "Clicking on 1st BinocularsIcon copy version");
        }
        public void clickOn2ndBinocularsIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnBinoculars2nd);
            commonMethod.clickElement(driver, icnBinoculars2nd, "Opening the rollovered company");
        }
        public void clickOnLockIconWithoutCheckingCreateDcf()
        {
            commonMethod.explicitWaitByVisibility(driver, icnLock);
            commonMethod.clickElement(driver, icnLock, "Clicked Lock Icon");
            Thread.Sleep(2000);
        }
        public void clickOn1stBinocularsIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnBinoculars1st);
            commonMethod.clickElement(driver, icnBinoculars1st, "Opening the rollovered company");
        }
    }


}
