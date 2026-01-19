from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import Select
from pages.base_page import BasePage
import time

class PatientPage(BasePage):
    # Selectors from PatientTable.razor
    ADD_BUTTON = (By.XPATH, "//button[contains(text(), 'Add Patient')]")
    SEARCH_INPUT = (By.CSS_SELECTOR, "input[placeholder='Search...']")
    
    # Form fields from PatientForm.razor
    INPUT_NOM = (By.XPATH, "//label[contains(text(), 'Nom *')]/following-sibling::input")
    INPUT_PRENOM = (By.XPATH, "//label[contains(text(), 'Prénom *')]/following-sibling::input")
    INPUT_EMAIL = (By.XPATH, "//label[contains(text(), 'Email *')]/following-sibling::input")
    INPUT_PHONE = (By.XPATH, "//label[contains(text(), 'Téléphone')]/following-sibling::input")
    INPUT_ADDRESS = (By.XPATH, "//label[contains(text(), 'Adresse *')]/following-sibling::input")
    INPUT_DOB = (By.XPATH, "//label[contains(text(), 'Date de naissance')]/following-sibling::input")
    SELECT_SEXE = (By.XPATH, "//label[contains(text(), 'Sexe')]/following-sibling::select")
    
    SUBMIT_BTN = (By.CSS_SELECTOR, "button[type='submit'].btn-primary")
    
    def ROW_BY_NAME(self, name):
         return (By.XPATH, f"//td[contains(text(), '{name}')]")
    
    def DELETE_BTN_BY_NAME(self, name):
        return (By.XPATH, f"//td[contains(text(), '{name}')]/..//button[contains(@class, 'btn-danger')]")

    def __init__(self, driver):
        super().__init__(driver)
        self.url = "http://localhost:5220/patients"

    def navigate(self):
        self.driver.get(self.url)

    def create_patient(self, nom, prenom, email, phone, adresse, sexe="M", dob="01/01/2000"):
        self.click(self.ADD_BUTTON)
        time.sleep(1)
        
        self.type(self.INPUT_NOM, nom)
        self.type(self.INPUT_PRENOM, prenom)
        self.type(self.INPUT_EMAIL, email)
        self.type(self.INPUT_PHONE, phone)
        self.type(self.INPUT_ADDRESS, adresse)
        self.type(self.INPUT_DOB, dob)
        
        # Select Sexe
        if sexe:
            select_element = self.find(self.SELECT_SEXE)
            Select(select_element).select_by_value(sexe)
        
        self.take_screenshot("Patient_Form_Filled")
        self.click(self.SUBMIT_BTN)
        time.sleep(1)
        
        # Handle success alert from PatientForm.razor
        try:
            alert = self.driver.switch_to.alert
            alert.accept()
        except:
            pass
        
        time.sleep(1)

    def verify_patient_exists(self, name):
        try:
            # Type in search box to filter (handles pagination)
            self.type(self.SEARCH_INPUT, name)
            time.sleep(1) # Wait for debounce/filter
            
            self.find(self.ROW_BY_NAME(name))
            return True
        except:
            return False

    def delete_patient(self, name):
        self.click(self.DELETE_BTN_BY_NAME(name))
        time.sleep(1)
        try:
            alert = self.driver.switch_to.alert
            alert.accept()
        except:
            pass
        time.sleep(1)
