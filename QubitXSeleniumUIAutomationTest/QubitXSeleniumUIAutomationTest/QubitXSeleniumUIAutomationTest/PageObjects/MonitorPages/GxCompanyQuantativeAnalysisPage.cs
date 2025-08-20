using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxCompanyQuantativeAnalysisPage
    {

        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        ///

        public GxCompanyQuantativeAnalysisPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By CompanySelect = By.XPath("//div[text()=' Aaa ']");

        private By SelectData = By.XPath("//span[text()='Data']");

        private By SelectQA = By.XPath("//span[text()='Qualitative Analysis']");
       
        private By tabAddCommentary = By.XPath("//div[@class='large primary']");

        private By TxtTag = By.XPath("//div[contains(@class,'p-autocomplete p-component p-inputwrapper')]//input");
        private By SelectTag = By.XPath("//div[contains(@class, 'c375')]//li");
        private By date = By.XPath("//div[contains(@class , 'text-input__input-wrapper')]//input[@id='input-01']");
        private By SelectDate = By.XPath("//div[contains(@class,'inside-shown-month not-today')]//span[text()='29']");
        private By ConfirmDate = By.XPath("//div[@class='primary small' and contains(text(), 'OK')]");
        private By InputTitle = By.XPath("//div[@class='text-input__input-wrapper']//input");
        private By InputCommentary = By.XPath("//div[@class='textarea']//textarea");

        private By UploadImg = By.XPath("//input[@type='file']");
        private By ToAddDataBtn = By.XPath("//div[@class='medium primary' and text()='Add']");
        private By toast1 = By.XPath("//div[@style='display: inline-block;']");
        private By kebabBtn = By.XPath("//button[contains(@class, 'mat-focus')]//span");
        private By EditBtn = By.XPath("//button[text()=' Edit ']");

        private By SaveEditBtn = By.XPath("//div[text()='Save']");

        private By DeleteBtn = By.XPath("//button[text()=' Delete ']");

        private By NoDeleteBtn = By.XPath("//span[@class='mat-button-wrapper' and text()='No, Go back']");

        private By SaveDeleteBtn = By.XPath("//span[text()='Yes,Delete' ]");

        private By uploadedImg = By.XPath("//div[@class='dropped-file-manager__image-preview-container ng-star-inserted']");
        private By EneterEntity = By.XPath("//div[@class='ng-star-inserted']");
        private By UploadBtn = By.XPath("//div[@class='large primary' and text()='Upload']");

        private By EditedUploadImg = By.XPath("//div[@class='image-preview-container ng-star-inserted']");

        private By AddedData = By.XPath("(//div[@class='col col-10'])[1]");

        private By EditedSavePopup = By.XPath("//span[@class='message']");

        private By DeletePopup = By.XPath("//span[@class='message']");


        private By AddComentaryAgain = By.XPath("//div[@class='medium primary']");

         

        public void SelectCompany()
        {
           // commonMethod.clickElement(driver, CompanySelect, "Select Company");
            commonMethod.clickElement(driver, SelectData, "Select Data");
            commonMethod.clickElement(driver, SelectQA, "select Qualitative Analysis");
        }


       
        public void clickOnTag(string url)
        {
            try
            {
                commonMethod.clickElement(driver, TxtTag, "enter Text");
                // Thread.Sleep(2000);
                commonMethod.enterKeys(driver, TxtTag, url, "Tag Written");

                //Thread.Sleep(2000);
                commonMethod.clickElement(driver, TxtTag, "enter Text");
                // commonMethod.clickElement(driver, SelectTag, "tag selected");

            }
            catch (Exception e) { Console.WriteLine(e.ToString()); }
        }


        public void ClickOnDate()
        {
            try
            {
                commonMethod.clickElement(driver, date, "Add date");
                Thread.Sleep(2000);
                commonMethod.clickElement(driver, SelectDate, "Date Added");
                Thread.Sleep(2000);
                commonMethod.clickElement(driver, ConfirmDate, "Data Added Successfull");

            }
            catch (Exception e) { Console.WriteLine(e.ToString()); }

        }

        public void AddTitle(string title)
        {
            commonMethod.clickElement(driver, InputTitle, "Input Title");
            Thread.Sleep(2000);
            commonMethod.enterKeys(driver, InputTitle, title, "Input title successfully");
        }


        public void AddCommentary(string commentary)
        {
            commonMethod.clickElement(driver, InputCommentary, "add commentary");

            commonMethod.enterKeys(driver, InputCommentary, commentary, "commentary Added successfully");
        }


        public void AddImage(string path)
        {
            //commonMethod.clickElement(driver, UploadImg, "Upload image");
            commonMethod.enterKeys(driver, UploadImg, path, "Uploaded image");
        }


        public void AddData()
        {
            commonMethod.clickElement(driver, ToAddDataBtn, "Added Data Successfully");
        }

        public bool checkForPopupToast(string text)

        {

            By toast = By.XPath($"//div[@style='display: inline-block;']//span[text()='{text}']");

            return commonMethod.checkElementPresent(driver, toast, "Chech for tost");

        }



        //public void EditData()
        //{
        //    commonMethod.clickElement(driver, kebabBtn, "Clicked kebab btn");
        //    Thread.Sleep(2000);
        //    commonMethod.clickElement(driver, EditBtn, "clicked edit btn");
        //}
        public void KebabOption()
        {
            commonMethod.clickElement(driver, kebabBtn, "Clicked kebab btn");
        }
        public void EditDetails()
        {

            //commonMethod.clickElement(driver, kebabBtn, "Clicked kebab btn");
            //Thread.Sleep(2000);
            commonMethod.clickElement(driver, EditBtn, "clicked edit btn");

            // Thread.Sleep(2000);

            //commonMethod.clickElement(driver, InputTitle,  "Data Added Successfully");
            //Thread.Sleep(2000);
            //commonMethod.enterKeys(driver, InputTitle, details , "Details edited successfully");
            //Thread.Sleep(2000);
            //commonMethod.clickElement(driver, SaveEditBtn, "Saved Successfully");


        }
        public void Editing(string details)
        {

            commonMethod.clickElement(driver, InputTitle, "Data Added Successfully");
            Thread.Sleep(2000);
            commonMethod.enterKeys(driver, InputTitle, details, "Details edited successfully");
            Thread.Sleep(2000);
            commonMethod.clickElement(driver, SaveEditBtn, "Saved Successfully");

        }

        public void DeleteData()
        {
            // commonMethod.clickElement(driver, kebabBtn, "searching for delete option");
            commonMethod.clickElement(driver, DeleteBtn, "data deleting");
            Thread.Sleep(2000);
        }

        public void truncateData()
        {
           // commonMethod.explicitWaitByVisibility(driver, SaveDeleteBtn);

            commonMethod.clickElement(driver, SaveDeleteBtn, "data Deleted successfully");

        }


        public bool IsUploadImgPresent()

        {


            return commonMethod.checkElementPresent(driver, UploadImg, "Chech for tost");

        }

       
        public bool IsDatePresent()

        {


            return commonMethod.checkElementPresent(driver, date, "Chech for Date");

        }

        public bool IsTagPresent()

        {


            return commonMethod.checkElementPresent(driver, TxtTag, "Chech for IsTagPresent");

        }

        public bool IsTitlePresent()

        {


            return commonMethod.checkElementPresent(driver, InputTitle, "Chech for Title");

        }


        public bool IsCommentaryPresent()

        {


            return commonMethod.checkElementPresent(driver, InputCommentary, "Chech for Commentary");

        }

        public bool IsUploadedImgPresent()

        {


            return commonMethod.checkElementPresent(driver, uploadedImg, "Chech for Uploaded Image");

        }

        public bool IsUploadedBtnPresent()

        {


            return commonMethod.checkElementPresent(driver, UploadBtn, "Chech for Upload button");

        }

        public bool IsAddedDataPresent()

        {


            return commonMethod.checkElementPresent(driver, AddedData, "check for Data is added ");

        }

        public bool IsEditBtn()

        {


            return commonMethod.checkElementPresent(driver, EditBtn, "check for Edit button ");

        }

        public bool IsDeleteBtn()

        {


            return commonMethod.checkElementPresent(driver, DeleteBtn, "check for Delete button ");

        }

        public bool IsEditedImgUploaded()

        {


            return commonMethod.checkElementPresent(driver, EditedUploadImg, "check for  Image is there  ");

        }


        public bool IsEditedDetailsSaved()

        {


            return commonMethod.checkElementPresent(driver, EditedSavePopup, "check for  Edited details save successfully  ");

        }

        public bool IsNoDeleteOption()

        {


            return commonMethod.checkElementPresent(driver, NoDeleteBtn, " check for  no optin In delete ");

        }

        public bool IsYesDeleteOption()

        {


            return commonMethod.checkElementPresent(driver, SaveDeleteBtn, " check for  Yes optin In delete ");

        }

        public bool IsDeletePopup()

        {


            return commonMethod.checkElementPresent(driver, DeletePopup, " check for  Delete Popup");

        }


        public void AddAgain()
        {
            commonMethod.clickElement(driver, AddComentaryAgain, "Adding details again");
        }





    }


}

