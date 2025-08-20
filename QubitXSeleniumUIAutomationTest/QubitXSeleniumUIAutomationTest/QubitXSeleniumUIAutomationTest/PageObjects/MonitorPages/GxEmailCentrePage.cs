using OpenQA.Selenium;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages

{

    public class GxEmailCentrePage

    {

        IWebDriver driver;

        CommonUtils commonMethod = new CommonUtils();

        Verification validation = new Verification();

        BaseClass baseClass = new BaseClass();


        /// <summary>

        /// <param name="driver"></param>

        /// <param name="_test"></param>

        /// </summary>
        /// 
        public GxEmailCentrePage(IWebDriver driver)

        {

            this.driver = driver;

        }



        private By crtEmailBtn = By.XPath("//button[@class='btn-custom-primary']");

        private By editEmailBtn = By.XPath("((//tr[@class='hover-effect ng-star-inserted']//td)[3]//s73-icon-button[@class='mr-3 ng-star-inserted'])[2]");

        private By prevEmailBtn = By.XPath("((//tr[@class='hover-effect ng-star-inserted']//td)[3]//s73-icon-button[@class='mr-3 ng-star-inserted'])[4]");

        private string elementToDelete = "(//td//div[ @class='container']//div[text()=' ${text} '])//ancestor::tr//div[@class='actions-container']//s73-icon-button[3]";

        private string elementToEdit = "(//td//div[ @class='container']//p[text()=' ${text} '])//ancestor::tr//div[@class='actions-container']//s73-icon-button[2]";

        private string elementToPreview = "(//td//div[ @class='container']//div[text()=' ${text} '])//ancestor::tr//div[@class='actions-container']//s73-icon-button[4]";

        private By emailFormatDropdown = By.XPath("//div[@class='col-6 select-template-dropdown']");

        private By emailFormatName = By.XPath("//div[@class='col-3']//div[text()=' Email Format Name']//following-sibling::div//input");

        private By emailSubject = By.XPath("//div[@class='row editor-row']//input[@data-placeholder='Enter']");

        private By emailBody = By.XPath("//div[(contains(@class,'ql-editor')) and (@contenteditable='true')]");

        private By stringSrchFiled = By.XPath("//input[@class='search-input ng-untouched ng-pristine ng-valid']");

        private string stringTag = "//div[(@class='variable-box ng-star-inserted') and (contains(text(),'${text}'))]";

        private By companyStringTag = By.XPath("//div[(@class='variable-box ng-star-inserted') and (contains(text(),'Company'))]");

        private By recipientStringTag = By.XPath("//div[(@class='variable-box ng-star-inserted') and (contains(text(),'Recipient'))]");

        private By expiryStringTag = By.XPath("//div[(@class='variable-box ng-star-inserted') and (contains(text(),'Expiry'))]");

        private string createdEmailFormat = "//td//div[ @class='container']//div[text()=' ${text} ']";

        private By emailPreview = By.XPath("//button[contains(text(),'Preview')]");

        private By emailSave = By.XPath("//button[(@class='btn-custom-primary')]");

        private By emailSaveDraft = By.XPath("//button[(@class='btn-custom-secondry')]");

        private By checkForInEmailPage = By.XPath("//span[text()='Edit Email Format']");

        private By previewCloseBtn = By.XPath("//div[@class='modal-header']//i[@class='fas fa-times close-icon']");

        private By confirmDelModal = By.XPath("//div[(@id='container') and (text()='Ok, Delete')]");

        private By cancelDelModal = By.XPath("//div[(@id='container') and (text()=' No, Go back ')]");

        private By closeDelModal = By.XPath("//span[text()=\"Delete Email Format?\"]//following-sibling::div//button");






        public void clickOnCreateEmailFormatButton()

        {

            commonMethod.explicitWaitByVisibility(driver, crtEmailBtn);

            commonMethod.clickElement(driver, crtEmailBtn, "Clicked on Add Create Email");

        }

        public void enterEmailFormatName(string text)

        {

            commonMethod.explicitWaitByVisibility(driver, emailFormatName);

            commonMethod.enterKeys(driver, emailFormatName, text, "Enter Email Format Name");

        }



        public void enterEmailFormatSubject(string text)
        {


            commonMethod.enterKeys(driver, emailSubject, text, "Enter Email Subject");

        }

        public void enterEmailFormatBody(string text)

        {

            commonMethod.clickElement(driver, emailBody, "clicked");
            commonMethod.enterKeys(driver, emailBody, text, "Enter body text");

        }



        public void clickOnPreviewEmailFormat()

        {


            commonMethod.clickElement(driver, emailPreview, "Clicked on Preview Email");

        }

        public void emailPreviewClose()

        {

            commonMethod.explicitWaitByVisibility(driver, previewCloseBtn);

            commonMethod.clickElement(driver, previewCloseBtn, "Closed the preview");

        }

        public bool isEmailFormatNamePresent()
        {
            return commonMethod.checkElementPresent(driver, emailFormatName, "Check is Email Format Name present");

        }
        public bool isEmailFormatNameSame(string text)
        {
            return commonMethod.getElementValue(driver, emailFormatName, "Check if entered name is same").Equals(text);

        }
        public bool isEmailFormatSubjectPresent()
        {
            return commonMethod.checkElementPresent(driver, emailSubject, "Check is Email Format Subject present");

        }
        public bool isEmailFormatSubjectSame(string text)
        {
            return commonMethod.getElementValue(driver, emailSubject, "Check if entered subject is same").Equals(text);


        }
        public bool isEmailFormatBodyPresent()
        {
            return commonMethod.checkElementPresent(driver, emailBody, "Check is Email Format Body present");

        }
        public bool isEmailFormatBodySame(string text)
        {
            return commonMethod.getElementText(driver, emailBody, "Check if entered body is same").Equals(text);


        }
        public bool isEmailFormatDropdownPresent()
        {
            return commonMethod.checkElementPresent(driver, emailFormatDropdown, "Check is Email Format Dropdown present");

        }
        public bool isEmailFormatStringSearchPresent()
        {
            return commonMethod.checkElementPresent(driver, stringSrchFiled, "Check is Email Format String search present");

        }
        public bool isEmailFormatCompanyStringPresent()
        {
            return commonMethod.checkElementPresent(driver, companyStringTag, "Check is Email Format Company String present");

        }
        public bool isEmailFormatNameRecipientStringPresent()
        {

            return commonMethod.checkElementPresent(driver, recipientStringTag, "Check is Email Format Recipient String present");

        }
        public bool isEmailFormatNameExpiryStringPresent()
        {
            return commonMethod.checkElementPresent(driver, expiryStringTag, "Check is Email Format Expiry String present");

        }



        public void clickOnSaveAsDraft()
        {
            commonMethod.clickElement(driver, emailSaveDraft, "Clicked on Saved As Draft");
        }

        public bool isEmailFormatDraftSaved(string text)
        {
            By savedEmail = By.XPath($"//td//div[ @class='container']//div//p[text()=' {text} ']");
            return commonMethod.checkElementPresent(driver, savedEmail, "Checking if the email draft is saved");

        }

        public bool isEmailFormatDraftPresent(string text)
        {
            By savedEmail = By.XPath($"//td//div[ @class='container']//div//p[text()=' {text} ']");
            return commonMethod.checkElementPresent(driver, savedEmail, "Checking if the email draft is present");

        }

        public bool checkForPopupToast(string text)
        {
            By toast = By.XPath($"//div[@class='cdk-overlay-container']//span[text()='{text}']");
            return commonMethod.checkElementPresent(driver, toast, "Checked for tost");

        }


        public bool checkDraftTag()
        {
            By tag = By.XPath("//div[@class='ng-star-inserted']//p//following::div//ul");
            return commonMethod.checkElementPresent(driver, tag, "Check for Draft Tag");

        }

        public void clickEmailEditBtn(string text)
        {
            By editEmailBtn = By.XPath(elementToEdit.Replace("${text}", text));
            commonMethod.clickElement(driver, editEmailBtn, "Cicked edit email button");
        }

        public bool isOnEmailFormatPage()
        {
            return commonMethod.checkElementPresent(driver, checkForInEmailPage, "Check if email format page is visible");

        }
        public void clickSaveEmailButton()
        {
            commonMethod.clickElement(driver, emailSave, "Clicked on save email button");
        }
        public bool isEmailFormatPresent(string text)
        {
            By savedEmail = By.XPath(createdEmailFormat.Replace("${text}", text));
            return commonMethod.checkElementPresent(driver, savedEmail, "Checking if the email format is saved");

        }

        public bool isEmailFormatSaved(string text)
        {
            By savedEmail = By.XPath(createdEmailFormat.Replace("${text}", text));
            return commonMethod.checkElementPresent(driver, savedEmail, "Checking if the email format is saved");

        }

        public void clickDeleteEmailFormat(string text)
        {

            By delEmailBtn = By.XPath(elementToDelete.Replace("${text}", text));
            commonMethod.clickElement(driver, delEmailBtn, "Clicked On Delete email Format button");

        }
        public bool checkYesBtnPresentWhileDeleting()
        {

            return commonMethod.checkElementPresent(driver, confirmDelModal, "Check if yes btn present while deleting");
        }
        public bool checkNoBtnPresentWhileDeleting()
        {
            return commonMethod.checkElementPresent(driver, cancelDelModal, "Check if No btn present while deleting");
        }
        public bool checkCloseBtnPresentWhileDeleting()
        {

            return commonMethod.checkElementPresent(driver, closeDelModal, "Check if close btn present while deleting");
        }
        public void clickConfirmDeleteModal()
        {
            commonMethod.clickElement(driver, confirmDelModal, "Confirming the deletion of email format");

        }

        public bool isEmailFormatDeleted(string text)
        {
            By deletedEmail = By.XPath(createdEmailFormat.Replace("${text}", text));
            return !commonMethod.checkElementPresent(driver, deletedEmail, "Checking if the email is deleted");

        }

        public void clickPreviewButton(string text)
        {
            By previewEmailBtn = By.XPath(elementToPreview.Replace("${text}", text));
            commonMethod.clickElement(driver, previewEmailBtn, "Clicked On Preview email Format button");
        }

        public bool isCloseIconPresent()
        {
            By closebtn = By.XPath("//div[@class='modal-header']//i");
            return commonMethod.checkElementPresent(driver, closebtn, "checking if close button present");
        }

        public bool isPreviewEmailSubjectSame(string text)
        {
            By previewSub = By.XPath("(//div[@class='preview-area']//div)[1]");
            return commonMethod.getElementText(driver, previewSub, "check for preview subject").Equals(text);
        }

        public bool isPreviewEmailBodySame(string text)
        {
            By previewBody = By.XPath("(//div[@class='preview-area']//div)[2]");
            return commonMethod.getElementText(driver, previewBody, "check for preview body").Equals(text);
        }
    }



}

