import pytest
import time
from pages.login_page import LoginPage
from pages.dashboard_page import DashboardPage
from pages.patient_page import PatientPage

class TestPatientLifecycle:
    
    def test_create_and_delete_patient(self, driver):
        # 1. Login
        login_page = LoginPage(driver)
        login_page.navigate()
        login_page.login("admin@local.com", "Admin123!")
        
        # 2. Navigate to Patients
        dashboard_page = DashboardPage(driver)
        dashboard_page.is_loaded()
        
        # Navigate using direct URL or menu (PatientPage handles URL)
        patient_page = PatientPage(driver)
        patient_page.navigate()
        patient_page.take_screenshot("Patients_List_Before")
        
        # 3. Create Patient
        timestamp = int(time.time())
        nom = "Patient"
        prenom = f"Test_{timestamp}"
        email = f"patient{timestamp}@test.com"
        phone = f"06" + str(timestamp)[-8:]
        
        patient_page.create_patient(
            nom=nom,
            prenom=prenom,
            email=email,
            phone=phone,
            adresse="123 Python Lane",
            dob="1990-01-01"
        )
        search_term = prenom 
        
        # 4. Verify Creation
        assert patient_page.verify_patient_exists(search_term), f"Patient {search_term} was not created!"
        patient_page.take_screenshot("Patient_Created")
        
        # 5. Delete Patient
        patient_page.delete_patient(search_term)
        
        # 6. Verify Deletion
        assert not patient_page.verify_patient_exists(search_term), f"Patient {search_term} was not deleted!"
        patient_page.take_screenshot("Patient_Deleted")
