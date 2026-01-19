import pytest
import time
from pages.login_page import LoginPage
from pages.dashboard_page import DashboardPage
from pages.medication_page import MedicationPage

class TestMedicationCRUD:
    
    def test_create_and_delete_medication(self, driver):
        # 1. Login
        login_page = LoginPage(driver)
        login_page.navigate()
        login_page.login("admin@local.com", "Admin123!")
        
        # 2. Verify Dashboard
        dashboard_page = DashboardPage(driver)
        assert dashboard_page.is_loaded(), "Dashboard did not load"
        dashboard_page.take_screenshot("Dashboard_Loaded")
        
        # 3. Navigate to Medications
        dashboard_page.navigate_to_medications()
        med_page = MedicationPage(driver)
        med_page.take_screenshot("Medications_List_Before")
        
        # 4. Create Medication
        test_med_name = "PyMed_Test"
        med_page.create_medication(
            name=test_med_name,
            generic="Pythonium",
            fabricant="PyPharma", 
            stock=100,
            dosage="500", # Number only as Unit is separate
            unite="mg",
            expiration="2026-12-31",
            classe="Antibiotique",
            description="Test description for automation"
        )
        
        # 5. Verify Creation
        assert med_page.verify_medication_exists(test_med_name), "Medication was not created!"
        med_page.take_screenshot("Medication_Created")
        
        # 6. Delete Medication
        med_page.delete_medication(test_med_name)
        
        # 7. Verify Deletion
        assert not med_page.verify_medication_exists(test_med_name), "Medication was not deleted!"
        med_page.take_screenshot("Medication_Deleted")
